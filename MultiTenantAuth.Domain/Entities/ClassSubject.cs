namespace MultiTenantAuth.Domain.Entities;

/// <summary>
/// Links Class ↔ Subject (many-to-many)
/// REAL WORLD: same subject can be in multiple classes
/// </summary>
public class ClassSubject
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }
    public Guid CampusId { get; set; }

    public Guid ClassId { get; set; }
    public Guid SubjectId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}