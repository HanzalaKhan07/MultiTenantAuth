// Seed service handles initial data setup
// Business logic separated from Program.cs

using Microsoft.AspNetCore.Identity;
using MultiTenantAuth.Infrastructure.Data.Identity;

namespace MultiTenantAuth.Infrastructure.Services;

public class DataSeeder
{
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public DataSeeder(RoleManager<ApplicationRole> roleManager, UserManager<ApplicationUser> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task SeedAsync()
    {
        // Create roles
        var roles = new[] { "SuperAdmin", "SchoolAdmin", "CampusAdmin", "Teacher", "Student" };
        foreach (var role in roles)
        {
            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new ApplicationRole { Name = role });
            }
        }

        // Create SuperAdmin user
        var adminEmail = "admin@system.com";
        var adminUser = await _userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            var user = new ApplicationUser
            {
                Email = adminEmail,
                UserName = adminEmail,
                FirstName = "System",
                LastName = "Admin",
                TenantId = Guid.NewGuid(),
                CampusId = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow
            };

            await _userManager.CreateAsync(user, "Admin@1234");
            await _userManager.AddToRoleAsync(user, "SuperAdmin");
        }
    }
}