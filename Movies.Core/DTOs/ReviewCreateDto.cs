using System.ComponentModel.DataAnnotations;

namespace Movies.Core.DTOs
{
    /// <summary>
    /// A new review of a movie.
    /// </summary>
    public record ReviewCreateDto
    {
        /// <summary>
        /// The name of the reviewer.
        /// </summary>
        /// <example>Anna</example>
        [Required]
        [MaxLength(35)]
        public string ReviewerName { get; init; } = string.Empty;

        /// <summary>
        /// The review text.
        /// </summary>
        /// <example>A mind-bending movie with great music.</example>
        [Required]
        [MaxLength(500)]
        public string Comment { get; init; } = string.Empty;

        /// <summary>
        /// The rating from 1 to 5.
        /// </summary>
        /// <example>5</example>
        [Range(1, 5)]
        public int Rating { get; init; }
    }
}
