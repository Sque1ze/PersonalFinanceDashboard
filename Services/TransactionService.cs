using Microsoft.EntityFrameworkCore;
using PersonalFinanceDashboard.Data;
using PersonalFinanceDashboard.Models;
using PersonalFinanceDashboard.ViewModels.Transactions;

namespace PersonalFinanceDashboard.Services;

public class TransactionService : ITransactionService
{
    private readonly ApplicationDbContext _context;
    private readonly ICategoryService _categoryService;

    public TransactionService(ApplicationDbContext context, ICategoryService categoryService)
    {
        _context = context;
        _categoryService = categoryService;
    }

    public async Task<TransactionFilterViewModel> GetFilteredAsync(string userId, TransactionFilterViewModel filter)
    {
        var query = _context.Transactions
            .Include(t => t.Category)
            .Where(t => t.UserId == userId);

        if (filter.Type.HasValue)
        {
            query = query.Where(t => t.Type == filter.Type.Value);
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == filter.CategoryId.Value);
        }

        if (filter.Month.HasValue && filter.Year.HasValue)
        {
            var start = new DateTime(filter.Year.Value, filter.Month.Value, 1);
            var end = start.AddMonths(1);
            query = query.Where(t => t.Date >= start && t.Date < end);
        }
        else
        {
            if (filter.FromDate.HasValue)
            {
                query = query.Where(t => t.Date >= filter.FromDate.Value.Date);
            }
            if (filter.ToDate.HasValue)
            {
                var toDate = filter.ToDate.Value.Date.AddDays(1);
                query = query.Where(t => t.Date < toDate);
            }
        }

        var transactions = await query
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync();

        filter.Transactions = transactions;
        filter.TotalIncome = transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
        filter.TotalExpense = transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
        filter.Categories = await _categoryService.GetSelectListAsync(userId, filter.Type, filter.CategoryId);
        return filter;
    }

    public async Task<Transaction?> GetByIdAsync(int id, string userId)
    {
        return await _context.Transactions
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    }

    public async Task<TransactionFormViewModel?> GetFormModelAsync(int id, string userId)
    {
        var transaction = await GetByIdAsync(id, userId);
        if (transaction == null) return null;

        return await PrepareFormModelAsync(userId, new TransactionFormViewModel
        {
            Id = transaction.Id,
            Title = transaction.Title,
            Amount = transaction.Amount,
            Type = transaction.Type,
            CategoryId = transaction.CategoryId,
            Date = transaction.Date,
            Description = transaction.Description
        });
    }

    public async Task<TransactionFormViewModel> PrepareFormModelAsync(string userId, TransactionFormViewModel model)
    {
        model.Categories = await _categoryService.GetSelectListAsync(userId, model.Type, model.CategoryId == 0 ? null : model.CategoryId);
        return model;
    }

    public async Task CreateAsync(string userId, TransactionFormViewModel model)
    {
        await ValidateCategoryOwnershipAsync(model.CategoryId, userId, model.Type);

        _context.Transactions.Add(new Transaction
        {
            UserId = userId,
            Title = model.Title.Trim(),
            Amount = model.Amount,
            Type = model.Type,
            CategoryId = model.CategoryId,
            Date = model.Date.Date,
            Description = model.Description,
            CreatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(string userId, TransactionFormViewModel model)
    {
        var transaction = await GetByIdAsync(model.Id, userId) ?? throw new InvalidOperationException("Transaction not found.");
        await ValidateCategoryOwnershipAsync(model.CategoryId, userId, model.Type);

        transaction.Title = model.Title.Trim();
        transaction.Amount = model.Amount;
        transaction.Type = model.Type;
        transaction.CategoryId = model.CategoryId;
        transaction.Date = model.Date.Date;
        transaction.Description = model.Description;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var transaction = await GetByIdAsync(id, userId) ?? throw new InvalidOperationException("Transaction not found.");
        _context.Transactions.Remove(transaction);
        await _context.SaveChangesAsync();
    }

    private async Task ValidateCategoryOwnershipAsync(int categoryId, string userId, TransactionType type)
    {
        var valid = await _context.Categories.AnyAsync(c => c.Id == categoryId && c.UserId == userId && c.Type == type);
        if (!valid)
        {
            throw new InvalidOperationException("Selected category is not valid for this user and transaction type.");
        }
    }
}
