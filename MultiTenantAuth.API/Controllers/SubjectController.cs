using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenantAuth.Application.DTOs.Subject;
using MultiTenantAuth.Application.Interfaces;

namespace MultiTenantAuth.API.Controllers;

[ApiController]
[Route("api/v1/tenants/{tenantId}/campuses/{campusId}/subjects")]
[Authorize]
public class SubjectController : ControllerBase
{
    private readonly ISubjectService _subjectService;

    public SubjectController(ISubjectService subjectService)
    {
        _subjectService = subjectService;
    }

    // ✅ GET ALL SUBJECTS (tenant + campus level)
    [HttpGet]
    public async Task<IActionResult> GetAll(Guid tenantId, Guid campusId)
    {
        var result = await _subjectService.GetAllAsync(tenantId, campusId);
        return Ok(result);
    }

    // ✅ CREATE SUBJECT
    [HttpPost]
    public async Task<IActionResult> Create(
        Guid tenantId,
        Guid campusId,
        [FromBody] CreateSubjectRequest request)
    {
        var result = await _subjectService.CreateAsync(tenantId, campusId, request);
        return Ok(result);
    }

    // ✅ DELETE SUBJECT
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid tenantId, Guid campusId, Guid id)
    {
        await _subjectService.DeleteAsync(id, tenantId, campusId);
        return Ok(new { message = "Subject deleted successfully" });
    }
}