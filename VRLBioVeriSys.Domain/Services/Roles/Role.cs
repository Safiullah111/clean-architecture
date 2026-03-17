using VRLBioVeriSys.Domain.Shared.Common.BaseEntity;
using System.ComponentModel.DataAnnotations;


namespace VRLBioVeriSys.Domain.Services.Roles;

public class Role : BaseEntity<Guid>
{
    [Required] [MaxLength(100)] public string? Name { get; set; }
    public string? Description { get; set; }
    [Required] [MaxLength(100)] public string? NormalizedName { get; set; }

    public Role(Guid id, string name, string description) : base(id)
    {
        Id = id;
        Name = name;
        Description = description;
    }

    public Role()
    {
    }
}