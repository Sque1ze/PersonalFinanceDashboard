using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceDashboard.Models;
using PersonalFinanceDashboard.Services;
using PersonalFinanceDashboard.ViewModels.Transactions;

namespace PersonalFinanceDashboard.Controllers;

[Authorize]
public class ExpensesController : BaseController
{
    private readonly ITransactionService _transactionService;

    public ExpensesController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    public async Task<IActionResult> Index([FromQuery] TransactionFilterViewModel filter)
    {
        filter.Type = TransactionType.Expense;
        var model = await _transactionService.GetFilteredAsync(CurrentUserId, filter);
        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        var model = await _transactionService.PrepareFormModelAsync(CurrentUserId, new TransactionFormViewModel { Type = TransactionType.Expense, Date = DateTime.Today });
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TransactionFormViewModel model)
    {
        model.Type = TransactionType.Expense;
        if (!ModelState.IsValid) return View(await _transactionService.PrepareFormModelAsync(CurrentUserId, model));

        try
        {
            await _transactionService.CreateAsync(CurrentUserId, model);
            Success("Expense was created successfully.");
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await _transactionService.PrepareFormModelAsync(CurrentUserId, model));
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _transactionService.GetFormModelAsync(id, CurrentUserId);
        if (model == null || model.Type != TransactionType.Expense) return NotFound();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TransactionFormViewModel model)
    {
        model.Type = TransactionType.Expense;
        if (!ModelState.IsValid) return View(await _transactionService.PrepareFormModelAsync(CurrentUserId, model));
        await _transactionService.UpdateAsync(CurrentUserId, model);
        Success("Expense was updated successfully.");
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await _transactionService.GetByIdAsync(id, CurrentUserId);
        return item == null || item.Type != TransactionType.Expense ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _transactionService.DeleteAsync(id, CurrentUserId);
        Success("Expense was deleted successfully.");
        return RedirectToAction(nameof(Index));
    }
}
