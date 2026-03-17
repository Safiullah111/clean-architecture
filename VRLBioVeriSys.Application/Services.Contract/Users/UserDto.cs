using VRLBioVeriSys.Application.Contract.Common;

namespace VRLBioVeriSys.Application.Contract.Services.Users;

public class UserDto :EntityDto<Guid>
{
    public string? UserName { get; set; }
    public string? UserEmail { get; set; } 
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public bool IsActive { get; set; }
}
