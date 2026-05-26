namespace MultiTenantAuth.Application.DTOs.Subject;

public class SubjectResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}