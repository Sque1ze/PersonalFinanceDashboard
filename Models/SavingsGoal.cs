using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonalFinanceDashboard.Models;

public class SavingsGoal
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Goal title is required")]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Range(1, 999999999, ErrorMessage = "Target amount must be greater than zero")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TargetAmount { get; set; }

    [Range(0, 999999999, ErrorMessage = "Current amount cannot be negative")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal CurrentAmount { get; set; }

    [DataType(DataType.Date)]
    public DateTime? Deadline { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser? User { get; set; }

    public decimal ProgressPercent => TargetAmount <= 0 ? 0 : Math.Min(100, Math.Round(CurrentAmount / TargetAmount * 100, 2));
}
