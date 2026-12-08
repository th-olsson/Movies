using Movies.Contracts;
using Movies.Core.DomainContracts;
using Movies.Core.DTOs;
using Movies.Core.Entities;

namespace Movies.Services
{
    public class ActorService : IActorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ActorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ActorDto>> GetActorsAsync()
        {
            var actors = await _unitOfWork.Actors.GetAllAsync();

            return actors.Select(a => ToDto(a));
        }

        public async Task<ActorDto?> GetActorAsync(int id)
        {
            var actor = await _unitOfWork.Actors.GetAsync(id);

            return actor == null ? null : ToDto(actor);
        }

        public async Task<ActorDto> CreateActorAsync(ActorCreateDto createDto)
        {
            var actor = new Actor
            {
                Name = createDto.Name,
                BirthYear = createDto.BirthYear
            };

            _unitOfWork.Actors.Add(actor);
            await _unitOfWork.CompleteAsync();

            return ToDto(actor);
        }

        public async Task<bool> UpdateActorAsync(int id, ActorUpdateDto updateDto)
        {
            var actor = await _unitOfWork.Actors.GetAsync(id, trackChanges: true);

            if (actor == null) return false;

            actor.Name = updateDto.Name;
            actor.BirthYear = updateDto.BirthYear;

            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<bool> DeleteActorAsync(int id)
        {
            var actor = await _unitOfWork.Actors.GetAsync(id, trackChanges: true);

            if (actor == null) return false;

            _unitOfWork.Actors.Remove(actor);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<AddActorToMovieResult> AddActorToMovieAsync(int movieId, int actorId)
        {
            var movie = await _unitOfWork.Movies.GetWithActorsAsync(movieId, trackChanges: true);
            var actor = await _unitOfWork.Actors.GetAsync(actorId, trackChanges: true);

            if (movie == null || actor == null) return AddActorToMovieResult.NotFound;
            if (movie.Actors.Any(a => a.Id == actorId)) return AddActorToMovieResult.AlreadyAdded;

            movie.Actors.Add(actor);
            await _unitOfWork.CompleteAsync();

            return AddActorToMovieResult.Success;
        }

        private static ActorDto ToDto(Actor actor) => new()
        {
            Id = actor.Id,
            Name = actor.Name,
            BirthYear = actor.BirthYear
        };
    }
}