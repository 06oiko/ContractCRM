using ContractCRM.Core.DTOs;
using ContractCRM.Core.Paging;

namespace ContractCRM.Core.Interfaces;

public interface IAdvisorService
{
    Task<PagedResult<AdvisorListItemDto>> GetPageAsync(
        int? page,
        int? pageSize,
        string? search,
        CancellationToken ct = default);

    Task<PagedResult<AdvisorListItemDto>> GetDeletedPageAsync(
        int? page,
        int? pageSize,
        string? search,
        CancellationToken ct = default);

    Task<AdvisorDetailsDto?> GetAdvisor(
        int id,
        CancellationToken ct = default);

    Task<int> AddAdvisor(
        string firstName,
        string lastName,
        string email,
        string phone,
        string personalNumber,
        DateOnly birthDate,
        CancellationToken ct = default);

    Task<bool> UpdateAdvisor(
        int id,
        string firstName,
        string lastName,
        string email,
        string phone,
        string personalNumber,
        DateOnly birthDate,
        CancellationToken ct = default);

    Task<bool> DeleteAdvisor(
        int id,
        CancellationToken ct = default);

    Task<bool> RestoreAdvisor(
        int id,
        CancellationToken ct = default);
}
