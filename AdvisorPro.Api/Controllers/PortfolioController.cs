using AdvisorPro.Api.Controllers.Base;
using AdvisorPro.Core.DTO.Portfolio;
using AdvisorPro.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdvisorPro.Api.Controllers
{
    [Authorize]
    public class PortfolioController : CustomControllerBase
    {
        private readonly ApplicationDbContext _db;

        public PortfolioController(ApplicationDbContext db)
        {
            _db = db;
        }

        //GET: api/v1/portfolio/{clientId}/summary
        [HttpGet("{clientId:guid}/summary")]
        public async Task<ActionResult<PortfolioSummaryDto>> GetPortfolioSummary(Guid clientId)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var clientQuery = _db.Clients.AsQueryable();

            if (!IsAdmin())
            {
                clientQuery = clientQuery.Where(c => c.AdvisorId == userId.Value);
            }

            var clientExists = await clientQuery.AnyAsync(c => c.Id == clientId);
            if (!clientExists)
            {
                return NotFound();
            }



            //Investment
            var investments = await _db.Investments
                .Where(i => i.ClientId == clientId)
                .ToListAsync();


            //No investment
            if (investments.Count == 0)
            {
                var result = new PortfolioSummaryDto
                {
                    ClientId = clientId,
                    TotalValue = 0,
                    TotalProfitLoss = 0,
                    AssetBreakdown = new List<AssetBreakdownDto>()
                };
                return Ok(result);
            }

            //Have investment
            var totalValue = investments.Sum(i => i.PositionValue);
            var totalProfitloss = investments.Sum(i => i.ProfitLoss);
            var assetBreakdown = investments
                .GroupBy(i => i.AssetType)
                .Select(group => new AssetBreakdownDto
                {
                    AssetType = group.Key.ToString(),
                    TotalValue = group.Sum(i => i.PositionValue)
                })
                .OrderByDescending(x => x.TotalValue)
                .ToList();

            var summary = new PortfolioSummaryDto
            {
                ClientId = clientId,
                TotalValue = totalValue,
                TotalProfitLoss = totalProfitloss,
                AssetBreakdown = assetBreakdown
            };

            return Ok(summary);
        }
    }
}
