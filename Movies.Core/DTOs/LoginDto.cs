using System.ComponentModel.DataAnnotations;

namespace Movies.Core.DTOs
{
    /// <summary>
    /// The credentials used to log in.
    /// </summary>
    public record LoginDto
    {
        /// <summary>
        /// The email address of the user.
        /// </summary>
        /// <example>admin@movies.local</example>
        [Required]
        [EmailAddress]
        public string Email { get; init; } = string.Empty;

        /// <summary>
        /// The password.
        /// </summary>
        [Required]
        public string Password { get; init; } = string.Empty;
    }
}