using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportPlatform.Application.Dtos;
using SupportPlatform.Application.Features.Customers.Commands;
using SupportPlatform.Application.Features.Customers.Queries;

namespace SupportPlatform.Api.Controllers;

[Authorize]
public class CustomersController : BaseApiController
{
    private readonly ISender _mediator;

    public CustomersController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerRequest request)
    {
        var result = await _mediator.Send(new CreateCustomerCommand(request));
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetCustomerByIdQuery(id));
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search, [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _mediator.Send(new ListCustomersQuery(search, pageIndex, pageSize));
        return HandleResult(result);
    }
}
