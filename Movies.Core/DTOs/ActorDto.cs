namespace Movies.Core.DTOs
{
    /// <summary>
    /// An actor.
    /// </summary>
    public record ActorDto
    {
        /// <summary>
        /// The id of the actor.
        /// </summary>
        /// <example>1</example>
        public required int Id { get; init; }

        /// <summary>
        /// The full name of the actor.
        /// </summary>
        /// <example>Leonardo DiCaprio</example>
        public required string Name { get; init; }

        /// <summary>
        /// The year the actor was born.
        /// </summary>
        /// <example>1974</example>
        public required int BirthYear { get; init; }
    }
}
