using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceDashboard.Models;
using PersonalFinanceDashboard.Services;
using PersonalFinanceDashboard.ViewModels.Transactions;

namespace PersonalFinanceDashboard.Controllers;

[Authorize]
public class TransactionsController : BaseController
{
    private readonly ITransactionService _transactionService;
    private readonly ICategoryService _categoryService;

    public TransactionsController(ITransactionService transactionService, ICategoryService categoryService)
    {
        _transactionService = transactionService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index([FromQuery] TransactionFilterViewModel filter)
    {
        var model = await _transactionService.GetFilteredAsync(CurrentUserId, filter);
        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var transaction = await _transactionService.GetByIdAsync(id, CurrentUserId);
        return transaction == null ? NotFound() : View(transaction);
    }

    public async Task<IActionResult> Create(TransactionType type = TransactionType.Income)
    {
        var model = await _transactionService.PrepareFormModelAsync(CurrentUserId, new TransactionFormViewModel { Type = type, Date = DateTime.Today });
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TransactionFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await _transactionService.PrepareFormModelAsync(CurrentUserId, model));
        }

        try
        {
            await _transactionService.CreateAsync(CurrentUserId, model);
            Success("Transaction was created successfully.");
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
        return model == null ? NotFound() : View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TransactionFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await _transactionService.PrepareFormModelAsync(CurrentUserId, model));
        }

        try
        {
            await _transactionService.UpdateAsync(CurrentUserId, model);
            Success("Transaction was updated successfully.");
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await _transactionService.PrepareFormModelAsync(CurrentUserId, model));
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var transaction = await _transactionService.GetByIdAsync(id, CurrentUserId);
        return transaction == null ? NotFound() : View(transaction);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _transactionService.DeleteAsync(id, CurrentUserId);
        Success("Transaction was deleted successfully.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> GetCategoriesByType(TransactionType type)
    {
        var categories = await _categoryService.GetAllAsync(CurrentUserId, type);
        return Json(categories.Select(c => new { id = c.Id, name = c.Name }));
    }
}
