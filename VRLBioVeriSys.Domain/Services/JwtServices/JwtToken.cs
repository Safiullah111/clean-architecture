

namespace VRLBioVeriSys.Domain.Services.JwtServices;

public class JwtToken
{
    public string Token { get; set; } = null!;
    public DateTime Expiry { get; set; }
    public string RefreshToken { get; set; } = null!;
    public DateTime RefreshTokenExpiry { get; set; }
}
