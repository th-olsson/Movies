using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Movies.Contracts;
using Movies.Core.DomainContracts;
using Movies.Core.Entities;
using Movies.Core.Settings;

namespace Movies.Services
{
    public class ServiceManager : IServiceManager
    {
        public IMovieService MovieService { get; }
        public IActorService ActorService { get; }
        public IReviewService ReviewService { get; }
        public IGenreService GenreService { get; }
        public IAuthService AuthService { get; }

        public ServiceManager(
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider,
            JwtSettings jwtSettings,
            UserManager<ApplicationUser> userManager,
            ILoggerFactory loggerFactory)
        {
            MovieService = new MovieService(unitOfWork);
            ActorService = new ActorService(unitOfWork);
            ReviewService = new ReviewService(unitOfWork, timeProvider);
            GenreService = new GenreService(unitOfWork);
            AuthService = new AuthService(
                userManager, jwtSettings, timeProvider, loggerFactory.CreateLogger<AuthService>());
        }
    }
}