using MultiTenantAuth.Domain.Common;

namespace MultiTenantAuth.Domain.Entities;

public class Tenant : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<Campus> Campuses { get; set; } = new List<Campus>();
}