using ShipCompany.Application.Models;

namespace ShipCompany.Application.Services;

public interface IReportService
{
    Task<List<VoyageUtilizationRow>> VoyageUtilizationAsync(DateTime? fromDate, CancellationToken cancellationToken = default);
    Task<List<RevenueByRouteRow>> RevenueByRouteAsync(DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default);
    Task<List<OverdueInvoiceRow>> OverdueInvoicesAsync(DateTime? asOfDate, CancellationToken cancellationToken = default);
    Task<List<MaintenanceCostRow>> MaintenanceCostsAsync(CancellationToken cancellationToken = default);
    Task<List<IncidentSummaryRow>> IncidentSummaryAsync(DateTime? fromDate, CancellationToken cancellationToken = default);
    Task<List<VoyageProfitabilityRow>> VoyageProfitabilityAsync(DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default);
    Task<List<ClaimSummaryRow>> ClaimSummaryAsync(CancellationToken cancellationToken = default);
    Task<List<CrewAvailabilityRow>> CrewAvailabilityAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    Task<List<ExpiringCertificateRow>> ExpiringCertificatesAsync(int withinDays, CancellationToken cancellationToken = default);
}
