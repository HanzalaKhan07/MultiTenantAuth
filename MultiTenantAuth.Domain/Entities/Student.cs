namespace MultiTenantAuth.Domain.Entities;

public class Student
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }              // Link to User
    public Guid TenantId { get; set; }            // Which School
    public Guid CampusId { get; set; }            // Which Campus
    public Guid ClassId { get; set; }             // Enrolled in which Class
    public string RollNumber { get; set; }        // 15, 20, etc
    public string AdmissionNo { get; set; }       // 2024-001
    public DateTime DOB { get; set; }
    public string PhoneNumber { get; set; }
    public string ParentName { get; set; }
    public string ParentPhone { get; set; }
    public string Address { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; } = false;
}