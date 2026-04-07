using StorefrontSystem.Entity.Identity;

namespace StorefrontSystem.Business.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(AppUser user, string role);
    }
}
