using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using CinemaBookingApi.DTOs.Movie;
using CinemaBookingApi.Services.Interfaces;

namespace CinemaBookingApi.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/movies")]
    [Produces("application/json")]
    public class MoviesV1Controller : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MoviesV1Controller(IMovieService movieService)
        {
            _movieService = movieService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var movies = await _movieService.GetAllAsync();
            var result = movies.Select(m => new MovieDtoV1
            {
                Id = m.Id,
                Name = m.Name,
                AvailableInCinema = m.AvailableInCinema
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var movie = await _movieService.GetByIdAsync(id);
            if (movie == null) return NotFound();

            var result = new MovieDtoV1
            {
                Id = movie.Id,
                Name = movie.Name,
                AvailableInCinema = movie.AvailableInCinema
            };

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMovieRequest request)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var created = await _movieService.CreateAsync(request);

            var result = new MovieDtoV1
            {
                Id = created.Id,
                Name = created.Name,
                AvailableInCinema = created.AvailableInCinema
            };

            return CreatedAtAction(nameof(GetById), new { id = created.Id, version = "1.0" }, result);
        }
    }
}