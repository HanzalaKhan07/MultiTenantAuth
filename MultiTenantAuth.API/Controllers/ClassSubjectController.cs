using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenantAuth.Application.DTOs.Class;
using MultiTenantAuth.Application.Interfaces;

namespace MultiTenantAuth.API.Controllers;

[ApiController]
[Route("api/v1/tenants/{tenantId}/campuses/{campusId}/classes")]
[Authorize]
public class ClassSubjectController : ControllerBase
{
    private readonly IClassSubjectService _classSubjectService;

    public ClassSubjectController(IClassSubjectService classSubjectService)
    {
        _classSubjectService = classSubjectService;
    }

    // ✅ ASSIGN SUBJECTS TO CLASS
    [HttpPost("{classId}/subjects")]
    public async Task<IActionResult> AssignSubjects(
        Guid tenantId,
        Guid campusId,
        Guid classId,
        [FromBody] AssignSubjectToClassRequest request)
    {
        await _classSubjectService.AssignSubjectsAsync(
            tenantId,
            campusId,
            classId,
            request.SubjectIds
        );

        return Ok(new { message = "Subjects assigned successfully" });
    }
}