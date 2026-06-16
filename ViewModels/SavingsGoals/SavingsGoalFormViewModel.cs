using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceDashboard.ViewModels.SavingsGoals;

public class SavingsGoalFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Range(1, 999999999)]
    public decimal TargetAmount { get; set; }

    [Range(0, 999999999)]
    public decimal CurrentAmount { get; set; }

    [DataType(DataType.Date)]
    public DateTime? Deadline { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }
}
