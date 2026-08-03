using CinemaBookingApi.DTOs.Auditorium;
using CinemaBookingApi.Models;
using CinemaBookingApi.Repositories.Interfaces;
using CinemaBookingApi.Services.Interfaces;

namespace CinemaBookingApi.Services
{
    public class AuditoriumService : IAuditoriumService
    {
        private readonly IAuditoriumRepository _auditoriumRepository;

        public AuditoriumService(IAuditoriumRepository auditoriumRepository)
        {
            _auditoriumRepository = auditoriumRepository;
        }

        public async Task<AuditoriumDto> CreateAsync(CreateAuditoriumRequest request)
        {
           
            var auditorium = new Auditorium
            {
                RoomNumber = request.RoomNumber,
                Capacity = request.Capacity,
                Available = request.Available
            };

            var created = await _auditoriumRepository.AddAsync(auditorium);

            return new AuditoriumDto
            {
                Id = created.Id,
                RoomNumber = created.RoomNumber,
                Capacity = created.Capacity,
                Available = created.Available
            };
        }

        public async Task<AuditoriumDto?> GetByIdAsync(int id)
        {
            var auditorium = await _auditoriumRepository.GetByIdAsync(id);
            if (auditorium == null) return null;

            return new AuditoriumDto
            {
                Id = auditorium.Id,
                RoomNumber = auditorium.RoomNumber,
                Capacity = auditorium.Capacity,
                Available = auditorium.Available
            };
        }

        public async Task<List<AuditoriumDto>> GetAllAsync()
        {
            var auditoriums = await _auditoriumRepository.GetAllAsync();

            return auditoriums.Select(a => new AuditoriumDto
            {
                Id = a.Id,
                RoomNumber = a.RoomNumber,
                Capacity = a.Capacity,
                Available = a.Available
            }).ToList();
        }

        public async Task<AuditoriumDto?> UpdateAsync(int id, UpdateAuditoriumRequest request)
        {
            var existing = await _auditoriumRepository.GetByIdAsync(id);
            if (existing == null) return null;

            existing.RoomNumber = request.RoomNumber;
            existing.Capacity = request.Capacity;
            existing.Available = request.Available;

            var updated = await _auditoriumRepository.UpdateAsync(existing);

            return new AuditoriumDto
            {
                Id = updated.Id,
                RoomNumber = updated.RoomNumber,
                Capacity = updated.Capacity,
                Available = updated.Available
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _auditoriumRepository.DeleteAsync(id);
        }
    }
}