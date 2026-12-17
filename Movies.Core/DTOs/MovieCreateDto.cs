using System.ComponentModel.DataAnnotations;

namespace Movies.Core.DTOs
{
    /// <summary>
    /// A new movie, with genres and optional details.
    /// </summary>
    public record MovieCreateDto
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

        /// <summary>
        /// The ids of the movie's genres. At least one is required.
        /// </summary>
        /// <example>[1, 3]</example>
        [MinLength(1, ErrorMessage = "A movie must have at least one genre.")]
        public List<int> GenreIds { get; init; } = [];

        /// <summary>
        /// A short description of the plot. Optional.
        /// </summary>
        /// <example>A thief who steals secrets from dreams is asked to plant an idea instead.</example>
        [MaxLength(1000)]
        public string? Synopsis { get; init; }

        /// <summary>
        /// The original language. Optional.
        /// </summary>
        /// <example>English</example>
        [MaxLength(50)]
        public string? Language { get; init; }

        /// <summary>
        /// The budget in US dollars. Optional. A documentary cannot have a budget over 1 000 000.
        /// </summary>
        /// <example>160000000</example>
        [Range(0, int.MaxValue, ErrorMessage = "Budget cannot be negative.")]
        public int? Budget { get; init; }
    }
}
