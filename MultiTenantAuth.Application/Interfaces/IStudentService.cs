using MultiTenantAuth.Application.DTOs.Student;

namespace MultiTenantAuth.Application.Interfaces;

public interface IStudentService
{
    Task<IEnumerable<StudentResponseDto>> GetAllAsync(Guid tenantId, Guid campusId);
    Task<IEnumerable<StudentResponseDto>> GetByClassAsync(Guid tenantId, Guid campusId, Guid classId);
    Task<StudentResponseDto> GetByIdAsync(Guid id, Guid tenantId, Guid campusId);
    Task<StudentResponseDto> CreateAsync(Guid tenantId, Guid campusId, CreateStudentRequest request);
    Task<StudentResponseDto> UpdateAsync(Guid id, Guid tenantId, Guid campusId, CreateStudentRequest request);
    Task DeleteAsync(Guid id, Guid tenantId, Guid campusId);
}