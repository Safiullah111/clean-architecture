using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VRLBioVeriSys.Application.Contract.Common;
using VRLBioVeriSys.Application.Contract.Services.Users;

namespace VRLBIOVERISYS.Presentation.Controllers.Users;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IUserAppServices _userAppServices;

    public UserController(IUserAppServices userAppServices)
    {
        _userAppServices = userAppServices;
    }


    [HttpPost("create-user")]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateUser(CreateUserDto request)
    {

        return Ok(await _userAppServices.CreateAsync(request));
    }

    [HttpGet("get-user-by/{id}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetUserById(Guid id)
    {

        return Ok(await _userAppServices.GetAsync(id));
    }

    [HttpGet("get-user-list")]
    public async Task<ActionResult<ApiResponse<List<UserDto>>>> GetUserListAsync([FromQuery] GetUserListDto userListDto)
    {

        return Ok(await _userAppServices.GetListAsync(userListDto));
    }

    [HttpPut("update-user")]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateUserAsync(Guid id, UpdateUserDto update)
    {

        return Ok(await _userAppServices.UpdateAsync(id,update));
    }

    [HttpDelete("delete-user/{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteUserAsync(Guid id)
    {

        return Ok(await _userAppServices.DeleteAsync(id));
    }
}
