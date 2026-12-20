using Microsoft.AspNetCore.Mvc;
using TechAdvisorAI.Api.Contracts.Catalogue;
using TechAdvisorAI.Application.Catalogue.Categories.Commands.CreateCategory;
using TechAdvisorAI.Application.Catalogue.Categories.Commands.UpdateCategory;
using TechAdvisorAI.Application.Catalogue.Categories.DTOs;
using TechAdvisorAI.Application.Catalogue.Categories.Queries.GetCategories;
using TechAdvisorAI.Application.Catalogue.Categories.Queries.GetCategoryById;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Common.Models;

namespace TechAdvisorAI.Api.Controllers.Catalogue;

[ApiController]
[Route("api/categories")]
public sealed class CategoriesController(
    ICommandHandler<CreateCategoryCommand, Guid> createCategoryHandler,
    ICommandHandler<UpdateCategoryCommand, Guid> updateCategoryHandler,
    IQueryHandler<GetCategoryByIdQuery, CategoryDto> getCategoryByIdHandler,
    IQueryHandler<GetCategoriesQuery, PagedResult<CategoryDto>> getCategoriesHandler)
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResult<CategoryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<CategoryDto>>> GetCategories(
        [FromQuery] int pageNumber = PaginationRequest.DefaultPageNumber,
        [FromQuery] int pageSize = PaginationRequest.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var pagination = new PaginationRequest(pageNumber, pageSize);

        var query = new GetCategoriesQuery(pagination);

        var result = await getCategoriesHandler.HandleAsync(query, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<CategoryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryDto>> GetCategoryById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetCategoryByIdQuery(id);

        var result = await getCategoryByIdHandler.HandleAsync(query, cancellationToken);

        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Guid>> CreateCategory([FromBody] CreateCategoryRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateCategoryCommand(request.Name, request.Slug, request.Description);

        var categoryId = await createCategoryHandler.HandleAsync(command, cancellationToken);

        return CreatedAtAction(nameof(GetCategoryById), new { id = categoryId }, categoryId);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateCategory([FromRoute] Guid id, [FromBody] UpdateCategoryRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateCategoryCommand(id, request.Name, request.Slug, request.Description);

        await updateCategoryHandler.HandleAsync(command, cancellationToken);

        return NoContent();
    }
}