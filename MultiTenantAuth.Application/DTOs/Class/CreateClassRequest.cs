namespace MultiTenantAuth.Application.DTOs.Class;

public class CreateClassRequest
{
    public string Name { get; set; }
    public string Grade { get; set; }
    public string Section { get; set; }
    public int MaxStudents { get; set; }
}