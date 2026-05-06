// ITenantService defines all operations related to Tenants (Schools)
// Service interfaces live in Application layer
// Controllers call these services, services call repositories

using MultiTenantAuth.Application.DTOs.Tenant;

namespace MultiTenantAuth.Application.Interfaces;

public interface ITenantService
{
    /// Get all tenants from database
    /// Only SuperAdmin should call this
    Task<IEnumerable<TenantResponseDto>> GetAllAsync();

    /// Get single tenant by ID
    Task<TenantResponseDto> GetByIdAsync(Guid id);

    /// Create new tenant (school)
    /// Only SuperAdmin can do this
    Task<TenantResponseDto> CreateAsync(CreateTenantRequest request);

    /// Update existing tenant details
    Task<TenantResponseDto> UpdateAsync(Guid id, CreateTenantRequest request);

    /// Soft delete tenant
    /// Tenant data stays in database but marked as deleted
    Task DeleteAsync(Guid id);
}