using ContractCRM.Core.Interfaces;
using ContractCRM.Models.Client;
using ContractCRM.Models.Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContractCRM.Controllers;

[Authorize]
public class ClientsController : Controller
{
    private readonly IClientService _clientService;

    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        int? page,
        int? pageSize,
        string? search,
        CancellationToken ct = default)
    {
        var result = await _clientService.GetPageAsync(page, pageSize, search, ct);
        var model = new ClientIndexVm
        {
            Clients = result.Items
                .Select(client => new ClientTableRowVm
                {
                    Id = client.Id,
                    FirstName = client.FirstName,
                    LastName = client.LastName,
                    Email = client.Email,
                    Phone = client.Phone,
                    PersonalNumber = client.PersonalNumber,
                    Age = client.Age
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
        var result = await _clientService.GetDeletedPageAsync(page, pageSize, search, ct);
        var model = new ClientIndexVm
        {
            Clients = result.Items
                .Select(client => new ClientTableRowVm
                {
                    Id = client.Id,
                    FirstName = client.FirstName,
                    LastName = client.LastName,
                    Email = client.Email,
                    Phone = client.Phone,
                    PersonalNumber = client.PersonalNumber,
                    Age = client.Age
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
    public IActionResult Create()
    {
        var clientVm = new ClientUpsertVm();

        return View("ClientUpsert", clientVm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClientUpsertVm clientVm, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
        {
            return View("ClientUpsert", clientVm);
        }

        await _clientService.AddClient(
            clientVm.FirstName,
            clientVm.LastName,
            clientVm.Email,
            clientVm.Phone,
            clientVm.PersonalNumber,
            clientVm.BirthDate,
            ct);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
    {
        var client = await _clientService.GetClient(id, ct);

        if (client is null)
        {
            return NotFound();
        }

        var clientVm = new ClientUpsertVm
        {
            Id = client.Id,
            FirstName = client.FirstName,
            LastName = client.LastName,
            Email = client.Email,
            Phone = client.Phone,
            PersonalNumber = client.PersonalNumber,
            BirthDate = client.BirthDate
        };

        return View("ClientUpsert", clientVm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        ClientUpsertVm clientVm,
        CancellationToken ct = default)
    {
        if (clientVm.Id != id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View("ClientUpsert", clientVm);
        }

        var updated = await _clientService.UpdateClient(
            id,
            clientVm.FirstName,
            clientVm.LastName,
            clientVm.Email,
            clientVm.Phone,
            clientVm.PersonalNumber,
            clientVm.BirthDate,
            ct);

        if (!updated)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct = default)
    {
        var client = await _clientService.GetClient(id, ct);

        if (client is null)
        {
            return NotFound();
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        var model = new ClientDetailsVm
        {
            Id = client.Id,
            FirstName = client.FirstName,
            LastName = client.LastName,
            Email = client.Email,
            Phone = client.Phone,
            PersonalNumber = client.PersonalNumber,
            BirthDate = client.BirthDate,
            Age = CalculateAge(client.BirthDate, today),
            Contracts = client.Contracts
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
                .ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
    {
        var deleted = await _clientService.DeleteClient(id, ct);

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
        var restored = await _clientService.RestoreClient(id, ct);

        if (!restored)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Deleted));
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
