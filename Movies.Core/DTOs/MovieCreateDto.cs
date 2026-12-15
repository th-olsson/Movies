using System.ComponentModel.DataAnnotations;

namespace Movies.Core.DTOs
{
    public record MovieCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; init; } = string.Empty;

        [Range(1888, 2100)]
        public int Year { get; init; }

        [Range(1, 600)]
        public int Duration { get; init; }

        [MinLength(1, ErrorMessage = "A movie must have at least one genre.")]
        public List<int> GenreIds { get; init; } = [];

        // Optional movie details
        [MaxLength(1000)]
        public string? Synopsis { get; init; }

        [MaxLength(50)]
        public string? Language { get; init; }

        [Range(0, int.MaxValue, ErrorMessage = "Budget cannot be negative.")]
        public int? Budget { get; init; }
    }
}