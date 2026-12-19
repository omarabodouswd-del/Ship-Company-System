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

    public async Task<List<VoyageProfitabilityRow>> VoyageProfitabilityAsync(DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default)
    {
        var revenues = await (
            from b in _db.Bookings.AsNoTracking()
            join i in _db.Invoices.AsNoTracking() on b.BookingId equals i.BookingId
            where i.Status != "Cancelled"
            group i by b.VoyageId into g
            select new { VoyageId = g.Key, Revenue = g.Sum(x => x.TotalAmount) }
            ).ToListAsync(cancellationToken);

        var maintenances = await _db.Maintenances.AsNoTracking().Where(m => m.Status != "Cancelled").ToListAsync(cancellationToken);
        var voyageCounts = await (
            from v in _db.Voyages.AsNoTracking()
            where v.Status != "Cancelled"
            group v by v.VesselId into g
            select new { VesselId = g.Key, Count = g.Count() }
            ).ToListAsync(cancellationToken);

        var query =
            from v in _db.Voyages.AsNoTracking()
            join ve in _db.Vessels.AsNoTracking() on v.VesselId equals ve.VesselId
            join r in _db.Routes.AsNoTracking() on v.RouteId equals r.RouteId
            where (fromDate == null || v.DepartureDate >= fromDate)
                && (toDate == null || v.DepartureDate <= toDate)
            select new { v.VoyageCode, VesselName = ve.Name, RouteName = r.Name, v.DepartureDate, v.Status, v.VesselId, v.VoyageId };

        return (await query.ToListAsync(cancellationToken))
            .Select(v =>
            {
                var revenue = revenues.FirstOrDefault(x => x.VoyageId == v.VoyageId)?.Revenue ?? 0m;
                var voyageCount = voyageCounts.FirstOrDefault(x => x.VesselId == v.VesselId)?.Count ?? 0;
                var allocated = voyageCount == 0
                    ? 0m
                    : Math.Round(maintenances.Where(m => m.VesselId == v.VesselId).Sum(m => m.Cost) / voyageCount, 2);
                var profit = revenue - allocated;
                return new VoyageProfitabilityRow
                {
                    VoyageCode = v.VoyageCode,
                    VesselName = v.VesselName,
                    RouteName = v.RouteName,
                    DepartureDate = v.DepartureDate,
                    Status = v.Status,
                    Revenue = revenue,
                    AllocatedMaintenanceCost = allocated,
                    Profit = profit,
                    MarginPercent = revenue == 0 ? null : (decimal?)Math.Round(profit / revenue * 100m, 2),
                };
            })
            .OrderByDescending(r => r.Profit)
            .ToList();
    }

    public async Task<List<ClaimSummaryRow>> ClaimSummaryAsync(CancellationToken cancellationToken = default)
    {
        var claims = await _db.CargoClaims.AsNoTracking().ToListAsync(cancellationToken);
        return claims
            .GroupBy(c => c.Status)
            .Select(g => new ClaimSummaryRow
            {
                Status = g.Key,
                ClaimCount = g.Count(),
                TotalClaimAmount = g.Sum(c => c.ClaimAmount),
                ResolvedCount = g.Count(c => c.ResolutionDate != null),
            })
            .OrderByDescending(r => r.ClaimCount)
            .ToList();
    }

    public async Task<List<CrewAvailabilityRow>> CrewAvailabilityAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        var assignments = await _db.VoyageAssignments.AsNoTracking().ToListAsync(cancellationToken);
        var crews = await _db.CrewMembers.AsNoTracking().ToListAsync(cancellationToken);
        return crews
            .Select(c =>
            {
                var count = assignments.Count(a => a.CrewMemberId == c.CrewMemberId && a.AssignmentStart <= toDate && a.AssignmentEnd >= fromDate);
                return new CrewAvailabilityRow
                {
                    FullName = c.FullName,
                    Position = c.Position,
                    Nationality = c.Nationality,
                    Status = c.Status,
                    AssignmentCountInPeriod = count,
                    IsAvailableInPeriod = count == 0,
                };
            })
            .OrderByDescending(r => r.IsAvailableInPeriod)
            .ThenBy(r => r.Position)
            .ThenBy(r => r.FullName)
            .ToList();
    }

    public async Task<List<ExpiringCertificateRow>> ExpiringCertificatesAsync(int withinDays, CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;
        var crewCerts = await (
            from cc in _db.CrewCertifications.AsNoTracking()
            join c in _db.CrewMembers.AsNoTracking() on cc.CrewMemberId equals c.CrewMemberId
            select new ExpiringCertificateRow
            {
                OwnerKind = "Crew",
                OwnerName = c.FullName,
                CertificateName = cc.CertificationName,
                CertificateCode = cc.CertificationCode,
                IssuingAuthority = cc.IssuingAuthority,
                IssueDate = cc.IssueDate,
                ExpiryDate = cc.ExpiryDate,
            }
            ).ToListAsync(cancellationToken);
        var vesselCerts = await (
            from vc in _db.VesselCertificates.AsNoTracking()
            join v in _db.Vessels.AsNoTracking() on vc.VesselId equals v.VesselId
            select new ExpiringCertificateRow
            {
                OwnerKind = "Vessel",
                OwnerName = v.Name,
                CertificateName = vc.CertificateName,
                CertificateCode = vc.CertificateCode,
                IssuingAuthority = vc.IssuingAuthority,
                IssueDate = vc.IssueDate,
                ExpiryDate = vc.ExpiryDate,
            }
            ).ToListAsync(cancellationToken);

        return crewCerts.Concat(vesselCerts)
            .Select(r =>
            {
                r.DaysToExpiry = (r.ExpiryDate.Date - today).Days;
                return r;
            })
            .Where(r => r.DaysToExpiry <= withinDays)
            .OrderBy(r => r.ExpiryDate)
            .ToList();
    }
}
