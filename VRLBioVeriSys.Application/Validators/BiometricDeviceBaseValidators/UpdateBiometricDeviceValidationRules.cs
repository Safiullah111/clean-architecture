using FluentValidation;
using FluentValidation.Validators;
using System.ComponentModel.DataAnnotations;
using VRLBioVeriSys.Application.Services.Contract.BiometricDevices;

namespace VRLBioVeriSys.Application.Validators.BiometricDeviceBaseValidators;

public class UpdateBiometricDeviceValidationRules : AbstractValidator<UpdateBiometricDeviceDto>
{
    public UpdateBiometricDeviceValidationRules()
    {
        RuleFor(x => x.DeviceName)
                 .NotEmpty()
                 .MaximumLength(100);

        RuleFor(x => x.DeviceMacAddress)
                    .NotEmpty()
                    .MaximumLength(50);

        RuleFor(x => x.SerialNumber)
                  .MaximumLength(100)
                  .When(x => !string.IsNullOrWhiteSpace(x.SerialNumber));

        RuleFor(x => x.Location)
                  .MaximumLength(200)
                  .When(x => !string.IsNullOrWhiteSpace(x.Location));
    }
}
