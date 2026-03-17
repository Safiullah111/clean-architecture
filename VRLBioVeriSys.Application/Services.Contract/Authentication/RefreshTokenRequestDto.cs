

namespace VRLBioVeriSys.Application.Services.Contract.Authentication;

public class RefreshTokenRequestDto
{
    public string Token { get; set; }
    public string UserEmail { get; set; }
    public string UserName { get; set; }
}