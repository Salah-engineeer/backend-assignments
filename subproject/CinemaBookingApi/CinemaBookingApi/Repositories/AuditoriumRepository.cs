using Microsoft.EntityFrameworkCore;
using CinemaBookingApi.Data;
using CinemaBookingApi.Models;
using CinemaBookingApi.Repositories.Interfaces;

namespace CinemaBookingApi.Repositories
{
    public class AuditoriumRepository : IAuditoriumRepository
    {
        private readonly AppDbContext _context;

        public AuditoriumRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Auditorium> AddAsync(Auditorium auditorium)
        {
            _context.Auditoriums.Add(auditorium);
            await _context.SaveChangesAsync();
            return auditorium;
        }

        public async Task<Auditorium?> GetByIdAsync(int id)
        {
            return await _context.Auditoriums.FindAsync(id);
        }

        public async Task<List<Auditorium>> GetAllAsync()
        {
            return await _context.Auditoriums.ToListAsync();
        }

        public async Task<Auditorium> UpdateAsync(Auditorium auditorium)
        {
            await _context.SaveChangesAsync();
            return auditorium;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Auditoriums.FindAsync(id);
            if (existing == null) return false;

            _context.Auditoriums.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}