using ContractCRM.Core.DTOs;
using ContractCRM.Core.Paging;

namespace ContractCRM.Core.Interfaces;

public interface IClientService
{
    Task<PagedResult<ClientListItemDto>> GetPageAsync(
        int? page,
        int? pageSize,
        string? search,
        CancellationToken ct = default);

    Task<PagedResult<ClientListItemDto>> GetDeletedPageAsync(
        int? page,
        int? pageSize,
        string? search,
        CancellationToken ct = default);

    Task<ClientDetailsDto?> GetClient(
        int id,
        CancellationToken ct = default);

    Task<int> AddClient(
        string firstName,
        string lastName,
        string email,
        string phone,
        string personalNumber,
        DateOnly birthDate,
        CancellationToken ct = default);

    Task<bool> UpdateClient(
        int id,
        string firstName,
        string lastName,
        string email,
        string phone,
        string personalNumber,
        DateOnly birthDate,
        CancellationToken ct = default);

    Task<bool> DeleteClient(
        int id,
        CancellationToken ct = default);

    Task<bool> RestoreClient(
        int id,
        CancellationToken ct = default);
}
