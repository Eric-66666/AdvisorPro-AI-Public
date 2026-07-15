using AdvisorPro.Core.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AdvisorPro.Api.Controllers.Base
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public abstract class CustomControllerBase : ControllerBase
    {
        protected Guid? GetCurrentUserId()
        {
            var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(idStr))
                return null;

            return Guid.TryParse(idStr, out var id) ? id : null;
        }

        protected bool IsAdmin()
        {
            return User.IsInRole(nameof(AppRoles.Admin));
        }
    }
}
