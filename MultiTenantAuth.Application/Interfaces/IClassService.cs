using MultiTenantAuth.Application.DTOs.Class;

namespace MultiTenantAuth.Application.Interfaces;

public interface IClassService
{
    Task<IEnumerable<ClassResponseDto>> GetAllAsync(Guid tenantId, Guid campusId);
    Task<ClassResponseDto> GetByIdAsync(Guid id, Guid tenantId, Guid campusId);
    Task<ClassResponseDto> CreateAsync(Guid tenantId, Guid campusId, CreateClassRequest request);
    Task<ClassResponseDto> UpdateAsync(Guid id, Guid tenantId, Guid campusId, CreateClassRequest request);
    Task DeleteAsync(Guid id, Guid tenantId, Guid campusId);
}