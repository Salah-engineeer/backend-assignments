using CinemaBookingApi.Models;

namespace CinemaBookingApi.Repositories.Interfaces
{
    public interface IShowTimeRepository
    {
        Task<ShowTime> AddAsync(ShowTime showTime);
        Task<ShowTime?> GetByIdAsync(int id);
        Task<List<ShowTime>> GetAllAsync();
        Task<ShowTime> UpdateAsync(ShowTime showTime);
        Task<bool> DeleteAsync(int id);
    }
}