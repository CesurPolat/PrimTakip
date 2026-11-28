using System.Globalization;
using PrimTakip.Application.Pagination;

namespace PrimTakip.Presentation.Models;

public sealed class PaginationViewModel(int pageNumber, int pageSize, int totalPages, Dictionary<string, string> filters)
{
    public const int DefaultPageSize = 20;
    public static IEnumerable<int> PageSizes { get; } = Array.AsReadOnly(new[] { 10, DefaultPageSize, 50, 100 });

    public static int NormalizePageSize(int pageSize) =>
        PageSizes.Contains(pageSize) ? pageSize : DefaultPageSize;

    public int PageNumber { get; } = pageNumber;
    public int PageSize { get; } = pageSize;
    public IEnumerable<KeyValuePair<string, string>> Filters => filters;
    public int TotalPages { get; } = totalPages;

    public static PaginationViewModel Create<T>(PagedResult<T> page, params (string Key, string? Value)[] filters)
    {
        var routeValues = filters.Where(filter => !string.IsNullOrWhiteSpace(filter.Value))
            .ToDictionary(filter => filter.Key, filter => filter.Value!);
        return new PaginationViewModel(page.PageNumber, page.PageSize, page.TotalPages, routeValues);
    }

    public Dictionary<string, string> RoutesFor(int page) =>
        new(filters)
        {
            ["pageNumber"] = page.ToString(CultureInfo.InvariantCulture),
            ["pageSize"] = PageSize.ToString(CultureInfo.InvariantCulture)
        };
}
