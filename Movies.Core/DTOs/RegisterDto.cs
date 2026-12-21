using System.ComponentModel.DataAnnotations;

namespace Movies.Core.DTOs
{
    /// <summary>
    /// A new user account.
    /// </summary>
    public record RegisterDto
    {
        /// <summary>
        /// The email address, also used as username. Must be unique.
        /// </summary>
        /// <example>anna@example.com</example>
        [Required]
        [EmailAddress]
        public string Email { get; init; } = string.Empty;

        /// <summary>
        /// At least 8 characters with an uppercase letter, a lowercase letter, a digit and a special character.
        /// </summary>
        [Required]
        public string Password { get; init; } = string.Empty;

        /// <summary>
        /// The full name of the user. Optional.
        /// </summary>
        /// <example>Anna Andersson</example>
        [MaxLength(100)]
        public string? FullName { get; init; }
    }
}