// ICampusService defines all operations related to Campuses
// Campus = Branch of a school (tenant)

using MultiTenantAuth.Application.DTOs.Campus;

namespace MultiTenantAuth.Application.Interfaces;

public interface ICampusService
{
    /// Get all campuses for current tenant
    /// Automatically filtered by tenant from JWT token
    Task<IEnumerable<CampusResponseDto>> GetAllAsync(Guid tenantId);

    /// Get single campus by ID
    Task<CampusResponseDto> GetByIdAsync(Guid id, Guid tenantId);

    /// Create new campus under tenant
    Task<CampusResponseDto> CreateAsync(Guid tenantId, CreateCampusRequest request);

    /// Update campus details
    Task<CampusResponseDto> UpdateAsync(Guid id, Guid tenantId, CreateCampusRequest request);

    /// Soft delete campus
    Task DeleteAsync(Guid id, Guid tenantId);
}