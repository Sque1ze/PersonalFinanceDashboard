using Microsoft.AspNetCore.Mvc.Rendering;
using PersonalFinanceDashboard.Models;
using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceDashboard.ViewModels.Transactions;

public class TransactionFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Range(0.01, 999999999)]
    public decimal Amount { get; set; }

    [Required]
    public TransactionType Type { get; set; } = TransactionType.Income;

    [Required]
    public int CategoryId { get; set; }

    [DataType(DataType.Date)]
    public DateTime Date { get; set; } = DateTime.Today;

    [StringLength(500)]
    public string? Description { get; set; }

    public List<SelectListItem> Categories { get; set; } = new();
}
