using Microsoft.AspNetCore.Mvc;
using TechAdvisorAI.Api.Contracts.Customers;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Customers.DTOs;
using TechAdvisorAI.Application.Customers.Queries;
using TechAdvisorAI.Application.Customers.Commands;


namespace TechAdvisorAI.Api.Controllers;

[ApiController]

[Route("api/customers/me")]
public sealed class CustomersController(ICurrentUserService currentUserService) : ControllerBase
{
    [HttpPut]
    public async Task<ActionResult<CustomerDto>> Upsert(UpsertCustomerRequest request,
        [FromServices] ICommandHandler<UpsertCustomerCommand, CustomerDto> handler, CancellationToken ct)
    {
        if (currentUserService.CustomerId is not Guid customerId) return Unauthorized();
        return Ok(await handler.HandleAsync(new(customerId, request.DisplayName), ct));
    }
    [HttpGet]
    public async Task<ActionResult<CustomerDto>> Get(
        [FromServices] IQueryHandler<GetCustomerQuery, CustomerDto> handler, CancellationToken ct)
    {
        if (currentUserService.CustomerId is not Guid customerId) return Unauthorized();
        return Ok(await handler.HandleAsync(new(customerId), ct));
    }
}
