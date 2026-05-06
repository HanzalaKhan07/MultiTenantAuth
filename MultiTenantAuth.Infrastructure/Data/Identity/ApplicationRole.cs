using Microsoft.AspNetCore.Identity;

namespace MultiTenantAuth.Infrastructure.Data.Identity;

public class ApplicationRole : IdentityRole<Guid>
{
    public string Description { get; set; } = string.Empty;
}