using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize]
public sealed class ReportController : Controller
{
    private readonly IReportService _reports;

    public ReportController(IReportService reports)
    {
        _reports = reports;
    }

    public async Task<IActionResult> Statistics(DateTime? fromDate, DateTime? toDate, int withinDays = 30)
    {
        return View(new ReportStatisticsViewModel
        {
            FromDate = fromDate,
            ToDate = toDate,
            WithinDays = withinDays,
            Utilization = await _reports.VoyageUtilizationAsync(fromDate),
            Incidents = await _reports.IncidentSummaryAsync(fromDate),
            MaintenanceCosts = await _reports.MaintenanceCostsAsync(),
            CrewAvailability = await _reports.CrewAvailabilityAsync(
                (fromDate ?? DateTime.UtcNow.Date).Date,
                (toDate ?? DateTime.UtcNow.Date.AddMonths(3)).Date),
            ExpiringCertificates = await _reports.ExpiringCertificatesAsync(withinDays),
        });
    }

    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Managerial(DateTime? fromDate, DateTime? toDate, DateTime? asOfDate)
    {
        return View(new ReportManagerialViewModel
        {
            FromDate = fromDate,
            ToDate = toDate,
            AsOfDate = asOfDate,
            RevenueByRoute = await _reports.RevenueByRouteAsync(fromDate, toDate),
            OverdueInvoices = await _reports.OverdueInvoicesAsync(asOfDate),
            Profitability = await _reports.VoyageProfitabilityAsync(fromDate, toDate),
            ClaimSummary = await _reports.ClaimSummaryAsync(),
        });
    }
}
