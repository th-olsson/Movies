using Movies.Contracts;
using Movies.Core.DomainContracts;

namespace Movies.Services
{
    public class ServiceManager : IServiceManager
    {
        public IMovieService MovieService { get; }
        public IActorService ActorService { get; }
        public IReviewService ReviewService { get; }
        public IGenreService GenreService { get; }

        public ServiceManager(IUnitOfWork unitOfWork, TimeProvider timeProvider)
        {
            MovieService = new MovieService(unitOfWork);
            ActorService = new ActorService(unitOfWork);
            ReviewService = new ReviewService(unitOfWork, timeProvider);
            GenreService = new GenreService(unitOfWork);
        }
    }
}