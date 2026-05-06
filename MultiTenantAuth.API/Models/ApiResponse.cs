// Standard response wrapper for ALL API endpoints
// Frontend always gets this format
// Success=true when operation works, false when error occurs

namespace MultiTenantAuth.API.Models;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }
}