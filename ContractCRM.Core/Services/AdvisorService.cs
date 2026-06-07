using ContractCRM.Core.DTOs;
using ContractCRM.Core.Entities;
using ContractCRM.Core.Interfaces;
using ContractCRM.Core.Paging;
using Microsoft.EntityFrameworkCore;

namespace ContractCRM.Core.Services;

public sealed class AdvisorService : IAdvisorService
{
    private readonly IApplicationDbContext _dbContext;

    public AdvisorService(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<AdvisorListItemDto>> GetPageAsync(
        int? page,
        int? pageSize,
        string? search,
        CancellationToken ct = default)
    {
        return await GetPageCoreAsync(
            _dbContext.Advisors.AsNoTracking(),
            page,
            pageSize,
            search,
            ct);
    }

    public async Task<PagedResult<AdvisorListItemDto>> GetDeletedPageAsync(
        int? page,
        int? pageSize,
        string? search,
        CancellationToken ct = default)
    {
        return await GetPageCoreAsync(
            _dbContext.Advisors
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(advisor => advisor.IsDeleted),
            page,
            pageSize,
            search,
            ct);
    }

    public Task<AdvisorDetailsDto?> GetAdvisor(
        int id,
        CancellationToken ct = default)
    {
        return _dbContext.Advisors
            .AsNoTracking()
            .Where(advisor => advisor.Id == id)
            .Select(advisor => new AdvisorDetailsDto
            {
                Id = advisor.Id,
                FirstName = advisor.FirstName,
                LastName = advisor.LastName,
                Email = advisor.Email,
                Phone = advisor.Phone,
                PersonalNumber = advisor.PersonalNumber,
                BirthDate = advisor.BirthDate,
                Contracts = advisor.ContractAdvisors
                    .OrderByDescending(contractAdvisor => contractAdvisor.ContractNavigation.ConclusionDate)
                    .ThenByDescending(contractAdvisor => contractAdvisor.ContractNavigation.Id)
                    .Select(contractAdvisor => new ContractListItemDto
                    {
                        Id = contractAdvisor.ContractId,
                        RegistrationNumber = contractAdvisor.ContractNavigation.RegistrationNumber,
                        InstitutionName = contractAdvisor.ContractNavigation.InstitutionNavigation.Name,
                        ClientFullName =
                            contractAdvisor.ContractNavigation.ClientNavigation.FirstName + " " +
                            contractAdvisor.ContractNavigation.ClientNavigation.LastName,
                        ManagerFullName = contractAdvisor.ContractNavigation.ContractAdvisors
                            .Where(item => item.IsManager)
                            .Select(item =>
                                item.AdvisorNavigation.FirstName + " " +
                                item.AdvisorNavigation.LastName)
                            .FirstOrDefault() ?? string.Empty,
                        ConclusionDate = contractAdvisor.ContractNavigation.ConclusionDate,
                        ValidFrom = contractAdvisor.ContractNavigation.ValidFrom,
                        TerminationDate = contractAdvisor.ContractNavigation.TerminationDate
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<int> AddAdvisor(
        string firstName,
        string lastName,
        string email,
        string phone,
        string personalNumber,
        DateOnly birthDate,
        CancellationToken ct)
    {
        var advisor = new Advisor
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Phone = phone,
            PersonalNumber = personalNumber,
            BirthDate = birthDate
        };

        _dbContext.Advisors.Add(advisor);

        await _dbContext.SaveChangesAsync(ct);

        return advisor.Id;
    }

    public async Task<bool> UpdateAdvisor(
        int id,
        string firstName,
        string lastName,
        string email,
        string phone,
        string personalNumber,
        DateOnly birthDate,
        CancellationToken ct = default)
    {
        var advisor = await _dbContext.Advisors
            .FirstOrDefaultAsync(advisor => advisor.Id == id, ct);

        if (advisor is null)
        {
            return false;
        }

        advisor.FirstName = firstName;
        advisor.LastName = lastName;
        advisor.Email = email;
        advisor.Phone = phone;
        advisor.PersonalNumber = personalNumber;
        advisor.BirthDate = birthDate;

        await _dbContext.SaveChangesAsync(ct);

        return true;
    }

    public async Task<bool> DeleteAdvisor(
        int id,
        CancellationToken ct = default)
    {
        var advisor = await _dbContext.Advisors
            .FirstOrDefaultAsync(advisor => advisor.Id == id, ct);

        if (advisor is null)
        {
            return false;
        }

        _dbContext.Advisors.Remove(advisor);

        await _dbContext.SaveChangesAsync(ct);

        return true;
    }

    public async Task<bool> RestoreAdvisor(
        int id,
        CancellationToken ct = default)
    {
        var advisor = await _dbContext.Advisors
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(advisor => advisor.Id == id && advisor.IsDeleted, ct);

        if (advisor is null)
        {
            return false;
        }

        advisor.IsDeleted = false;
        advisor.DeletedAt = null;

        await _dbContext.SaveChangesAsync(ct);

        return true;
    }

    private static async Task<PagedResult<AdvisorListItemDto>> GetPageCoreAsync(
        IQueryable<Advisor> source,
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

        var advisors = await query
            .OrderBy(advisor => advisor.LastName)
            .ThenBy(advisor => advisor.FirstName)
            .ThenBy(advisor => advisor.Id)
            .Skip(skip)
            .Take(pageQuery.PageSize)
            .Select(advisor => new
            {
                advisor.Id,
                advisor.FirstName,
                advisor.LastName,
                advisor.Email,
                advisor.Phone,
                advisor.PersonalNumber,
                advisor.BirthDate
            })
            .ToListAsync(ct);

        var items = advisors
            .Select(advisor => new AdvisorListItemDto
            {
                Id = advisor.Id,
                FirstName = advisor.FirstName,
                LastName = advisor.LastName,
                Email = advisor.Email,
                Phone = advisor.Phone,
                PersonalNumber = advisor.PersonalNumber,
                Age = CalculateAge(advisor.BirthDate, today)
            })
            .ToList();

        return PagedResult<AdvisorListItemDto>.Create(
            items,
            pageQuery.Page,
            pageQuery.PageSize,
            count);
    }

    private static IQueryable<Advisor> ApplySearch(
        IQueryable<Advisor> query,
        string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return query;
        }

        var term = $"%{search.Trim()}%";

        return query.Where(advisor =>
            EF.Functions.Like(advisor.FirstName, term) ||
            EF.Functions.Like(advisor.LastName, term) ||
            EF.Functions.Like(advisor.Email, term) ||
            EF.Functions.Like(advisor.Phone, term) ||
            EF.Functions.Like(advisor.PersonalNumber, term));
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
