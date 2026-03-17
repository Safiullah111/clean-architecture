using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VRLBioVeriSys.Application.Contract.Common;

namespace VRLBioVeriSys.Application.Contract.Services.Users;

public class GetUserListDto: PaginationDto
{
    public string? Filter { get; set; } = string.Empty;
}
