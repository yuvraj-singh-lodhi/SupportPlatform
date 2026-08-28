using SupportPlatform.Domain.Entities;
using SupportPlatform.Domain.Enums;
using Xunit;

namespace SupportPlatform.UnitTests.Domain;

public class TicketDomainTests
{
    [Fact]
    public void CreateTicket_ShouldCalculateCorrectSlaDeadlinesForCriticalPriority()
    {
        // Arrange
        var tenantId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        // Act
        var ticket = Ticket.Create(tenantId, "TICK-001", "Outage issue", "System crash", TicketPriority.Critical, customerId);

        // Assert
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Equal(SlaStatus.Healthy, ticket.SlaStatus);
        Assert.True(ticket.FirstResponseDeadline <= now.AddHours(1.1));
        Assert.True(ticket.ResolutionDeadline <= now.AddHours(4.1));
    }

    [Fact]
    public void UpdateStatus_ToClosed_ShouldSetClosedAtTimestamp()
    {
        // Arrange
        var ticket = Ticket.Create(Guid.NewGuid(), "TICK-002", "Title", "Desc", TicketPriority.Medium, Guid.NewGuid());

        // Act
        var result = ticket.UpdateStatus(TicketStatus.Closed);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(TicketStatus.Closed, ticket.Status);
        Assert.NotNull(ticket.ClosedAt);
    }

    [Fact]
    public void UpdateStatus_ReopeningClosedTicket_ShouldReturnFailureResult()
    {
        // Arrange
        var ticket = Ticket.Create(Guid.NewGuid(), "TICK-003", "Title", "Desc", TicketPriority.Low, Guid.NewGuid());
        ticket.UpdateStatus(TicketStatus.Closed);

        // Act
        var result = ticket.UpdateStatus(TicketStatus.Open);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Ticket.Closed", result.Error.Code);
    }

    [Fact]
    public void AssignAgent_ShouldUpdateStatusToInProgressAndAddAssignmentHistory()
    {
        // Arrange
        var ticket = Ticket.Create(Guid.NewGuid(), "TICK-004", "Title", "Desc", TicketPriority.Medium, Guid.NewGuid());
        var agentId = Guid.NewGuid();
        var adminId = Guid.NewGuid();

        // Act
        ticket.AssignAgent(agentId, adminId, "Assigned to primary agent");

        // Assert
        Assert.Equal(agentId, ticket.AssignedAgentId);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Single(ticket.Assignments);
    }
}
