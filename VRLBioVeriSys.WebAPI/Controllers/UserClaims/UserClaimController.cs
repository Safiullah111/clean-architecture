using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VRLBioVeriSys.Application.Contract.Common;
using VRLBioVeriSys.Application.Services.Contract.UserClaims;

namespace VRLBIOVERISYS.Presentation.Controllers.UserClaims;

[Authorize]
[ApiController]
[Route("api/users/{userId:guid}/claims")]
public class UserClaimController : ControllerBase
{
    private readonly IUserClaimAppService _userClaimAppService;

    public UserClaimController(IUserClaimAppService userClaimAppService)
    {
        _userClaimAppService = userClaimAppService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<UserClaimDto>>>> GetClaims(Guid userId)
    {
        var result = await _userClaimAppService.GetClaimsAsync(userId);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<bool>>> AddClaim(Guid userId, [FromBody] CreateUserClaimDto input)
    {
        var result = await _userClaimAppService.AddClaimAsync(userId, input);
        return Ok(result);
    }

    [HttpDelete]
    public async Task<ActionResult<ApiResponse<bool>>> RemoveClaim(Guid userId, [FromBody] DeleteUserClaimDto input)
    {
        var result = await _userClaimAppService.RemoveClaimAsync(userId, input);
        return Ok(result);
    }

    [HttpPut]
    public async Task<ActionResult<ApiResponse<bool>>> ReplaceClaims(Guid userId, [FromBody] List<UpdateUserClaimDto> input)
    {
        var result = await _userClaimAppService.ReplaceClaimsAsync(userId, input);
        return Ok(result);
    }
}

