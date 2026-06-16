using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceDashboard.Services;

namespace PersonalFinanceDashboard.Controllers;

[Authorize]
public class AnalyticsController : BaseController
{
    private readonly IAnalyticsService _analyticsService;

    public AnalyticsController(IAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    public async Task<IActionResult> Index(DateTime? fromDate, DateTime? toDate)
    {
        var model = await _analyticsService.GetAnalyticsAsync(CurrentUserId, fromDate, toDate);
        return View(model);
    }
}
