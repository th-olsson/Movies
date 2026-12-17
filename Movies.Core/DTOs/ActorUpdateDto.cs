using System.ComponentModel.DataAnnotations;

namespace Movies.Core.DTOs
{
    /// <summary>
    /// The new values for an actor.
    /// </summary>
    public record ActorUpdateDto
    {
        /// <summary>
        /// The full name of the actor.
        /// </summary>
        /// <example>Leonardo DiCaprio</example>
        [Required]
        [MaxLength(100)]
        public string Name { get; init; } = string.Empty;

        /// <summary>
        /// The year the actor was born.
        /// </summary>
        /// <example>1974</example>
        [Range(1850, 2026)]
        public int BirthYear { get; init; }
    }
}
