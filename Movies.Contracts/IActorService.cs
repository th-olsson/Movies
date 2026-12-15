using Movies.Core.DTOs;
using Movies.Core.Paging;

namespace Movies.Contracts
{
    public interface IActorService
    {
        Task<PagedResult<ActorDto>> GetActorsAsync(PagingParameters parameters);
        Task<ActorDto> GetActorAsync(int id);
        Task<ActorDto> CreateActorAsync(ActorCreateDto createDto);
        Task UpdateActorAsync(int id, ActorUpdateDto updateDto);
        Task DeleteActorAsync(int id);
        Task AddActorToMovieAsync(int movieId, int actorId);
    }
}