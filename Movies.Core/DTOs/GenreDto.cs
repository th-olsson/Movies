namespace Movies.Core.DTOs
{
    /// <summary>
    /// A genre that movies can belong to.
    /// </summary>
    public class GenreDto
    {
        /// <summary>
        /// The id of the genre.
        /// </summary>
        /// <example>3</example>
        public required int Id { get; init; }

        /// <summary>
        /// The name of the genre.
        /// </summary>
        /// <example>Sci-Fi</example>
        public required string Name { get; init; }
    }
}
