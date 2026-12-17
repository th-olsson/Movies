namespace Movies.Core.DTOs
{
    /// <summary>
    /// A movie (API v1).
    /// </summary>
    public record MovieDto
    {
        /// <summary>
        /// The id of the movie.
        /// </summary>
        /// <example>3</example>
        public required int Id { get; init; }

        /// <summary>
        /// The title of the movie.
        /// </summary>
        /// <example>Inception</example>
        public required string Title { get; init; }

        /// <summary>
        /// The release year.
        /// </summary>
        /// <example>2010</example>
        public required int Year { get; init; }

        /// <summary>
        /// The length of the movie in minutes.
        /// </summary>
        /// <example>148</example>
        public required int Duration { get; init; }
    }
}
