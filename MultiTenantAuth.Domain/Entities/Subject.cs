namespace MultiTenantAuth.Domain.Entities;

/// <summary>
/// GLOBAL SUBJECT (Math, English, Physics)
/// NOT tied to any class
/// </summary>
public class Subject
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }
    public Guid CampusId { get; set; }

    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;

    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}