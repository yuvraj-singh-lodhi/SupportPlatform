using SupportPlatform.Domain.Interfaces;
using FluentValidation;
using SupportPlatform.Application.Features.Tickets.Commands;

namespace SupportPlatform.Application.Validators;

public class CreateTicketCommandValidator : AbstractValidator<CreateTicketCommand>
{
    public CreateTicketCommandValidator()
    {
        RuleFor(x => x.Request.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Description).NotEmpty();
        RuleFor(x => x.Request.CustomerId).NotEmpty();
    }
}
