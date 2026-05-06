namespace MultiTenantAuth.Application.DTOs.Auth;

public class RegisterSchoolRequest
{
    public string SchoolName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AdminEmail { get; set; } = string.Empty;
    public string AdminPassword { get; set; } = string.Empty;
    public string AdminFirstName { get; set; } = string.Empty;
    public string AdminLastName { get; set; } = string.Empty;
}