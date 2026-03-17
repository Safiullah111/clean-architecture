

namespace VRLBioVeriSys.Application.Services.Contract.UserRoles;

public class UserRoleDto
{
    public Guid UserId { get; set; }
    public List<string> Roles { get; set; } = new();
}
