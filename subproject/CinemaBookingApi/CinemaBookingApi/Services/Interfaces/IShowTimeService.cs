using CinemaBookingApi.DTOs.ShowTime;

namespace CinemaBookingApi.Services.Interfaces
{
    public interface IShowTimeService
    {
        Task<ShowTimeDto> CreateAsync(CreateShowTimeRequest request);
        Task<ShowTimeDto?> GetByIdAsync(int id);
        Task<List<ShowTimeDto>> GetAllAsync();
        Task<ShowTimeDto?> UpdateAsync(int id, UpdateShowTimeRequest request);
        Task<bool> DeleteAsync(int id);
    }
}