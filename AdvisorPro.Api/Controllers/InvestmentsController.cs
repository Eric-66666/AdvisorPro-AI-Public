using AdvisorPro.Api.Controllers.Base;
using AdvisorPro.Core.Domain.Entities;
using AdvisorPro.Core.DTO.Investments;
using AdvisorPro.Core.Enums;
using AdvisorPro.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdvisorPro.Api.Controllers
{
    [Authorize]
    public class InvestmentsController : CustomControllerBase
    {
        private readonly ApplicationDbContext _db;

        public InvestmentsController(ApplicationDbContext db)
        {
            _db = db;
        }


        //Advisor: can only see their own data
        //Admin: can see all data


        //GET: api/v1/investments/by-client/{clientId}
        [HttpGet("by-client/{clientId:guid}")]
        public async Task<ActionResult<IEnumerable<InvestmentListItemDto>>> GetInvestmentsByClient(Guid clientId)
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
                return NotFound();


            var investments = await _db.Investments
                .Where(i => i.ClientId == clientId)
                .OrderByDescending(i => i.CreatedAt)
                .Select(i => new InvestmentListItemDto
                {
                    Id = i.Id,
                    ClientId = i.ClientId,
                    AssetType = i.AssetType.ToString(),
                    Symbol = i.Symbol,
                    Units = i.Units,
                    AveragePrice = i.AveragePrice,
                    CurrentPrice = i.CurrentPrice,
                    PositionValue = i.PositionValue,
                    ProfitLoss = i.ProfitLoss,
                    CreatedAt = i.CreatedAt
                })
                .ToListAsync();

            return Ok(investments);
        }

        //GET: api/v1/investments/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<InvestmentDetailDto>> GetInvestmentById(Guid id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var query = _db.Investments
                .Include(i => i.Client)
                .AsQueryable();

            if (!IsAdmin())
            {
                query = query.Where(i => i.Client != null && i.Client.AdvisorId == userId.Value);
            }

            var investment = await query.FirstOrDefaultAsync(i => i.Id == id);

            if (investment == null)
            {
                return NotFound();
            }

            var dto = new InvestmentDetailDto
            {
                Id = investment.Id,
                ClientId = investment.ClientId,
                AssetType = investment.AssetType.ToString(),
                Symbol = investment.Symbol,
                Units = investment.Units,
                AveragePrice = investment.AveragePrice,
                CurrentPrice = investment.CurrentPrice,
                PositionValue = investment.PositionValue,
                ProfitLoss = investment.ProfitLoss,
                CreatedAt = investment.CreatedAt
            };

            return Ok(dto);
        }

        //POST: api/v1/investments
        [HttpPost]
        public async Task<ActionResult<InvestmentDetailDto>> CreateInvestment(CreateInvestmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!Enum.TryParse(dto.AssetType, out AssetType assetType))
            {
                return BadRequest("Invalid asset type");
            }

            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            //check if the client exists and belongs to the current user
            var clientQuery = _db.Clients.AsQueryable();
            if (!IsAdmin())
            {
                clientQuery = clientQuery.Where(c => c.AdvisorId == userId.Value);
            }

            var client = await clientQuery.FirstOrDefaultAsync(c => c.Id == dto.ClientId);
            if (client == null)
            {
                return NotFound("Client not found");
            }

            var investment = new Investment
            {
                Id = Guid.NewGuid(),
                ClientId = dto.ClientId,
                AssetType = assetType,
                Symbol = dto.Symbol,
                Units = dto.Units,
                AveragePrice = dto.AveragePrice,
                CurrentPrice = dto.CurrentPrice,
                CreatedAt = DateTime.UtcNow
            };

            _db.Investments.Add(investment);
            await _db.SaveChangesAsync();

            var result = new InvestmentDetailDto
            {
                Id = investment.Id,
                ClientId = investment.ClientId,
                AssetType = investment.AssetType.ToString(),
                Symbol = investment.Symbol,
                Units = investment.Units,
                AveragePrice = investment.AveragePrice,
                CurrentPrice = investment.CurrentPrice,
                PositionValue = investment.PositionValue,
                ProfitLoss = investment.ProfitLoss,
                CreatedAt = investment.CreatedAt
            };

            return CreatedAtAction(nameof(GetInvestmentById), new { id = investment.Id}, result);
        }

        //PUT: api/v1/investments/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateInvestment(Guid id, UpdateInvestmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!Enum.TryParse(dto.AssetType, out AssetType assetType))
            {
                return BadRequest("Invalid asset type");
            }

            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var query = _db.Investments
                .Include(i => i.Client)
                .AsQueryable();

            if (!IsAdmin())
            {
                query = query.Where(i => i.Client != null && i.Client.AdvisorId == userId.Value);
            }

            var investment = await query.FirstOrDefaultAsync(i => i.Id == id);
            if (investment == null)
            {
                return NotFound();
            }

            investment.AssetType = assetType;
            investment.Symbol = dto.Symbol;
            investment.Units = dto.Units;
            investment.AveragePrice = dto.AveragePrice;
            investment.CurrentPrice = dto.CurrentPrice;

            await _db.SaveChangesAsync();

            return NoContent();
        }

        //DELETE: api/v1/investments/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteInvestment(Guid id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var query = _db.Investments
                .Include(i => i.Client)
                .AsQueryable();

            if (!IsAdmin())
            {
                query = query.Where(i => i.Client != null && i.Client.AdvisorId == userId.Value);
            }

            var investment = await query.FirstOrDefaultAsync(i => i.Id == id);

            if (investment == null)
            {
                return NotFound();
            }

            _db.Investments.Remove(investment);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
