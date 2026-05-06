using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenantAuth.API.Models;
using MultiTenantAuth.Application.DTOs.Campus;
using MultiTenantAuth.Application.Interfaces;

namespace MultiTenantAuth.API.Controllers;

[ApiController]
[Route("api/v1/tenants/{tenantId}/campuses")]
[Authorize]
public class CampusController : ControllerBase
{
    private readonly ICampusService _campusService;

    public CampusController(ICampusService campusService)
    {
        _campusService = campusService;
    }

    private Guid GetTenantIdFromClaims()
    {
        var tenantClaim = User.FindFirst("tenantId")?.Value;
        if (!Guid.TryParse(tenantClaim, out var tenantId))
            throw new Exception("TenantId not found in token");
        return tenantId;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<CampusResponseDto>>>> GetAll(Guid tenantId)
    {
        try
        {
            var userTenantId = GetTenantIdFromClaims();
            if (!User.IsInRole("SuperAdmin") && tenantId != userTenantId)
                throw new Exception("Access denied");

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
            var userTenantId = GetTenantIdFromClaims();
            if (!User.IsInRole("SuperAdmin") && tenantId != userTenantId)
                throw new Exception("Access denied");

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
            var userTenantId = GetTenantIdFromClaims();
            if (!User.IsInRole("SuperAdmin") && tenantId != userTenantId)
                throw new Exception("Access denied");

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
            var userTenantId = GetTenantIdFromClaims();
            if (!User.IsInRole("SuperAdmin") && tenantId != userTenantId)
                throw new Exception("Access denied");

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
            var userTenantId = GetTenantIdFromClaims();
            if (!User.IsInRole("SuperAdmin") && tenantId != userTenantId)
                throw new Exception("Access denied");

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