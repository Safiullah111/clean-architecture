using Microsoft.AspNetCore.Identity;

namespace VRLBioVeriSys.EntityFrameWork.Identity;

public class ApplicationRole : IdentityRole<Guid>
{
    public string? Description { get; set; }
}