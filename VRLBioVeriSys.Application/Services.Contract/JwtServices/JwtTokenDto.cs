namespace VRLBioVeriSys.Application.Services.Contract.JwtServices;

public class JwtTokenDto
{
    public string Token { get; set; } = null!;
    public DateTime Expiry { get; set; }
    public string RefreshToken { get; set; } = null!;
    public DateTime RefreshTokenExpiry { get; set; }
}