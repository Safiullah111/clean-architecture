using VRLBioVeriSys.Application.Configurations.GenericServices;
using VRLBioVeriSys.Application.Contract.Common;
using VRLBioVeriSys.Application.Contract.Services.Users;

namespace VRLBioVeriSys.Application.Services.Contract.BiometricDevices;

public interface IBiometricDeviceAppService
{
    Task<ApiResponse<BiometricDeviceDto?>> GetAsync(Guid id);

    Task<ApiResponse<List<BiometricDeviceDto>>> GetListAsync(GetBiometricDeviceListDto input);

    Task<ApiResponse<Guid>> CreateAsync(CreateBiometricDeviceDto input);

    Task<ApiResponse<bool>> UpdateAsync(Guid id, UpdateBiometricDeviceDto input);

    Task<ApiResponse<bool>> DeleteAsync(Guid id);
}
