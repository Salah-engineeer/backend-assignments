using TaskManagerApi.Api.DTOs;

namespace TaskManagerApi.Api.Services.Interfaces;

public interface IAuthService
{
    /// <summary>Throws InvalidOperationException-derived conflict if the email is already registered.</summary>
    Task<AuthResponse> RegisterAsync(RegisterRequest request);

    /// <summary>Returns null if the email/password combination is invalid.</summary>
    Task<AuthResponse?> LoginAsync(LoginRequest request);
}
