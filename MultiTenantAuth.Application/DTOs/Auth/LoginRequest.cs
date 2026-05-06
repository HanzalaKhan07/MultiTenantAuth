// This is what the frontend sends when user logs in
// It only has email and password — nothing sensitive

namespace MultiTenantAuth.Application.DTOs.Auth;

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}