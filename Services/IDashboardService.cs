using PersonalFinanceDashboard.ViewModels.Dashboard;

namespace PersonalFinanceDashboard.Services;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardAsync(string userId);
}
