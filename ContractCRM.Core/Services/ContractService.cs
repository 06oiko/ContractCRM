using ContractCRM.Core.DTOs;
using ContractCRM.Core.Entities;
using ContractCRM.Core.Interfaces;
using ContractCRM.Core.Paging;
using Microsoft.EntityFrameworkCore;

namespace ContractCRM.Core.Services;

public sealed class ContractService : IContractService
{
    private readonly IApplicationDbContext _dbContext;

    public ContractService(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<ContractListItemDto>> GetPageAsync(
        int? page,
        int? pageSize,
        string? search,
        CancellationToken ct = default)
    {
        return await GetPageCoreAsync(
            _dbContext.Contracts.AsNoTracking(),
            page,
            pageSize,
            search,
            ct);
    }

    public async Task<PagedResult<ContractListItemDto>> GetDeletedPageAsync(
        int? page,
        int? pageSize,
        string? search,
        CancellationToken ct = default)
    {
        return await GetPageCoreAsync(
            _dbContext.Contracts
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(contract => contract.IsDeleted),
            page,
            pageSize,
            search,
            ct);
    }

    public async Task<ContractDetailsDto?> GetContract(
        int id,
        CancellationToken ct = default)
    {
        var contract = await _dbContext.Contracts
            .AsNoTracking()
            .Where(contract => contract.Id == id)
            .Select(contract => new
            {
                contract.Id,
                contract.RegistrationNumber,
                contract.InstitutionId,
                InstitutionName = contract.InstitutionNavigation.Name,
                contract.ClientId,
                ClientFullName = contract.ClientNavigation.FirstName + " " + contract.ClientNavigation.LastName,
                contract.ConclusionDate,
                contract.ValidFrom,
                contract.TerminationDate,
                Advisors = contract.ContractAdvisors
                    .Select(contractAdvisor => new ContractAdvisorItemDto
                    {
                        AdvisorId = contractAdvisor.AdvisorId,
                        AdvisorFullName =
                            contractAdvisor.AdvisorNavigation.FirstName + " " +
                            contractAdvisor.AdvisorNavigation.LastName,
                        IsManager = contractAdvisor.IsManager
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (contract is null)
        {
            return null;
        }

        return new ContractDetailsDto
        {
            Id = contract.Id,
            RegistrationNumber = contract.RegistrationNumber,
            InstitutionId = contract.InstitutionId,
            InstitutionName = contract.InstitutionName,
            ClientId = contract.ClientId,
            ClientFullName = contract.ClientFullName,
            ManagerAdvisorId = contract.Advisors
                .Where(advisor => advisor.IsManager)
                .Select(advisor => advisor.AdvisorId)
                .FirstOrDefault(),
            ConclusionDate = contract.ConclusionDate,
            ValidFrom = contract.ValidFrom,
            TerminationDate = contract.TerminationDate,
            Advisors = contract.Advisors
        };
    }

    public async Task<IReadOnlyList<LookupItemDto>> GetInstitutionOptions(CancellationToken ct = default)
    {
        return await _dbContext.Institutions
            .AsNoTracking()
            .OrderBy(institution => institution.Name)
            .Select(institution => new LookupItemDto
            {
                Id = institution.Id,
                Name = institution.Name
            })
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<LookupItemDto>> GetClientOptions(CancellationToken ct = default)
    {
        return await _dbContext.Clients
            .AsNoTracking()
            .OrderBy(client => client.LastName)
            .ThenBy(client => client.FirstName)
            .Select(client => new LookupItemDto
            {
                Id = client.Id,
                Name = client.FirstName + " " + client.LastName
            })
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<LookupItemDto>> GetAdvisorOptions(CancellationToken ct = default)
    {
        return await _dbContext.Advisors
            .AsNoTracking()
            .OrderBy(advisor => advisor.LastName)
            .ThenBy(advisor => advisor.FirstName)
            .Select(advisor => new LookupItemDto
            {
                Id = advisor.Id,
                Name = advisor.FirstName + " " + advisor.LastName
            })
            .ToListAsync(ct);
    }

    public async Task<int> AddContract(
        string registrationNumber,
        int institutionId,
        int clientId,
        int managerAdvisorId,
        IReadOnlyCollection<int> advisorIds,
        DateOnly conclusionDate,
        DateOnly validFrom,
        DateOnly? terminationDate,
        CancellationToken ct = default)
    {
        var assignedDate = DateOnly.FromDateTime(DateTime.Today);
        var normalizedAdvisorIds = NormalizeAdvisorIds(advisorIds, managerAdvisorId);
        var contract = new Contract
        {
            RegistrationNumber = registrationNumber,
            InstitutionId = institutionId,
            InstitutionNavigation = null!,
            ClientId = clientId,
            ClientNavigation = null!,
            ConclusionDate = conclusionDate,
            ValidFrom = validFrom,
            TerminationDate = terminationDate,
            ContractAdvisors = normalizedAdvisorIds
                .Select(advisorId => new ContractAdvisor
                {
                    AdvisorId = advisorId,
                    AdvisorNavigation = null!,
                    ContractNavigation = null!,
                    IsManager = advisorId == managerAdvisorId,
                    AssignedDate = assignedDate
                })
                .ToList()
        };

        _dbContext.Contracts.Add(contract);

        await _dbContext.SaveChangesAsync(ct);

        return contract.Id;
    }

    public async Task<bool> UpdateContract(
        int id,
        string registrationNumber,
        int institutionId,
        int clientId,
        int managerAdvisorId,
        IReadOnlyCollection<int> advisorIds,
        DateOnly conclusionDate,
        DateOnly validFrom,
        DateOnly? terminationDate,
        CancellationToken ct = default)
    {
        var contract = await _dbContext.Contracts
            .Include(contract => contract.ContractAdvisors)
            .FirstOrDefaultAsync(contract => contract.Id == id, ct);

        if (contract is null)
        {
            return false;
        }

        contract.RegistrationNumber = registrationNumber;
        contract.InstitutionId = institutionId;
        contract.ClientId = clientId;
        contract.ConclusionDate = conclusionDate;
        contract.ValidFrom = validFrom;
        contract.TerminationDate = terminationDate;

        var assignedDate = DateOnly.FromDateTime(DateTime.Today);
        var normalizedAdvisorIds = NormalizeAdvisorIds(advisorIds, managerAdvisorId);
        var currentAdvisorIds = contract.ContractAdvisors
            .Select(contractAdvisor => contractAdvisor.AdvisorId)
            .ToHashSet();

        var advisorsToRemove = contract.ContractAdvisors
            .Where(contractAdvisor => !normalizedAdvisorIds.Contains(contractAdvisor.AdvisorId))
            .ToList();

        _dbContext.ContractAdvisors.RemoveRange(advisorsToRemove);

        foreach (var advisorId in normalizedAdvisorIds.Except(currentAdvisorIds))
        {
            contract.ContractAdvisors.Add(new ContractAdvisor
            {
                AdvisorId = advisorId,
                AdvisorNavigation = null!,
                ContractId = contract.Id,
                ContractNavigation = contract,
                AssignedDate = assignedDate
            });
        }

        foreach (var contractAdvisor in contract.ContractAdvisors)
        {
            contractAdvisor.IsManager = contractAdvisor.AdvisorId == managerAdvisorId;
        }

        await _dbContext.SaveChangesAsync(ct);

        return true;
    }

    public async Task<bool> DeleteContract(
        int id,
        CancellationToken ct = default)
    {
        var contract = await _dbContext.Contracts
            .FirstOrDefaultAsync(contract => contract.Id == id, ct);

        if (contract is null)
        {
            return false;
        }

        _dbContext.Contracts.Remove(contract);

        await _dbContext.SaveChangesAsync(ct);

        return true;
    }

    public async Task<bool> RestoreContract(
        int id,
        CancellationToken ct = default)
    {
        var contract = await _dbContext.Contracts
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(contract => contract.Id == id && contract.IsDeleted, ct);

        if (contract is null)
        {
            return false;
        }

        contract.IsDeleted = false;
        contract.DeletedAt = null;

        await _dbContext.SaveChangesAsync(ct);

        return true;
    }

    private static async Task<PagedResult<ContractListItemDto>> GetPageCoreAsync(
        IQueryable<Contract> source,
        int? page,
        int? pageSize,
        string? search,
        CancellationToken ct)
    {
        var pageQuery = PageQueryNormalizer.Normalize(page, pageSize, search);
        var query = ApplySearch(source, pageQuery.Search);
        var skip = (pageQuery.Page - 1) * pageQuery.PageSize;

        var count = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(contract => contract.ConclusionDate)
            .ThenByDescending(contract => contract.Id)
            .Skip(skip)
            .Take(pageQuery.PageSize)
            .Select(contract => new ContractListItemDto
            {
                Id = contract.Id,
                RegistrationNumber = contract.RegistrationNumber,
                InstitutionName = contract.InstitutionNavigation.Name,
                ClientFullName = contract.ClientNavigation.FirstName + " " + contract.ClientNavigation.LastName,
                ManagerFullName = contract.ContractAdvisors
                    .Where(contractAdvisor => contractAdvisor.IsManager)
                    .Select(contractAdvisor =>
                        contractAdvisor.AdvisorNavigation.FirstName + " " +
                        contractAdvisor.AdvisorNavigation.LastName)
                    .FirstOrDefault() ?? string.Empty,
                ConclusionDate = contract.ConclusionDate,
                ValidFrom = contract.ValidFrom,
                TerminationDate = contract.TerminationDate
            })
            .ToListAsync(ct);

        return PagedResult<ContractListItemDto>.Create(
            items,
            pageQuery.Page,
            pageQuery.PageSize,
            count);
    }

    private static IQueryable<Contract> ApplySearch(
        IQueryable<Contract> query,
        string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return query;
        }

        var term = $"%{search.Trim()}%";

        return query.Where(contract =>
            EF.Functions.Like(contract.RegistrationNumber, term) ||
            EF.Functions.Like(contract.InstitutionNavigation.Name, term) ||
            EF.Functions.Like(contract.ClientNavigation.FirstName, term) ||
            EF.Functions.Like(contract.ClientNavigation.LastName, term) ||
            contract.ContractAdvisors.Any(contractAdvisor =>
                EF.Functions.Like(contractAdvisor.AdvisorNavigation.FirstName, term) ||
                EF.Functions.Like(contractAdvisor.AdvisorNavigation.LastName, term)));
    }

    private static HashSet<int> NormalizeAdvisorIds(
        IReadOnlyCollection<int> advisorIds,
        int managerAdvisorId)
    {
        var normalizedAdvisorIds = advisorIds
            .Where(advisorId => advisorId > 0)
            .ToHashSet();

        if (managerAdvisorId > 0)
        {
            normalizedAdvisorIds.Add(managerAdvisorId);
        }

        return normalizedAdvisorIds;
    }
}
