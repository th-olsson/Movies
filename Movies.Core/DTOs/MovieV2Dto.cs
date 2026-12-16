namespace Movies.Core.DTOs
{
    // v2 of MovieDto: "duration" is renamed (breaking change) and genres are included
    public class MovieV2Dto
    {
        public required int Id { get; set; }
        public required string Title { get; set; }
        public required int Year { get; set; }
        public required int DurationInMinutes { get; set; }
        public required List<string> Genres { get; set; }
    }
}