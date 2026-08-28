using SupportPlatform.Domain.Interfaces;
using MediatR;
using SupportPlatform.Application.Common.Interfaces;
using SupportPlatform.Application.Common.Models;
using SupportPlatform.Application.Dtos;
using SupportPlatform.Domain.Common;
using SupportPlatform.Domain.Entities;

namespace SupportPlatform.Application.Features.Customers.Queries;

public record ListCustomersQuery(string? SearchTerm, int PageIndex = 1, int PageSize = 10) : IRequest<Result<PagedList<CustomerDto>>>;

public class ListCustomersQueryHandler : IRequestHandler<ListCustomersQuery, Result<PagedList<CustomerDto>>>
{
    private readonly IRepository<Customer> _customerRepository;
    private readonly ICurrentTenantService _tenantService;

    public ListCustomersQueryHandler(IRepository<Customer> customerRepository, ICurrentTenantService tenantService)
    {
        _customerRepository = customerRepository;
        _tenantService = tenantService;
    }

    public async Task<Result<PagedList<CustomerDto>>> Handle(ListCustomersQuery query, CancellationToken cancellationToken)
    {
        var tenantId = _tenantService.TenantId;
        var customers = await _customerRepository.ListAsync(c => c.TenantId == tenantId, cancellationToken);

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var term = query.SearchTerm.ToLowerInvariant();
            customers = customers.Where(c => c.Name.ToLowerInvariant().Contains(term) || c.Email.ToLowerInvariant().Contains(term)).ToList();
        }

        var dtos = customers.Select(c => new CustomerDto(
            c.Id,
            c.TenantId,
            c.Name,
            c.Email,
            c.Phone,
            c.CompanyName,
            c.Notes,
            c.CreatedAt
        )).ToList();

        var paged = PagedList<CustomerDto>.Create(dtos, query.PageIndex, query.PageSize);
        return Result.Success(paged);
    }
}
