namespace Movies.Core.Entities
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public int Duration { get; set; }

        public MovieDetails? MovieDetails { get; set; }
        public ICollection<Genre> Genres { get; set; } = [];
        public ICollection<Review> Reviews { get; set; } = [];
        public ICollection<Actor> Actors { get; set; } = [];
    }
}
