using System;
using VRLBioVeriSys.Domain.Shared.Common.BaseEntity;

namespace VRLBIOVERISYS.Domain.Services.RoleClaims;

public class RoleClaim : BaseEntity<Guid>
{
    public Guid RoleId { get; set; }

    public string ClaimType { get; set; } = string.Empty;

    public string ClaimValue { get; set; } = string.Empty;
}

