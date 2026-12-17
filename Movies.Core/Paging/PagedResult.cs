namespace Movies.Core.Paging
{
    /// <summary>
    /// A page of items together with paging metadata.
    /// </summary>
    public class PagedResult<T>
    {
        /// <summary>
        /// The items on the current page.
        /// </summary>
        public IEnumerable<T> Data { get; }

        /// <summary>
        /// Information about the current page and the total number of items.
        /// </summary>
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

    /// <summary>
    /// Paging metadata returned with every list.
    /// </summary>
    public class PaginationMetadata
    {
        /// <summary>
        /// The total number of items across all pages.
        /// </summary>
        /// <example>42</example>
        public int TotalItems { get; init; }

        /// <summary>
        /// The current page number.
        /// </summary>
        /// <example>1</example>
        public int CurrentPage { get; init; }

        /// <summary>
        /// The total number of pages.
        /// </summary>
        /// <example>5</example>
        public int TotalPages { get; init; }

        /// <summary>
        /// The number of items per page.
        /// </summary>
        /// <example>10</example>
        public int PageSize { get; init; }
    }
}