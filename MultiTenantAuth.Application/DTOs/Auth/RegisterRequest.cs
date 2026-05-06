// What admin sends when creating a new user

namespace MultiTenantAuth.Application.DTOs.Auth;

public class RegisterRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public Guid TenantId { get; set; }
    public Guid CampusId { get; set; }
    public Guid RoleId { get; set; }
}