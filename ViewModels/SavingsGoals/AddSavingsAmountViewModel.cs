using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceDashboard.ViewModels.SavingsGoals;

public class AddSavingsAmountViewModel
{
    public int GoalId { get; set; }

    [Range(0.01, 999999999)]
    public decimal Amount { get; set; }
}
