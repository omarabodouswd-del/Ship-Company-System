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
        var query = _db.Voyages.AsNoTracking()
            .Where(v => fromDate == null || v.DepartureDate >= fromDate);
        return await query
            .Join(_db.Vessels, v => v.VesselId, s => s.VesselId, (v, s) => new { v, s })
            .Join(_db.Routes, x => x.v.RouteId, r => r.RouteId, (x, r) => new { x.v, x.s, r })
            .Select(x => new VoyageUtilizationRow(
                x.v.VoyageId,
                x.s.Name,
                x.r.Name,
                x.s.CapacityTons,
                x.s.CapacityVolumeM3,
                _db.Shipments
                    .Where(sh => _db.Bookings.Any(b => b.BookingId == sh.BookingId && b.VoyageId == x.v.VoyageId))
                    .Sum(sh => (decimal?)sh.Weight) ?? 0,
                _db.Shipments
                    .Where(sh => _db.Bookings.Any(b => b.BookingId == sh.BookingId && b.VoyageId == x.v.VoyageId))
                    .Sum(sh => (decimal?)sh.Volume) ?? 0,
                x.s.CapacityTons > 0
                    ? Math.Round((_db.Shipments.Where(sh => _db.Bookings.Any(b => b.BookingId == sh.BookingId && b.VoyageId == x.v.VoyageId)).Sum(sh => (decimal?)sh.Weight) ?? 0) * 100m / x.s.CapacityTons, 2)
                    : 0,
                x.s.CapacityVolumeM3 > 0
                    ? Math.Round((_db.Shipments.Where(sh => _db.Bookings.Any(b => b.BookingId == sh.BookingId && b.VoyageId == x.v.VoyageId)).Sum(sh => (decimal?)sh.Volume) ?? 0) * 100m / x.s.CapacityVolumeM3, 2)
                    : 0))
            .OrderBy(x => x.VoyageId)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<RevenueByRouteRow>> RevenueByRouteAsync(DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default)
    {
        var voyageRoutes = await _db.Voyages.AsNoTracking()
            .Where(v => (fromDate == null || v.DepartureDate >= fromDate) && (toDate == null || v.DepartureDate <= toDate))
            .Join(_db.Routes.AsNoTracking(), v => v.RouteId, r => r.RouteId, (v, r) => new { v.VoyageId, RouteName = r.Name })
            .ToListAsync(cancellationToken);
        var routeByVoyage = voyageRoutes.ToDictionary(x => x.VoyageId, x => x.RouteName);
        var voyageIds = routeByVoyage.Keys.ToList();
        var bookingRows = await _db.Bookings.AsNoTracking()
            .Where(b => voyageIds.Contains(b.VoyageId))
            .Select(b => new { b.BookingId, b.VoyageId })
            .ToListAsync(cancellationToken);
        var routeByBooking = bookingRows.ToDictionary(b => b.BookingId, b => routeByVoyage[b.VoyageId]);
        var bookingIds = routeByBooking.Keys.ToList();
        var invoiceRows = await _db.Invoices.AsNoTracking()
            .Where(i => bookingIds.Contains(i.BookingId))
            .Select(i => new { i.BookingId, i.Amount, i.PaymentStatus })
            .ToListAsync(cancellationToken);

        return routeByVoyage.Values.Distinct()
            .Select(routeName => new RevenueByRouteRow(
                routeName,
                voyageRoutes.Count(x => x.RouteName == routeName),
                bookingRows.Count(b => routeByVoyage[b.VoyageId] == routeName),
                invoiceRows.Where(i => routeByBooking[i.BookingId] == routeName).Sum(i => (decimal?)i.Amount) ?? 0,
                invoiceRows.Where(i => i.PaymentStatus == "Paid" && routeByBooking[i.BookingId] == routeName).Sum(i => (decimal?)i.Amount) ?? 0))
            .OrderBy(x => x.RouteName)
            .ToList();
    }

    public async Task<List<OverdueInvoiceRow>> OverdueInvoicesAsync(DateTime? asOfDate, CancellationToken cancellationToken = default)
    {
        var asOf = (asOfDate ?? DateTime.UtcNow).Date;
        var raw = await _db.Invoices.AsNoTracking()
            .Where(i => i.PaymentStatus != "Paid" && i.DueDate < asOf)
            .Join(_db.Bookings, i => i.BookingId, b => b.BookingId, (i, b) => new { i, b })
            .Join(_db.Customers, x => x.b.CustomerId, c => c.UserId, (x, c) => new { x.i, x.b, c })
            .Join(_db.Users, x => x.c.UserId, u => u.UserId, (x, u) => new { x.i, x.b, u })
            .OrderBy(x => x.i.DueDate)
            .Select(x => new
            {
                x.i.InvoiceId,
                x.i.BookingId,
                CustomerName = x.u.FullName,
                x.i.Amount,
                x.i.IssueDate,
                x.i.DueDate,
                x.i.PaymentStatus
            })
            .ToListAsync(cancellationToken);
        return raw.Select(x => new OverdueInvoiceRow(
            x.InvoiceId,
            x.BookingId,
            x.CustomerName,
            x.Amount,
            x.IssueDate,
            x.DueDate,
            x.PaymentStatus,
            (asOf - x.DueDate).Days)).ToList();
    }

    public async Task<List<MaintenanceCostRow>> MaintenanceCostsAsync(CancellationToken cancellationToken = default)
    {
        return await _db.MaintenanceRecords.AsNoTracking()
            .Join(_db.Vessels, m => m.VesselId, v => v.VesselId, (m, v) => new { m, v })
            .OrderByDescending(x => x.m.Cost)
            .Select(x => new MaintenanceCostRow(
                x.m.MaintenanceId,
                x.v.Name,
                x.m.RequestDate,
                x.m.CompletionDate,
                x.m.Cost,
                x.m.Status))
            .ToListAsync(cancellationToken);
    }

    public async Task<List<IncidentSummaryRow>> IncidentSummaryAsync(DateTime? fromDate, CancellationToken cancellationToken = default)
    {
        return await _db.PortIncidents.AsNoTracking()
            .Where(i => fromDate == null || i.IncidentDate >= fromDate)
            .Join(_db.Ports, i => i.PortId, p => p.PortId, (i, p) => new { i, p })
            .OrderByDescending(x => x.i.IncidentDate)
            .Select(x => new IncidentSummaryRow(
                x.i.IncidentId,
                x.p.Name,
                x.i.IncidentDate,
                x.i.IncidentType,
                x.i.Severity))
            .ToListAsync(cancellationToken);
    }

    public async Task<List<VoyageProfitabilityRow>> VoyageProfitabilityAsync(DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default)
    {
        var voyages = await _db.Voyages.AsNoTracking()
            .Where(v => v.Status != "Cancelled"
                && (fromDate == null || v.DepartureDate >= fromDate)
                && (toDate == null || v.DepartureDate <= toDate))
            .Join(_db.Routes, v => v.RouteId, r => r.RouteId, (v, r) => new { v, r })
            .ToListAsync(cancellationToken);

        var rows = new List<VoyageProfitabilityRow>();
        foreach (var x in voyages)
        {
            var revenue = await _db.Invoices.AsNoTracking()
                .Where(i => _db.Bookings.Any(b => b.BookingId == i.BookingId && b.VoyageId == x.v.VoyageId))
                .SumAsync(i => (decimal?)i.Amount, cancellationToken) ?? 0;
            var bookingCount = await _db.Bookings.AsNoTracking().CountAsync(b => b.VoyageId == x.v.VoyageId, cancellationToken);
            var vesselMaintenance = await _db.MaintenanceRecords.AsNoTracking()
                .Where(m => m.VesselId == x.v.VesselId && m.Status != "Rejected")
                .SumAsync(m => (decimal?)m.Cost, cancellationToken) ?? 0;
            var vesselVoyages = await _db.Voyages.AsNoTracking()
                .CountAsync(v => v.VesselId == x.v.VesselId && v.Status != "Cancelled", cancellationToken);
            var allocated = vesselVoyages > 0 ? Math.Round(vesselMaintenance / vesselVoyages, 2) : 0m;
            rows.Add(new VoyageProfitabilityRow(
                x.v.VoyageId,
                x.r.Name,
                bookingCount,
                revenue,
                allocated,
                revenue > 0 ? revenue - allocated : null));
        }

        return rows;
    }

    public async Task<List<ClaimSummaryRow>> ClaimSummaryAsync(CancellationToken cancellationToken = default)
    {
        var claimCounts = await _db.CargoClaims.AsNoTracking()
            .GroupBy(c => c.Status)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);
        return claimCounts
            .Select(g => new ClaimSummaryRow(g.Key, g.Count))
            .OrderBy(e => e.Status)
            .ToList();
    }

    public async Task<List<CrewAvailabilityRow>> CrewAvailabilityAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return await _db.CrewMembers.AsNoTracking()
            .Select(c => new CrewAvailabilityRow(
                c.CrewMemberId,
                c.FullName,
                c.Position,
                c.Status,
                _db.CrewAssignments.Count(a => a.CrewMemberId == c.CrewMemberId
                    && _db.Voyages.Any(v => v.VoyageId == a.VoyageId && v.DepartureDate >= fromDate && v.DepartureDate <= toDate)),
                _db.CrewAssignments.Where(a => a.CrewMemberId == c.CrewMemberId).Sum(a => (decimal?)a.HoursWorked) ?? 0))
            .OrderBy(x => x.FullName)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ExpiringCertificateRow>> ExpiringCertificatesAsync(int withinDays, CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;
        var cutoff = today.AddDays(withinDays);

        var vesselRaw = await _db.VesselCertificates.AsNoTracking()
            .Join(_db.Vessels, c => c.VesselId, v => v.VesselId, (c, v) => new { c, v })
            .Where(x => x.c.ExpiryDate <= cutoff)
            .Select(x => new
            {
                OwnerName = x.v.Name,
                CertificateName = x.c.CertificateType,
                x.c.ExpiryDate
            })
            .ToListAsync(cancellationToken);
        var vesselRows = vesselRaw.Select(x => new ExpiringCertificateRow(
            x.OwnerName,
            x.CertificateName,
            x.ExpiryDate,
            (x.ExpiryDate - today).Days)).ToList();

        var crewRaw = await _db.Certifications.AsNoTracking()
            .Join(_db.CrewMembers, c => c.CrewMemberId, m => m.CrewMemberId, (c, m) => new { c, m })
            .Where(x => x.c.ExpiryDate <= cutoff)
            .Select(x => new
            {
                OwnerName = x.m.FullName,
                CertificateName = x.c.CertificationName,
                x.c.ExpiryDate
            })
            .ToListAsync(cancellationToken);
        var crewRows = crewRaw.Select(x => new ExpiringCertificateRow(
            x.OwnerName,
            x.CertificateName,
            x.ExpiryDate,
            (x.ExpiryDate - today).Days)).ToList();

        return vesselRows.Concat(crewRows)
            .OrderBy(c => c.ExpiryDate)
            .ToList();
    }
}
