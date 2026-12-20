using TechAdvisorAI.Application.Common.Exceptions;

namespace TechAdvisorAI.Application.Common.Models;

public sealed record PaginationRequest
{
    public const int DefaultPageNumber = 1;
    public const int DefaultPageSize = 20;
    public const int MaximumPageSize = 100;

    public int PageNumber { get; }

    public int PageSize { get; }

    public int Skip { get; }

    public PaginationRequest(
        int pageNumber = DefaultPageNumber,
        int pageSize = DefaultPageSize)
    {
        if (pageNumber < 1)
        {
            throw new ValidationException(
                "Page number must be greater than zero.");
        }

        if (pageSize < 1 || pageSize > MaximumPageSize)
        {
            throw new ValidationException(
                $"Page size must be between 1 and {MaximumPageSize}.");
        }

        var skip = ((long)pageNumber - 1) * pageSize;

        if (skip > int.MaxValue)
        {
            throw new ValidationException(
                "The requested page exceeds the supported range.");
        }

        PageNumber = pageNumber;
        PageSize = pageSize;
        Skip = (int)skip;
    }
}