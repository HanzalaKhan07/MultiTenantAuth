using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MultiTenantAuth.Application.DTOs.Teacher;
using MultiTenantAuth.Domain.Entities;
using MultiTenantAuth.Infrastructure.Data;
using MultiTenantAuth.Infrastructure.Data.Identity;

public class TeacherService : ITeacherService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public TeacherService(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // 🧑‍🏫 CREATE TEACHER (Identity + Teacher Profile)
    public async Task<TeacherResponseDto> CreateAsync(Guid tenantId, Guid campusId, CreateTeacherRequest request)
    {
        // 1️⃣ Create Login User (Identity)
        var user = new ApplicationUser
        {
            Email = request.Email,
            UserName = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            TenantId = tenantId,
            CampusId = campusId
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
            throw new Exception(string.Join(",", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(user, "Teacher");

        // 2️⃣ Create Teacher Profile
        var teacher = new Teacher
        {
            UserId = user.Id,
            TenantId = tenantId,
            CampusId = campusId,

            EmployeeId = request.EmployeeId,
            CNIC = request.CNIC,
            Qualification = request.Qualification,
            ExperienceYears = request.ExperienceYears,
            Salary = request.Salary,
            PhoneNumber = request.PhoneNumber,
            Address = request.Address,
            JoiningDate = request.JoiningDate
        };

        _context.Teachers.Add(teacher);
        await _context.SaveChangesAsync();

        // 3️⃣ Return combined response
        return new TeacherResponseDto
        {
            Id = teacher.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,

            EmployeeId = teacher.EmployeeId,
            CNIC = teacher.CNIC,
            Qualification = teacher.Qualification,
            ExperienceYears = teacher.ExperienceYears,
            Salary = teacher.Salary,
            PhoneNumber = teacher.PhoneNumber,
            Address = teacher.Address,
            JoiningDate = teacher.JoiningDate
        };
    }

    // 📥 GET ALL TEACHERS
    public async Task<List<TeacherResponseDto>> GetAllAsync(Guid tenantId, Guid campusId)
    {
        var teachers = await _context.Teachers
            .Where(t => t.TenantId == tenantId && t.CampusId == campusId && !t.IsDeleted)
            .ToListAsync();

        var userIds = teachers.Select(t => t.UserId).ToList();

        var users = await _userManager.Users
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id);

        return teachers.Select(t => new TeacherResponseDto
        {
            Id = t.Id,

            Email = users[t.UserId].Email,
            FirstName = users[t.UserId].FirstName,
            LastName = users[t.UserId].LastName,

            EmployeeId = t.EmployeeId,
            CNIC = t.CNIC,
            Qualification = t.Qualification,
            ExperienceYears = t.ExperienceYears,
            Salary = t.Salary,
            PhoneNumber = t.PhoneNumber,
            Address = t.Address,
            JoiningDate = t.JoiningDate
        }).ToList();
    }

    // ❌ DELETE (Soft Delete)
    public async Task DeleteAsync(Guid id, Guid tenantId, Guid campusId)
    {
        var teacher = await _context.Teachers
            .FirstOrDefaultAsync(t => t.Id == id && t.TenantId == tenantId && t.CampusId == campusId);

        if (teacher == null)
            throw new Exception("Teacher not found");

        teacher.IsDeleted = true;
        await _context.SaveChangesAsync();
    }

    // 📥 GET BY ID
    public async Task<TeacherResponseDto> GetByIdAsync(Guid id, Guid tenantId, Guid campusId)
    {
        var teacher = await _context.Teachers
            .FirstOrDefaultAsync(t => t.Id == id && t.TenantId == tenantId && t.CampusId == campusId);

        if (teacher == null)
            throw new Exception("Teacher not found");

        var user = await _userManager.FindByIdAsync(teacher.UserId.ToString());

        return new TeacherResponseDto
        {
            Id = teacher.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,

            EmployeeId = teacher.EmployeeId,
            CNIC = teacher.CNIC,
            Qualification = teacher.Qualification,
            ExperienceYears = teacher.ExperienceYears,
            Salary = teacher.Salary,
            PhoneNumber = teacher.PhoneNumber,
            Address = teacher.Address,
            JoiningDate = teacher.JoiningDate
        };
    }
}