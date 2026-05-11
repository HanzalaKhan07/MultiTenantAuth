using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenantAuth.API.Models;
using MultiTenantAuth.Application.DTOs.Tenant;
using MultiTenantAuth.Application.Interfaces;
using MultiTenantAuth.Infrastructure.Services;

namespace MultiTenantAuth.API.Controllers;

[ApiController]
[Route("api/v1/tenants")]
[Authorize]
public class TenantController : ControllerBase
{
    private readonly ITenantService _tenantService;
    private readonly IMultiTenantAuthorizationService _authService;

    public TenantController(
        ITenantService tenantService,
        IMultiTenantAuthorizationService authService)
    {
        _tenantService = tenantService;
        _authService = authService;
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<ActionResult<ApiResponse<IEnumerable<TenantResponseDto>>>> GetAll()
    {
        try
        {
            if (!_authService.IsSuperAdmin(User))
                return Forbid();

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

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<TenantResponseDto>>> GetById(Guid id)
    {
        try
        {
            if (!_authService.CanAccessSchool(User, id))
                return Forbid();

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

    [HttpPost]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<ActionResult<ApiResponse<TenantResponseDto>>> Create([FromBody] CreateTenantRequest request)
    {
        try
        {
            if (!_authService.IsSuperAdmin(User))
                return Forbid();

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

    [HttpPut("{id}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<ActionResult<ApiResponse<TenantResponseDto>>> Update(Guid id, [FromBody] CreateTenantRequest request)
    {
        try
        {
            if (!_authService.IsSuperAdmin(User))
                return Forbid();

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

    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
    {
        try
        {
            if (!_authService.IsSuperAdmin(User))
                return Forbid();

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