using Microsoft.AspNetCore.Mvc;
using TechAdvisorAI.Api.Contracts.Ordering;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Orders.Queries;
using TechAdvisorAI.Application.Orders.DTOs;
using TechAdvisorAI.Application.Orders.Commands;


namespace TechAdvisorAI.Api.Controllers;

[ApiController]

[Route("api/orders")]
public sealed class OrdersController(ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet("quote")]
    public async Task<ActionResult<CheckoutQuoteDto>> Quote(
        [FromServices] IQueryHandler<GetCheckoutQuoteQuery, CheckoutQuoteDto> handler, CancellationToken ct)
    {
        if (currentUserService.CustomerId is not Guid customerId) return Unauthorized();
        return Ok(await handler.HandleAsync(new(customerId), ct));
    }
    [HttpPost("checkout")]
    public async Task<ActionResult<OrderDto>> Checkout(CheckoutRequest request,
        [FromHeader(Name = "Idempotency-Key")] string key,
        [FromServices] ICommandHandler<CheckoutCommand, OrderDto> handler, CancellationToken ct)
    {
        if (currentUserService.CustomerId is not Guid customerId) return Unauthorized();
        var order = await handler.HandleAsync(new(customerId, request.CartId, request.Revision, request.Fingerprint, key, request.Confirmed), ct);
        // Return the same status for first attempt and successful replay.
        return Ok(order);
    }
    [HttpGet("{orderId:guid}")]
    public async Task<ActionResult<OrderDto>> Get(Guid orderId,
        [FromServices] IQueryHandler<GetOrderQuery, OrderDto> handler, CancellationToken ct)
    {
        if (currentUserService.CustomerId is not Guid customerId) return Unauthorized();
        return Ok(await handler.HandleAsync(new(customerId, orderId), ct));
    }
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> List(
        [FromServices] IQueryHandler<ListOrdersQuery, IReadOnlyList<OrderDto>> handler,
        CancellationToken ct, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (currentUserService.CustomerId is not Guid customerId) return Unauthorized();
        return Ok(await handler.HandleAsync(new(customerId, page, pageSize), ct));
    }
    [HttpPost("{orderId:guid}/cancel")]
    public async Task<ActionResult<OrderDto>> Cancel(Guid orderId,
        [FromServices] ICommandHandler<CancelOrderCommand, OrderDto> handler, CancellationToken ct)
    {
        if (currentUserService.CustomerId is not Guid customerId) return Unauthorized();
        return Ok(await handler.HandleAsync(new(customerId, orderId), ct));
    }
}
