using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportPlatform.Application.Dtos;
using SupportPlatform.Application.Features.Tickets.Commands;
using SupportPlatform.Application.Features.Tickets.Queries;

namespace SupportPlatform.Api.Controllers;

[Authorize]
public class TicketsController : BaseApiController
{
    private readonly ISender _mediator;

    public TicketsController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTicket([FromBody] CreateTicketRequest request)
    {
        var result = await _mediator.Send(new CreateTicketCommand(request));
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetTicketByIdQuery(id));
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/assign")]
    public async Task<IActionResult> AssignAgent(Guid id, [FromBody] AssignTicketRequest request)
    {
        var result = await _mediator.Send(new AssignTicketCommand(id, request));
        return HandleResult(result);
    }

    [HttpPost("{id:guid}/messages")]
    public async Task<IActionResult> AddMessage(Guid id, [FromBody] AddMessageRequest request)
    {
        var result = await _mediator.Send(new AddTicketMessageCommand(id, request));
        return HandleResult(result);
    }
}
