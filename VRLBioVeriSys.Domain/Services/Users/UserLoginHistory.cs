using VRLBioVeriSys.Domain.Shared.Common.BaseEntity;

namespace VRLBioVeriSys.Domain.Services.Users;

public class UserLoginHistory : BaseEntity<Guid>
{
    public Guid? UserId { get; set; }
    public DateTime LoginTime { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? DeviceId { get; set; }
    public LoginSource Source { get; set; }
    public bool IsSuccess { get; set; }
    public string? FailureReason { get; set; }
}
