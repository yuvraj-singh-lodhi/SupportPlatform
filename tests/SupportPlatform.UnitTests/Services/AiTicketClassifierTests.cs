using SupportPlatform.Domain.Enums;
using SupportPlatform.Infrastructure.Services;
using Xunit;

namespace SupportPlatform.UnitTests.Services;

public class AiTicketClassifierTests
{
    private readonly AiTicketClassifier _classifier = new();

    [Fact]
    public async Task ClassifyAsync_BillingMessage_ShouldDetectBillingCategoryAndHighPriority()
    {
        // Act
        var result = await _classifier.ClassifyAsync("Invoice Error", "I got billed twice for my subscription payment");

        // Assert
        Assert.Equal("Billing", result.Category);
        Assert.Equal(TicketPriority.High, result.Priority);
        Assert.Contains("billing department", result.SuggestedResponse, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ClassifyAsync_OutageMessage_ShouldDetectTechnicalIssueCategoryAndCriticalPriority()
    {
        // Act
        var result = await _classifier.ClassifyAsync("System Outage", "Database crash error on login page");

        // Assert
        Assert.Equal("Technical Issue", result.Category);
        Assert.Equal(TicketPriority.Critical, result.Priority);
        Assert.Equal("Frustrated", result.Sentiment);
    }
}
