using System.ComponentModel.DataAnnotations;
using VRLBioVeriSys.Application.Contract.Common;

namespace VRLBioVeriSys.Application.Contract.Services.Roles;

public class CreateRoleDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }
    public string Description { get; set; }
}
