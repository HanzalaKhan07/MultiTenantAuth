using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MultiTenantAuth.Domain.Entities;
using MultiTenantAuth.Infrastructure.Data.Identity;

namespace MultiTenantAuth.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AppDbContext(DbContextOptions<AppDbContext> options, IHttpContextAccessor httpContextAccessor)
        : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Campus> Campuses { get; set; }
    public DbSet<Class> Classes { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<ClassSubject> ClassSubjects { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Tenant Config
        builder.Entity<Tenant>()
            .HasKey(x => x.Id);
        builder.Entity<Tenant>()
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(255);
        builder.Entity<Tenant>()
            .HasMany(x => x.Campuses)
            .WithOne(x => x.Tenant)
            .HasForeignKey(x => x.TenantId);
        builder.Entity<Tenant>()
            .HasQueryFilter(x => !x.IsDeleted);

        // Campus Config
        builder.Entity<Campus>()
            .HasKey(x => x.Id);
        builder.Entity<Campus>()
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(255);
        builder.Entity<Campus>()
            .HasQueryFilter(x => !x.IsDeleted);

        // Class Config
        builder.Entity<Class>()
            .HasKey(x => x.Id);
        builder.Entity<Class>()
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(255);
        builder.Entity<Class>()
            .Property(x => x.Grade)
            .IsRequired()
            .HasMaxLength(50);
        builder.Entity<Class>()
            .Property(x => x.Section)
            .IsRequired()
            .HasMaxLength(10);
        builder.Entity<Class>()
            .HasQueryFilter(x => !x.IsDeleted);

        // Student Config
        builder.Entity<Student>()
            .HasKey(x => x.Id);
        builder.Entity<Student>()
            .Property(x => x.RollNumber)
            .IsRequired()
            .HasMaxLength(20);
        builder.Entity<Student>()
            .Property(x => x.AdmissionNo)
            .IsRequired()
            .HasMaxLength(30);
        builder.Entity<Student>()
            .Property(x => x.ParentName)
            .IsRequired()
            .HasMaxLength(255);
        builder.Entity<Student>()
            .HasQueryFilter(x => !x.IsDeleted);

        //Teacher Config

        builder.Entity<Teacher>()
     .HasKey(x => x.Id);

        builder.Entity<Teacher>()
            .Property(x => x.EmployeeId)
            .IsRequired()
            .HasMaxLength(50);

        builder.Entity<Teacher>()
            .Property(x => x.Qualification)
            .HasMaxLength(200);

        builder.Entity<Teacher>()
            .Property(x => x.CNIC)
            .HasMaxLength(20);

        builder.Entity<Teacher>()
    .Property(x => x.Salary)
    .HasPrecision(18, 2);

        builder.Entity<Teacher>()
            .HasQueryFilter(x => !x.IsDeleted);

        // Subject Config
        builder.Entity<Subject>()
            .HasKey(x => x.Id);

        builder.Entity<Subject>()
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Entity<Subject>()
            .Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(20);

        builder.Entity<Subject>()
            .HasQueryFilter(x => !x.IsDeleted);


        // ClassSubject Config
        builder.Entity<ClassSubject>()
            .HasKey(x => x.Id);

        // Relationship: ClassSubject → Class
        builder.Entity<ClassSubject>()
            .HasOne<Class>()
            .WithMany()
            .HasForeignKey(x => x.ClassId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationship: ClassSubject → Subject
        builder.Entity<ClassSubject>()
            .HasOne<Subject>()
            .WithMany()
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        // User Config
        builder.Entity<ApplicationUser>()
            .HasQueryFilter(x => !x.IsDeleted);
    }

    private Guid GetTenantIdFromClaims()
    {
        var tenantClaim = _httpContextAccessor?.HttpContext?.User
            .FindFirst("tenantId")?.Value;

        return Guid.TryParse(tenantClaim, out var tenantId) ? tenantId : Guid.Empty;
    }
}