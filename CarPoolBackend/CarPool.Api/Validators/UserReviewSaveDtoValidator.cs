using FluentValidation;
using CarPool.Api.DTOs.UserReview;

namespace CarPool.Api.Validators
{
    public class UserReviewSaveDtoValidator : AbstractValidator<UserReviewSaveDto>
    {
        public UserReviewSaveDtoValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("User ID must be greater than 0.");

            RuleFor(x => x.Content)
                .MaximumLength(500)
                .WithMessage("Review content cannot exceed 500 characters.")
                .When(x => !string.IsNullOrEmpty(x.Content));

            RuleFor(x => x.Stars)
                .InclusiveBetween((byte)1, (byte)5)
                .WithMessage("Stars rating must be between 1 and 5.");

            RuleFor(x => x.TripId)
                .GreaterThan(0)
                .WithMessage("Trip ID must be greater than 0.");
        }
    }
}