using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using VRLBioVeriSys.Application.Contract.Common;
using VRLBioVeriSys.Application.Services.Contract.RoleClaims;

namespace VRLBIOVERISYS.Presentation.Controllers.RoleClaims;

[ApiController]
[Route("api/roles/{roleId:guid}/claims")]
public class RoleClaimController : ControllerBase
{
    private readonly IRoleClaimAppService _roleClaimAppService;

    public RoleClaimController(IRoleClaimAppService roleClaimAppService)
    {
        _roleClaimAppService = roleClaimAppService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<RoleClaimDto>>>> GetClaims(Guid roleId)
    {
        var result = await _roleClaimAppService.GetClaimsAsync(roleId);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<bool>>> AddClaim(Guid roleId, [FromBody] CreateRoleClaimDto input)
    {
        var result = await _roleClaimAppService.AddClaimAsync(roleId, input);
        return Ok(result);
    }

    [HttpDelete]
    public async Task<ActionResult<ApiResponse<bool>>> RemoveClaim(Guid roleId, [FromBody] DeleteRoleClaimDto input)
    {
        var result = await _roleClaimAppService.RemoveClaimAsync(roleId, input);
        return Ok(result);
    }

    [HttpPut]
    public async Task<ActionResult<ApiResponse<bool>>> ReplaceClaims(Guid roleId, [FromBody] List<UpdateRoleClaimDto> input)
    {
        var result = await _roleClaimAppService.ReplaceClaimsAsync(roleId, input);
        return Ok(result);
    }
}

