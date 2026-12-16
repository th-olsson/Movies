using System.ComponentModel.DataAnnotations;

namespace Movies.Core.DTOs
{
    public class MovieDetailsPatchDto
    {
        [MaxLength(1000)]
        public string Synopsis { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Language { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Budget cannot be negative.")]
        public int Budget { get; set; }
    }
}