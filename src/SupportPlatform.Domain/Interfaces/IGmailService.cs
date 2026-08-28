namespace SupportPlatform.Domain.Interfaces;

public record IngestedEmail(
    string MessageId,
    string ThreadId,
    string FromEmail,
    string FromName,
    string Subject,
    string Body,
    DateTime DateReceived
);

public interface IGmailService
{
    Task<IReadOnlyList<IngestedEmail>> FetchUnprocessedEmailsAsync(string userEmail, CancellationToken cancellationToken = default);
    Task MarkEmailProcessedAsync(string userEmail, string messageId, CancellationToken cancellationToken = default);
}
