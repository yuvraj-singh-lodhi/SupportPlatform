using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportPlatform.Application.Features.Tickets.Queries;

namespace SupportPlatform.Api.Controllers;

[Authorize]
public class DashboardController : BaseApiController
{
    private readonly ISender _mediator;

    public DashboardController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboard()
    {
        var result = await _mediator.Send(new GetDashboardMetricsQuery());
        return HandleResult(result);
    }
}
