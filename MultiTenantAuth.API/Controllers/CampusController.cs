using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenantAuth.API.Models;
using MultiTenantAuth.Application.DTOs.Campus;
using MultiTenantAuth.Application.Interfaces;
using MultiTenantAuth.Infrastructure.Services;

namespace MultiTenantAuth.API.Controllers;

[ApiController]
[Route("api/v1/tenants/{tenantId}/campuses")]
[Authorize]
public class CampusController : ControllerBase
{
    private readonly ICampusService _campusService;
    private readonly IMultiTenantAuthorizationService _authService;

    public CampusController(
        ICampusService campusService,
        IMultiTenantAuthorizationService authService)
    {
        _campusService = campusService;
        _authService = authService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<CampusResponseDto>>>> GetAll(Guid tenantId)
    {
        try
        {
            if (!_authService.CanAccessSchool(User, tenantId))
                return Forbid();

            var campuses = await _campusService.GetAllAsync(tenantId);

            return Ok(new ApiResponse<IEnumerable<CampusResponseDto>>
            {
                Success = true,
                Message = "Campuses retrieved successfully",
                Data = campuses
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<IEnumerable<CampusResponseDto>>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<CampusResponseDto>>> GetById(Guid tenantId, Guid id)
    {
        try
        {
            if (!_authService.CanAccessSchool(User, tenantId))
                return Forbid();

            var campus = await _campusService.GetByIdAsync(id, tenantId);

            return Ok(new ApiResponse<CampusResponseDto>
            {
                Success = true,
                Message = "Campus retrieved successfully",
                Data = campus
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<CampusResponseDto>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,SchoolAdmin")]
    public async Task<ActionResult<ApiResponse<CampusResponseDto>>> Create(Guid tenantId, [FromBody] CreateCampusRequest request)
    {
        try
        {
            if (!_authService.CanAccessSchool(User, tenantId))
                return Forbid();

            var campus = await _campusService.CreateAsync(tenantId, request);

            return Ok(new ApiResponse<CampusResponseDto>
            {
                Success = true,
                Message = "Campus created successfully",
                Data = campus
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<CampusResponseDto>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "SuperAdmin,SchoolAdmin")]
    public async Task<ActionResult<ApiResponse<CampusResponseDto>>> Update(Guid tenantId, Guid id, [FromBody] CreateCampusRequest request)
    {
        try
        {
            if (!_authService.CanAccessSchool(User, tenantId))
                return Forbid();

            var campus = await _campusService.UpdateAsync(id, tenantId, request);

            return Ok(new ApiResponse<CampusResponseDto>
            {
                Success = true,
                Message = "Campus updated successfully",
                Data = campus
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<CampusResponseDto>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin,SchoolAdmin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid tenantId, Guid id)
    {
        try
        {
            if (!_authService.CanAccessSchool(User, tenantId))
                return Forbid();

            await _campusService.DeleteAsync(id, tenantId);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Campus deleted successfully",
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