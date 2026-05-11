using System.Security.Claims;

namespace MultiTenantAuth.Application.Interfaces;

public interface IMultiTenantAuthorizationService
{
    Guid GetUserTenantId(ClaimsPrincipal user);
    bool IsSuperAdmin(ClaimsPrincipal user);
    bool CanAccessSchool(ClaimsPrincipal user, Guid schoolId);
}