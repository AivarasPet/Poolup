using FluentValidation;
using Carpool.Application.DTOs;

namespace CarPool.Api.Validators
{
    public class ConversationStartDtoValidator : AbstractValidator<ConversationStartDto>
    {
        public ConversationStartDtoValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("User ID must be greater than 0.");

            RuleFor(x => x.Content)
                .NotEmpty()
                .WithMessage("Message content is required.")
                .MaximumLength(1000)
                .WithMessage("Message content cannot exceed 1000 characters.");
        }
    }
}