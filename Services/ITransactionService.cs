using PersonalFinanceDashboard.Models;
using PersonalFinanceDashboard.ViewModels.Transactions;

namespace PersonalFinanceDashboard.Services;

public interface ITransactionService
{
    Task<TransactionFilterViewModel> GetFilteredAsync(string userId, TransactionFilterViewModel filter);
    Task<Transaction?> GetByIdAsync(int id, string userId);
    Task<TransactionFormViewModel?> GetFormModelAsync(int id, string userId);
    Task<TransactionFormViewModel> PrepareFormModelAsync(string userId, TransactionFormViewModel model);
    Task CreateAsync(string userId, TransactionFormViewModel model);
    Task UpdateAsync(string userId, TransactionFormViewModel model);
    Task DeleteAsync(int id, string userId);
}
