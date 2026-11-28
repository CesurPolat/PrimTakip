namespace PrimTakip.Application.Pagination;

public sealed class PagedResult<T>
{
    public List<T> Items { get; }
    public int PageNumber { get; }
    public int PageSize { get; }
    public int TotalCount { get; }
    public int TotalPages { get; }

    public PagedResult(List<T> items, int pageNumber, int pageSize, int totalCount)
    {
        ArgumentNullException.ThrowIfNull(items);
        TotalPages = GetPageCount(pageSize, totalCount);
        PageNumber = Math.Clamp(pageNumber, 1, TotalPages);
        PageSize = pageSize;
        TotalCount = totalCount;
        Items = items;
    }

    public PagedResult<TResult> Select<TResult>(Func<T, TResult> selector) =>
        new(Items.Select(selector).ToList(), PageNumber, PageSize, TotalCount);

    public static int ClampPage(int pageNumber, int pageSize, int totalCount) =>
        Math.Clamp(pageNumber, 1, GetPageCount(pageSize, totalCount));

    public static PagedResult<T> FromList(List<T> source, int pageNumber, int pageSize)
    {
        ArgumentNullException.ThrowIfNull(source);
        var page = ClampPage(pageNumber, pageSize, source.Count);
        var start = (page - 1) * pageSize;
        var items = source.GetRange(start, Math.Min(pageSize, source.Count - start));
        return new PagedResult<T>(items, page, pageSize, source.Count);
    }

    private static int GetPageCount(int pageSize, int totalCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);
        ArgumentOutOfRangeException.ThrowIfNegative(totalCount);
        return Math.Max(1, (int)((totalCount + (long)pageSize - 1) / pageSize));
    }
}
