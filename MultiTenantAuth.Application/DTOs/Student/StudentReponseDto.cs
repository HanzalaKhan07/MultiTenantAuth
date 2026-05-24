namespace MultiTenantAuth.Application.DTOs.Student;

public class StudentResponseDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid TenantId { get; set; }
    public Guid CampusId { get; set; }
    public Guid ClassId { get; set; }
    public string Email { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string RollNumber { get; set; }
    public string AdmissionNo { get; set; }
    public DateTime DOB { get; set; }
    public string PhoneNumber { get; set; }
    public string ParentName { get; set; }
    public string ParentPhone { get; set; }
    public string Address { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}