using System.Security.Claims;
using MultiTenantAuth.Application.Interfaces;

namespace MultiTenantAuth.Infrastructure.Services;

public class MultiTenantAuthorizationService : IMultiTenantAuthorizationService
{
    public Guid GetUserTenantId(ClaimsPrincipal user)
    {
        var tenantClaim = user.FindFirst("tenantId")?.Value;
        if (!Guid.TryParse(tenantClaim, out var tenantId))
            throw new Exception("TenantId not found in token");
        return tenantId;
    }

    public bool IsSuperAdmin(ClaimsPrincipal user)
    {
        return user.IsInRole("SuperAdmin");
    }

    public bool CanAccessSchool(ClaimsPrincipal user, Guid schoolId)
    {
        if (IsSuperAdmin(user))
            return true;

        var userTenantId = GetUserTenantId(user);
        return userTenantId == schoolId;
    }
}