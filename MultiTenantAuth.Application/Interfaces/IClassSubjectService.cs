namespace MultiTenantAuth.Application.Interfaces;

public interface IClassSubjectService
{
    Task AssignSubjectsAsync(Guid tenantId, Guid campusId, Guid classId, List<Guid> subjectIds);
}