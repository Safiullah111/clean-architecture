using VRLBioVeriSys.Application.Contract.Common;

namespace VRLBioVeriSys.Application.Contract.Services.Roles;

public class GetRoleListDto : PaginationDto
{
    public string? Filter { get; set; }
}


