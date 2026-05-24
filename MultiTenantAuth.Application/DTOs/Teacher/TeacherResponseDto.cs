namespace MultiTenantAuth.Application.DTOs.Teacher;

/// <summary>
/// Response returned to API consumers
/// Combines Identity + Teacher data
/// </summary>
public class TeacherResponseDto
{
    public Guid Id { get; set; }

    // Identity data
    public string Email { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    // Teacher data
    public string EmployeeId { get; set; }
    public string CNIC { get; set; }
    public string Qualification { get; set; }
    public int ExperienceYears { get; set; }
    public decimal Salary { get; set; }

    public string PhoneNumber { get; set; }
    public string Address { get; set; }
    public DateTime JoiningDate { get; set; }
}