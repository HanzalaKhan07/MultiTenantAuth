using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenantAuth.API.Models;
using MultiTenantAuth.Application.DTOs.Class;
using MultiTenantAuth.Application.Interfaces;
using MultiTenantAuth.Infrastructure.Services;

namespace MultiTenantAuth.API.Controllers;

[ApiController]
[Route("api/v1/tenants/{tenantId}/campuses/{campusId}/classes")]
[Authorize]
public class ClassController : ControllerBase
{
    private readonly IClassService _classService;
    private readonly IMultiTenantAuthorizationService _authService;

    public ClassController(
        IClassService classService,
        IMultiTenantAuthorizationService authService)
    {
        _classService = classService;
        _authService = authService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<ClassResponseDto>>>> GetAll(Guid tenantId, Guid campusId)
    {
        try
        {
            if (!_authService.CanAccessSchool(User, tenantId))
                return Forbid();

            var classes = await _classService.GetAllAsync(tenantId, campusId);

            return Ok(new ApiResponse<IEnumerable<ClassResponseDto>>
            {
                Success = true,
                Message = "Classes retrieved successfully",
                Data = classes
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<IEnumerable<ClassResponseDto>>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ClassResponseDto>>> GetById(Guid tenantId, Guid campusId, Guid id)
    {
        try
        {
            if (!_authService.CanAccessSchool(User, tenantId))
                return Forbid();

            var @class = await _classService.GetByIdAsync(id, tenantId, campusId);

            return Ok(new ApiResponse<ClassResponseDto>
            {
                Success = true,
                Message = "Class retrieved successfully",
                Data = @class
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<ClassResponseDto>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,SchoolAdmin")]
    public async Task<ActionResult<ApiResponse<ClassResponseDto>>> Create(Guid tenantId, Guid campusId, [FromBody] CreateClassRequest request)
    {
        try
        {
            if (!_authService.CanAccessSchool(User, tenantId))
                return Forbid();

            var @class = await _classService.CreateAsync(tenantId, campusId, request);

            return Ok(new ApiResponse<ClassResponseDto>
            {
                Success = true,
                Message = "Class created successfully",
                Data = @class
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<ClassResponseDto>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "SuperAdmin,SchoolAdmin")]
    public async Task<ActionResult<ApiResponse<ClassResponseDto>>> Update(Guid tenantId, Guid campusId, Guid id, [FromBody] CreateClassRequest request)
    {
        try
        {
            if (!_authService.CanAccessSchool(User, tenantId))
                return Forbid();

            var @class = await _classService.UpdateAsync(id, tenantId, campusId, request);

            return Ok(new ApiResponse<ClassResponseDto>
            {
                Success = true,
                Message = "Class updated successfully",
                Data = @class
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<ClassResponseDto>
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

            await _classService.DeleteAsync(id, tenantId, campusId);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Class deleted successfully",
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