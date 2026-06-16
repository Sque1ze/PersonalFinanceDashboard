using PersonalFinanceDashboard.Models;

namespace PersonalFinanceDashboard.ViewModels.Dashboard;

public class DashboardViewModel
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Balance => TotalIncome - TotalExpense;
    public int TransactionCount { get; set; }
    public string TopExpenseCategory { get; set; } = "No expenses yet";
    public decimal TopExpenseAmount { get; set; }
    public decimal SavingsProgressAverage { get; set; }
    public decimal ThisMonthIncome { get; set; }
    public decimal ThisMonthExpense { get; set; }
    public decimal SavingsRate { get; set; }

    public List<Transaction> RecentTransactions { get; set; } = new();
    public List<SavingsGoalDashboardItem> SavingsGoals { get; set; } = new();
}

public class SavingsGoalDashboardItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public decimal CurrentAmount { get; set; }
    public decimal ProgressPercent { get; set; }
}
