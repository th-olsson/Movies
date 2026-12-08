using Movies.Core.DTOs;

namespace Movies.Contracts
{
    public interface IActorService
    {
        Task<IEnumerable<ActorDto>> GetActorsAsync();
        Task<ActorDto?> GetActorAsync(int id);
        Task<ActorDto> CreateActorAsync(ActorCreateDto createDto);
        Task<bool> UpdateActorAsync(int id, ActorUpdateDto updateDto);
        Task<bool> DeleteActorAsync(int id);
        Task<AddActorToMovieResult> AddActorToMovieAsync(int movieId, int actorId);
    }
}