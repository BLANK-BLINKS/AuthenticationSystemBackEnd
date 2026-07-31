using Authentication.API.Models;

namespace Authentication.API.Interfaces
{
    public interface ITokenService
    {
        Task<string> CreateTokenAsync(AplicationUser user);

        string GenerateRefreshToken();
    }
}
