using MultiTenantAuth.Application.DTOs.Auth;

namespace MultiTenantAuth.Application.Interfaces;

public interface IAuthService
{
    /// Login user with email and password
    Task<LoginResponse> LoginAsync(LoginRequest request);

    /// Register new user in existing school
    /// SuperAdmin or SchoolAdmin only
    Task<RegisterResponse> RegisterAsync(RegisterRequest request);

    /// Refresh expired JWT token
    Task<LoginResponse> RefreshTokenAsync(string refreshToken);

    /// Self-service school registration
    /// Creates new tenant + admin user + auto-login
    /// No authentication required
    Task<LoginResponse> RegisterSchoolAsync(RegisterSchoolRequest request);
}