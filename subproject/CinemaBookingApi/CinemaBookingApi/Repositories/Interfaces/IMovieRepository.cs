using CinemaBookingApi.Models;
using CinemaBookingApi.DTOs.Movie;

namespace CinemaBookingApi.Repositories.Interfaces
{
    public interface IMovieRepository
    {
        Task<Movie> AddAsync(Movie movie);
        Task<Movie?> GetByIdAsync(int id);
        Task<List<Movie>> GetAllAsync();
        Task<Movie> UpdateAsync(Movie movie);
        Task<bool> DeleteAsync(int id);
        Task<(List<Movie> Items, int TotalCount)> GetFilteredAsync(MovieFilterParams filter);
    }
}