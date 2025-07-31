using FluentValidation;
using CarPool.Api.DTOs.User;

namespace CarPool.Api.Validators
{
    public class DeviceTokenRegistrationDtoValidator : AbstractValidator<DeviceTokenRegistrationDto>
    {
        public DeviceTokenRegistrationDtoValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("User ID is required.")
                .Must(BeAValidInteger)
                .WithMessage("User ID must be a valid integer.");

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

        private static bool BeAValidInteger(string userId)
        {
            return int.TryParse(userId, out var result) && result > 0;
        }
    }
}