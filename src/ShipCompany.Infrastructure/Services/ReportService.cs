using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public sealed class ReportService : IReportService
{
    private readonly ShipCompanyDbContext _db;

    public ReportService(ShipCompanyDbContext db)
    {
        _db = db;
    }

    public async Task<List<VoyageUtilizationRow>> VoyageUtilizationAsync(DateTime? fromDate, CancellationToken cancellationToken = default)
    {
        var loads = await (
            from s in _db.Shipments.AsNoTracking()
            group s by s.VoyageId into g
            select new { VoyageId = g.Key, LoadTons = g.Sum(x => x.WeightTons) }
            ).ToListAsync(cancellationToken);

        var query =
            from v in _db.Voyages.AsNoTracking()
            join ve in _db.Vessels.AsNoTracking() on v.VesselId equals ve.VesselId
            join r in _db.Routes.AsNoTracking() on v.RouteId equals r.RouteId
            where fromDate == null || v.DepartureDate >= fromDate
            select new { v.VoyageCode, VesselName = ve.Name, RouteName = r.Name, v.DepartureDate, v.ArrivalDate, v.Status, ve.CapacityTons, v.VoyageId };

        var rows = (await query.ToListAsync(cancellationToken))
            .Select(v =>
            {
                var load = loads.FirstOrDefault(l => l.VoyageId == v.VoyageId)?.LoadTons ?? 0m;
                return new VoyageUtilizationRow
                {
                    VoyageCode = v.VoyageCode,
                    VesselName = v.VesselName,
                    RouteName = v.RouteName,
                    DepartureDate = v.DepartureDate,
                    ArrivalDate = v.ArrivalDate,
                    Status = v.Status,
                    CapacityTons = v.CapacityTons,
                    LoadTons = load,
                    UtilizationPercent = v.CapacityTons == 0 ? 0m : Math.Round(load / v.CapacityTons * 100m, 2),
                };
            })
            .OrderByDescending(r => r.UtilizationPercent)
            .ToList();
        return rows;
    }

    public async Task<List<RevenueByRouteRow>> RevenueByRouteAsync(DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default)
    {
        var query =
            from i in _db.Invoices.AsNoTracking()
            join b in _db.Bookings.AsNoTracking() on i.BookingId equals b.BookingId
            join v in _db.Voyages.AsNoTracking() on b.VoyageId equals v.VoyageId
            join r in _db.Routes.AsNoTracking() on v.RouteId equals r.RouteId
            where i.Status != "Cancelled"
                && (fromDate == null || i.IssueDate >= fromDate)
                && (toDate == null || i.IssueDate <= toDate)
            group i by new { r.Name, i.IssueDate.Year, i.IssueDate.Month, i.Currency } into g
            orderby g.Key.Name, g.Key.Year, g.Key.Month
            select new RevenueByRouteRow
            {
                RouteName = g.Key.Name,
                ReportYear = g.Key.Year,
                ReportMonth = g.Key.Month,
                Currency = g.Key.Currency,
                RevenueAmount = g.Sum(x => x.TotalAmount),
                CollectedAmount = g.Sum(x => x.PaidAmount),
                InvoiceCount = g.Count(),
            };

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<List<OverdueInvoiceRow>> OverdueInvoicesAsync(DateTime? asOfDate, CancellationToken cancellationToken = default)
    {
        var asOf = (asOfDate ?? DateTime.UtcNow).Date;
        var query =
            from i in _db.Invoices.AsNoTracking()
            join b in _db.Bookings.AsNoTracking() on i.BookingId equals b.BookingId
            join cu in _db.Customers.AsNoTracking() on b.CustomerId equals cu.UserId
            where i.DueDate < asOf && i.TotalAmount - i.PaidAmount > 0 && i.Status != "Cancelled"
            orderby i.DueDate
            select new OverdueInvoiceRow
            {
                InvoiceCode = i.InvoiceCode,
                CompanyName = cu.CompanyName,
                BookingCode = b.BookingCode,
                IssueDate = i.IssueDate,
                DueDate = i.DueDate,
                Currency = i.Currency,
                TotalAmount = i.TotalAmount,
                PaidAmount = i.PaidAmount,
                OutstandingAmount = i.TotalAmount - i.PaidAmount,
                Status = i.Status,
            };

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<List<MaintenanceCostRow>> MaintenanceCostsAsync(CancellationToken cancellationToken = default)
    {
        var records = await _db.Maintenances.AsNoTracking().Where(m => m.Status != "Cancelled").ToListAsync(cancellationToken);
        var query =
            from ve in _db.Vessels.AsNoTracking()
            join vt in _db.VesselTypes.AsNoTracking() on ve.VesselTypeId equals vt.VesselTypeId
            orderby ve.Name
            select new { ve.Name, VesselType = vt.Name, ve.VesselId };

        return (await query.ToListAsync(cancellationToken))
            .Select(v =>
            {
                var own = records.Where(m => m.VesselId == v.VesselId).ToList();
                return new MaintenanceCostRow
                {
                    VesselName = v.Name,
                    VesselType = v.VesselType,
                    MaintenanceCount = own.Count(),
                    TotalCost = own.Sum(m => m.Cost),
                    InProgressCost = own.Where(m => m.Status == "InProgress").Sum(m => m.Cost),
                    InProgressCount = own.Count(m => m.Status == "InProgress"),
                    ScheduledCount = own.Count(m => m.Status == "Scheduled"),
                };
            })
            .OrderByDescending(r => r.TotalCost)
            .ToList();
    }

    public async Task<List<IncidentSummaryRow>> IncidentSummaryAsync(DateTime? fromDate, CancellationToken cancellationToken = default)
    {
        var query =
            from i in _db.Incidents.AsNoTracking()
            join ve in _db.Vessels.AsNoTracking() on i.VesselId equals ve.VesselId
            join po in _db.Ports.AsNoTracking() on ve.HomePortId equals po.PortId
            where fromDate == null || i.IncidentDate >= fromDate
            group i by new { po.Name, i.Severity, i.IncidentType } into g
            orderby g.Key.Name, g.Count() descending
            select new IncidentSummaryRow
            {
                HomePort = g.Key.Name,
                Severity = g.Key.Severity,
                IncidentType = g.Key.IncidentType,
                IncidentCount = g.Count(),
                ResolvedCount = g.Count(x => x.IsResolved),
            };

        return await query.ToListAsync(cancellationToken);
    }
}
