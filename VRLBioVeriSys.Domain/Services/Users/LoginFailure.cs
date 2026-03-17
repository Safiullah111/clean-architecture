using VRLBioVeriSys.Domain.Shared.Common.BaseEntity;

namespace VRLBioVeriSys.Domain.Services.Users;

public class LoginFailure : BaseEntity<Guid>
{
    public string Email { get; set; } = string.Empty;
    public string IPAddress { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public DateTime AttemptTime { get; set; } = DateTime.UtcNow;
}
