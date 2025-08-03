using FluentValidation;
using CarPool.Api.DTOs.User;
using Carpool.Domain.Enum;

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
                .Must(x => System.Enum.IsDefined(typeof(DeviceType), x))
                .WithMessage("Device type must be a valid value.");
        }
    }
}