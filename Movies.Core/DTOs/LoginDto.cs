using System.ComponentModel.DataAnnotations;

namespace Movies.Core.DTOs
{
    /// <summary>
    /// The credentials used to log in.
    /// </summary>
    public record LoginDto
    {
        /// <summary>
        /// The username.
        /// </summary>
        /// <example>admin</example>
        [Required]
        public string UserName { get; init; } = string.Empty;

        /// <summary>
        /// The password.
        /// </summary>
        [Required]
        public string Password { get; init; } = string.Empty;
    }
}
