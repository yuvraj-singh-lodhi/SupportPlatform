using SupportPlatform.Domain.Interfaces;
using MediatR;
using SupportPlatform.Application.Common.Interfaces;
using SupportPlatform.Application.Dtos;
using SupportPlatform.Domain.Common;
using SupportPlatform.Domain.Entities;

namespace SupportPlatform.Application.Features.Tickets.Queries;

public record GetTicketByIdQuery(Guid Id) : IRequest<Result<TicketDto>>;

public class GetTicketByIdQueryHandler : IRequestHandler<GetTicketByIdQuery, Result<TicketDto>>
{
    private readonly IRepository<Ticket> _ticketRepository;
    private readonly ICurrentTenantService _tenantService;

    public GetTicketByIdQueryHandler(IRepository<Ticket> ticketRepository, ICurrentTenantService tenantService)
    {
        _ticketRepository = ticketRepository;
        _tenantService = tenantService;
    }

    public async Task<Result<TicketDto>> Handle(GetTicketByIdQuery query, CancellationToken cancellationToken)
    {
        var tenantId = _tenantService.TenantId;
        var tickets = await _ticketRepository.ListAsync(t => t.Id == query.Id && t.TenantId == tenantId, cancellationToken);
        var ticket = tickets.FirstOrDefault();

        if (ticket == null)
        {
            return Result.Failure<TicketDto>(new Error("Ticket.NotFound", "Ticket not found"));
        }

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
            ticket.Messages.Select(m => new TicketMessageDto(
                m.Id,
                m.TicketId,
                m.SenderEmail,
                m.SenderName,
                m.Body,
                m.IsInternalNote,
                m.CreatedAt
            )).ToList()
        );

        return Result.Success(dto);
    }
}
