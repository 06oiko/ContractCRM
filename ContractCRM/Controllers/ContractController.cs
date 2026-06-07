using ContractCRM.Core.Interfaces;
using ContractCRM.Models.Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ContractCRM.Controllers;

[Authorize]
public class ContractsController : Controller
{
    private readonly IContractService _contractService;

    public ContractsController(IContractService contractService)
    {
        _contractService = contractService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        int? page,
        int? pageSize,
        string? search,
        CancellationToken ct = default)
    {
        var result = await _contractService.GetPageAsync(page, pageSize, search, ct);
        var model = new ContractIndexVm
        {
            Contracts = result.Items
                .Select(contract => new ContractTableRowVm
                {
                    Id = contract.Id,
                    RegistrationNumber = contract.RegistrationNumber,
                    InstitutionName = contract.InstitutionName,
                    ClientFullName = contract.ClientFullName,
                    ManagerFullName = contract.ManagerFullName,
                    ConclusionDate = contract.ConclusionDate,
                    ValidFrom = contract.ValidFrom,
                    TerminationDate = contract.TerminationDate
                })
                .ToList(),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
            Search = search
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Deleted(
        int? page,
        int? pageSize,
        string? search,
        CancellationToken ct = default)
    {
        var result = await _contractService.GetDeletedPageAsync(page, pageSize, search, ct);
        var model = new ContractIndexVm
        {
            Contracts = result.Items
                .Select(contract => new ContractTableRowVm
                {
                    Id = contract.Id,
                    RegistrationNumber = contract.RegistrationNumber,
                    InstitutionName = contract.InstitutionName,
                    ClientFullName = contract.ClientFullName,
                    ManagerFullName = contract.ManagerFullName,
                    ConclusionDate = contract.ConclusionDate,
                    ValidFrom = contract.ValidFrom,
                    TerminationDate = contract.TerminationDate
                })
                .ToList(),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
            Search = search
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct = default)
    {
        var contract = await _contractService.GetContract(id, ct);

        if (contract is null)
        {
            return NotFound();
        }

        var model = new ContractDetailsVm
        {
            Id = contract.Id,
            RegistrationNumber = contract.RegistrationNumber,
            InstitutionId = contract.InstitutionId,
            InstitutionName = contract.InstitutionName,
            ClientId = contract.ClientId,
            ClientFullName = contract.ClientFullName,
            ManagerAdvisorId = contract.ManagerAdvisorId,
            ConclusionDate = contract.ConclusionDate,
            ValidFrom = contract.ValidFrom,
            TerminationDate = contract.TerminationDate,
            Advisors = contract.Advisors
                .Select(advisor => new ContractAdvisorDetailsVm
                {
                    AdvisorId = advisor.AdvisorId,
                    AdvisorFullName = advisor.AdvisorFullName,
                    IsManager = advisor.IsManager
                })
                .ToList()
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct = default)
    {
        var model = new ContractUpsertVm
        {
            ConclusionDate = DateOnly.FromDateTime(DateTime.Today),
            ValidFrom = DateOnly.FromDateTime(DateTime.Today)
        };

        await PopulateOptions(model, ct);

        return View("Upsert", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ContractUpsertVm model,
        CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
        {
            await PopulateOptions(model, ct);
            return View("Upsert", model);
        }

        await _contractService.AddContract(
            model.RegistrationNumber,
            model.InstitutionId,
            model.ClientId,
            model.ManagerAdvisorId,
            model.AdvisorIds,
            model.ConclusionDate,
            model.ValidFrom,
            model.TerminationDate,
            ct);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
    {
        var contract = await _contractService.GetContract(id, ct);

        if (contract is null)
        {
            return NotFound();
        }

        var model = new ContractUpsertVm
        {
            Id = contract.Id,
            RegistrationNumber = contract.RegistrationNumber,
            InstitutionId = contract.InstitutionId,
            ClientId = contract.ClientId,
            ManagerAdvisorId = contract.ManagerAdvisorId,
            AdvisorIds = contract.Advisors
                .Select(advisor => advisor.AdvisorId)
                .ToList(),
            ConclusionDate = contract.ConclusionDate,
            ValidFrom = contract.ValidFrom,
            TerminationDate = contract.TerminationDate
        };

        await PopulateOptions(model, ct);

        return View("Upsert", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        ContractUpsertVm model,
        CancellationToken ct = default)
    {
        if (model.Id != id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await PopulateOptions(model, ct);
            return View("Upsert", model);
        }

        var updated = await _contractService.UpdateContract(
            id,
            model.RegistrationNumber,
            model.InstitutionId,
            model.ClientId,
            model.ManagerAdvisorId,
            model.AdvisorIds,
            model.ConclusionDate,
            model.ValidFrom,
            model.TerminationDate,
            ct);

        if (!updated)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAdvisor(
        int? id,
        ContractUpsertVm model,
        CancellationToken ct = default)
    {
        if (model.AdvisorIdToAdd.HasValue &&
            model.AdvisorIdToAdd.Value > 0 &&
            !model.AdvisorIds.Contains(model.AdvisorIdToAdd.Value))
        {
            model.AdvisorIds.Add(model.AdvisorIdToAdd.Value);
        }

        model.AdvisorIds = model.AdvisorIds
            .Distinct()
            .ToList();
        model.AdvisorIdToAdd = null;

        await PopulateOptions(model, ct);

        ViewData["FormAction"] = id.HasValue
            ? nameof(Edit)
            : nameof(Create);

        return View("Upsert", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveAdvisor(
        int? id,
        int advisorId,
        ContractUpsertVm model,
        CancellationToken ct = default)
    {
        model.AdvisorIds = model.AdvisorIds
            .Where(currentAdvisorId => currentAdvisorId != advisorId)
            .Distinct()
            .ToList();

        if (model.ManagerAdvisorId == advisorId)
        {
            model.ManagerAdvisorId = 0;
        }

        await PopulateOptions(model, ct);

        ViewData["FormAction"] = id.HasValue
            ? nameof(Edit)
            : nameof(Create);

        return View("Upsert", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
    {
        var deleted = await _contractService.DeleteContract(id, ct);

        if (!deleted)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restore(int id, CancellationToken ct = default)
    {
        var restored = await _contractService.RestoreContract(id, ct);

        if (!restored)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Deleted));
    }

    private async Task PopulateOptions(
        ContractUpsertVm model,
        CancellationToken ct)
    {
        model.InstitutionOptions = (await _contractService.GetInstitutionOptions(ct))
            .Select(institution => new SelectListItem(
                institution.Name,
                institution.Id.ToString()))
            .ToList();

        model.ClientOptions = (await _contractService.GetClientOptions(ct))
            .Select(client => new SelectListItem(
                client.Name,
                client.Id.ToString()))
            .ToList();

        model.AdvisorOptions = (await _contractService.GetAdvisorOptions(ct))
            .Select(advisor => new SelectListItem(
                advisor.Name,
                advisor.Id.ToString()))
            .ToList();
    }
}
