using SupportPlatform.Domain.Interfaces;
using MediatR;
using SupportPlatform.Application.Common.Interfaces;
using SupportPlatform.Application.Dtos;
using SupportPlatform.Domain.Common;
using SupportPlatform.Domain.Entities;

namespace SupportPlatform.Application.Features.Customers.Queries;

public record GetCustomerByIdQuery(Guid Id) : IRequest<Result<CustomerDto>>;

public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, Result<CustomerDto>>
{
    private readonly IRepository<Customer> _customerRepository;
    private readonly ICurrentTenantService _tenantService;

    public GetCustomerByIdQueryHandler(IRepository<Customer> customerRepository, ICurrentTenantService tenantService)
    {
        _customerRepository = customerRepository;
        _tenantService = tenantService;
    }

    public async Task<Result<CustomerDto>> Handle(GetCustomerByIdQuery query, CancellationToken cancellationToken)
    {
        var tenantId = _tenantService.TenantId;
        var customers = await _customerRepository.ListAsync(c => c.Id == query.Id && c.TenantId == tenantId, cancellationToken);
        var customer = customers.FirstOrDefault();

        if (customer == null)
        {
            return Result.Failure<CustomerDto>(new Error("Customer.NotFound", "Customer not found"));
        }

        var dto = new CustomerDto(
            customer.Id,
            customer.TenantId,
            customer.Name,
            customer.Email,
            customer.Phone,
            customer.CompanyName,
            customer.Notes,
            customer.CreatedAt
        );

        return Result.Success(dto);
    }
}
