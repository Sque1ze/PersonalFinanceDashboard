namespace PersonalFinanceDashboard.ViewModels.Analytics;

public class AnalyticsViewModel
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public decimal PeriodIncome { get; set; }
    public decimal PeriodExpense { get; set; }
    public decimal PeriodBalance => PeriodIncome - PeriodExpense;
    public decimal AverageDailyExpense { get; set; }

    public List<string> ExpenseCategoryLabels { get; set; } = new();
    public List<decimal> ExpenseCategoryValues { get; set; } = new();

    public List<string> MonthlyLabels { get; set; } = new();
    public List<decimal> MonthlyIncomeValues { get; set; } = new();
    public List<decimal> MonthlyExpenseValues { get; set; } = new();

    public List<string> BalanceLabels { get; set; } = new();
    public List<decimal> BalanceValues { get; set; } = new();
}
