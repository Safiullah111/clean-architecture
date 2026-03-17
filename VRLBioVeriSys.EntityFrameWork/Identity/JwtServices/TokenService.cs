using System.Security.Cryptography;
using VRLBioVeriSys.Domain.Services.JwtServices;
using VRLBioVeriSys.Domain.Services.Users;
using VRLBioVeriSys.EntityFrameWork.Identity;
using VRLBioVeriSys.EntityFrameWork.Identity.JwtServices;

namespace VRLBIOVERISYS.EntityFrameWork.Identity.JwtServices;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public class TokenService : ITokenService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtSettings _jwtSettings;

    public TokenService(
        UserManager<ApplicationUser> userManager,
        IOptions<JwtSettings> jwtSettings)
    {
        _userManager = userManager;
        _jwtSettings = jwtSettings.Value;
    }

    public JwtToken GenerateJwtToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.UserEmail),
            new Claim(ClaimTypes.Name, user.UserName ?? "")
        };

        var key = new SymmetricSecurityKey(
       Encoding.UTF8.GetBytes(_jwtSettings.Key)
   );
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expiry = DateTime.UtcNow.AddMinutes(60);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: expiry,
            signingCredentials: creds
        );

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);
        var refreshToken = GenerateRefreshToken();

        return new JwtToken
        {
            Token = accessToken,
            Expiry = expiry,
            RefreshToken = refreshToken,
            RefreshTokenExpiry = DateTime.UtcNow.AddDays(7)
        };
    }


    public string GenerateRefreshToken()
    {
        var randomBytes = new byte[32];
        RandomNumberGenerator.Fill(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }

    public async Task SetRefreshTokenAsync(User user, string token, DateTime expiry)
    {
        var applicationUser = await _userManager.FindByIdAsync(user.Id.ToString());

        if (applicationUser == null)
            throw new Exception("Identity user not found.");

        await _userManager.SetAuthenticationTokenAsync(
            applicationUser,
            IdentityTokenProvider.Provider,
            IdentityTokenProvider.RefreshToken,
            token
        );
    }

    public async Task<string?> GetRefreshTokenAsync(User user)
    {
        var applicationUser = await _userManager.FindByIdAsync(user.Id.ToString());

        if (applicationUser == null)
            throw new Exception("Identity user not found.");

        return await _userManager.GetAuthenticationTokenAsync(
            applicationUser,
            IdentityTokenProvider.Provider,
            IdentityTokenProvider.RefreshToken
        );
    }

    public async Task RemoveRefreshTokenAsync(User user)
    {
        var applicationUser = await _userManager.FindByIdAsync(user.Id.ToString());

        if (applicationUser == null)
            throw new Exception("Identity user not found.");

        await _userManager.RemoveAuthenticationTokenAsync(
            applicationUser,
            IdentityTokenProvider.Provider,
            IdentityTokenProvider.RefreshToken
        );
    }

    public bool ValidateRefreshToken(string token, string? savedToken, DateTime expiry)
    {
        if (savedToken == null) return false;
        if (savedToken != token) return false;

        return true;
    }
}