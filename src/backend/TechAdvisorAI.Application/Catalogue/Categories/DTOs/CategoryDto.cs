namespace TechAdvisorAI.Application.Catalogue.Categories.DTOs;

public sealed record CategoryDto(
    Guid Id,
    string Name,
    string Slug,
    string? Description);