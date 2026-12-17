using System.ComponentModel.DataAnnotations;

namespace Movies.Core.DTOs
{
    /// <summary>
    /// The details of a movie that can be changed with JSON Patch.
    /// </summary>
    public class MovieDetailsPatchDto
    {
        /// <summary>
        /// A short description of the plot.
        /// </summary>
        /// <example>A thief who steals secrets from dreams is asked to plant an idea instead.</example>
        [MaxLength(1000)]
        public string Synopsis { get; set; } = string.Empty;

        /// <summary>
        /// The original language.
        /// </summary>
        /// <example>English</example>
        [MaxLength(50)]
        public string Language { get; set; } = string.Empty;

        /// <summary>
        /// The budget in US dollars. A documentary cannot have a budget over 1 000 000.
        /// </summary>
        /// <example>160000000</example>
        [Range(0, int.MaxValue, ErrorMessage = "Budget cannot be negative.")]
        public int Budget { get; set; }
    }
}
