// Success message when user is created

namespace MultiTenantAuth.Application.DTOs.Auth;

public class RegisterResponse
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Message { get; set; } = "User created successfully";
}