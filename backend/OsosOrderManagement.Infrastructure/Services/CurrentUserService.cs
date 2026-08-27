using Microsoft.AspNetCore.Http;
using OsosOrderManagement.Application.Common.Interfaces;
using System.Security.Claims;

namespace OsosOrderManagement.Infrastructure.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int UserId
        {
            get
            {
                var userId = _httpContextAccessor.HttpContext?
                    .User
                    .FindFirstValue(ClaimTypes.NameIdentifier);
                return int.Parse(userId!);
            }
        }
    }
}
