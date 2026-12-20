using Microsoft.AspNetCore.Mvc;
using TechAdvisorAI.Api.Contracts.Inventory;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Inventory.DTOs;
using TechAdvisorAI.Application.Inventory.Queries;
using TechAdvisorAI.Application.Inventory.Commands;


namespace TechAdvisorAI.Api.Controllers;

[ApiController]

[Route("api/inventory")]
public sealed class InventoryController(ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet("{productId:guid}")]
    public async Task<ActionResult<StockDto>> Get(Guid productId,
        [FromServices] IQueryHandler<GetStockQuery, StockDto> handler, CancellationToken ct)
    {
        // Public stock availability; hide internal reservation counts in a future public-facing projection.
        return Ok(await handler.HandleAsync(new(productId), ct));
    }
    [HttpPost("{productId:guid}/receive")]
    public async Task<ActionResult<StockDto>> Receive(Guid productId, ReceiveStockRequest request,
        [FromServices] ICommandHandler<ReceiveStockCommand, StockDto> handler, CancellationToken ct)
    {
        if (!currentUserService.IsAdmin) return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(await handler.HandleAsync(new(productId, request.Quantity), ct));
    }
}
