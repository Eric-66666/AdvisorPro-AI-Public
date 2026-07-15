using AdvisorPro.Api.Controllers.Base;
using AdvisorPro.Core.Domain.IdentityEntities;
using AdvisorPro.Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdvisorPro.Api.Controllers
{
    [Authorize(Roles = nameof(AppRoles.Admin))]
    public class UsersController : CustomControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;

        public UsersController(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager) 
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public record UserListItemDto(Guid Id, string Email, IList<string> Roles);

        // GET: api/v1/users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserListItemDto>>> GetUsers()
        {
            var result = new List<UserListItemDto>();

            var users = await _userManager.Users
                .OrderBy(u => u.Email)
                .ToListAsync();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                result.Add(new UserListItemDto(user.Id, user.Email ?? "", roles));
            }

            return Ok(result);
        }

        public record CreateUserRequest(string Email, string Password, string Role);

        //POST: api/v1/users
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            //validation
            if (string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password) ||
                string.IsNullOrWhiteSpace(request.Role))
            {
                return BadRequest("Email, Password, Role are required");
            }

            if (!Enum.TryParse<AppRoles>(request.Role, out var role))
            {
                return BadRequest("Invalid role");
            }

            if (!await _roleManager.RoleExistsAsync(request.Role))
            {
                return BadRequest("Role does not exist");
            }

            var emailConflict = await _userManager.FindByEmailAsync(request.Email);
            if (emailConflict != null)
            {
                return Conflict("Email already exists");
            }
            //create user and role
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var msg = string.Join("; ", result.Errors.Select(e => e.Description));
                return BadRequest("Failed to create user: " + msg);
            }

            var addRole = await _userManager.AddToRoleAsync(user, request.Role);
            if (!addRole.Succeeded)
            {
                var msg = string.Join("; ", addRole.Errors.Select(e => e.Description));
                return BadRequest("Failed to add role: " + msg);
            }

            return CreatedAtAction(nameof(GetUsers), new { }, null);
        }
    }
}
