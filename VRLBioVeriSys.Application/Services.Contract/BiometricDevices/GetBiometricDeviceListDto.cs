using VRLBioVeriSys.Application.Contract.Common;

namespace VRLBioVeriSys.Application.Services.Contract.BiometricDevices;

public class GetBiometricDeviceListDto : PaginationDto
{
    public string? Filter { get; set; } = string.Empty;
}

