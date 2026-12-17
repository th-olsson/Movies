namespace Movies.Core.DTOs
{
    /// <summary>
    /// A review of a movie.
    /// </summary>
    public record ReviewDto
    {
        /// <summary>
        /// The id of the review.
        /// </summary>
        /// <example>12</example>
        public required int Id { get; init; }

        /// <summary>
        /// The name of the reviewer.
        /// </summary>
        /// <example>Anna</example>
        public required string ReviewerName { get; init; }

        /// <summary>
        /// The review text.
        /// </summary>
        /// <example>A mind-bending movie with great music.</example>
        public required string Comment { get; init; }

        /// <summary>
        /// The rating from 1 to 5.
        /// </summary>
        /// <example>5</example>
        public required int Rating { get; init; }
    }
}
