using VRLBioVeriSys.Application.Contract.Common;

namespace VRLBioVeriSys.Application.Services.Contract.BiometricDevices
{
    public class UpdateBiometricDeviceDto : EntityDto<Guid>
    {
        public string DeviceName { get; set; } = string.Empty;
        public string DeviceMacAddress { get; set; } = string.Empty;
        public string? SerialNumber { get; set; }
        public string? Location { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
