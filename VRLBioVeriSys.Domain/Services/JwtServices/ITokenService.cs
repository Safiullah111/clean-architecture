using VRLBioVeriSys.Domain.Services.Users;

namespace VRLBioVeriSys.Domain.Services.JwtServices;


public interface ITokenService
{
    JwtToken GenerateJwtToken(User user);
    string GenerateRefreshToken();
    Task SetRefreshTokenAsync(User user, string token, DateTime expiry);
    Task<string?> GetRefreshTokenAsync(User user);
    Task RemoveRefreshTokenAsync(User user);
    bool ValidateRefreshToken(string token, string? savedToken, DateTime expiryDate);
}