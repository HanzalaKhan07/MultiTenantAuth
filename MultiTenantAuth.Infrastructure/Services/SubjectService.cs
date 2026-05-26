using Microsoft.EntityFrameworkCore;
using MultiTenantAuth.Application.DTOs.Subject;
using MultiTenantAuth.Application.Interfaces;
using MultiTenantAuth.Domain.Entities;
using MultiTenantAuth.Infrastructure.Data;

namespace MultiTenantAuth.Infrastructure.Services;

public class SubjectService : ISubjectService
{
    private readonly AppDbContext _context;

    public SubjectService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SubjectResponseDto>> GetAllAsync(Guid tenantId, Guid campusId)
    {
        var subjects = await _context.Subjects
            .Where(x => x.TenantId == tenantId
                     && x.CampusId == campusId
                     && !x.IsDeleted)
            .ToListAsync();

        return subjects.Select(Map);
    }

    public async Task<SubjectResponseDto> CreateAsync(Guid tenantId, Guid campusId, CreateSubjectRequest request)
    {
        var subject = new Subject
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            CampusId = campusId,
            Name = request.Name,
            Code = request.Code
        };

        _context.Subjects.Add(subject);
        await _context.SaveChangesAsync();

        return Map(subject);
    }

    public async Task DeleteAsync(Guid id, Guid tenantId, Guid campusId)
    {
        var subject = await _context.Subjects
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.TenantId == tenantId &&
                x.CampusId == campusId);

        if (subject == null)
            throw new Exception("Subject not found");

        subject.IsDeleted = true;
        await _context.SaveChangesAsync();
    }

    private SubjectResponseDto Map(Subject s)
    {
        return new SubjectResponseDto
        {
            Id = s.Id,
            Name = s.Name,
            Code = s.Code,
            CreatedAt = s.CreatedAt
        };
    }
}