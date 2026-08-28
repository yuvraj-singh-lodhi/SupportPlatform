using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SupportPlatform.Application.Common.Interfaces;
using SupportPlatform.Domain.Interfaces;
using SupportPlatform.Infrastructure.BackgroundJobs;
using SupportPlatform.Infrastructure.Identity;
using SupportPlatform.Infrastructure.Persistence;
using SupportPlatform.Infrastructure.Persistence.Repositories;
using SupportPlatform.Infrastructure.Services;

namespace SupportPlatform.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Server=(localdb)\\mssqllocaldb;Database=SupportPlatformDb;Trusted_Connection=True;MultipleActiveResultSets=true";

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<ICurrentTenantService, CurrentTenantService>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        services.AddSingleton<IAiTicketClassifier, AiTicketClassifier>();
        services.AddSingleton<IGmailService, GmailService>();

        services.AddDistributedMemoryCache();
        services.AddSingleton<ICacheService, RedisCacheService>();

        services.AddHostedService<GmailSyncWorker>();
        services.AddHostedService<TicketSlaMonitorWorker>();

        return services;
    }
}
