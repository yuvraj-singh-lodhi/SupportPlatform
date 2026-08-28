using SupportPlatform.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SupportPlatform.Domain.Common;
using SupportPlatform.Domain.Entities;

namespace SupportPlatform.Infrastructure.BackgroundJobs;

public class TicketSlaMonitorWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TicketSlaMonitorWorker> _logger;

    public TicketSlaMonitorWorker(IServiceProvider serviceProvider, ILogger<TicketSlaMonitorWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("TicketSlaMonitorWorker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var ticketRepo = scope.ServiceProvider.GetRequiredService<IRepository<Ticket>>();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                var tickets = await ticketRepo.ListAsync(t => t.Status != Domain.Enums.TicketStatus.Closed && t.Status != Domain.Enums.TicketStatus.Resolved, stoppingToken);
                var now = DateTime.UtcNow;

                int updatedCount = 0;
                foreach (var ticket in tickets)
                {
                    var previousStatus = ticket.SlaStatus;
                    ticket.UpdateSlaStatus(now);
                    if (previousStatus != ticket.SlaStatus)
                    {
                        updatedCount++;
                    }
                }

                if (updatedCount > 0)
                {
                    await unitOfWork.SaveChangesAsync(stoppingToken);
                    _logger.LogInformation("TicketSlaMonitorWorker updated SLA status for {Count} tickets.", updatedCount);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in TicketSlaMonitorWorker SLA evaluation cycle.");
            }

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}
