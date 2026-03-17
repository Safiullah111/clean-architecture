using VRLBioVeriSys.Domain.Services.Roles;
using VRLBioVeriSys.Domain.Shared.Common.BaseEntity;
using System.ComponentModel.DataAnnotations;
using VRLBIOVERISYS.Domain.Services.UserRoles;


namespace VRLBioVeriSys.Domain.Services.Users;

public class User : BaseEntity<Guid>
{
    [Required]
    [MaxLength(100)]
    public string UserName { get; set; }

    [Required]
    [MaxLength(100)]
    [EmailAddress]
    public string UserEmail { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; }

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; }   

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; }

    [Required]
    public bool IsActive { get; set; }

    [Required]
    public AccessLevel AccessLevel { get; set; }
    public DateTime? LockoutEnd { get; set; }
    public int AccessFailedCount { get; set; }

    public ICollection<UserRole>? UserRoles { get; set; }
    public ICollection<UserLogin>? UserLogins { get; set; }

    public User( Guid id, string userName, string userEmail, string password, string firstName, string lastName, bool isActive,AccessLevel accessLevel):base(id)
    {
        UserName = userName;
        UserEmail = userEmail;
        Password = password;
        FirstName = firstName;
        LastName = lastName;
        IsActive = isActive;
        AccessLevel = accessLevel;
    }
    public User()
    {

    }
}
