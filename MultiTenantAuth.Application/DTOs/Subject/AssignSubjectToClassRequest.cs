namespace MultiTenantAuth.Application.DTOs.Class;

public class AssignSubjectToClassRequest
{
    public List<Guid> SubjectIds { get; set; } = new();
}