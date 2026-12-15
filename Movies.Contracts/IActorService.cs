using Movies.Core.DTOs;

namespace Movies.Contracts
{
    public interface IActorService
    {
        Task<IEnumerable<ActorDto>> GetActorsAsync();
        Task<ActorDto> GetActorAsync(int id);
        Task<ActorDto> CreateActorAsync(ActorCreateDto createDto);
        Task UpdateActorAsync(int id, ActorUpdateDto updateDto);
        Task DeleteActorAsync(int id);
        Task AddActorToMovieAsync(int movieId, int actorId);
    }
}