using CinemaBookingApi.DTOs.Auditorium;

namespace CinemaBookingApi.Services.Interfaces
{
    public interface IAuditoriumService
    {
        Task<AuditoriumDto> CreateAsync(CreateAuditoriumRequest request);
        Task<AuditoriumDto?> GetByIdAsync(int id);
        Task<List<AuditoriumDto>> GetAllAsync();
        Task<AuditoriumDto?> UpdateAsync(int id, UpdateAuditoriumRequest request);
        Task<bool> DeleteAsync(int id);
    }
} 