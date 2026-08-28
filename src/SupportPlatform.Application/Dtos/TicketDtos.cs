using SupportPlatform.Domain.Interfaces;
using SupportPlatform.Domain.Enums;

namespace SupportPlatform.Application.Dtos;

public record TicketMessageDto(
    Guid Id,
    Guid TicketId,
    string SenderEmail,
    string SenderName,
    string Body,
    bool IsInternalNote,
    DateTime CreatedAt
);

public record TicketDto(
    Guid Id,
    Guid TenantId,
    string TicketNumber,
    string Title,
    string Description,
    TicketStatus Status,
    TicketPriority Priority,
    string? Category,
    string? Sentiment,
    string? SuggestedResponse,
    Guid CustomerId,
    Guid? AssignedAgentId,
    DateTime FirstResponseDeadline,
    DateTime ResolutionDeadline,
    SlaStatus SlaStatus,
    DateTime? FirstRespondedAt,
    DateTime? ResolvedAt,
    DateTime? ClosedAt,
    DateTime CreatedAt,
    IReadOnlyCollection<TicketMessageDto> Messages
);

public record CreateTicketRequest(
    string Title,
    string Description,
    TicketPriority Priority,
    Guid CustomerId
);

public record AssignTicketRequest(
    Guid AgentId,
    string? Reason
);

public record AddMessageRequest(
    string Body,
    bool IsInternalNote = false
);

public record DashboardMetricsDto(
    int TotalTickets,
    int OpenTickets,
    int InProgressTickets,
    int ResolvedTickets,
    int BreachedSlaTickets,
    int CriticalTickets
);
