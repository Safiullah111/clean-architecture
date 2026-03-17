using VRLBioVeriSys.Domain.Services.Users;

namespace VRLBioVeriSys.Application.Services.Contract.Authentication;

public class LoginRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    /// <summary>Source of the login attempt (Web, Fingerprint, Mobile, Api). Defaults to Api when not provided.</summary>
    public LoginSource? Source { get; set; }
    /// <summary>Device identifier, e.g. for biometric/fingerprint devices.</summary>
    public Guid? DeviceId { get; set; }
    /// <summary>Client IP address. Can be set from server from request context.</summary>
    public string? IpAddress { get; set; }
    /// <summary>Client User-Agent. Can be set from server from request context.</summary>
    public string? UserAgent { get; set; }
}

