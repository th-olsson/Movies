using System.ComponentModel.DataAnnotations;

namespace Movies.Core.DTOs
{
    public record ReviewCreateDto
    {
        [Required]
        [MaxLength(35)]
        public string ReviewerName { get; init; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Comment { get; init; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; init; }
    }
}
