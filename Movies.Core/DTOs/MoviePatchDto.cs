using System.ComponentModel.DataAnnotations;

namespace Movies.Core.DTOs
{
    // Target of a JSON Patch document: the movie plus its (optional) details
    public class MoviePatchDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Range(1888, 2100)]
        public int Year { get; set; }

        [Range(1, 600)]
        public int Duration { get; set; }

        // Null when the movie has no details yet. Use "add /details" to create them.
        public MovieDetailsPatchDto? Details { get; set; }
    }
}