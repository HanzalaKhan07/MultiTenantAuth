namespace MultiTenantAuth.Application.DTOs.Teacher;

/// <summary>
/// Request from SuperAdmin to create Teacher
/// Includes BOTH login + teacher data
/// </summary>
public class CreateTeacherRequest
{
    // 🔐 Login Data (ApplicationUser)
    public string Email { get; set; }
    public string Password { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    // 🧑‍🏫 Teacher Data
    public string EmployeeId { get; set; }
    public string CNIC { get; set; }
    public string Qualification { get; set; }
    public int ExperienceYears { get; set; }
    public decimal Salary { get; set; }
    public string PhoneNumber { get; set; }
    public string Address { get; set; }
    public DateTime JoiningDate { get; set; }
}