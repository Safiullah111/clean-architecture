using VRLBioVeriSys.Domain.Shared.Common.BaseEntity;
using System.ComponentModel.DataAnnotations.Schema;

namespace VRLBioVeriSys.Domain.Services.Users;

public class UserLogin : BaseEntity<Guid>
{
    public Guid UserId { get; set; }
    public string Email { get; set; }
    public bool IsSuccessful { get; set; }
    public string IPAddress { get; set; } = string.Empty;
    public string? UserAgent { get; set; }
    public string LoginProvider { get; set; } = string.Empty;
    public string ProviderDisplayName { get; set; }= string.Empty;
    public string ProviderKey { get; set; }= string.Empty;
    public DateTime LoginTime { get; set; } = DateTime.UtcNow;
    public User? User { get; set; }
}

