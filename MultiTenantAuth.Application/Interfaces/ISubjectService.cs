using MultiTenantAuth.Application.DTOs.Subject;

namespace MultiTenantAuth.Application.Interfaces;

public interface ISubjectService
{
    Task<IEnumerable<SubjectResponseDto>> GetAllAsync(Guid tenantId, Guid campusId);
    Task<SubjectResponseDto> CreateAsync(Guid tenantId, Guid campusId, CreateSubjectRequest request);
    Task DeleteAsync(Guid id, Guid tenantId, Guid campusId);
}