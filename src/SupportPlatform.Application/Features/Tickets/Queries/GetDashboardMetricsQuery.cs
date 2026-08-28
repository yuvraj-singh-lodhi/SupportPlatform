using SupportPlatform.Domain.Interfaces;
using MediatR;
using SupportPlatform.Application.Common.Interfaces;
using SupportPlatform.Application.Dtos;
using SupportPlatform.Domain.Common;
using SupportPlatform.Domain.Entities;
using SupportPlatform.Domain.Enums;

namespace SupportPlatform.Application.Features.Tickets.Queries;

public record GetDashboardMetricsQuery : IRequest<Result<DashboardMetricsDto>>;

public class GetDashboardMetricsQueryHandler : IRequestHandler<GetDashboardMetricsQuery, Result<DashboardMetricsDto>>
{
    private readonly IRepository<Ticket> _ticketRepository;
    private readonly ICurrentTenantService _tenantService;
    private readonly ICacheService _cacheService;

    public GetDashboardMetricsQueryHandler(
        IRepository<Ticket> ticketRepository,
        ICurrentTenantService tenantService,
        ICacheService cacheService)
    {
        _ticketRepository = ticketRepository;
        _tenantService = tenantService;
        _cacheService = cacheService;
    }

    public async Task<Result<DashboardMetricsDto>> Handle(GetDashboardMetricsQuery query, CancellationToken cancellationToken)
    {
        var tenantId = _tenantService.TenantId;
        var cacheKey = $"dashboard_metrics_{tenantId}";

        var cached = await _cacheService.GetAsync<DashboardMetricsDto>(cacheKey, cancellationToken);
        if (cached != null)
        {
            return Result.Success(cached);
        }

        var tickets = await _ticketRepository.ListAsync(t => t.TenantId == tenantId, cancellationToken);

        var metrics = new DashboardMetricsDto(
            TotalTickets: tickets.Count,
            OpenTickets: tickets.Count(t => t.Status == TicketStatus.Open),
            InProgressTickets: tickets.Count(t => t.Status == TicketStatus.InProgress),
            ResolvedTickets: tickets.Count(t => t.Status == TicketStatus.Resolved),
            BreachedSlaTickets: tickets.Count(t => t.SlaStatus == SlaStatus.Breached),
            CriticalTickets: tickets.Count(t => t.Priority == TicketPriority.Critical)
        );

        await _cacheService.SetAsync(cacheKey, metrics, TimeSpan.FromMinutes(5), cancellationToken);

        return Result.Success(metrics);
    }
}
