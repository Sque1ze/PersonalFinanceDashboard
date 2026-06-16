using PersonalFinanceDashboard.ViewModels.Analytics;

namespace PersonalFinanceDashboard.Services;

public interface IAnalyticsService
{
    Task<AnalyticsViewModel> GetAnalyticsAsync(string userId, DateTime? fromDate, DateTime? toDate);
}
