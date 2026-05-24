namespace MultiTenantAuth.Domain.Entities;

/// <summary>
/// Teacher business profile (NOT login data)
/// Linked with ApplicationUser via UserId
/// </summary>
public class Teacher
{
    public Guid Id { get; set; }

    // 🔗 Link to Identity (login account)
    public Guid UserId { get; set; }

    // 🏫 Multi-Tenant support
    public Guid TenantId { get; set; }
    public Guid CampusId { get; set; }

    // 🧾 HR / Employee Information
    public string EmployeeId { get; set; } = string.Empty;
    public string CNIC { get; set; } = string.Empty;

    public string Qualification { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }

    public decimal Salary { get; set; }

    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public DateTime JoiningDate { get; set; }

    // ⚙️ Status
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}