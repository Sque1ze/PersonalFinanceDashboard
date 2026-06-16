using Microsoft.EntityFrameworkCore;
using PersonalFinanceDashboard.Data;
using PersonalFinanceDashboard.Models;
using PersonalFinanceDashboard.ViewModels.Analytics;

namespace PersonalFinanceDashboard.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly ApplicationDbContext _context;

    public AnalyticsService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<AnalyticsViewModel> GetAnalyticsAsync(string userId, DateTime? fromDate, DateTime? toDate)
    {
        var query = _context.Transactions
            .Include(t => t.Category)
            .Where(t => t.UserId == userId);

        var start = fromDate?.Date ?? DateTime.Today.AddMonths(-11).AddDays(-DateTime.Today.Day + 1);
        var end = toDate.HasValue ? toDate.Value.Date.AddDays(1) : DateTime.Today.AddDays(1);
        query = query.Where(t => t.Date >= start && t.Date < end);

        var transactions = await query.OrderBy(t => t.Date).ToListAsync();

        var expenseByCategory = transactions
            .Where(t => t.Type == TransactionType.Expense)
            .GroupBy(t => t.Category!.Name)
            .Select(g => new { Label = g.Key, Amount = g.Sum(t => t.Amount) })
            .OrderByDescending(x => x.Amount)
            .ToList();

        var months = Enumerable.Range(0, 12)
            .Select(i => new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-11 + i))
            .ToList();

        var monthlyIncome = new List<decimal>();
        var monthlyExpense = new List<decimal>();
        foreach (var month in months)
        {
            var next = month.AddMonths(1);
            monthlyIncome.Add(transactions.Where(t => t.Type == TransactionType.Income && t.Date >= month && t.Date < next).Sum(t => t.Amount));
            monthlyExpense.Add(transactions.Where(t => t.Type == TransactionType.Expense && t.Date >= month && t.Date < next).Sum(t => t.Amount));
        }

        var balanceLabels = new List<string>();
        var balanceValues = new List<decimal>();
        decimal runningBalance = 0;

        foreach (var dayGroup in transactions.GroupBy(t => t.Date.Date).OrderBy(g => g.Key))
        {
            runningBalance += dayGroup.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
            runningBalance -= dayGroup.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
            balanceLabels.Add(dayGroup.Key.ToString("dd.MM"));
            balanceValues.Add(runningBalance);
        }

        var daysInPeriod = Math.Max(1, (end - start).Days);
        var periodIncome = transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
        var periodExpense = transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

        return new AnalyticsViewModel
        {
            FromDate = fromDate,
            ToDate = toDate,
            PeriodIncome = periodIncome,
            PeriodExpense = periodExpense,
            AverageDailyExpense = Math.Round(periodExpense / daysInPeriod, 2),
            ExpenseCategoryLabels = expenseByCategory.Select(x => x.Label).ToList(),
            ExpenseCategoryValues = expenseByCategory.Select(x => x.Amount).ToList(),
            MonthlyLabels = months.Select(m => m.ToString("MMM yyyy")).ToList(),
            MonthlyIncomeValues = monthlyIncome,
            MonthlyExpenseValues = monthlyExpense,
            BalanceLabels = balanceLabels,
            BalanceValues = balanceValues
        };
    }
}
