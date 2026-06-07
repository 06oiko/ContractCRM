using ContractCRM.Core.DTOs;
using ContractCRM.Core.Entities;
using ContractCRM.Core.Interfaces;
using ContractCRM.Core.Paging;
using Microsoft.EntityFrameworkCore;

namespace ContractCRM.Core.Services;

public sealed class ClientService : IClientService
{
    private readonly IApplicationDbContext _dbContext;

    public ClientService(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<ClientListItemDto>> GetPageAsync(
        int? page,
        int? pageSize,
        string? search,
        CancellationToken ct = default)
    {
        return await GetPageCoreAsync(
            _dbContext.Clients.AsNoTracking(),
            page,
            pageSize,
            search,
            ct);
    }

    public async Task<PagedResult<ClientListItemDto>> GetDeletedPageAsync(
        int? page,
        int? pageSize,
        string? search,
        CancellationToken ct = default)
    {
        return await GetPageCoreAsync(
            _dbContext.Clients
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(client => client.IsDeleted),
            page,
            pageSize,
            search,
            ct);
    }

    public Task<ClientDetailsDto?> GetClient(
        int id,
        CancellationToken ct = default)
    {
        return _dbContext.Clients
            .AsNoTracking()
            .Where(client => client.Id == id)
            .Select(client => new ClientDetailsDto
            {
                Id = client.Id,
                FirstName = client.FirstName,
                LastName = client.LastName,
                Email = client.Email,
                Phone = client.Phone,
                PersonalNumber = client.PersonalNumber,
                BirthDate = client.BirthDate,
                Contracts = client.Contracts
                    .OrderByDescending(contract => contract.ConclusionDate)
                    .ThenByDescending(contract => contract.Id)
                    .Select(contract => new ContractListItemDto
                    {
                        Id = contract.Id,
                        RegistrationNumber = contract.RegistrationNumber,
                        InstitutionName = contract.InstitutionNavigation.Name,
                        ClientFullName = client.FirstName + " " + client.LastName,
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
                    .ToList()
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<int> AddClient(
        string firstName,
        string lastName,
        string email,
        string phone,
        string personalNumber,
        DateOnly birthDate,
        CancellationToken ct)
    {
        var client = new Client
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Phone = phone,
            PersonalNumber = personalNumber,
            BirthDate = birthDate
        };

        _dbContext.Clients.Add(client);

        await _dbContext.SaveChangesAsync(ct);

        return client.Id;
    }

    public async Task<bool> UpdateClient(
        int id,
        string firstName,
        string lastName,
        string email,
        string phone,
        string personalNumber,
        DateOnly birthDate,
        CancellationToken ct = default)
    {
        var client = await _dbContext.Clients
            .FirstOrDefaultAsync(client => client.Id == id, ct);

        if (client is null)
        {
            return false;
        }

        client.FirstName = firstName;
        client.LastName = lastName;
        client.Email = email;
        client.Phone = phone;
        client.PersonalNumber = personalNumber;
        client.BirthDate = birthDate;

        await _dbContext.SaveChangesAsync(ct);

        return true;
    }

    public async Task<bool> DeleteClient(
        int id,
        CancellationToken ct = default)
    {
        var client = await _dbContext.Clients
            .FirstOrDefaultAsync(client => client.Id == id, ct);

        if (client is null)
        {
            return false;
        }

        _dbContext.Clients.Remove(client);

        await _dbContext.SaveChangesAsync(ct);

        return true;
    }

    public async Task<bool> RestoreClient(
        int id,
        CancellationToken ct = default)
    {
        var client = await _dbContext.Clients
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(client => client.Id == id && client.IsDeleted, ct);

        if (client is null)
        {
            return false;
        }

        client.IsDeleted = false;
        client.DeletedAt = null;

        await _dbContext.SaveChangesAsync(ct);

        return true;
    }

    private static async Task<PagedResult<ClientListItemDto>> GetPageCoreAsync(
        IQueryable<Client> source,
        int? page,
        int? pageSize,
        string? search,
        CancellationToken ct)
    {
        var pageQuery = PageQueryNormalizer.Normalize(page, pageSize, search);
        var query = ApplySearch(source, pageQuery.Search);
        var skip = (pageQuery.Page - 1) * pageQuery.PageSize;
        var today = DateOnly.FromDateTime(DateTime.Today);

        var count = await query.CountAsync(ct);

        var clients = await query
            .OrderBy(client => client.LastName)
            .ThenBy(client => client.FirstName)
            .ThenBy(client => client.Id)
            .Skip(skip)
            .Take(pageQuery.PageSize)
            .Select(client => new
            {
                client.Id,
                client.FirstName,
                client.LastName,
                client.Email,
                client.Phone,
                client.PersonalNumber,
                client.BirthDate
            })
            .ToListAsync(ct);

        var items = clients
            .Select(client => new ClientListItemDto
            {
                Id = client.Id,
                FirstName = client.FirstName,
                LastName = client.LastName,
                Email = client.Email,
                Phone = client.Phone,
                PersonalNumber = client.PersonalNumber,
                Age = CalculateAge(client.BirthDate, today)
            })
            .ToList();

        return PagedResult<ClientListItemDto>.Create(
            items,
            pageQuery.Page,
            pageQuery.PageSize,
            count);
    }

    private static IQueryable<Client> ApplySearch(
        IQueryable<Client> query,
        string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return query;
        }

        var term = $"%{search.Trim()}%";

        return query.Where(client =>
            EF.Functions.Like(client.FirstName, term) ||
            EF.Functions.Like(client.LastName, term) ||
            EF.Functions.Like(client.Email, term) ||
            EF.Functions.Like(client.Phone, term) ||
            EF.Functions.Like(client.PersonalNumber, term));
    }

    private static int CalculateAge(DateOnly birthDate, DateOnly currentDate)
    {
        var age = currentDate.Year - birthDate.Year;

        if (birthDate > currentDate.AddYears(-age))
        {
            age--;
        }

        return age;
    }
}
