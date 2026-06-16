using PersonalFinanceDashboard.Models;
using PersonalFinanceDashboard.ViewModels.SavingsGoals;

namespace PersonalFinanceDashboard.Services;

public interface ISavingsGoalService
{
    Task<List<SavingsGoal>> GetAllAsync(string userId);
    Task<SavingsGoal?> GetByIdAsync(int id, string userId);
    Task<SavingsGoalFormViewModel?> GetFormModelAsync(int id, string userId);
    Task CreateAsync(string userId, SavingsGoalFormViewModel model);
    Task UpdateAsync(string userId, SavingsGoalFormViewModel model);
    Task DeleteAsync(int id, string userId);
    Task AddAmountAsync(string userId, AddSavingsAmountViewModel model);
}
