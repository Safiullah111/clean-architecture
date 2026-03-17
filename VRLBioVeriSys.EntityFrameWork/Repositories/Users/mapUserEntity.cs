using VRLBioVeriSys.Domain.Services.Users;
using VRLBioVeriSys.EntityFrameWork.Identity;

namespace VRLBioVeriSys.EntityFrameWork.Repositories.Users;

public class MapUserEntity
{
    public User? MapToUser(ApplicationUser? _user)
    {
        return _user == null ? null : new User
        {
            Id = _user.Id,
            UserName = _user.UserName!,
            UserEmail = _user.Email!,
            FirstName = _user.FirstName,
            LastName = _user.LastName,
            IsActive = true
        };
    }

    public ApplicationUser MapToApplicationUser(User entity)
    {
        return new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = entity.UserEmail,
            Email = entity.UserEmail,
            FirstName = entity.FirstName,
            LastName = entity.LastName
        };
    }
}