using CinemaBookingApi.DTOs;
using CinemaBookingApi.DTOs.Booking;

namespace CinemaBookingApi.Services.Interfaces
{
    public interface IBookingService
    {
        Task<BookingDto> CreateAsync(CreateBookingRequest request);
        Task<BookingDto?> GetByIdAsync(int id);
        Task<List<BookingDto>> GetAllAsync();
        Task<BookingDto> CancelAsync(int id);
        Task<PagedResult<BookingDto>> GetFilteredAsync(BookingFilterParams filter);
    }
}