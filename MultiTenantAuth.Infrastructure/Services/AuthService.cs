using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MultiTenantAuth.Application.DTOs.Auth;
using MultiTenantAuth.Application.Interfaces;
using MultiTenantAuth.Domain.Entities;
using MultiTenantAuth.Infrastructure.Data.Identity;

namespace MultiTenantAuth.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _configuration = configuration;
        _unitOfWork = unitOfWork;
    }

    // ============================================================
    // METHOD 1: Login
    // ============================================================

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
            throw new Exception("Invalid email or password");

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!isPasswordValid)
            throw new Exception("Invalid email or password");

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "Teacher";

        var token = GenerateJwtToken(user, role);

        return new LoginResponse
        {
            UserId = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            TenantId = user.TenantId,
            CampusId = user.CampusId,
            Role = role,
            Token = token,
            RefreshToken = Guid.NewGuid().ToString()
        };
    }

    // ============================================================
    // METHOD 2: Register User (WITH VALIDATIONS & AUTO-ASSIGN)
    // ============================================================

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
    {
        // ========== VALIDATION 1: Email must not exist ==========
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
            throw new Exception("User with this email already exists");

        // ========== STEP 1: Get or default CampusId ==========
        Guid campusId = request.CampusId;

        // If CampusId is empty, use default campus
        if (campusId == Guid.Empty)
        {
            var defaultCampus = (await _unitOfWork.CampusRepository.GetAllAsync())
                .FirstOrDefault(c => c.TenantId == request.TenantId && c.Name == "Main Campus");

            if (defaultCampus == null)
                throw new Exception("No default campus found for this school. Please create a campus first.");

            campusId = defaultCampus.Id;
        }

        // ========== VALIDATION 2: Campus must exist ==========
        var campus = await _unitOfWork.CampusRepository.GetByIdAsync(campusId);
        if (campus == null)
            throw new Exception("Campus does not exist");

        // ========== VALIDATION 3: Campus must belong to this school ==========
        if (campus.TenantId != request.TenantId)
            throw new Exception("Campus does not belong to this school");

        // ========== VALIDATION 4: School must exist ==========
        var school = await _unitOfWork.TenantRepository.GetByIdAsync(request.TenantId);
        if (school == null)
            throw new Exception("School does not exist");

        // ========== NOW SAFE - Create user ==========
        var user = new ApplicationUser
        {
            Email = request.Email,
            UserName = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            TenantId = request.TenantId,
            CampusId = campusId,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

        return new RegisterResponse
        {
            UserId = user.Id,
            Email = user.Email,
            Message = "User registered successfully"
        };
    }

    // ============================================================
    // METHOD 3: Refresh Token
    // ============================================================

    public async Task<LoginResponse> RefreshTokenAsync(string refreshToken)
    {
        throw new NotImplementedException("Refresh token feature coming soon");
    }

    // ============================================================
    // METHOD 4: Register School (WITH AUTO-CREATE DEFAULT CAMPUS)
    // ============================================================

    public async Task<LoginResponse> RegisterSchoolAsync(RegisterSchoolRequest request)
    {
        // ========== VALIDATION 1: School name must not exist ==========
        var existingTenant = await _unitOfWork.TenantRepository.GetAllAsync();
        if (existingTenant.Any(t => t.Name == request.SchoolName))
            throw new Exception($"School with name '{request.SchoolName}' already exists");

        // ========== VALIDATION 2: Email must not exist ==========
        var existingUser = await _userManager.FindByEmailAsync(request.AdminEmail);
        if (existingUser != null)
            throw new Exception($"User with email '{request.AdminEmail}' already exists");

        // ========== STEP 1: Create school (tenant) ==========
        var tenantId = Guid.NewGuid();
        var school = new Tenant
        {
            Id = tenantId,
            TenantId = tenantId,
            Name = request.SchoolName,
            Description = request.Description,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.TenantRepository.AddAsync(school);
        await _unitOfWork.SaveChangesAsync();

        // ========== STEP 2: AUTO-CREATE DEFAULT CAMPUS ==========
        var defaultCampus = new Campus
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = "Main Campus",
            Location = request.SchoolName,
            PhoneNumber = "",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.CampusRepository.AddAsync(defaultCampus);
        await _unitOfWork.SaveChangesAsync();

        // ========== STEP 3: Create admin user ==========
        var adminUser = new ApplicationUser
        {
            Email = request.AdminEmail,
            UserName = request.AdminEmail,
            FirstName = request.AdminFirstName,
            LastName = request.AdminLastName,
            TenantId = tenantId,
            CampusId = defaultCampus.Id,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(adminUser, request.AdminPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new Exception($"Failed to create admin user: {errors}");
        }

        // ========== STEP 4: Assign role ==========
        await _userManager.AddToRoleAsync(adminUser, "SchoolAdmin");

        // ========== STEP 5: Generate token ==========
        var roles = await _userManager.GetRolesAsync(adminUser);
        var role = roles.FirstOrDefault() ?? "SchoolAdmin";
        var token = GenerateJwtToken(adminUser, role);

        // ========== STEP 6: Return response ==========
        return new LoginResponse
        {
            UserId = adminUser.Id,
            Email = adminUser.Email,
            FirstName = adminUser.FirstName,
            LastName = adminUser.LastName,
            TenantId = adminUser.TenantId,
            CampusId = adminUser.CampusId,
            Role = role,
            Token = token,
            RefreshToken = Guid.NewGuid().ToString()
        };
    }

    // ============================================================
    // HELPER METHOD: Generate JWT Token
    // ============================================================

    private string GenerateJwtToken(ApplicationUser user, string role)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var secretKey = Encoding.ASCII.GetBytes(jwtSettings["SecretKey"]!);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim("tenantId", user.TenantId.ToString()),
            new Claim("campusId", user.CampusId.ToString()),
            new Claim(ClaimTypes.Role, role)
        };

        var key = new SymmetricSecurityKey(secretKey);
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(int.Parse(jwtSettings["ExpirationMinutes"]!)),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}