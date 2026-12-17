namespace Movies.Core.DTOs
{
    /// <summary>
    /// A movie in API v2. Compared to v1, "duration" is renamed to "durationInMinutes" and genres are included.
    /// </summary>
    public class MovieV2Dto
    {
        /// <summary>
        /// The id of the movie.
        /// </summary>
        /// <example>3</example>
        public required int Id { get; set; }

        /// <summary>
        /// The title of the movie.
        /// </summary>
        /// <example>Inception</example>
        public required string Title { get; set; }

        /// <summary>
        /// The release year.
        /// </summary>
        /// <example>2010</example>
        public required int Year { get; set; }

        /// <summary>
        /// The length of the movie in minutes.
        /// </summary>
        /// <example>148</example>
        public required int DurationInMinutes { get; set; }

        /// <summary>
        /// The names of the movie's genres.
        /// </summary>
        /// <example>["Action", "Sci-Fi"]</example>
        public required List<string> Genres { get; set; }
    }
}
