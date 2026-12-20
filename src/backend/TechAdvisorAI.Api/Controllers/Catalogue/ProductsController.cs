using Microsoft.AspNetCore.Mvc;
using TechAdvisorAI.Api.Contracts.Catalogue;
using TechAdvisorAI.Application.Catalogue.Products.Commands.ActivateProduct;
using TechAdvisorAI.Application.Catalogue.Products.Commands.AddProductSpecification;
using TechAdvisorAI.Application.Catalogue.Products.Commands.ChangeProductPrice;
using TechAdvisorAI.Application.Catalogue.Products.Commands.CreateProduct;
using TechAdvisorAI.Application.Catalogue.Products.Commands.DeactivateProduct;
using TechAdvisorAI.Application.Catalogue.Products.Commands.RemoveProductSpecification;
using TechAdvisorAI.Application.Catalogue.Products.Commands.UpdateProduct;
using TechAdvisorAI.Application.Catalogue.Products.Commands.UpdateProductSpecification;
using TechAdvisorAI.Application.Catalogue.Products.DTOs;
using TechAdvisorAI.Application.Catalogue.Products.Models;
using TechAdvisorAI.Application.Catalogue.Products.Queries.GetProductById;
using TechAdvisorAI.Application.Catalogue.Products.Queries.SearchProducts;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Common.Models;

namespace TechAdvisorAI.Api.Controllers.Catalogue;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(
    ICommandHandler<CreateProductCommand, Guid> createProductHandler,
    ICommandHandler<UpdateProductCommand, Guid> updateProductHandler,
    ICommandHandler<ChangeProductPriceCommand, Guid> changePriceHandler,
    ICommandHandler<ActivateProductCommand, Guid> activateProductHandler,
    ICommandHandler<DeactivateProductCommand, Guid> deactivateProductHandler,
    ICommandHandler<AddProductSpecificationCommand, Guid> addSpecificationHandler,
    ICommandHandler<UpdateProductSpecificationCommand, Guid> updateSpecificationHandler,
    ICommandHandler<RemoveProductSpecificationCommand, Guid> removeSpecificationHandler,
    IQueryHandler<GetProductByIdQuery, ProductDto> getProductByIdHandler,
    IQueryHandler<SearchProductsQuery, PagedResult<ProductSummaryDto>> searchProductsHandler)
    : ControllerBase
{
    // Search Products

    [HttpGet]
    [ProducesResponseType<PagedResult<ProductSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<ProductSummaryDto>>> SearchProducts(
        [FromQuery] SearchProductsRequest request, CancellationToken cancellationToken)
    {
        var filter = new ProductSearchFilter(
            searchTerm: request.SearchTerm,
            categoryId: request.CategoryId,
            brand: request.Brand,
            minPrice: request.MinPrice,
            maxPrice: request.MaxPrice,
            currency: request.Currency,
            isActive: request.IncludeInactive ? null : true,
            sortBy: request.SortBy,
            sortDescending: request.SortDescending);

        var pagination = new PaginationRequest(request.PageNumber, request.PageSize);

        var query = new SearchProductsQuery(filter, pagination);

        var result = await searchProductsHandler.HandleAsync(query, cancellationToken);

        return Ok(result);
    }

    // Get Product by ID

    [HttpGet("{id:guid}")]
    [ProducesResponseType<ProductDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> GetProductById([FromRoute] Guid id,
        [FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
    {
        var query = new GetProductByIdQuery(id, includeInactive);

        var result = await getProductByIdHandler.HandleAsync(query, cancellationToken);

        return Ok(result);
    }

    // Create Product

    [HttpPost]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Guid>> CreateProduct(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateProductCommand(
            request.Name,
            request.Slug,
            request.Brand,
            request.Sku,
            request.CategoryId,
            request.Amount!.Value,
            request.Currency,
            request.Description);

        var productId = await createProductHandler.HandleAsync(command, cancellationToken);

        return CreatedAtAction(nameof(GetProductById),
            new
            {
                id = productId,
                includeInactive = true
            },
            productId);
    }

    // Update Product

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateProduct([FromRoute] Guid id,
        [FromBody] UpdateProductRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateProductCommand(
            id,
            request.Name,
            request.Slug,
            request.Brand,
            request.Description);

        await updateProductHandler.HandleAsync(command, cancellationToken);

        return NoContent();
    }

    // Change Product Price

    [HttpPatch("{id:guid}/price")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ChangePrice([FromRoute] Guid id,
        [FromBody] ChangeProductPriceRequest request, CancellationToken cancellationToken)
    {
        var command = new ChangeProductPriceCommand(
            id,
            request.Amount!.Value,
            request.Currency);

        await changePriceHandler.HandleAsync(command, cancellationToken);

        return NoContent();
    }

    // Activate Product

    [HttpPatch("{id:guid}/activate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ActivateProduct([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new ActivateProductCommand(id);

        await activateProductHandler.HandleAsync(command, cancellationToken);

        return NoContent();
    }

    // Deactivate Product

    [HttpPatch("{id:guid}/deactivate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeactivateProduct([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeactivateProductCommand(id);

        await deactivateProductHandler.HandleAsync(command, cancellationToken);

        return NoContent();
    }

    // Add Specification

    [HttpPost("{id:guid}/specifications")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddSpecification([FromRoute] Guid id,
        [FromBody] AddSpecificationRequest request, CancellationToken cancellationToken)
    {
        var command = new AddProductSpecificationCommand(id, request.Name, request.Value);

        await addSpecificationHandler.HandleAsync(command, cancellationToken);

        return NoContent();
    }

    // Update Specification

    [HttpPut("{id:guid}/specifications/{name}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateSpecification([FromRoute] Guid id, [FromRoute] string name, 
        [FromBody] UpdateSpecificationRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateProductSpecificationCommand(id, name, request.Value);

        await updateSpecificationHandler.HandleAsync(command, cancellationToken);

        return NoContent();
    }

    // Remove Specification

    [HttpDelete("{id:guid}/specifications/{name}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RemoveSpecification(
        [FromRoute] Guid id, [FromRoute] string name, CancellationToken cancellationToken)
    {
        var command = new RemoveProductSpecificationCommand(id, name);

        await removeSpecificationHandler.HandleAsync(command, cancellationToken);

        return NoContent();
    }
}