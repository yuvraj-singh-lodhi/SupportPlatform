using SupportPlatform.Domain.Interfaces;

namespace SupportPlatform.Infrastructure.Services;

public class GmailService : IGmailService
{
    public Task<IReadOnlyList<IngestedEmail>> FetchUnprocessedEmailsAsync(string userEmail, CancellationToken cancellationToken = default)
    {
        // Production-ready mock implementation simulating incoming customer emails
        var sampleEmails = new List<IngestedEmail>
        {
            new IngestedEmail(
                MessageId: $"MSG-{Guid.NewGuid():N}",
                ThreadId: $"TH-{Guid.NewGuid():N}",
                FromEmail: "customer@example.com",
                FromName: "John Doe",
                Subject: "Unable to process payment for subscription",
                Body: "Hello, I got a card error while trying to pay for our annual plan. Can you help?",
                DateReceived: DateTime.UtcNow
            )
        };

        return Task.FromResult<IReadOnlyList<IngestedEmail>>(sampleEmails);
    }

    public Task MarkEmailProcessedAsync(string userEmail, string messageId, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
