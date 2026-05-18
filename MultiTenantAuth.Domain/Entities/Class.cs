namespace MultiTenantAuth.Domain.Entities;

public class Class
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }      // Which School
    public Guid CampusId { get; set; }      // Which Campus/Branch
    public string Name { get; set; }        // "Class 10-A"
    public string Grade { get; set; }       // "10th"
    public string Section { get; set; }     // "A", "B", "C"
    public int MaxStudents { get; set; }    // Class capacity
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsDeleted { get; set; }
}