using FluentValidation;
using VRLBioVeriSys.Application.Services.Contract.BiometricDevices;

namespace VRLBioVeriSys.Application.Validators.BiometricDeviceBaseValidators;

public class CreateBiometricDeviceValidationRules : AbstractValidator<CreateBiometricDeviceDto>
{
    public CreateBiometricDeviceValidationRules()
    {
        RuleFor(x => x.DeviceName)
         .NotEmpty()
         .MaximumLength(100);

        RuleFor(x => x.DeviceMacAddress)
                    .NotEmpty().WithMessage("DeviceMacAddress is required.")
                    .MaximumLength(50);

        RuleFor(x => x.SerialNumber)
                  .MaximumLength(100)
                  .When(x => !string.IsNullOrWhiteSpace(x.SerialNumber));

        RuleFor(x => x.Location)
                  .MaximumLength(200)
                  .When(x => !string.IsNullOrWhiteSpace(x.Location));
    }
}
