namespace Movies.Core.Paging
{
    /// <summary>
    /// Paging options for list endpoints.
    /// </summary>
    public class PagingParameters
    {
        private const int DefaultPageSize = 10;
        private const int MaxPageSize = 100;

        private int _page = 1;
        private int _pageSize = DefaultPageSize;

        /// <summary>
        /// The page number, starting at 1. Values below 1 are treated as 1.
        /// </summary>
        /// <example>1</example>
        public int Page
        {
            get => _page;
            set => _page = value < 1 ? 1 : value;
        }

        /// <summary>
        /// The number of items per page. Default 10, max 100.
        /// </summary>
        /// <example>10</example>
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value switch
            {
                < 1 => DefaultPageSize,
                > MaxPageSize => MaxPageSize,
                _ => value
            };
        }
    }
}