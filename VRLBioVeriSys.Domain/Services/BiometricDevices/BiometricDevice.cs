using VRLBioVeriSys.Domain.Shared.Common.BaseEntity;

namespace VRLBIOVERISYS.Domain.Services.BiometricDevices;

public class BiometricDevice : BaseEntity<Guid>
{
    public string DeviceName { get; set; } = string.Empty;
    public string DeviceMacAddress { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }
    public string? Location { get; set; }
    public bool IsActive { get; set; } = true;
}
