using CinemaBookingApi.Models;

namespace CinemaBookingApi.Repositories.Interfaces
{
    public interface IAuditoriumRepository
    {
        Task<Auditorium> AddAsync(Auditorium auditorium);
        Task<Auditorium?> GetByIdAsync(int id);
        Task<List<Auditorium>> GetAllAsync();
        Task<Auditorium> UpdateAsync(Auditorium auditorium);
        Task<bool> DeleteAsync(int id);
    }
}