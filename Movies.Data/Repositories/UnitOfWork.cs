using Movies.Core.DomainContracts;

namespace Movies.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MovieApiContext _context;

        public IMovieRepository Movies { get; }
        public IActorRepository Actors { get; }
        public IReviewRepository Reviews { get; }
        public IGenreRepository Genres { get; }

        public UnitOfWork(MovieApiContext context)
        {
            _context = context;

            // All repositories share the same DbContext instance.
            // CompleteAsync saves every change made through them in one transaction.
            Movies = new MovieRepository(context);
            Actors = new ActorRepository(context);
            Reviews = new ReviewRepository(context);
            Genres = new GenreRepository(context);
        }

        public async Task CompleteAsync() => await _context.SaveChangesAsync();
    }
}