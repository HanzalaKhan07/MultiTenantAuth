// What SchoolAdmin sends to create a new campus/branch

namespace MultiTenantAuth.Application.DTOs.Campus;

public class CreateCampusRequest
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
}