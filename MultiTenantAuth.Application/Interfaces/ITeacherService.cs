using MultiTenantAuth.Application.DTOs.Teacher;

public interface ITeacherService
{
    Task<List<TeacherResponseDto>> GetAllAsync(Guid tenantId, Guid campusId);

    Task<TeacherResponseDto> GetByIdAsync(Guid id, Guid tenantId, Guid campusId);

    Task<TeacherResponseDto> CreateAsync(Guid tenantId, Guid campusId, CreateTeacherRequest request);

    Task DeleteAsync(Guid id, Guid tenantId, Guid campusId);
}