using Movies.Contracts;
using Movies.Core.DomainContracts;
using Movies.Core.DTOs;
using Movies.Core.Entities;
using Movies.Core.Exceptions;
using Movies.Core.Paging;

namespace Movies.Services
{
    public class ActorService : IActorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ActorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<ActorDto>> GetActorsAsync(PagingParameters parameters)
        {
            var actors = await _unitOfWork.Actors.GetAllAsync(parameters);

            return actors.Map(a => ToDto(a));
        }

        public async Task<ActorDto> GetActorAsync(int id)
        {
            var actor = await _unitOfWork.Actors.GetAsync(id)
                ?? throw new NotFoundException(nameof(Actor), id);

            return ToDto(actor);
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

        public async Task UpdateActorAsync(int id, ActorUpdateDto updateDto)
        {
            var actor = await _unitOfWork.Actors.GetAsync(id, trackChanges: true)
                ?? throw new NotFoundException(nameof(Actor), id);

            actor.Name = updateDto.Name;
            actor.BirthYear = updateDto.BirthYear;

            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteActorAsync(int id)
        {
            var actor = await _unitOfWork.Actors.GetAsync(id, trackChanges: true)
                ?? throw new NotFoundException(nameof(Actor), id);

            _unitOfWork.Actors.Remove(actor);
            await _unitOfWork.CompleteAsync();
        }

        public async Task AddActorToMovieAsync(int movieId, int actorId)
        {
            var movie = await _unitOfWork.Movies.GetWithActorsAsync(movieId, trackChanges: true)
                ?? throw new NotFoundException(nameof(Movie), movieId);

            var actor = await _unitOfWork.Actors.GetAsync(actorId, trackChanges: true)
                ?? throw new NotFoundException(nameof(Actor), actorId);

            if (movie.Actors.Any(a => a.Id == actorId))
                throw new ConflictException($"Actor with id {actorId} is already associated with movie with id {movieId}.");

            movie.Actors.Add(actor);
            await _unitOfWork.CompleteAsync();
        }

        private static ActorDto ToDto(Actor actor) => new()
        {
            Id = actor.Id,
            Name = actor.Name,
            BirthYear = actor.BirthYear
        };
    }
}