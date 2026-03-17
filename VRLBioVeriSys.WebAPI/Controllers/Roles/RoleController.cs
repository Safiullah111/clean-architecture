using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VRLBioVeriSys.Application.Contract.Common;
using VRLBioVeriSys.Application.Contract.Services.Roles;

namespace VRLBIOVERISYS.Presentation.Controllers.Roles;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class RoleController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IRoleAppService _roleAppService;

    public RoleController(IMediator mediator, IRoleAppService roleAppService)
    {
        _mediator = mediator;
        _roleAppService = roleAppService;
    }
    // [Authorize]
    [HttpPost("create-role")]
    //[AuthorizePermission(Permissions.Roles.Create)]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateRole(CreateRoleDto request)
    {
        return Ok(await _roleAppService.CreateAsync(request));
    }

    [Authorize]
    [HttpGet("get-role-by-id/{id}")]
    public async Task<ActionResult<ApiResponse<RoleDto>>> GetRoleById(Guid id)
    {
        return Ok(await _roleAppService.GetAsync(id));
    }

    [HttpGet("get-role-list")]
    public async Task<ActionResult<ApiResponse<List<RoleDto>>>> GetRoleListAsync([FromQuery] GetRoleListDto roleListDto)
    {
        return Ok(await _roleAppService.GetListAsync(roleListDto));
    }
    [Authorize]
    [HttpPut("update-role-by/{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateRoleAsync(Guid id, UpdateRoleDto roleDto)
    {
        return Ok(await _roleAppService.UpdateAsync(id, roleDto));
    }
}
