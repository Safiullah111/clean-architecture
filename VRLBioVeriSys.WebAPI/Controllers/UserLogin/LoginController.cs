using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VRLBioVeriSys.Application.Contract.Common;
using VRLBioVeriSys.Application.Services.Contract.Authentication;
using VRLBioVeriSys.Application.Services.Contract.JwtServices;

namespace VRLBIOVERISYS.Presentation.Controllers.UserLogin;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class LoginController : ControllerBase
{
    private readonly ILoginAppService _loginAppService;

    public LoginController(ILoginAppService loginAppService)
    {
        _loginAppService = loginAppService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<JwtTokenDto>>> LoginAsync([FromBody] LoginRequestDto login)
    {
        if (login.IpAddress == null)
            login.IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        if (login.UserAgent == null)
            login.UserAgent = HttpContext.Request.Headers.UserAgent.FirstOrDefault();
        var result = await _loginAppService.LoginAsync(login);
        return Ok(result);
    }



    [Authorize]
    [HttpPost("log-out")]
    public async Task<ActionResult<ApiResponse<JwtTokenDto>>> LogOutAsync()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            var error = new ApiError
            {
                Code = "InvalidUserId",
                Message = "User identifier is missing or invalid."
            };

            return Unauthorized(ApiResponse<JwtTokenDto>.Fail(error));
        }

        var result = await _loginAppService.LogoutAsync(userId);
        return Ok(result);
    }



    [AllowAnonymous]
    [HttpPost("refresh-token")]
    public async Task<ActionResult<ApiResponse<JwtTokenDto>>> RefreshTokenAsync([FromBody] RefreshTokenRequestDto refresh)
    {
        var result = await _loginAppService.RefreshTokenAsync(refresh);
        return Ok(result);
    }
}
