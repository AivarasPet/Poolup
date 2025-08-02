using FluentValidation;
using CarPool.Api.DTOs.User;

namespace CarPool.Api.Validators
{
    public class DeviceTokenRegistrationDtoValidator : AbstractValidator<DeviceTokenRegistrationDto>
    {
        public DeviceTokenRegistrationDtoValidator()
        {
            RuleFor(x => x.DeviceToken)
                .NotEmpty()
                .WithMessage("Device token is required.")
                .MinimumLength(10)
                .WithMessage("Device token appears to be invalid.");

            RuleFor(x => x.DeviceType)
                .NotEmpty()
                .WithMessage("Device type is required.")
                .Must(x => x.ToLower() == "android" || x.ToLower() == "ios")
                .WithMessage("Device type must be either 'android' or 'ios'.");
        }
    }
}