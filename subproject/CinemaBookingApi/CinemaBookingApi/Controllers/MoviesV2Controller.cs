using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using CinemaBookingApi.DTOs.Movie;
using CinemaBookingApi.Services.Interfaces;

namespace CinemaBookingApi.Controllers
{
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/movies")]
    [Produces("application/json")]
    public class MoviesV2Controller : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MoviesV2Controller(IMovieService movieService)
        {
            _movieService = movieService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] MovieFilterParams filter)
        {
            var result = await _movieService.GetFilteredAsync(filter);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var movie = await _movieService.GetByIdAsync(id);
            if (movie == null) return NotFound();
            return Ok(movie);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMovieRequest request)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var created = await _movieService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id, version = "2.0" }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateMovieRequest request)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var updated = await _movieService.UpdateAsync(id, request);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _movieService.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}