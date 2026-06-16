using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceDashboard.Data;
using PersonalFinanceDashboard.Models;
using PersonalFinanceDashboard.ViewModels.Categories;

namespace PersonalFinanceDashboard.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;

    public CategoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Category>> GetAllAsync(string userId, TransactionType? type = null)
    {
        var query = _context.Categories.Where(c => c.UserId == userId);
        if (type.HasValue)
        {
            query = query.Where(c => c.Type == type.Value);
        }

        return await query.OrderBy(c => c.Type).ThenBy(c => c.Name).ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id, string userId)
    {
        return await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
    }

    public async Task CreateAsync(string userId, CategoryFormViewModel model)
    {
        var exists = await _context.Categories.AnyAsync(c => c.UserId == userId && c.Name == model.Name && c.Type == model.Type);
        if (exists)
        {
            throw new InvalidOperationException("Category with this name already exists.");
        }

        _context.Categories.Add(new Category
        {
            UserId = userId,
            Name = model.Name.Trim(),
            Type = model.Type
        });
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(string userId, CategoryFormViewModel model)
    {
        var category = await GetByIdAsync(model.Id, userId) ?? throw new InvalidOperationException("Category not found.");
        var exists = await _context.Categories.AnyAsync(c => c.UserId == userId && c.Id != model.Id && c.Name == model.Name && c.Type == model.Type);
        if (exists)
        {
            throw new InvalidOperationException("Category with this name already exists.");
        }

        category.Name = model.Name.Trim();
        category.Type = model.Type;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var category = await GetByIdAsync(id, userId) ?? throw new InvalidOperationException("Category not found.");
        var hasTransactions = await _context.Transactions.AnyAsync(t => t.CategoryId == id && t.UserId == userId);
        if (hasTransactions)
        {
            throw new InvalidOperationException("This category is used by transactions and cannot be deleted.");
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
    }

    public async Task EnsureDefaultCategoriesAsync(string userId)
    {
        var incomeCategories = new[] { "Зарплата", "Фріланс", "Подарунки", "Інвестиції", "Інше" };
        var expenseCategories = new[] { "Їжа", "Транспорт", "Комунальні послуги", "Розваги", "Навчання", "Здоров’я", "Покупки", "Інше" };

        await AddMissingCategoriesAsync(userId, incomeCategories, TransactionType.Income);
        await AddMissingCategoriesAsync(userId, expenseCategories, TransactionType.Expense);
        await _context.SaveChangesAsync();
    }

    public async Task<List<SelectListItem>> GetSelectListAsync(string userId, TransactionType? type = null, int? selectedId = null)
    {
        var categories = await GetAllAsync(userId, type);
        return categories.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name,
            Selected = selectedId.HasValue && selectedId.Value == c.Id
        }).ToList();
    }

    private async Task AddMissingCategoriesAsync(string userId, IEnumerable<string> names, TransactionType type)
    {
        foreach (var name in names)
        {
            var exists = await _context.Categories.AnyAsync(c => c.UserId == userId && c.Name == name && c.Type == type);
            if (!exists)
            {
                _context.Categories.Add(new Category { UserId = userId, Name = name, Type = type });
            }
        }
    }
}
