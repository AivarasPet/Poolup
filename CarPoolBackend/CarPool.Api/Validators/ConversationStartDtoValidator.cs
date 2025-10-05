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
        }
    }
}