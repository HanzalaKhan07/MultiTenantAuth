namespace MultiTenantAuth.Application.DTOs.Class;

public class ClassResponseDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid CampusId { get; set; }
    public string Name { get; set; }
    public string Grade { get; set; }
    public string Section { get; set; }
    public int MaxStudents { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}