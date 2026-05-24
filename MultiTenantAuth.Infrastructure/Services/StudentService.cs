using MultiTenantAuth.Application.DTOs.Student;
using MultiTenantAuth.Application.Interfaces;
using MultiTenantAuth.Domain.Entities;
using MultiTenantAuth.Infrastructure.Data;
using MultiTenantAuth.Infrastructure.Data.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MultiTenantAuth.Infrastructure.Services;

/// <summary>
/// Student Service (SaaS Multi-Tenant Safe Implementation)
/// Handles student CRUD + user creation + tenant isolation
/// </summary>
public class StudentService : IStudentService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public StudentService(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // =========================================================
    // GET ALL STUDENTS (Tenant + Campus scoped)
    // FIX: Avoid LINQ Select(MapToDto) ambiguity + prevent missing user data
    // =========================================================
    public async Task<IEnumerable<StudentResponseDto>> GetAllAsync(Guid tenantId, Guid campusId)
    {
        var students = await _context.Students
            .Where(s => s.TenantId == tenantId &&
                        s.CampusId == campusId &&
                        !s.IsDeleted)
            .OrderBy(s => s.ClassId)
            .ThenBy(s => s.RollNumber)
            .ToListAsync();

        // Load all related users in ONE query (prevents N+1 problem)
        var userIds = students.Select(s => s.UserId).ToList();

        var users = await _userManager.Users
            .Where(u => userIds.Contains(u.Id))
            .ToListAsync();

        // Manual mapping (safe + explicit)
        return students.Select(student =>
        {
            var user = users.FirstOrDefault(u => u.Id == student.UserId);
            return MapToDto(student, user);
        }).ToList();
    }

    // =========================================================
    // GET STUDENTS BY CLASS
    // =========================================================
    public async Task<IEnumerable<StudentResponseDto>> GetByClassAsync(
        Guid tenantId,
        Guid campusId,
        Guid classId)
    {
        var students = await _context.Students
            .Where(s => s.TenantId == tenantId &&
                        s.CampusId == campusId &&
                        s.ClassId == classId &&
                        !s.IsDeleted)
            .OrderBy(s => s.RollNumber)
            .ToListAsync();

        var userIds = students.Select(s => s.UserId).ToList();

        var users = await _userManager.Users
            .Where(u => userIds.Contains(u.Id))
            .ToListAsync();

        return students.Select(student =>
        {
            var user = users.FirstOrDefault(u => u.Id == student.UserId);
            return MapToDto(student, user);
        }).ToList();
    }

    // =========================================================
    // GET STUDENT BY ID
    // =========================================================
    public async Task<StudentResponseDto> GetByIdAsync(Guid id, Guid tenantId, Guid campusId)
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(s =>
                s.Id == id &&
                s.TenantId == tenantId &&
                s.CampusId == campusId &&
                !s.IsDeleted);

        if (student == null)
            throw new Exception("Student not found");

        var user = await _userManager.FindByIdAsync(student.UserId.ToString());

        return MapToDto(student, user);
    }

    // =========================================================
    // CREATE STUDENT (User + Student Profile)
    // =========================================================
    public async Task<StudentResponseDto> CreateAsync(
        Guid tenantId,
        Guid campusId,
        CreateStudentRequest request)
    {
        // Step 1: Validate class exists in tenant
        var classExists = await _context.Classes
            .AnyAsync(c =>
                c.Id == request.ClassId &&
                c.TenantId == tenantId &&
                c.CampusId == campusId &&
                !c.IsDeleted);

        if (!classExists)
            throw new Exception("Class not found");

        // Step 2: Create Application User (Identity)
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            UserName = request.Email,
            NormalizedEmail = request.Email.ToUpper(),
            NormalizedUserName = request.Email.ToUpper(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            TenantId = tenantId,
            CampusId = campusId,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
            throw new Exception($"User creation failed: {string.Join(", ", result.Errors.Select(e => e.Description))}");

        // Step 3: Assign Role
        await _userManager.AddToRoleAsync(user, "Student");

        // Step 4: Create Student Profile
        var student = new Student
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TenantId = tenantId,
            CampusId = campusId,
            ClassId = request.ClassId,
            RollNumber = request.RollNumber,
            AdmissionNo = request.AdmissionNo,
            DOB = request.DOB,
            PhoneNumber = request.PhoneNumber,
            ParentName = request.ParentName,
            ParentPhone = request.ParentPhone,
            Address = request.Address,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return MapToDto(student, user);
    }

    // =========================================================
    // UPDATE STUDENT
    // =========================================================
    public async Task<StudentResponseDto> UpdateAsync(
        Guid id,
        Guid tenantId,
        Guid campusId,
        CreateStudentRequest request)
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(s =>
                s.Id == id &&
                s.TenantId == tenantId &&
                s.CampusId == campusId &&
                !s.IsDeleted);

        if (student == null)
            throw new Exception("Student not found");

        // Validate class
        var classExists = await _context.Classes
            .AnyAsync(c =>
                c.Id == request.ClassId &&
                c.TenantId == tenantId &&
                c.CampusId == campusId &&
                !c.IsDeleted);

        if (!classExists)
            throw new Exception("Class not found");

        // Update student fields
        student.ClassId = request.ClassId;
        student.RollNumber = request.RollNumber;
        student.AdmissionNo = request.AdmissionNo;
        student.DOB = request.DOB;
        student.PhoneNumber = request.PhoneNumber;
        student.ParentName = request.ParentName;
        student.ParentPhone = request.ParentPhone;
        student.Address = request.Address;

        await _context.SaveChangesAsync();

        var user = await _userManager.FindByIdAsync(student.UserId.ToString());

        return MapToDto(student, user);
    }

    // =========================================================
    // DELETE STUDENT (Soft Delete)
    // =========================================================
    public async Task DeleteAsync(Guid id, Guid tenantId, Guid campusId)
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(s =>
                s.Id == id &&
                s.TenantId == tenantId &&
                s.CampusId == campusId &&
                !s.IsDeleted);

        if (student == null)
            throw new Exception("Student not found");

        // Soft delete (important in SaaS systems)
        student.IsDeleted = true;

        await _context.SaveChangesAsync();
    }

    // =========================================================
    // MAPPING METHOD (Centralized DTO conversion)
    // IMPORTANT: Keeps mapping consistent across project
    // =========================================================
    private StudentResponseDto MapToDto(Student student, ApplicationUser? user = null)
    {
        return new StudentResponseDto
        {
            Id = student.Id,
            UserId = student.UserId,
            TenantId = student.TenantId,
            CampusId = student.CampusId,
            ClassId = student.ClassId,

            Email = user?.Email ?? "",
            FirstName = user?.FirstName ?? "",
            LastName = user?.LastName ?? "",

            RollNumber = student.RollNumber,
            AdmissionNo = student.AdmissionNo,
            DOB = student.DOB,
            PhoneNumber = student.PhoneNumber,
            ParentName = student.ParentName,
            ParentPhone = student.ParentPhone,
            Address = student.Address,

            IsActive = student.IsActive,
            CreatedAt = student.CreatedAt
        };
    }
}