using PersonalFinanceDashboard.Models;
using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceDashboard.ViewModels.Categories;

public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public TransactionType Type { get; set; } = TransactionType.Expense;
}
