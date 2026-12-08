using System.ComponentModel.DataAnnotations;

namespace Movies.Core.DTOs
{
    public record MovieUpdateDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; init; } = string.Empty;

        [Range(1888, 2100)]
        public int Year { get; init; }

        [Range(1, 600)]
        public int Duration { get; init; }
    }
}
