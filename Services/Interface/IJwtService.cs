using Qlabs.Models.Entity;

namespace Qlabs.Services.Interface
{
    public interface IJwtService
    {
        string GenerateToken(Users user, int roleId);
    }
}
