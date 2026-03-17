namespace VRLBIOVERISYS.Presentation.Controllers.UserRoles;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VRLBioVeriSys.Application.Contract.Common;
using VRLBioVeriSys.Application.Services.Contract.UserRoles;

[Authorize]
[ApiController]
[Route("api/[controller]/{userId}/roles")]
public class UserRoleController : ControllerBase
{
    private readonly IUserRoleAppService _userRoleAppService;

    public UserRoleController(IUserRoleAppService userRoleAppService)
    {
        _userRoleAppService = userRoleAppService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<UserRoleDto>>> GetRoles(Guid userId)
    {
        var result = await _userRoleAppService.GetUserRolesAsync(userId);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<bool>>> AssignRoles(Guid userId, [FromBody] List<string> roles)
    {
        var result = await _userRoleAppService.AssignRolesAsync(userId, roles);
        return Ok(result);
    }

    [HttpPost("{role}")]
    public async Task<ActionResult<ApiResponse<bool>>> AssignRole(Guid userId, string role)
    {
        var result = await _userRoleAppService.AssignRoleAsync(userId, role);
        return Ok(result);
    }

    [HttpDelete("{role}")]
    public async Task<ActionResult<ApiResponse<bool>>> RemoveRole(Guid userId, string role)
    {
        var result = await _userRoleAppService.RemoveRoleAsync(userId, role);
        return Ok(result);
    }
}
