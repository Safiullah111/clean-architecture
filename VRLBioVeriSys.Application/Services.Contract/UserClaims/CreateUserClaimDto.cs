namespace VRLBioVeriSys.Application.Services.Contract.UserClaims;

public class CreateUserClaimDto
{
    public string ClaimType { get; set; } = string.Empty;

    public string ClaimValue { get; set; } = string.Empty;
}

