using Microsoft.EntityFrameworkCore;
using PersonalFinanceDashboard.Data;
using PersonalFinanceDashboard.Models;
using PersonalFinanceDashboard.ViewModels.Dashboard;

namespace PersonalFinanceDashboard.Services;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _context;

    public DashboardService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardViewModel> GetDashboardAsync(string userId)
    {
        var transactions = await _context.Transactions
            .Include(t => t.Category)
            .Where(t => t.UserId == userId)
            .ToListAsync();

        var goals = await _context.SavingsGoals
            .Where(g => g.UserId == userId)
            .OrderBy(g => g.Deadline)
            .ToListAsync();

        var now = DateTime.Today;
        var monthStart = new DateTime(now.Year, now.Month, 1);
        var nextMonth = monthStart.AddMonths(1);

        var topExpense = transactions
            .Where(t => t.Type == TransactionType.Expense)
            .GroupBy(t => t.Category!.Name)
            .Select(g => new { Category = g.Key, Amount = g.Sum(t => t.Amount) })
            .OrderByDescending(g => g.Amount)
            .FirstOrDefault();

        var totalIncome = transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
        var totalExpense = transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
        var thisMonthIncome = transactions.Where(t => t.Type == TransactionType.Income && t.Date >= monthStart && t.Date < nextMonth).Sum(t => t.Amount);
        var thisMonthExpense = transactions.Where(t => t.Type == TransactionType.Expense && t.Date >= monthStart && t.Date < nextMonth).Sum(t => t.Amount);

        return new DashboardViewModel
        {
            TotalIncome = totalIncome,
            TotalExpense = totalExpense,
            TransactionCount = transactions.Count,
            TopExpenseCategory = topExpense?.Category ?? "No expenses yet",
            TopExpenseAmount = topExpense?.Amount ?? 0,
            ThisMonthIncome = thisMonthIncome,
            ThisMonthExpense = thisMonthExpense,
            SavingsRate = thisMonthIncome <= 0 ? 0 : Math.Round((thisMonthIncome - thisMonthExpense) / thisMonthIncome * 100, 2),
            SavingsProgressAverage = goals.Count == 0 ? 0 : Math.Round((decimal)goals.Average(g => (double)g.ProgressPercent), 2),
            RecentTransactions = transactions.OrderByDescending(t => t.Date).ThenByDescending(t => t.CreatedAt).Take(6).ToList(),
            SavingsGoals = goals.Take(4).Select(g => new SavingsGoalDashboardItem
            {
                Id = g.Id,
                Title = g.Title,
                TargetAmount = g.TargetAmount,
                CurrentAmount = g.CurrentAmount,
                ProgressPercent = g.ProgressPercent
            }).ToList()
        };
    }
}
