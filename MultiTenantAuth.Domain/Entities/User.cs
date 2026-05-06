using MultiTenantAuth.Domain.Common;

namespace MultiTenantAuth.Domain.Entities;

public class User : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public Guid TenantId { get; set; }
    public Guid CampusId { get; set; }
    public Guid RoleId { get; set; }
}