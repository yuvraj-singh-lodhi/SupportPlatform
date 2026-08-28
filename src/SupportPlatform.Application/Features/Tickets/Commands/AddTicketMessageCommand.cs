using SupportPlatform.Domain.Interfaces;
using MediatR;
using SupportPlatform.Application.Common.Interfaces;
using SupportPlatform.Application.Dtos;
using SupportPlatform.Domain.Common;
using SupportPlatform.Domain.Entities;

namespace SupportPlatform.Application.Features.Tickets.Commands;

public record AddTicketMessageCommand(Guid TicketId, AddMessageRequest Request) : IRequest<Result<TicketMessageDto>>;

public class AddTicketMessageCommandHandler : IRequestHandler<AddTicketMessageCommand, Result<TicketMessageDto>>
{
    private readonly IRepository<Ticket> _ticketRepository;
    private readonly ICurrentUserService _userService;
    private readonly ICurrentTenantService _tenantService;
    private readonly IUnitOfWork _unitOfWork;

    public AddTicketMessageCommandHandler(
        IRepository<Ticket> ticketRepository,
        ICurrentUserService userService,
        ICurrentTenantService tenantService,
        IUnitOfWork unitOfWork)
    {
        _ticketRepository = ticketRepository;
        _userService = userService;
        _tenantService = tenantService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<TicketMessageDto>> Handle(AddTicketMessageCommand command, CancellationToken cancellationToken)
    {
        var tenantId = _tenantService.TenantId;
        var tickets = await _ticketRepository.ListAsync(t => t.Id == command.TicketId && t.TenantId == tenantId, cancellationToken);
        var ticket = tickets.FirstOrDefault();

        if (ticket == null)
        {
            return Result.Failure<TicketMessageDto>(new Error("Ticket.NotFound", "Ticket not found"));
        }

        var senderEmail = _userService.Email ?? "agent@support.com";
        var senderName = "Support Agent";

        var message = TicketMessage.Create(
            tenantId,
            ticket.Id,
            senderEmail,
            senderName,
            command.Request.Body,
            command.Request.IsInternalNote
        );

        ticket.AddMessage(message);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = new TicketMessageDto(
            message.Id,
            message.TicketId,
            message.SenderEmail,
            message.SenderName,
            message.Body,
            message.IsInternalNote,
            message.CreatedAt
        );

        return Result.Success(dto);
    }
}
