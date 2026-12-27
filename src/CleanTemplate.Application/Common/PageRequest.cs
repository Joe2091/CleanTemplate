using System.ComponentModel.DataAnnotations;

namespace CleanTemplate.Application.Common;

public sealed record PageRequest
{
    public const int MaxPage = 1_000_000;
    public const int MaxPageSize = 100;

    [Range(1, MaxPage)]
    public int Page { get; init; } = 1;

    [Range(1, MaxPageSize)]
    public int PageSize { get; init; } = 20;
}
