using SupportPlatform.Domain.Enums;
using SupportPlatform.Domain.Interfaces;

namespace SupportPlatform.Infrastructure.Services;

public class AiTicketClassifier : IAiTicketClassifier
{
    public Task<AiClassificationResult> ClassifyAsync(string ticketTitle, string ticketDescription, CancellationToken cancellationToken = default)
    {
        var text = $"{ticketTitle} {ticketDescription}".ToLowerInvariant();

        string category = "General Inquiry";
        TicketPriority priority = TicketPriority.Medium;
        string sentiment = "Neutral";
        string suggestedResponse = "Thank you for reaching out. A support engineer is reviewing your request.";

        if (text.Contains("billing") || text.Contains("invoice") || text.Contains("refund") || text.Contains("payment"))
        {
            category = "Billing";
            priority = TicketPriority.High;
            suggestedResponse = "Our billing department has received your request regarding payment/invoicing. We will check your billing history and update you shortly.";
        }
        else if (text.Contains("error") || text.Contains("crash") || text.Contains("bug") || text.Contains("outage") || text.Contains("broken"))
        {
            category = "Technical Issue";
            priority = text.Contains("outage") || text.Contains("crash") ? TicketPriority.Critical : TicketPriority.High;
            sentiment = "Frustrated";
            suggestedResponse = "We apologize for the technical difficulty you are experiencing. Our engineering team is looking into system logs to diagnose the issue.";
        }
        else if (text.Contains("password") || text.Contains("login") || text.Contains("account") || text.Contains("access"))
        {
            category = "Account";
            priority = TicketPriority.Medium;
            suggestedResponse = "For account security and password assistance, please follow the account recovery verification steps sent to your registered email.";
        }

        return Task.FromResult(new AiClassificationResult(category, priority, sentiment, suggestedResponse));
    }
}
