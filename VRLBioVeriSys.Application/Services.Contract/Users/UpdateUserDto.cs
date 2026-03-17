namespace VRLBioVeriSys.Application.Contract.Services.Users;

public class UpdateUserDto
{
    public string? UserName { get; set; } 

    public string? UserEmail { get; set; }
    public string? Password { get; set; } 

    public string? FirstName { get; set; }

    public string? LastName { get; set; } 

    public bool? IsActive { get; set; } 
}
