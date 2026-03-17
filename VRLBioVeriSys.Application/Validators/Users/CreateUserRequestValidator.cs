using FluentValidation;
using VRLBioVeriSys.Application.Contract.Services.Users;

namespace VRLBioVeriSys.Application.Validators.User
{
    public class CreateUserRequestValidator : AbstractValidator<CreateUserDto>
    {
        public CreateUserRequestValidator()
        {
            RuleFor(x => x.UserName).NotEmpty().WithMessage("Username is required.");
            RuleFor(x => x.UserEmail).EmailAddress().WithMessage("Invalid email.");
        }
    }

}
