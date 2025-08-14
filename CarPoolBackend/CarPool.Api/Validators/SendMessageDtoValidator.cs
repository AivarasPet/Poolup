using FluentValidation;
using Carpool.Application.DTOs;

namespace CarPool.Api.Validators
{
    public class SendMessageDtoValidator : AbstractValidator<SendMessageDto>
    {
        public SendMessageDtoValidator()
        {
            RuleFor(x => x.Content)
                .NotEmpty()
                .WithMessage("Message content is required.")
                .MaximumLength(1000)
                .WithMessage("Message content cannot exceed 1000 characters.");

            RuleFor(x => x.ConversationId)
                .GreaterThan(0)
                .WithMessage("Conversation ID must be greater than 0.");
        }
    }
}