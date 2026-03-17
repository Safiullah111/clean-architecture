using VRLBioVeriSys.Domain.Shared.Common.BaseEntity;
using System.ComponentModel.DataAnnotations.Schema;
using VRLBioVeriSys.Domain.Services.Users;
using VRLBioVeriSys.Domain.Services.Roles;

namespace VRLBIOVERISYS.Domain.Services.UserRoles;

public class UserRole : BaseEntity<Guid>
{
    public Guid UserId { get; set; }
    public List<string> Roles { get; set; } = new();
}
