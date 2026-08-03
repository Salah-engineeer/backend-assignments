using CinemaBookingApi.DTOs;
using CinemaBookingApi.DTOs.Movie;
using CinemaBookingApi.Exceptions;
using CinemaBookingApi.Models;
using CinemaBookingApi.Repositories.Interfaces;
using CinemaBookingApi.Services.Interfaces;

namespace CinemaBookingApi.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IShowTimeRepository _showTimeRepository;

        public MovieService(IMovieRepository movieRepository, IShowTimeRepository showTimeRepository)
        {
            _movieRepository = movieRepository;
            _showTimeRepository = showTimeRepository;
        }

        public async Task<MovieDtoV2> CreateAsync(CreateMovieRequest request)
        {
            var allMovies = await _movieRepository.GetAllAsync();
            bool alreadyExists = allMovies.Any(m => m.Name == request.Name);

            if (alreadyExists)
            {
                throw new MovieAlreadyExistsException(request.Name);
            }

            var movie = new Movie
            {
                Name = request.Name,
                Genre = request.Genre,
                ReleaseDate = request.ReleaseDate,
                AvailableInCinema = request.AvailableInCinema
            };

            var created = await _movieRepository.AddAsync(movie);

            return new MovieDtoV2
            {
                Id = created.Id,
                Name = created.Name,
                Genre = created.Genre,
                ReleaseDate = created.ReleaseDate,
                AvailableInCinema = created.AvailableInCinema
            };
        }

        public async Task<MovieDtoV2?> GetByIdAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            if (movie == null) return null;

            return new MovieDtoV2
            {
                Id = movie.Id,
                Name = movie.Name,
                Genre = movie.Genre,
                ReleaseDate = movie.ReleaseDate,
                AvailableInCinema = movie.AvailableInCinema
            };
        }

        public async Task<List<MovieDtoV2>> GetAllAsync()
        {
            var movies = await _movieRepository.GetAllAsync();

            return movies.Select(m => new MovieDtoV2
            {
                Id = m.Id,
                Name = m.Name,
                Genre = m.Genre,
                ReleaseDate = m.ReleaseDate,
                AvailableInCinema = m.AvailableInCinema
            }).ToList();
        }

        public async Task<MovieDtoV2?> UpdateAsync(int id, UpdateMovieRequest request)
        {
            var existing = await _movieRepository.GetByIdAsync(id);
            if (existing == null) return null;

            existing.Name = request.Name;
            existing.Genre = request.Genre;
            existing.ReleaseDate = request.ReleaseDate;
            existing.AvailableInCinema = request.AvailableInCinema;

            var updated = await _movieRepository.UpdateAsync(existing);

            return new MovieDtoV2
            {
                Id = updated.Id,
                Name = updated.Name,
                Genre = updated.Genre,
                ReleaseDate = updated.ReleaseDate,
                AvailableInCinema = updated.AvailableInCinema
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            if (movie == null)
            {
                throw new MovieNotFoundException(id);
            }

            var allShowTimes = await _showTimeRepository.GetAllAsync();
            bool hasActiveShowTimes = allShowTimes.Any(s => s.MovieId == id);

            if (hasActiveShowTimes)
            {
                throw new InvalidBookingException($"Cannot delete movie '{movie.Name}' because it has active showtimes.");
            }

            return await _movieRepository.DeleteAsync(id);
        }

        public async Task<PagedResult<MovieDtoV2>> GetFilteredAsync(MovieFilterParams filter)
        {
            var (items, totalCount) = await _movieRepository.GetFilteredAsync(filter);

            var dtoItems = items.Select(m => new MovieDtoV2
            {
                Id = m.Id,
                Name = m.Name,
                Genre = m.Genre,
                ReleaseDate = m.ReleaseDate,
                AvailableInCinema = m.AvailableInCinema
            }).ToList();

            return new PagedResult<MovieDtoV2>(dtoItems, totalCount, filter.Page, filter.PageSize);
        }
    }
}