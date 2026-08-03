using Microsoft.AspNetCore.Mvc;
using CinemaBookingApi.DTOs.Booking;
using CinemaBookingApi.Services.Interfaces;

namespace CinemaBookingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] BookingFilterParams filter)
        {
            var result = await _bookingService.GetFilteredAsync(filter);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var booking = await _bookingService.GetByIdAsync(id);
            if (booking == null) return NotFound();
            return Ok(booking);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBookingRequest request)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var created = await _bookingService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var cancelled = await _bookingService.CancelAsync(id);
            return Ok(cancelled);
        }
    }
}