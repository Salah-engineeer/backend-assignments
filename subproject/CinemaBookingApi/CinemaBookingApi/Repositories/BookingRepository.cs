using Microsoft.EntityFrameworkCore;
using CinemaBookingApi.Data;
using CinemaBookingApi.Models;
using CinemaBookingApi.Repositories.Interfaces;
using CinemaBookingApi.DTOs.Booking;

namespace CinemaBookingApi.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly AppDbContext _context;

        public BookingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Booking> AddAsync(Booking booking)
        {
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return booking;
        }

        public async Task<Booking?> GetByIdAsync(int id)
        {
            return await _context.Bookings.FindAsync(id);
        }

        public async Task<List<Booking>> GetAllAsync()
        {
            return await _context.Bookings.ToListAsync();
        }

        public async Task<Booking> UpdateAsync(Booking booking)
        {
            await _context.SaveChangesAsync();
            return booking;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Bookings.FindAsync(id);
            if (existing == null) return false;

            _context.Bookings.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(List<Booking> Items, int TotalCount)> GetFilteredAsync(BookingFilterParams filter)
        {
            IQueryable<Booking> query = _context.Bookings
                .Include(b => b.Customer)
                .AsQueryable();

            if (filter.CustomerId.HasValue)
            {
                query = query.Where(b => b.CustomerId == filter.CustomerId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.CustomerName))
            {
                var name = filter.CustomerName.ToLower();
                query = query.Where(b => b.Customer.Name.ToLower().Contains(name));
            }

            if (filter.ShowTimeId.HasValue)
            {
                query = query.Where(b => b.ShowTimeId == filter.ShowTimeId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                if (Enum.TryParse<Enums.BookingStatus>(filter.Status, true, out var statusEnum))
                {
                    query = query.Where(b => b.Status == statusEnum);
                }
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}