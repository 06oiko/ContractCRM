using ContractCRM.Core.Common;
using ContractCRM.Core.Entities;
using ContractCRM.Core.Interfaces;
using ContractCRM.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ContractCRM.Infrastructure.Persistence;

public class ApplicationDbContext :
    IdentityDbContext<ApplicationUser>,
    IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Advisor> Advisors => Set<Advisor>();
    public DbSet<Institution> Institutions => Set<Institution>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<ContractAdvisor> ContractAdvisors =>
        Set<ContractAdvisor>();

    protected override void OnModelCreating(
        ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken ct = default) 
    {
        ApplySoftDelete();
        ApplyAuditInformation();

        return base.SaveChangesAsync(ct);
    }

    private void ApplyAuditInformation()
    {
        var now = DateTimeOffset.UtcNow;

        foreach (var entry in ChangeTracker
                        .Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }
    }

    private void ApplySoftDelete() 
    {
        var now = DateTimeOffset.UtcNow;

        foreach (var entry in ChangeTracker
                        .Entries<SoftDeletableEntity>()
                        .Where(entry =>
                            entry.State == EntityState.Deleted))
        {
            entry.State = EntityState.Modified;

            entry.Entity.IsDeleted = true;
            entry.Entity.DeletedAt = now;
            entry.Entity.UpdatedAt = now;
        }
    }
}
