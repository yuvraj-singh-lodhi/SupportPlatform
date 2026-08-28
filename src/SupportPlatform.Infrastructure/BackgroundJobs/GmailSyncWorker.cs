using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SupportPlatform.Domain.Interfaces;

namespace SupportPlatform.Infrastructure.BackgroundJobs;

public class GmailSyncWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<GmailSyncWorker> _logger;

    public GmailSyncWorker(IServiceProvider serviceProvider, ILogger<GmailSyncWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("GmailSyncWorker background service started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var gmailService = scope.ServiceProvider.GetRequiredService<IGmailService>();

                var emails = await gmailService.FetchUnprocessedEmailsAsync("support@company.com", stoppingToken);
                _logger.LogInformation("GmailSyncWorker fetched {Count} unprocessed emails.", emails.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during Gmail synchronization background job.");
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
