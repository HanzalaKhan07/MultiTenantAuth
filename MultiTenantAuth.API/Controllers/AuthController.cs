using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiTenantAuth.API.Models;
using MultiTenantAuth.Application.DTOs.Auth;
using MultiTenantAuth.Application.Interfaces;
using System.Security.Claims;

namespace MultiTenantAuth.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// Helper method to get TenantId from JWT claims
    private Guid GetTenantIdFromClaims()
    {
        var tenantClaim = User.FindFirst("tenantId")?.Value;
        if (!Guid.TryParse(tenantClaim, out var tenantId))
            throw new Exception("TenantId not found in token");
        return tenantId;
    }

    /// Login with email and password
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request)
    {
        try
        {
            var response = await _authService.LoginAsync(request);

            return Ok(new ApiResponse<LoginResponse>
            {
                Success = true,
                Message = "Login successful",
                Data = response
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<LoginResponse>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }

    /// Register new user
    /// SuperAdmin can create for any school
    /// SchoolAdmin can create only for their own school
    [HttpPost("register")]
    [Authorize(Roles = "SuperAdmin,SchoolAdmin")]
    public async Task<ActionResult<ApiResponse<RegisterResponse>>> Register([FromBody] RegisterRequest request)
    {
        try
        {
            // Get current user's tenant
            var userTenantId = GetTenantIdFromClaims();

            // SchoolAdmin can only create users in their own school
            if (!User.IsInRole("SuperAdmin") && request.TenantId != userTenantId)
            {
                return Unauthorized(new ApiResponse<RegisterResponse>
                {
                    Success = false,
                    Message = "Access denied: You can only create users in your own school"
                });
            }

            var response = await _authService.RegisterAsync(request);

            return Ok(new ApiResponse<RegisterResponse>
            {
                Success = true,
                Message = "User registered successfully",
                Data = response
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<RegisterResponse>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }


    /// Self-service school registration
    /// Creates new school + admin user + auto-login
    [HttpPost("register-school")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> RegisterSchool([FromBody] RegisterSchoolRequest request)
    {
        try
        {
            var response = await _authService.RegisterSchoolAsync(request);

            return Ok(new ApiResponse<LoginResponse>
            {
                Success = true,
                Message = "School registered successfully! You are now logged in.",
                Data = response
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<LoginResponse>
            {
                Success = false,
                Message = "School registration failed",
                Errors = new List<string> { ex.Message }
            });
        }
    }


    /// Refresh expired JWT token
    [HttpPost("refresh")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> RefreshToken([FromBody] string refreshToken)
    {
        try
        {
            var response = await _authService.RefreshTokenAsync(refreshToken);

            return Ok(new ApiResponse<LoginResponse>
            {
                Success = true,
                Message = "Token refreshed successfully",
                Data = response
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<LoginResponse>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            });
        }
    }
}