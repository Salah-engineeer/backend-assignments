using Microsoft.AspNetCore.Mvc;
using CinemaBookingApi.DTOs.ShowTime;
using CinemaBookingApi.Services.Interfaces;

namespace CinemaBookingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ShowTimeController : ControllerBase
    {
        private readonly IShowTimeService _showTimeService;

        public ShowTimeController(IShowTimeService showTimeService)
        {
            _showTimeService = showTimeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _showTimeService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var showTime = await _showTimeService.GetByIdAsync(id);
            if (showTime == null) return NotFound();
            return Ok(showTime);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateShowTimeRequest request)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var created = await _showTimeService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateShowTimeRequest request)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var updated = await _showTimeService.UpdateAsync(id, request);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _showTimeService.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}