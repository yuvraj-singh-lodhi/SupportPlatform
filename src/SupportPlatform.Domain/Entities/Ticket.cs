using SupportPlatform.Domain.Common;
using SupportPlatform.Domain.Enums;

namespace SupportPlatform.Domain.Entities;

public class Ticket : TenantEntity, IAggregateRoot
{
    public string TicketNumber { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public TicketStatus Status { get; private set; } = TicketStatus.Open;
    public TicketPriority Priority { get; private set; } = TicketPriority.Medium;
    public string? Category { get; private set; }
    public string? Sentiment { get; private set; }
    public string? SuggestedResponse { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid? AssignedAgentId { get; private set; }
    
    public DateTime FirstResponseDeadline { get; private set; }
    public DateTime ResolutionDeadline { get; private set; }
    public SlaStatus SlaStatus { get; private set; } = SlaStatus.Healthy;
    
    public DateTime? FirstRespondedAt { get; private set; }
    public DateTime? ResolvedAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }

    private readonly List<TicketMessage> _messages = new();
    public IReadOnlyCollection<TicketMessage> Messages => _messages.AsReadOnly();

    private readonly List<TicketAssignment> _assignments = new();
    public IReadOnlyCollection<TicketAssignment> Assignments => _assignments.AsReadOnly();

    private readonly List<TicketTag> _tags = new();
    public IReadOnlyCollection<TicketTag> Tags => _tags.AsReadOnly();

    private Ticket() { }

    public static Ticket Create(
        Guid tenantId, 
        string ticketNumber, 
        string title, 
        string description, 
        TicketPriority priority, 
        Guid customerId,
        string? category = null, 
        string? sentiment = null,
        string? suggestedResponse = null)
    {
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            TicketNumber = ticketNumber,
            Title = title,
            Description = description,
            Priority = priority,
            Status = TicketStatus.Open,
            CustomerId = customerId,
            Category = category,
            Sentiment = sentiment,
            SuggestedResponse = suggestedResponse,
            CreatedAt = DateTime.UtcNow
        };
        ticket.SetTenant(tenantId);
        ticket.CalculateSlaDeadlines(ticket.CreatedAt);
        return ticket;
    }

    public Result UpdateStatus(TicketStatus newStatus)
    {
        if (Status == TicketStatus.Closed && newStatus != TicketStatus.Closed)
        {
            return Result.Failure(new Error("Ticket.Closed", "Cannot reopen a closed ticket. Create a new ticket instead."));
        }

        if (Status == newStatus) return Result.Success();

        Status = newStatus;
        Touch();

        if (newStatus == TicketStatus.Resolved && !ResolvedAt.HasValue)
        {
            ResolvedAt = DateTime.UtcNow;
        }
        else if (newStatus == TicketStatus.Closed && !ClosedAt.HasValue)
        {
            ClosedAt = DateTime.UtcNow;
        }

        return Result.Success();
    }

    public Result ChangePriority(TicketPriority priority)
    {
        if (Priority == priority) return Result.Success();
        Priority = priority;
        CalculateSlaDeadlines(DateTime.UtcNow);
        UpdateSlaStatus(DateTime.UtcNow);
        Touch();
        return Result.Success();
    }

    public void AssignAgent(Guid agentId, Guid assignedByUserId, string? reason = null)
    {
        AssignedAgentId = agentId;
        var assignment = TicketAssignment.Create(TenantId, Id, assignedByUserId, agentId, reason);
        _assignments.Add(assignment);
        if (Status == TicketStatus.Open)
        {
            Status = TicketStatus.InProgress;
        }
        Touch();
    }

    public void AddMessage(TicketMessage message)
    {
        _messages.Add(message);
        if (!message.IsInternalNote && !FirstRespondedAt.HasValue)
        {
            FirstRespondedAt = DateTime.UtcNow;
            UpdateSlaStatus(DateTime.UtcNow);
        }
        Touch();
    }

    public void AddTag(string tagName)
    {
        if (!_tags.Any(t => t.TagName.Equals(tagName, StringComparison.OrdinalIgnoreCase)))
        {
            _tags.Add(TicketTag.Create(TenantId, Id, tagName));
            Touch();
        }
    }

    public void RemoveTag(string tagName)
    {
        var tag = _tags.FirstOrDefault(t => t.TagName.Equals(tagName, StringComparison.OrdinalIgnoreCase));
        if (tag != null)
        {
            _tags.Remove(tag);
            Touch();
        }
    }

    public void SetClassification(string category, string sentiment, string? suggestedResponse, TicketPriority priority)
    {
        Category = category;
        Sentiment = sentiment;
        SuggestedResponse = suggestedResponse;
        ChangePriority(priority);
    }

    public void CalculateSlaDeadlines(DateTime fromTime)
    {
        var (firstRespHours, resHours) = Priority switch
        {
            TicketPriority.Critical => (1, 4),
            TicketPriority.High => (4, 12),
            TicketPriority.Medium => (12, 24),
            TicketPriority.Low => (24, 48),
            _ => (12, 24)
        };

        FirstResponseDeadline = fromTime.AddHours(firstRespHours);
        ResolutionDeadline = fromTime.AddHours(resHours);
    }

    public void UpdateSlaStatus(DateTime currentTime)
    {
        bool firstRespBreached = !FirstRespondedAt.HasValue && currentTime > FirstResponseDeadline;
        bool resolutionBreached = !ResolvedAt.HasValue && currentTime > ResolutionDeadline;

        if (firstRespBreached || resolutionBreached)
        {
            SlaStatus = SlaStatus.Breached;
            return;
        }

        bool firstRespNearBreach = !FirstRespondedAt.HasValue && currentTime.AddHours(1) >= FirstResponseDeadline;
        bool resolutionNearBreach = !ResolvedAt.HasValue && currentTime.AddHours(2) >= ResolutionDeadline;

        if (firstRespNearBreach || resolutionNearBreach)
        {
            SlaStatus = SlaStatus.NearBreach;
        }
        else
        {
            SlaStatus = SlaStatus.Healthy;
        }
    }
}
