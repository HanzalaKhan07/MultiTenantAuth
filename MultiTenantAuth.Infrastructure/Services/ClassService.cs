using MultiTenantAuth.Application.DTOs.Class;
using MultiTenantAuth.Application.Interfaces;
using MultiTenantAuth.Domain.Entities;
using MultiTenantAuth.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MultiTenantAuth.Infrastructure.Services;

public class ClassService : IClassService
{
    private readonly AppDbContext _context;

    public ClassService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ClassResponseDto>> GetAllAsync(Guid tenantId, Guid campusId)
    {
        var classes = await _context.Classes
            .Where(c => c.TenantId == tenantId && c.CampusId == campusId && !c.IsDeleted)
            .OrderBy(c => c.Grade).ThenBy(c => c.Section)
            .ToListAsync();

        return classes.Select(MapToDto);
    }

    public async Task<ClassResponseDto> GetByIdAsync(Guid id, Guid tenantId, Guid campusId)
    {
        var @class = await _context.Classes
            .FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId && c.CampusId == campusId && !c.IsDeleted);

        if (@class == null)
            throw new Exception("Class not found");

        return MapToDto(@class);
    }

    public async Task<ClassResponseDto> CreateAsync(Guid tenantId, Guid campusId, CreateClassRequest request)
    {
        var @class = new Class
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            CampusId = campusId,
            Name = request.Name,
            Grade = request.Grade,
            Section = request.Section,
            MaxStudents = request.MaxStudents,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.Classes.Add(@class);
        await _context.SaveChangesAsync();

        return MapToDto(@class);
    }

    public async Task<ClassResponseDto> UpdateAsync(Guid id, Guid tenantId, Guid campusId, CreateClassRequest request)
    {
        var @class = await _context.Classes
            .FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId && c.CampusId == campusId && !c.IsDeleted);

        if (@class == null)
            throw new Exception("Class not found");

        @class.Name = request.Name;
        @class.Grade = request.Grade;
        @class.Section = request.Section;
        @class.MaxStudents = request.MaxStudents;

        await _context.SaveChangesAsync();

        return MapToDto(@class);
    }

    public async Task DeleteAsync(Guid id, Guid tenantId, Guid campusId)
    {
        var @class = await _context.Classes
            .FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId && c.CampusId == campusId && !c.IsDeleted);

        if (@class == null)
            throw new Exception("Class not found");

        @class.IsDeleted = true;
        await _context.SaveChangesAsync();
    }

    private ClassResponseDto MapToDto(Class @class)
    {
        return new ClassResponseDto
        {
            Id = @class.Id,
            TenantId = @class.TenantId,
            CampusId = @class.CampusId,
            Name = @class.Name,
            Grade = @class.Grade,
            Section = @class.Section,
            MaxStudents = @class.MaxStudents,
            IsActive = @class.IsActive,
            CreatedAt = @class.CreatedAt
        };
    }
}