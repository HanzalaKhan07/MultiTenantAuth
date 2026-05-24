namespace MultiTenantAuth.Application.DTOs.Student;

public class CreateStudentRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public Guid ClassId { get; set; }
    public string RollNumber { get; set; }
    public string AdmissionNo { get; set; }
    public DateTime DOB { get; set; }
    public string PhoneNumber { get; set; }
    public string ParentName { get; set; }
    public string ParentPhone { get; set; }
    public string Address { get; set; }
}