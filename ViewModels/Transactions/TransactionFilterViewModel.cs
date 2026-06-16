using Microsoft.AspNetCore.Mvc.Rendering;
using PersonalFinanceDashboard.Models;

namespace PersonalFinanceDashboard.ViewModels.Transactions;

public class TransactionFilterViewModel
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int? Month { get; set; }
    public int? Year { get; set; }
    public int? CategoryId { get; set; }
    public TransactionType? Type { get; set; }

    public List<Transaction> Transactions { get; set; } = new();
    public List<SelectListItem> Categories { get; set; } = new();

    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Balance => TotalIncome - TotalExpense;
}
