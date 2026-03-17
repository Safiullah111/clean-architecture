using VRLBioVeriSys.Application.Contract.Common;

namespace VRLBioVeriSys.Application.Services.Contract.RoleClaims;

public class RoleClaimDto : EntityDto<Guid>
{
    public Guid RoleId { get; set; }

    public string ClaimType { get; set; } = string.Empty;

    public string ClaimValue { get; set; } = string.Empty;
}

