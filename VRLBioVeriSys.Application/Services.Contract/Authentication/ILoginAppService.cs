using VRLBioVeriSys.Application.Contract.Common;
using VRLBioVeriSys.Application.Services.Contract.JwtServices;

namespace VRLBioVeriSys.Application.Services.Contract.Authentication;

public interface ILoginAppService
{
    Task<ApiResponse<JwtTokenDto>> LoginAsync(LoginRequestDto login);
    Task<ApiResponse<JwtTokenDto>> LogoutAsync(Guid userId);
    Task<ApiResponse<JwtTokenDto>> RefreshTokenAsync(RefreshTokenRequestDto requestDto);
}