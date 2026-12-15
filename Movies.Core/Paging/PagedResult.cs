namespace Movies.Core.Paging
{
    public class PagedResult<T>
    {
        public IEnumerable<T> Data { get; }
        public PaginationMetadata Meta { get; }

        public PagedResult(IEnumerable<T> data, int totalItems, int currentPage, int pageSize)
        {
            Data = data;
            Meta = new PaginationMetadata
            {
                TotalItems = totalItems,
                CurrentPage = currentPage,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
            };
        }

        // Maps the items (e.g. entities to DTOs) while keeping the metadata
        public PagedResult<TOut> Map<TOut>(Func<T, TOut> selector) =>
            new(Data.Select(selector).ToList(), Meta.TotalItems, Meta.CurrentPage, Meta.PageSize);
    }

    public class PaginationMetadata
    {
        public int TotalItems { get; init; }
        public int CurrentPage { get; init; }
        public int TotalPages { get; init; }
        public int PageSize { get; init; }
    }
}