using MultiTenantAuth.Domain.Common;

namespace MultiTenantAuth.Domain.Entities;

public class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}