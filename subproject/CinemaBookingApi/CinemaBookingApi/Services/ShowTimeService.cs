using CinemaBookingApi.DTOs.ShowTime;
using CinemaBookingApi.Exceptions;
using CinemaBookingApi.Models;
using CinemaBookingApi.Repositories.Interfaces;
using CinemaBookingApi.Services.Interfaces;

namespace CinemaBookingApi.Services
{
    public class ShowTimeService : IShowTimeService
    {
        private readonly IShowTimeRepository _showTimeRepository;
        private readonly IMovieRepository _movieRepository;
        private readonly IAuditoriumRepository _auditoriumRepository;

        public ShowTimeService(
            IShowTimeRepository showTimeRepository,
            IMovieRepository movieRepository,
            IAuditoriumRepository auditoriumRepository)
        {
            _showTimeRepository = showTimeRepository;
            _movieRepository = movieRepository;
            _auditoriumRepository = auditoriumRepository;
        }

        public async Task<ShowTimeDto> CreateAsync(CreateShowTimeRequest request)
        {
            var movie = await _movieRepository.GetByIdAsync(request.MovieId);
            if (movie == null)
            {
                throw new MovieNotFoundException(request.MovieId);
            }

            if (!movie.AvailableInCinema)
            {
                throw new InvalidBookingException($"Movie '{movie.Name}' is not currently available in cinema.");
            }

            var auditorium = await _auditoriumRepository.GetByIdAsync(request.AuditoriumId);
            if (auditorium == null)
            {
                throw new AuditoriumNotFoundException(request.AuditoriumId);
            }

            var showTime = new ShowTime
            {
                StartTime = request.ShowTime,
                MovieId = request.MovieId,
                AuditoriumId = request.AuditoriumId
            };

            var created = await _showTimeRepository.AddAsync(showTime);

            return new ShowTimeDto
            {
                Id = created.Id,
                ShowTime = created.StartTime,
                MovieName = movie.Name,
                RoomNumber = auditorium.RoomNumber
            };
        }

        public async Task<ShowTimeDto?> GetByIdAsync(int id)
        {
            var showTime = await _showTimeRepository.GetByIdAsync(id);
            if (showTime == null) return null;

            var movie = await _movieRepository.GetByIdAsync(showTime.MovieId);
            var auditorium = await _auditoriumRepository.GetByIdAsync(showTime.AuditoriumId);

            return new ShowTimeDto
            {
                Id = showTime.Id,
                ShowTime = showTime.StartTime,
                MovieName = movie?.Name ?? "Unknown",
                RoomNumber = auditorium?.RoomNumber ?? 0
            };
        }

        public async Task<List<ShowTimeDto>> GetAllAsync()
        {
            var showTimes = await _showTimeRepository.GetAllAsync();
            var result = new List<ShowTimeDto>();

            foreach (var s in showTimes)
            {
                var movie = await _movieRepository.GetByIdAsync(s.MovieId);
                var auditorium = await _auditoriumRepository.GetByIdAsync(s.AuditoriumId);

                result.Add(new ShowTimeDto
                {
                    Id = s.Id,
                    ShowTime = s.StartTime,
                    MovieName = movie?.Name ?? "Unknown",
                    RoomNumber = auditorium?.RoomNumber ?? 0
                });
            }

            return result;
        }

        public async Task<ShowTimeDto?> UpdateAsync(int id, UpdateShowTimeRequest request)
        {
            var existing = await _showTimeRepository.GetByIdAsync(id);
            if (existing == null) return null;

            var movie = await _movieRepository.GetByIdAsync(request.MovieId);
            if (movie == null)
            {
                throw new MovieNotFoundException(request.MovieId);
            }

            if (!movie.AvailableInCinema)
            {
                throw new InvalidBookingException($"Movie '{movie.Name}' is not currently available in cinema.");
            }

            var auditorium = await _auditoriumRepository.GetByIdAsync(request.AuditoriumId);
            if (auditorium == null)
            {
                throw new AuditoriumNotFoundException(request.AuditoriumId);
            }

            existing.StartTime = request.ShowTime;
            existing.MovieId = request.MovieId;
            existing.AuditoriumId = request.AuditoriumId;

            var updated = await _showTimeRepository.UpdateAsync(existing);

            return new ShowTimeDto
            {
                Id = updated.Id,
                ShowTime = updated.StartTime,
                MovieName = movie.Name,
                RoomNumber = auditorium.RoomNumber
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var showTime = await _showTimeRepository.GetByIdAsync(id);
            if (showTime == null)
            {
                throw new ShowTimeNotFoundException(id);
            }

            return await _showTimeRepository.DeleteAsync(id);
        }
    }
}