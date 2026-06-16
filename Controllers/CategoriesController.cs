using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceDashboard.Models;
using PersonalFinanceDashboard.Services;
using PersonalFinanceDashboard.ViewModels.Categories;

namespace PersonalFinanceDashboard.Controllers;

[Authorize]
public class CategoriesController : BaseController
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index(TransactionType? type = null)
    {
        ViewBag.Type = type;
        return View(await _categoryService.GetAllAsync(CurrentUserId, type));
    }

    public IActionResult Create(TransactionType type = TransactionType.Expense)
    {
        return View(new CategoryFormViewModel { Type = type });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            await _categoryService.CreateAsync(CurrentUserId, model);
            Success("Category was created successfully.");
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await _categoryService.GetByIdAsync(id, CurrentUserId);
        if (category == null) return NotFound();

        return View(new CategoryFormViewModel { Id = category.Id, Name = category.Name, Type = category.Type });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            await _categoryService.UpdateAsync(CurrentUserId, model);
            Success("Category was updated successfully.");
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var category = await _categoryService.GetByIdAsync(id, CurrentUserId);
        return category == null ? NotFound() : View(category);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _categoryService.DeleteAsync(id, CurrentUserId);
            Success("Category was deleted successfully.");
        }
        catch (InvalidOperationException ex)
        {
            Error(ex.Message);
        }
        return RedirectToAction(nameof(Index));
    }
}
