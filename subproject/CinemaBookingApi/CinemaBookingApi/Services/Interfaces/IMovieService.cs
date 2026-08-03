using CinemaBookingApi.DTOs;
using CinemaBookingApi.DTOs.Movie;

namespace CinemaBookingApi.Services.Interfaces
{
    public interface IMovieService
    {
        Task<MovieDtoV2> CreateAsync(CreateMovieRequest request);
        Task<MovieDtoV2?> GetByIdAsync(int id);
        Task<List<MovieDtoV2>> GetAllAsync();
        Task<MovieDtoV2?> UpdateAsync(int id, UpdateMovieRequest request);
        Task<bool> DeleteAsync(int id);
        Task<PagedResult<MovieDtoV2>> GetFilteredAsync(MovieFilterParams filter);
    }
}