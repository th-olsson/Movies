using System.ComponentModel.DataAnnotations;

namespace Movies.Core.DTOs
{
    /// <summary>
    /// The target of a JSON Patch document: the movie plus its optional details.
    /// </summary>
    public class MoviePatchDto
    {
        /// <summary>
        /// The title of the movie. Must be unique.
        /// </summary>
        /// <example>Inception</example>
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// The release year.
        /// </summary>
        /// <example>2010</example>
        [Range(1888, 2100)]
        public int Year { get; set; }

        /// <summary>
        /// The length of the movie in minutes.
        /// </summary>
        /// <example>148</example>
        [Range(1, 600)]
        public int Duration { get; set; }

        /// <summary>
        /// The movie's details. Null when the movie has no details yet; use "add /details" to create them.
        /// </summary>
        public MovieDetailsPatchDto? Details { get; set; }
    }
}
