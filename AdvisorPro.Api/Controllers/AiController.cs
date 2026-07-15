using AdvisorPro.Api.Controllers.Base;
using AdvisorPro.Core.Domain.Entities;
using AdvisorPro.Core.DTO.Ai;
using AdvisorPro.Core.DTO.Portfolio;
using AdvisorPro.Core.Interfaces.Ai;
using AdvisorPro.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdvisorPro.Api.Controllers
{
    [Authorize]
    public class AiController : CustomControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IAiServiceClient _aiServiceClient;

        public AiController(ApplicationDbContext db, IAiServiceClient aiServiceClient)
        {
            _db = db;
            _aiServiceClient = aiServiceClient;
        }

        // POST: api/v1/ai/clients/{clientId}/summary
        [HttpPost("clients/{clientId:guid}/summary")]
        public async Task<ActionResult<AiClientSummaryResponseDto>> GenerateClientSummary(
            Guid clientId,
            CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var client = await GetAccessibleClientAsync(clientId, userId.Value, cancellationToken);
            if (client == null)
            {
                return NotFound();
            }

            var investments = await _db.Investments
                .Where(i => i.ClientId == clientId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync(cancellationToken);

            var totalValue = investments.Sum(i => i.PositionValue);
            var totalProfitLoss = investments.Sum(i => i.ProfitLoss);
            var assetBreakdown = investments
                .GroupBy(i => i.AssetType)
                .Select(group => new AssetBreakdownDto
                {
                    AssetType = group.Key.ToString(),
                    TotalValue = group.Sum(i => i.PositionValue)
                })
                .OrderByDescending(x => x.TotalValue)
                .ToList();

            var request = new AiClientSummaryRequestDto
            {
                ClientProfile = new AiClientProfileDto
                {
                    Id = client.Id,
                    Name = client.Name,
                    RiskLevel = client.RiskLevel.ToString(),
                    InvestmentPreferences = client.InvestmentPreferences
                },
                PortfolioSummary = new AiPortfolioSummaryDto
                {
                    ClientId = client.Id,
                    TotalValue = totalValue,
                    TotalProfitLoss = totalProfitLoss
                },
                AssetBreakdown = assetBreakdown,
                Investments = investments.Select(i => new AiInvestmentDto
                {
                    AssetType = i.AssetType.ToString(),
                    Symbol = i.Symbol,
                    Units = i.Units,
                    PositionValue = i.PositionValue,
                    ProfitLoss = i.ProfitLoss
                }).ToList()
            };

            try
            {
                var result = await _aiServiceClient.GenerateClientSummaryAsync(request, cancellationToken);
                return Ok(result);
            }
            catch (HttpRequestException)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    message = "AI service request failed."
                });
            }
            catch (TaskCanceledException)
            {
                return StatusCode(StatusCodes.Status504GatewayTimeout, new
                {
                    message = "AI service request timed out."
                });
            }
            catch (InvalidOperationException)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    message = "AI service returned an invalid response."
                });
            }
        }

        // POST: api/v1/ai/clients/{clientId}/documents/ingest
        [HttpPost("clients/{clientId:guid}/documents/ingest")]
        public async Task<ActionResult<AiRagDocumentIngestResponseDto>> IngestRagDocument(
            Guid clientId,
            AiRagDocumentIngestRequestDto request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.SourceTitle))
                return BadRequest("Source title is required.");

            if (string.IsNullOrWhiteSpace(request.Text))
                return BadRequest("Document text is required.");

            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var client = await GetAccessibleClientAsync(clientId, userId.Value, cancellationToken);
            if (client == null)
            {
                return NotFound();
            }

            var ragRequest = new AiRagDocumentIngestInternalRequestDto
            {
                DocumentId = Guid.NewGuid().ToString(),
                ClientId = client.Id.ToString(),
                AdvisorId = GetRagAdvisorId(client, userId.Value).ToString(),
                SourceTitle = request.SourceTitle,
                Text = request.Text
            };

            try
            {
                var result = await _aiServiceClient.IngestRagDocumentAsync(ragRequest, cancellationToken);
                return Ok(result);
            }
            catch (HttpRequestException)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    message = "AI service request failed."
                });
            }
            catch (TaskCanceledException)
            {
                return StatusCode(StatusCodes.Status504GatewayTimeout, new
                {
                    message = "AI service request timed out."
                });
            }
            catch (InvalidOperationException)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    message = "AI service returned an invalid response."
                });
            }
        }

        // POST: api/v1/ai/clients/{clientId}/rag/query
        [HttpPost("clients/{clientId:guid}/rag/query")]
        public async Task<ActionResult<AiRagQueryResponseDto>> QueryRag(
            Guid clientId,
            AiRagQueryRequestDto request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Question))
                return BadRequest("Question is required.");

            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var client = await GetAccessibleClientAsync(clientId, userId.Value, cancellationToken);
            if (client == null)
            {
                return NotFound();
            }

            var topK = request.TopK.GetValueOrDefault(4);
            if (topK <= 0)
            {
                topK = 4;
            }

            var ragRequest = new AiRagQueryInternalRequestDto
            {
                Question = request.Question,
                ClientId = client.Id.ToString(),
                AdvisorId = GetRagAdvisorId(client, userId.Value).ToString(),
                TopK = topK
            };

            try
            {
                var result = await _aiServiceClient.QueryRagAsync(ragRequest, cancellationToken);
                return Ok(result);
            }
            catch (HttpRequestException)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    message = "AI service request failed."
                });
            }
            catch (TaskCanceledException)
            {
                return StatusCode(StatusCodes.Status504GatewayTimeout, new
                {
                    message = "AI service request timed out."
                });
            }
            catch (InvalidOperationException)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    message = "AI service returned an invalid response."
                });
            }
        }

        private async Task<Client?> GetAccessibleClientAsync(
            Guid clientId,
            Guid userId,
            CancellationToken cancellationToken)
        {
            var clientQuery = _db.Clients.AsQueryable();

            if (!IsAdmin())
            {
                clientQuery = clientQuery.Where(c => c.AdvisorId == userId);
            }

            return await clientQuery.FirstOrDefaultAsync(c => c.Id == clientId, cancellationToken);
        }

        // Use the client's owning advisor as the RAG scope so admin actions
        // store and query documents under the correct advisor/client metadata.
        private Guid GetRagAdvisorId(Client client, Guid userId)
        {
            return IsAdmin() ? client.AdvisorId : userId;
        }
    }
}
