using Microsoft.AspNetCore.Mvc.Rendering;
using PersonalFinanceDashboard.Models;
using PersonalFinanceDashboard.ViewModels.Categories;

namespace PersonalFinanceDashboard.Services;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync(string userId, TransactionType? type = null);
    Task<Category?> GetByIdAsync(int id, string userId);
    Task CreateAsync(string userId, CategoryFormViewModel model);
    Task UpdateAsync(string userId, CategoryFormViewModel model);
    Task DeleteAsync(int id, string userId);
    Task EnsureDefaultCategoriesAsync(string userId);
    Task<List<SelectListItem>> GetSelectListAsync(string userId, TransactionType? type = null, int? selectedId = null);
}
