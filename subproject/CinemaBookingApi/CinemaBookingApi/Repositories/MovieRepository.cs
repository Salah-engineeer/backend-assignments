using Microsoft.EntityFrameworkCore;
using CinemaBookingApi.Data;
using CinemaBookingApi.Models;
using CinemaBookingApi.Repositories.Interfaces;
using CinemaBookingApi.DTOs.Movie;

namespace CinemaBookingApi.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly AppDbContext _context;

        public MovieRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Movie> AddAsync(Movie movie)
        {
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return movie;
        }

        public async Task<Movie?> GetByIdAsync(int id)
        {
            return await _context.Movies.FindAsync(id);
        }

        public async Task<List<Movie>> GetAllAsync()
        {
            return await _context.Movies.ToListAsync();
        }

        public async Task<Movie> UpdateAsync(Movie movie)
        {
            await _context.SaveChangesAsync();
            return movie;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Movies.FindAsync(id);
            if (existing == null) return false;

            _context.Movies.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(List<Movie> Items, int TotalCount)> GetFilteredAsync(MovieFilterParams filter)
        {
            IQueryable<Movie> query = _context.Movies.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.ToLower();
                query = query.Where(m => m.Name.ToLower().Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(filter.Genre))
            {
                query = query.Where(m => m.Genre.ToLower() == filter.Genre.ToLower());
            }

            query = (filter.SortBy?.ToLower()) switch
            {
                "releasedate" => filter.Descending
                    ? query.OrderByDescending(m => m.ReleaseDate)
                    : query.OrderBy(m => m.ReleaseDate),
                "name" => filter.Descending
                    ? query.OrderByDescending(m => m.Name)
                    : query.OrderBy(m => m.Name),
                _ => query.OrderBy(m => m.Id)
            };

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}