using Microsoft.AspNetCore.Mvc;
using CinemaBookingApi.DTOs.Auditorium;
using CinemaBookingApi.Services.Interfaces;

namespace CinemaBookingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuditoriumController : ControllerBase
    {
        private readonly IAuditoriumService _auditoriumService;

        public AuditoriumController(IAuditoriumService auditoriumService)
        {
            _auditoriumService = auditoriumService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _auditoriumService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var auditorium = await _auditoriumService.GetByIdAsync(id);
            if (auditorium == null) return NotFound();
            return Ok(auditorium);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAuditoriumRequest request)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var created = await _auditoriumService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateAuditoriumRequest request)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var updated = await _auditoriumService.UpdateAsync(id, request);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _auditoriumService.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}