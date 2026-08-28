using SupportPlatform.Domain.Interfaces;
using MediatR;
using SupportPlatform.Application.Common.Interfaces;
using SupportPlatform.Application.Dtos;
using SupportPlatform.Domain.Common;
using SupportPlatform.Domain.Entities;

namespace SupportPlatform.Application.Features.Tickets.Commands;

public record CreateTicketCommand(CreateTicketRequest Request) : IRequest<Result<TicketDto>>;

public class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, Result<TicketDto>>
{
    private readonly IRepository<Ticket> _ticketRepository;
    private readonly IAiTicketClassifier _aiClassifier;
    private readonly ICurrentTenantService _tenantService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTicketCommandHandler(
        IRepository<Ticket> ticketRepository,
        IAiTicketClassifier aiClassifier,
        ICurrentTenantService tenantService,
        IUnitOfWork unitOfWork)
    {
        _ticketRepository = ticketRepository;
        _aiClassifier = aiClassifier;
        _tenantService = tenantService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<TicketDto>> Handle(CreateTicketCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;
        var tenantId = _tenantService.TenantId;

        var ticketNumber = $"TICK-{Random.Shared.Next(100000, 999999)}";
        var classification = await _aiClassifier.ClassifyAsync(req.Title, req.Description, cancellationToken);

        var ticket = Ticket.Create(
            tenantId,
            ticketNumber,
            req.Title,
            req.Description,
            classification.Priority != default ? classification.Priority : req.Priority,
            req.CustomerId,
            classification.Category,
            classification.Sentiment,
            classification.SuggestedResponse
        );

        await _ticketRepository.AddAsync(ticket, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = MapToDto(ticket);
        return Result.Success(dto);
    }

    private static TicketDto MapToDto(Ticket t)
    {        return new TicketDto(
            t.Id,
            t.TenantId,
            t.TicketNumber,
            t.Title,
            t.Description,
            t.Status,
            t.Priority,
            t.Category,
            t.Sentiment,
            t.SuggestedResponse,
            t.CustomerId,
            t.AssignedAgentId,
            t.FirstResponseDeadline,
            t.ResolutionDeadline,
            t.SlaStatus,
            t.FirstRespondedAt,
            t.ResolvedAt,
            t.ClosedAt,
            t.CreatedAt,
            t.Messages.Select(m => new TicketMessageDto(
                m.Id,
                m.TicketId,
                m.SenderEmail,
                m.SenderName,
                m.Body,
                m.IsInternalNote,
                m.CreatedAt
            )).ToList()
        );
    }
}
