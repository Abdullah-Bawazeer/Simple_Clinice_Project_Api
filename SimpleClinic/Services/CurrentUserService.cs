using SimpleClinic.Services.IServices;
using System.Security.Claims;

namespace SimpleClinic.Services
{
    public class CurrentUserService :ICurrentUserService
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public CurrentUserService(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        public string? UserId => _contextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

        public string UserName => _contextAccessor.HttpContext?.User?.Identity?.Name;
        public string Role => _contextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Role);    

        public bool IsAuthenticated => _contextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

        public bool IsInRole(string role)
        {
            return _contextAccessor.HttpContext?.User?.IsInRole(role) ?? false;
        }
    }
}
