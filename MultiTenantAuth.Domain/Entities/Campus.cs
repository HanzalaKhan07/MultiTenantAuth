using MultiTenantAuth.Domain.Common;

namespace MultiTenantAuth.Domain.Entities;

public class Campus : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    // Navigation
    public Guid TenantId { get; set; }
    public Tenant? Tenant { get; set; }
}