using CinemaBookingApi.Models;
using CinemaBookingApi.DTOs.Booking;

namespace CinemaBookingApi.Repositories.Interfaces
{
    public interface IBookingRepository
    {
        Task<Booking> AddAsync(Booking booking);
        Task<Booking?> GetByIdAsync(int id);
        Task<List<Booking>> GetAllAsync();
        Task<Booking> UpdateAsync(Booking booking);
        Task<bool> DeleteAsync(int id);
        Task<(List<Booking> Items, int TotalCount)> GetFilteredAsync(BookingFilterParams filter);
    }
}