using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceDashboard.Services;
using PersonalFinanceDashboard.ViewModels.SavingsGoals;

namespace PersonalFinanceDashboard.Controllers;

[Authorize]
public class SavingsGoalsController : BaseController
{
    private readonly ISavingsGoalService _savingsGoalService;

    public SavingsGoalsController(ISavingsGoalService savingsGoalService)
    {
        _savingsGoalService = savingsGoalService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _savingsGoalService.GetAllAsync(CurrentUserId));
    }

    public IActionResult Create() => View(new SavingsGoalFormViewModel { Deadline = DateTime.Today.AddMonths(6) });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SavingsGoalFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        await _savingsGoalService.CreateAsync(CurrentUserId, model);
        Success("Savings goal was created successfully.");
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _savingsGoalService.GetFormModelAsync(id, CurrentUserId);
        return model == null ? NotFound() : View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SavingsGoalFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        await _savingsGoalService.UpdateAsync(CurrentUserId, model);
        Success("Savings goal was updated successfully.");
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var goal = await _savingsGoalService.GetByIdAsync(id, CurrentUserId);
        return goal == null ? NotFound() : View(goal);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _savingsGoalService.DeleteAsync(id, CurrentUserId);
        Success("Savings goal was deleted successfully.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAmount(AddSavingsAmountViewModel model)
    {
        if (!ModelState.IsValid)
        {
            Error("Enter a valid amount.");
            return RedirectToAction(nameof(Index));
        }

        await _savingsGoalService.AddAmountAsync(CurrentUserId, model);
        Success("Amount was added to the goal.");
        return RedirectToAction(nameof(Index));
    }
}
