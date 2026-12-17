namespace Movies.Core.Paging
{
    /// <summary>
    /// Paging and filter options for the movie list.
    /// </summary>
    public class MovieQueryParameters : PagingParameters
    {
        /// <summary>
        /// Only movies with this genre (exact name).
        /// </summary>
        public string? Genre { get; set; }

        /// <summary>
        /// Only movies released this year.
        /// </summary>
        public int? Year { get; set; }

        /// <summary>
        /// Only movies with this actor (exact name).
        /// </summary>
        public string? Actor { get; set; }
    }
}