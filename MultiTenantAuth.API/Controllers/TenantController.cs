// TenantController handles all Tenant API endpoints
// All endpoints require authentication
// Only SuperAdmin can create/update/delete tenants

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenantAuth.API.Models;
using MultiTenantAuth.Application.DTOs.Tenant;
using MultiTenantAuth.Application.Interfaces;

namespace MultiTenantAuth.API.Controllers;

[ApiController]
[Route("api/v1/tenants")]
[Authorize] // All endpoints require authentication
public class TenantController : ControllerBase
{
    private readonly ITenantService _tenantService;

    public TenantController(ITenantService tenantService)
    {
        _tenantService = tenantService;
    }

    /// Get all tenants (schools)
    /// Only SuperAdmin can access
    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TenantResponseDto>>>> GetAll()
    {
        try
        {
            var tenants = await _tenantService.GetAllAsync();

            return Ok(new ApiResponse<IEnumerable<TenantResponseDto>>
            {
                Success = true,
                Message = "Tenants retrieved successfully",
                Data = tenants
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<IEnumerable<TenantResponseDto>>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// Get single tenant by ID
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<TenantResponseDto>>> GetById(Guid id)
    {
        try
        {
            var tenant = await _tenantService.GetByIdAsync(id);

            return Ok(new ApiResponse<TenantResponseDto>
            {
                Success = true,
                Message = "Tenant retrieved successfully",
                Data = tenant
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<TenantResponseDto>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// Create new tenant
    /// Only SuperAdmin can create tenants
    [HttpPost]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<ActionResult<ApiResponse<TenantResponseDto>>> Create([FromBody] CreateTenantRequest request)
    {
        try
        {
            // FluentValidation validates request automatically
            var tenant = await _tenantService.CreateAsync(request);

            return Ok(new ApiResponse<TenantResponseDto>
            {
                Success = true,
                Message = "Tenant created successfully",
                Data = tenant
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<TenantResponseDto>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// Update tenant details
    /// Only SuperAdmin can update
    [HttpPut("{id}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<ActionResult<ApiResponse<TenantResponseDto>>> Update(Guid id, [FromBody] CreateTenantRequest request)
    {
        try
        {
            var tenant = await _tenantService.UpdateAsync(id, request);

            return Ok(new ApiResponse<TenantResponseDto>
            {
                Success = true,
                Message = "Tenant updated successfully",
                Data = tenant
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<TenantResponseDto>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// Delete tenant (soft delete)
    /// Only SuperAdmin can delete
    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
    {
        try
        {
            await _tenantService.DeleteAsync(id);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Tenant deleted successfully",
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