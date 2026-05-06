// What SuperAdmin sends to create a new school (tenant)

namespace MultiTenantAuth.Application.DTOs.Tenant;

public class CreateTenantRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}