using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    private readonly ITenantProvider _tenantProvider;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ITenantProvider tenantProvider)
        : base(options)
    {
        _tenantProvider = tenantProvider;
    }

    public DbSet<Company> Companies { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<TaskEntity> Tasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Global Query Filter for Multi-Tenancy AND Soft Delete
        modelBuilder.Entity<Role>().HasQueryFilter(r => r.CompanyId == _tenantProvider.CompanyId && !r.IsDeleted);
        modelBuilder.Entity<User>().HasQueryFilter(u => u.CompanyId == _tenantProvider.CompanyId && !u.IsDeleted);
        modelBuilder.Entity<TaskEntity>().HasQueryFilter(t => t.CompanyId == _tenantProvider.CompanyId && !t.IsDeleted);

        // Configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
