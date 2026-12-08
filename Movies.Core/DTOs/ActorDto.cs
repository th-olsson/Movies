namespace Movies.Core.DTOs
{
    public record ActorDto
    {
        public required int Id { get; init; }
        public required string Name { get; init; }
        public required int BirthYear { get; init; }
    }
}
