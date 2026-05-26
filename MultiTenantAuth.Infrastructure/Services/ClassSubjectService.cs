using Microsoft.EntityFrameworkCore;
using MultiTenantAuth.Domain.Entities;
using MultiTenantAuth.Infrastructure.Data;
using MultiTenantAuth.Application.Interfaces;

namespace MultiTenantAuth.Infrastructure.Services;

public class ClassSubjectService : IClassSubjectService
{
    private readonly AppDbContext _context;

    public ClassSubjectService(AppDbContext context)
    {
        _context = context;
    }

    public async Task AssignSubjectsAsync(Guid tenantId, Guid campusId, Guid classId, List<Guid> subjectIds)
    {
        // remove old links
        var existing = await _context.ClassSubjects
            .Where(x => x.TenantId == tenantId &&
                        x.CampusId == campusId &&
                        x.ClassId == classId)
            .ToListAsync();

        _context.ClassSubjects.RemoveRange(existing);

        // add new links
        foreach (var subjectId in subjectIds)
        {
            _context.ClassSubjects.Add(new ClassSubject
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                CampusId = campusId,
                ClassId = classId,
                SubjectId = subjectId
            });
        }

        await _context.SaveChangesAsync();
    }
}