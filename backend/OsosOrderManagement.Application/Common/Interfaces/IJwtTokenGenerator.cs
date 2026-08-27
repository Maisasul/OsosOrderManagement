using OsosOrderManagement.Domain.Entities;

namespace OsosOrderManagement.Application.Common.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
    }
}
