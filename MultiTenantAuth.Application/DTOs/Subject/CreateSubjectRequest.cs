namespace MultiTenantAuth.Application.DTOs.Subject;

public class CreateSubjectRequest
{
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
}