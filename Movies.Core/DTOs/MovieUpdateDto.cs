using System.ComponentModel.DataAnnotations;

namespace Movies.Core.DTOs
{
    /// <summary>
    /// The new title, year and duration of a movie. All values are replaced.
    /// </summary>
    public record MovieUpdateDto
    {
        /// <summary>
        /// The title of the movie. Must be unique.
        /// </summary>
        /// <example>Inception</example>
        [Required]
        [MaxLength(200)]
        public string Title { get; init; } = string.Empty;

        /// <summary>
        /// The release year.
        /// </summary>
        /// <example>2010</example>
        [Range(1888, 2100)]
        public int Year { get; init; }

        /// <summary>
        /// The length of the movie in minutes.
        /// </summary>
        /// <example>148</example>
        [Range(1, 600)]
        public int Duration { get; init; }
    }
}
