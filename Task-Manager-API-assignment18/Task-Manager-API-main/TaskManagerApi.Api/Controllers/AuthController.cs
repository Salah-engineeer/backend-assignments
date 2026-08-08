using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.Api.DTOs;
using TaskManagerApi.Api.Exceptions;
using TaskManagerApi.Api.Services.Interfaces;

namespace TaskManagerApi.Api.Controllers;

/// <summary>
/// Public registration and login endpoints. Both are explicitly
/// [AllowAnonymous] since the controller-level [Authorize] pattern used
/// elsewhere in this API would otherwise block them.
/// </summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Registers a new user. Password is hashed with BCrypt before storage.</summary>
    /// <response code="201">Registration succeeded; returns a JWT the client can use immediately.</response>
    /// <response code="400">The request body failed validation.</response>
    /// <response code="409">A user with this email is already registered.</response>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        try
        {
            var result = await _authService.RegisterAsync(request);
            return StatusCode(StatusCodes.Status201Created, result);
        }
        catch (EmailAlreadyRegisteredException ex)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Email already registered",
                Detail = ex.Message
            });
        }
    }

    /// <summary>Verifies email/password and returns a signed JWT on success.</summary>
    /// <response code="200">Login succeeded; returns a JWT.</response>
    /// <response code="401">Email or password was incorrect.</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        if (result == null)
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Invalid credentials",
                Detail = "Email or password is incorrect."
            });
        }

        return Ok(result);
    }
}
