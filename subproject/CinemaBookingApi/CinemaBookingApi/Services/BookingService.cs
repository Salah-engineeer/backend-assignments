using CinemaBookingApi.DTOs;
using CinemaBookingApi.DTOs.Booking;
using CinemaBookingApi.Enums;
using CinemaBookingApi.Exceptions;
using CinemaBookingApi.Models;
using CinemaBookingApi.Repositories.Interfaces;
using CinemaBookingApi.Services.Interfaces;

namespace CinemaBookingApi.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IShowTimeRepository _showTimeRepository;
        private readonly IMovieRepository _movieRepository;
        private readonly IEmailService _emailService;

        public BookingService(
            IBookingRepository bookingRepository,
            ICustomerRepository customerRepository,
            IShowTimeRepository showTimeRepository,
            IMovieRepository movieRepository,
            IEmailService emailService)
        {
            _bookingRepository = bookingRepository;
            _customerRepository = customerRepository;
            _showTimeRepository = showTimeRepository;
            _movieRepository = movieRepository;
            _emailService = emailService;
        }

        public async Task<BookingDto> CreateAsync(CreateBookingRequest request)
        {
            var customer = await _customerRepository.GetByIdAsync(request.CustomerId);
            if (customer == null)
            {
                throw new CustomerNotFoundException(request.CustomerId);
            }

            var showTime = await _showTimeRepository.GetByIdAsync(request.ShowTimeId);
            if (showTime == null)
            {
                throw new ShowTimeNotFoundException(request.ShowTimeId);
            }

            var movie = await _movieRepository.GetByIdAsync(showTime.MovieId);
            if (movie == null)
            {
                throw new InvalidBookingException("The movie for this showtime no longer exists.");
            }

            var booking = new Booking
            {
                BookingDate = DateTime.Now,
                Status = BookingStatus.Pending,
                CustomerId = request.CustomerId,
                ShowTimeId = request.ShowTimeId
            };

            var created = await _bookingRepository.AddAsync(booking);

            await _emailService.SendBookingConfirmationAsync(customer.Email, customer.Name, movie.Name, showTime.StartTime);

            return new BookingDto
            {
                Id = created.Id,
                Status = created.Status,
                BookingDate = created.BookingDate,
                CustomerId = created.CustomerId,
                MovieName = movie.Name,
                ShowStartTime = showTime.StartTime
            };
        }

        public async Task<BookingDto?> GetByIdAsync(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null) return null;

            var showTime = await _showTimeRepository.GetByIdAsync(booking.ShowTimeId);
            var movie = showTime == null ? null : await _movieRepository.GetByIdAsync(showTime.MovieId);

            return new BookingDto
            {
                Id = booking.Id,
                Status = booking.Status,
                BookingDate = booking.BookingDate,
                CustomerId = booking.CustomerId,
                MovieName = movie?.Name ?? "Unknown",
                ShowStartTime = showTime?.StartTime ?? default
            };
        }

        public async Task<List<BookingDto>> GetAllAsync()
        {
            var bookings = await _bookingRepository.GetAllAsync();
            var result = new List<BookingDto>();

            foreach (var b in bookings)
            {
                var showTime = await _showTimeRepository.GetByIdAsync(b.ShowTimeId);
                var movie = showTime == null ? null : await _movieRepository.GetByIdAsync(showTime.MovieId);

                result.Add(new BookingDto
                {
                    Id = b.Id,
                    Status = b.Status,
                    BookingDate = b.BookingDate,
                    CustomerId = b.CustomerId,
                    MovieName = movie?.Name ?? "Unknown",
                    ShowStartTime = showTime?.StartTime ?? default
                });
            }

            return result;
        }

        public async Task<BookingDto> CancelAsync(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking == null)
            {
                throw new BookingNotFoundException(id);
            }

            booking.Status = BookingStatus.Cancelled;
            var updated = await _bookingRepository.UpdateAsync(booking);

            var showTime = await _showTimeRepository.GetByIdAsync(updated.ShowTimeId);
            var movie = showTime == null ? null : await _movieRepository.GetByIdAsync(showTime.MovieId);

            var customer = await _customerRepository.GetByIdAsync(updated.CustomerId);
            if (customer != null)
            {
                await _emailService.SendBookingCancellationAsync(customer.Email, customer.Name, movie?.Name ?? "Unknown", showTime?.StartTime ?? default);
            }

            return new BookingDto
            {
                Id = updated.Id,
                Status = updated.Status,
                BookingDate = updated.BookingDate,
                CustomerId = updated.CustomerId,
                MovieName = movie?.Name ?? "Unknown",
                ShowStartTime = showTime?.StartTime ?? default
            };
        }

        public async Task<PagedResult<BookingDto>> GetFilteredAsync(BookingFilterParams filter)
        {
            var (items, totalCount) = await _bookingRepository.GetFilteredAsync(filter);
            var result = new List<BookingDto>();

            foreach (var b in items)
            {
                var showTime = await _showTimeRepository.GetByIdAsync(b.ShowTimeId);
                var movie = showTime == null ? null : await _movieRepository.GetByIdAsync(showTime.MovieId);

                result.Add(new BookingDto
                {
                    Id = b.Id,
                    Status = b.Status,
                    BookingDate = b.BookingDate,
                    CustomerId = b.CustomerId,
                    MovieName = movie?.Name ?? "Unknown",
                    ShowStartTime = showTime?.StartTime ?? default
                });
            }

            return new PagedResult<BookingDto>(result, totalCount, filter.Page, filter.PageSize);
        }
    }
}