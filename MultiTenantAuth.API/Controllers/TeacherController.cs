using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MultiTenantAuth.Application.Interfaces;
using MultiTenantAuth.Application.DTOs.Teacher;

namespace MultiTenantAuth.API.Controllers;

[ApiController]
[Route("api/v1/tenants/{tenantId}/campuses/{campusId}/teachers")]
[Authorize]
public class TeacherController : ControllerBase
{
    private readonly ITeacherService _service;
    private readonly IMultiTenantAuthorizationService _auth;

    public TeacherController(
        ITeacherService service,
        IMultiTenantAuthorizationService auth)
    {
        _service = service;
        _auth = auth;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(Guid tenantId, Guid campusId)
    {
        if (!_auth.CanAccessSchool(User, tenantId))
            return Forbid();

        var result = await _service.GetAllAsync(tenantId, campusId);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,SchoolAdmin")]
    public async Task<IActionResult> Create(
        Guid tenantId,
        Guid campusId,
        [FromBody] CreateTeacherRequest request)
    {
        if (!_auth.CanAccessSchool(User, tenantId))
            return Forbid();

        var result = await _service.CreateAsync(tenantId, campusId, request);
        return Ok(result);
    }
}