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

    public async Task<IActionResult> Statistics(DateTime? fromDate)
    {
        return View(new ReportStatisticsViewModel
        {
            FromDate = fromDate,
            Utilization = await _reports.VoyageUtilizationAsync(fromDate),
            Incidents = await _reports.IncidentSummaryAsync(fromDate),
            MaintenanceCosts = await _reports.MaintenanceCostsAsync(),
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
        });
    }
}
