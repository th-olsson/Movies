namespace Movies.Core.DTOs
{
    /// <summary>
    /// A movie with its details, reviews, actors and genres.
    /// </summary>
    public record MovieDetailDto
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

        /// <summary>
        /// A short description of the plot. Null if the movie has no details.
        /// </summary>
        /// <example>A thief who steals secrets from dreams is asked to plant an idea instead.</example>
        public required string? Synopsis { get; init; }

        /// <summary>
        /// The original language. Null if the movie has no details.
        /// </summary>
        /// <example>English</example>
        public required string? Language { get; init; }

        /// <summary>
        /// The budget in US dollars. Null if the movie has no details.
        /// </summary>
        /// <example>160000000</example>
        public required int? Budget { get; init; }

        /// <summary>
        /// The reviews of the movie.
        /// </summary>
        public required List<ReviewDto> Reviews { get; init; }

        /// <summary>
        /// The actors in the movie.
        /// </summary>
        public required List<ActorDto> Actors { get; init; }

        /// <summary>
        /// The names of the movie's genres.
        /// </summary>
        /// <example>["Action", "Sci-Fi"]</example>
        public required List<string> Genres { get; init; }
    }
}
