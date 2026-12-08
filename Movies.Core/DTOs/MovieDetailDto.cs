namespace Movies.Core.DTOs
{
    public record MovieDetailDto
    {
        // Film data
        public required int Id { get; init; }
        public required string Title { get; init; }
        public required int Year { get; init; }
        public required int Duration { get; init; }

        // Movie details
        public required string? Synopsis { get; init; }
        public required string? Language { get; init; }
        public required int? Budget { get; init; }

        // Relationships
        public required List<ReviewDto> Reviews { get; init; }
        public required List<ActorDto> Actors { get; init; }
        public required List<string> Genres { get; init; }
    }
}
