using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenantAuth.API.Models;
using MultiTenantAuth.Application.DTOs.Student;
using MultiTenantAuth.Application.Interfaces;
using MultiTenantAuth.Infrastructure.Services;

namespace MultiTenantAuth.API.Controllers;

[ApiController]
[Route("api/v1/tenants/{tenantId}/campuses/{campusId}/students")]
[Authorize]
public class StudentController : ControllerBase
{
    private readonly IStudentService _studentService;
    private readonly IMultiTenantAuthorizationService _authService;

    public StudentController(
        IStudentService studentService,
        IMultiTenantAuthorizationService authService)
    {
        _studentService = studentService;
        _authService = authService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<StudentResponseDto>>>> GetAll(Guid tenantId, Guid campusId)
    {
        try
        {
            if (!_authService.CanAccessSchool(User, tenantId))
                return Forbid();

            var students = await _studentService.GetAllAsync(tenantId, campusId);

            return Ok(new ApiResponse<IEnumerable<StudentResponseDto>>
            {
                Success = true,
                Message = "Students retrieved successfully",
                Data = students
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<IEnumerable<StudentResponseDto>>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("by-class/{classId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<StudentResponseDto>>>> GetByClass(Guid tenantId, Guid campusId, Guid classId)
    {
        try
        {
            if (!_authService.CanAccessSchool(User, tenantId))
                return Forbid();

            var students = await _studentService.GetByClassAsync(tenantId, campusId, classId);

            return Ok(new ApiResponse<IEnumerable<StudentResponseDto>>
            {
                Success = true,
                Message = "Class students retrieved successfully",
                Data = students
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<IEnumerable<StudentResponseDto>>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<StudentResponseDto>>> GetById(Guid tenantId, Guid campusId, Guid id)
    {
        try
        {
            if (!_authService.CanAccessSchool(User, tenantId))
                return Forbid();

            var student = await _studentService.GetByIdAsync(id, tenantId, campusId);

            return Ok(new ApiResponse<StudentResponseDto>
            {
                Success = true,
                Message = "Student retrieved successfully",
                Data = student
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<StudentResponseDto>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,SchoolAdmin")]
    public async Task<ActionResult<ApiResponse<StudentResponseDto>>> Create(Guid tenantId, Guid campusId, [FromBody] CreateStudentRequest request)
    {
        try
        {
            if (!_authService.CanAccessSchool(User, tenantId))
                return Forbid();

            var student = await _studentService.CreateAsync(tenantId, campusId, request);

            return Ok(new ApiResponse<StudentResponseDto>
            {
                Success = true,
                Message = "Student created successfully",
                Data = student
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<StudentResponseDto>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "SuperAdmin,SchoolAdmin")]
    public async Task<ActionResult<ApiResponse<StudentResponseDto>>> Update(Guid tenantId, Guid campusId, Guid id, [FromBody] CreateStudentRequest request)
    {
        try
        {
            if (!_authService.CanAccessSchool(User, tenantId))
                return Forbid();

            var student = await _studentService.UpdateAsync(id, tenantId, campusId, request);

            return Ok(new ApiResponse<StudentResponseDto>
            {
                Success = true,
                Message = "Student updated successfully",
                Data = student
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<StudentResponseDto>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin,SchoolAdmin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid tenantId, Guid campusId, Guid id)
    {
        try
        {
            if (!_authService.CanAccessSchool(User, tenantId))
                return Forbid();

            await _studentService.DeleteAsync(id, tenantId, campusId);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Student deleted successfully",
                Data = null
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }
}