using SupportPlatform.Domain.Interfaces;
using MediatR;
using SupportPlatform.Application.Common.Interfaces;
using SupportPlatform.Application.Dtos;
using SupportPlatform.Domain.Common;
using SupportPlatform.Domain.Entities;

namespace SupportPlatform.Application.Features.Tickets.Commands;

public record AssignTicketCommand(Guid TicketId, AssignTicketRequest Request) : IRequest<Result<TicketDto>>;

public class AssignTicketCommandHandler : IRequestHandler<AssignTicketCommand, Result<TicketDto>>
{
    private readonly IRepository<Ticket> _ticketRepository;
    private readonly ICurrentUserService _userService;
    private readonly ICurrentTenantService _tenantService;
    private readonly IUnitOfWork _unitOfWork;

    public AssignTicketCommandHandler(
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

    public async Task<Result<TicketDto>> Handle(AssignTicketCommand command, CancellationToken cancellationToken)
    {
        var tenantId = _tenantService.TenantId;
        var tickets = await _ticketRepository.ListAsync(t => t.Id == command.TicketId && t.TenantId == tenantId, cancellationToken);
        var ticket = tickets.FirstOrDefault();

        if (ticket == null)
        {
            return Result.Failure<TicketDto>(new Error("Ticket.NotFound", "Ticket not found"));
        }

        var currentUserId = _userService.UserId ?? Guid.Empty;
        ticket.AssignAgent(command.Request.AgentId, currentUserId, command.Request.Reason);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = new TicketDto(
            ticket.Id,
            ticket.TenantId,
            ticket.TicketNumber,
            ticket.Title,
            ticket.Description,
            ticket.Status,
            ticket.Priority,
            ticket.Category,
            ticket.Sentiment,
            ticket.SuggestedResponse,
            ticket.CustomerId,
            ticket.AssignedAgentId,
            ticket.FirstResponseDeadline,
            ticket.ResolutionDeadline,
            ticket.SlaStatus,
            ticket.FirstRespondedAt,
            ticket.ResolvedAt,
            ticket.ClosedAt,
            ticket.CreatedAt,
            new List<TicketMessageDto>()
        );

        return Result.Success(dto);
    }
}
