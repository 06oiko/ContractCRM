using ContractCRM.Core.DTOs;
using ContractCRM.Core.Paging;

namespace ContractCRM.Core.Interfaces;

public interface IContractService
{
    Task<PagedResult<ContractListItemDto>> GetPageAsync(int? page, int? pageSize, string? search, CancellationToken ct = default);

    Task<PagedResult<ContractListItemDto>> GetDeletedPageAsync(int? page, int? pageSize, string? search, CancellationToken ct = default);

    Task<ContractDetailsDto?> GetContract(
        int id,
        CancellationToken ct = default);

    Task<IReadOnlyList<LookupItemDto>> GetInstitutionOptions(CancellationToken ct = default);

    Task<IReadOnlyList<LookupItemDto>> GetClientOptions(CancellationToken ct = default);

    Task<IReadOnlyList<LookupItemDto>> GetAdvisorOptions(CancellationToken ct = default);

    Task<int> AddContract(
        string registrationNumber,
        int institutionId,
        int clientId,
        int managerAdvisorId,
        IReadOnlyCollection<int> advisorIds,
        DateOnly conclusionDate,
        DateOnly validFrom,
        DateOnly? terminationDate,
        CancellationToken ct = default);

    Task<bool> UpdateContract(
        int id,
        string registrationNumber,
        int institutionId,
        int clientId,
        int managerAdvisorId,
        IReadOnlyCollection<int> advisorIds,
        DateOnly conclusionDate,
        DateOnly validFrom,
        DateOnly? terminationDate,
        CancellationToken ct = default);

    Task<bool> DeleteContract(
        int id,
        CancellationToken ct = default);

    Task<bool> RestoreContract(
        int id,
        CancellationToken ct = default);
}
