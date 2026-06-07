using ContractCRM.Core.Interfaces;
using ContractCRM.Models.Advisor;
using ContractCRM.Models.Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContractCRM.Controllers;

[Authorize]
public class AdvisorsController : Controller
{
    private readonly IAdvisorService _advisorService;

    public AdvisorsController(IAdvisorService advisorService)
    {
        _advisorService = advisorService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        int? page,
        int? pageSize,
        string? search,
        CancellationToken ct = default)
    {
        var result = await _advisorService.GetPageAsync(page, pageSize, search, ct);
        var model = new AdvisorIndexVm
        {
            Advisors = result.Items
                .Select(advisor => new AdvisorTableRowVm
                {
                    Id = advisor.Id,
                    FirstName = advisor.FirstName,
                    LastName = advisor.LastName,
                    Email = advisor.Email,
                    Phone = advisor.Phone,
                    PersonalNumber = advisor.PersonalNumber,
                    Age = advisor.Age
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
        var result = await _advisorService.GetDeletedPageAsync(page, pageSize, search, ct);
        var model = new AdvisorIndexVm
        {
            Advisors = result.Items
                .Select(advisor => new AdvisorTableRowVm
                {
                    Id = advisor.Id,
                    FirstName = advisor.FirstName,
                    LastName = advisor.LastName,
                    Email = advisor.Email,
                    Phone = advisor.Phone,
                    PersonalNumber = advisor.PersonalNumber,
                    Age = advisor.Age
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
        var advisorVm = new AdvisorUpsertVm();

        return View("AdvisorUpsert", advisorVm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        AdvisorUpsertVm advisorVm,
        CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
        {
            return View("AdvisorUpsert", advisorVm);
        }

        await _advisorService.AddAdvisor(
            advisorVm.FirstName,
            advisorVm.LastName,
            advisorVm.Email,
            advisorVm.Phone,
            advisorVm.PersonalNumber,
            advisorVm.BirthDate,
            ct);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
    {
        var advisor = await _advisorService.GetAdvisor(id, ct);

        if (advisor is null)
        {
            return NotFound();
        }

        var advisorVm = new AdvisorUpsertVm
        {
            Id = advisor.Id,
            FirstName = advisor.FirstName,
            LastName = advisor.LastName,
            Email = advisor.Email,
            Phone = advisor.Phone,
            PersonalNumber = advisor.PersonalNumber,
            BirthDate = advisor.BirthDate
        };

        return View("AdvisorUpsert", advisorVm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        AdvisorUpsertVm advisorVm,
        CancellationToken ct = default)
    {
        if (advisorVm.Id != id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View("AdvisorUpsert", advisorVm);
        }

        var updated = await _advisorService.UpdateAdvisor(
            id,
            advisorVm.FirstName,
            advisorVm.LastName,
            advisorVm.Email,
            advisorVm.Phone,
            advisorVm.PersonalNumber,
            advisorVm.BirthDate,
            ct);

        if (!updated)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
    {
        var deleted = await _advisorService.DeleteAdvisor(id, ct);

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
        var restored = await _advisorService.RestoreAdvisor(id, ct);

        if (!restored)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Deleted));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct = default)
    {
        var advisor = await _advisorService.GetAdvisor(id, ct);

        if (advisor is null)
        {
            return NotFound();
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        var model = new AdvisorDetailsVm
        {
            Id = advisor.Id,
            FirstName = advisor.FirstName,
            LastName = advisor.LastName,
            Email = advisor.Email,
            Phone = advisor.Phone,
            PersonalNumber = advisor.PersonalNumber,
            BirthDate = advisor.BirthDate,
            Age = CalculateAge(advisor.BirthDate, today),
            Contracts = advisor.Contracts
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
