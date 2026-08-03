using Microsoft.EntityFrameworkCore;
using CinemaBookingApi.Data;
using CinemaBookingApi.Models;
using CinemaBookingApi.Repositories.Interfaces;

namespace CinemaBookingApi.Repositories
{
    public class ShowTimeRepository : IShowTimeRepository
    {
        private readonly AppDbContext _context;

        public ShowTimeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ShowTime> AddAsync(ShowTime showTime)
        {
            _context.ShowTimes.Add(showTime);
            await _context.SaveChangesAsync();
            return showTime;
        }

        public async Task<ShowTime?> GetByIdAsync(int id)
        {
            return await _context.ShowTimes.FindAsync(id);
        }

        public async Task<List<ShowTime>> GetAllAsync()
        {
            return await _context.ShowTimes.ToListAsync();
        }

        public async Task<ShowTime> UpdateAsync(ShowTime showTime)
        {
            await _context.SaveChangesAsync();
            return showTime;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.ShowTimes.FindAsync(id);
            if (existing == null) return false;

            _context.ShowTimes.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}