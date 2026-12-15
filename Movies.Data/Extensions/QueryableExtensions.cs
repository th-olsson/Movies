using Microsoft.EntityFrameworkCore;
using Movies.Core.Paging;

namespace Movies.Data.Extensions
{
    public static class QueryableExtensions
    {
        // Counts all matching rows, then fetches only the requested page.
        // The query must be ordered before calling this method.
        public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
            this IQueryable<T> query, PagingParameters parameters)
        {
            var totalItems = await query.CountAsync();

            var items = await query
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return new PagedResult<T>(items, totalItems, parameters.Page, parameters.PageSize);
        }
    }
}