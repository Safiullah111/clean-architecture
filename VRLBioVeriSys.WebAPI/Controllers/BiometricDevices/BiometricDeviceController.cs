using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VRLBioVeriSys.Application.Contract.Common;
using VRLBioVeriSys.Application.Services.Contract.BiometricDevices;

namespace VRLBIOVERISYS.Presentation.Controllers.BiometricDevices;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BiometricDeviceController : ControllerBase
{
    private readonly IBiometricDeviceAppService _biometricDeviceAppService;

    public BiometricDeviceController(IBiometricDeviceAppService biometricDeviceAppService)
    {
        _biometricDeviceAppService = biometricDeviceAppService;
    }

    [HttpPost("create-biometric-device")]
    public async Task<ActionResult<ApiResponse<Guid>>> CreateAsync([FromBody] CreateBiometricDeviceDto request)
    {
        return Ok(await _biometricDeviceAppService.CreateAsync(request));
    }

    [HttpGet("get-biometric-device-by/{id}")]
    public async Task<ActionResult<ApiResponse<BiometricDeviceDto?>>> GetByIdAsync(Guid id)
    {
        return Ok(await _biometricDeviceAppService.GetAsync(id));
    }

    [HttpGet("get-biometric-device-list")]
    public async Task<ActionResult<ApiResponse<List<BiometricDeviceDto>>>> GetListAsync([FromQuery] GetBiometricDeviceListDto input)
    {
        return Ok(await _biometricDeviceAppService.GetListAsync(input));
    }

    [HttpPut("update-biometric-device")]
    public async Task<ActionResult<ApiResponse<bool>>> UpdateAsync(Guid id, [FromBody] UpdateBiometricDeviceDto request)
    {
        return Ok(await _biometricDeviceAppService.UpdateAsync(id, request));
    }

    [HttpDelete("delete-biometric-device/{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteAsync(Guid id)
    {
        return Ok(await _biometricDeviceAppService.DeleteAsync(id));
    }
}

