using AdvisorPro.Api.Controllers.Base;
using AdvisorPro.Core.Domain.Entities;
using AdvisorPro.Core.DTO.Clients;
using AdvisorPro.Core.Enums;
using AdvisorPro.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace AdvisorPro.Api.Controllers
{
    [Authorize]
    public class ClientsController : CustomControllerBase
    {
        private readonly ApplicationDbContext _db;

        public ClientsController(ApplicationDbContext db)
        {
            _db = db;
        }

        //Advisor: can only see their own data
        //Admin: can see all data


        // GET: api/v1/clients
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientListItemDto>>> GetClients()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var query = _db.Clients.AsQueryable();

            if (!IsAdmin())
            {
                query = query.Where(c => c.AdvisorId == userId.Value);
            }

            var cliens = await query
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new ClientListItemDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Email = c.Email,
                    Phone = c.Phone,
                    RiskLevel = c.RiskLevel.ToString(),
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();

            return Ok(cliens);
        }

        // GET: api/v1/clients/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ClientDetailDto>> GetClient(Guid id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var query = _db.Clients.AsQueryable();

            if (!IsAdmin())
            {
                query = query.Where(c => c.AdvisorId == userId.Value);
            }

            var client = await query.FirstOrDefaultAsync(c => c.Id == id);

            if (client == null)
            {
                return NotFound();
            }

            var dto = new ClientDetailDto
            {
                Id = client.Id,
                AdvisorId = client.AdvisorId,
                Name = client.Name,
                Email = client.Email,
                Phone = client.Phone,
                RiskLevel = client.RiskLevel.ToString(),
                InvestmentPreferences = client.InvestmentPreferences,
                CreatedAt = client.CreatedAt
            };

            return Ok(dto);
        }

        // POST: api/v1/clients
        [HttpPost]
        public async Task<ActionResult<ClientDetailDto>> CreateClient(CreateClientDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if(!Enum.TryParse(dto.RiskLevel, out RiskLevel riskLevel))
            {
                return BadRequest("Invalid risk level");
            }



            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var client = new Client
            {
                Id = Guid.NewGuid(),
                AdvisorId = userId.Value,
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                RiskLevel = riskLevel,
                InvestmentPreferences = dto.InvestmentPreferences,
                CreatedAt = DateTime.UtcNow
            };

            _db.Clients.Add(client);
            await _db.SaveChangesAsync();



            var result = new ClientDetailDto
            {
                Id = client.Id,
                AdvisorId = userId.Value,
                Name = client.Name,
                Email = client.Email,
                Phone = client.Phone,
                RiskLevel = client.RiskLevel.ToString(),
                InvestmentPreferences = client.InvestmentPreferences,
                CreatedAt = client.CreatedAt
            };

            return CreatedAtAction(nameof(GetClient), new { id = client.Id}, result);
        }

        //PUT: api/v1/clients/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateClient(Guid id, UpdateClientDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!Enum.TryParse(dto.RiskLevel, out RiskLevel riskLevel))
            {
                return BadRequest("Invalid risk level");
            }

            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var query = _db.Clients.AsQueryable();
            if (!IsAdmin())
            {
                query = query.Where(c => c.AdvisorId == userId.Value);
            }

            var client = await query.FirstOrDefaultAsync(c => c.Id == id);

            if (client == null)
            {
                return NotFound();
            }

            client.Name = dto.Name;
            client.Email = dto.Email;
            client.Phone = dto.Phone;
            client.RiskLevel = riskLevel;
            client.InvestmentPreferences = dto.InvestmentPreferences;

            await _db.SaveChangesAsync();

            return NoContent();
        }

        //DELETE: api/v1/clients/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteClient(Guid id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var query = _db.Clients.AsQueryable();
            if (!IsAdmin())
            {
                query = query.Where(c => c.AdvisorId == userId.Value);
            }

            var client = await query.FirstOrDefaultAsync(c => c.Id == id);

            if (client == null)
            {
                return NotFound();
            }

            _db.Clients.Remove(client);
            await _db.SaveChangesAsync();

            return NoContent();
        }

    }
}
