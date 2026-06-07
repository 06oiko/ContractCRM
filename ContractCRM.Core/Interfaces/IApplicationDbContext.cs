using ContractCRM.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContractCRM.Core.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Client> Clients { get; }
    DbSet<Advisor> Advisors { get; }
    DbSet<Institution> Institutions { get; }
    DbSet<Contract> Contracts { get; }
    DbSet<ContractAdvisor> ContractAdvisors { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
