using Microsoft.EntityFrameworkCore;
using PrimTakip.Application.Pagination;

namespace PrimTakip.Infrastructure.Extensions;

public static class QueryablePaginationExtensions
{
    public static async Task<PagedResult<T>> ToPageAsync<T>(
        this IOrderedQueryable<T> query,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);

        var totalCount = await query.CountAsync(cancellationToken);
        var page = PagedResult<T>.ClampPage(pageNumber, pageSize, totalCount);

        var items = totalCount == 0
            ? new List<T>()
            : await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

        return new PagedResult<T>(items, page, pageSize, totalCount);
    }
}
