using SupportPlatform.Domain.Enums;

namespace SupportPlatform.Domain.Interfaces;

public record AiClassificationResult(
    string Category,
    TicketPriority Priority,
    string Sentiment,
    string SuggestedResponse
);

public interface IAiTicketClassifier
{
    Task<AiClassificationResult> ClassifyAsync(string ticketTitle, string ticketDescription, CancellationToken cancellationToken = default);
}
