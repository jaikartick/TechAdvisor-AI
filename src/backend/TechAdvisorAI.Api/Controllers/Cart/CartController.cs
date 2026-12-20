using Microsoft.AspNetCore.Mvc;
using TechAdvisorAI.Api.Contracts.Cart;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Cart.DTOs;
using TechAdvisorAI.Application.Cart.Queries;
using TechAdvisorAI.Application.Cart.Commands;


namespace TechAdvisorAI.Api.Controllers;

[ApiController]

[Route("api/cart")]
public sealed class CartController(ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<CartDto>> Get([FromServices] IQueryHandler<GetCartQuery, CartDto?> handler, CancellationToken ct)
    {
        if (currentUserService.CustomerId is not Guid customerId) return Unauthorized();
        var cart = await handler.HandleAsync(new(customerId), ct);
        return cart is null ? NoContent() : Ok(cart);
    }

    [HttpPut("items/{productId:guid}")]
    public async Task<ActionResult<CartDto>> Set(Guid productId, SetCartItemRequest request,
        [FromServices] ICommandHandler<SetCartItemCommand, CartDto> handler, CancellationToken ct)
    {
        if (currentUserService.CustomerId is not Guid customerId) return Unauthorized();
        return Ok(await handler.HandleAsync(new(customerId, productId, request.Quantity, request.ExpectedRevision), ct));
    }

    [HttpDelete("items/{productId:guid}")]
    public async Task<ActionResult<CartDto>> Remove(Guid productId, [FromQuery] Guid expectedRevision,
        [FromServices] ICommandHandler<RemoveCartItemCommand, CartDto> handler, CancellationToken ct)
    {
        if (currentUserService.CustomerId is not Guid customerId) return Unauthorized();
        return Ok(await handler.HandleAsync(new(customerId, productId, expectedRevision), ct));
    }
}
