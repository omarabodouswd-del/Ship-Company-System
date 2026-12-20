using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Contracts;
using ShipCompany.Application.Models;
using ShipCompany.Infrastructure.Data;

namespace ShipCompany.Infrastructure.Services;

public sealed class ReportService(ShipCompanyDbContext db) : IReportService
{
    public async Task<ReportsWorkspace> GetReportsAsync()
    {
        var now = DateTime.UtcNow;
        var routeRevenue = await db.Invoices.AsNoTracking().Where(x => x.PaymentStatus == "Paid" && x.Booking.Status != "Cancelled")
            .GroupBy(x => new { x.Booking.Voyage.Route.RouteName, x.Booking.Voyage.Vessel.OperatorCompany })
            .Select(x => new { x.Key.RouteName, x.Key.OperatorCompany, Amount = x.Sum(y => y.Amount) })
            .OrderByDescending(x => x.Amount).ToListAsync();
        var maintenanceCosts = await db.MaintenanceRecords.AsNoTracking().GroupBy(x => new { x.Vessel.Name, x.Vessel.OperatorCompany })
            .Select(x => new { x.Key.Name, x.Key.OperatorCompany, Amount = x.Sum(y => y.Cost) }).OrderByDescending(x => x.Amount).ToListAsync();
        var claimCounts = await db.CargoClaims.AsNoTracking()
            .GroupBy(x => new { x.Status, x.Shipment.Booking.Voyage.Vessel.OperatorCompany })
            .Select(x => new { x.Key.Status, x.Key.OperatorCompany, Count = x.Count() })
            .OrderBy(x => x.Status).ThenBy(x => x.OperatorCompany).ToListAsync();
        var claimSummary = await db.CargoClaims.AsNoTracking()
            .GroupBy(x => new { x.Status, x.ClaimType, x.Shipment.Booking.Voyage.Vessel.OperatorCompany })
            .Select(x => new { x.Key.Status, x.Key.ClaimType, x.Key.OperatorCompany, Count = x.Count() })
            .OrderBy(x => x.Status).ThenBy(x => x.ClaimType).ThenBy(x => x.OperatorCompany).ToListAsync();
        var voyages = await db.Voyages.AsNoTracking().Where(x => x.Status != "Cancelled")
            .Include(x => x.Vessel)
            .Include(x => x.Route).ThenInclude(x => x.OriginPort)
            .Include(x => x.Route).ThenInclude(x => x.DestinationPort)
            .Include(x => x.Bookings).ThenInclude(x => x.Invoice)
            .Include(x => x.Bookings).ThenInclude(x => x.Shipments)
            .OrderByDescending(x => x.DepartureDate).ToListAsync();
        var maintenance = await db.MaintenanceRecords.AsNoTracking().Include(x => x.Vessel).ToListAsync();
        var utilization = voyages.GroupBy(x => new { x.Vessel.Name, x.Vessel.OperatorCompany }).Select(group => new
        {
            group.Key.Name,
            group.Key.OperatorCompany,
            Percent = group.Average(voyage =>
            {
                var weight = voyage.Bookings.Where(x => x.Status != "Cancelled").SelectMany(x => x.Shipments).Sum(x => x.Weight);
                var volume = voyage.Bookings.Where(x => x.Status != "Cancelled").SelectMany(x => x.Shipments).Sum(x => x.Volume);
                var weightPercent = voyage.Vessel.CapacityWeight == 0 ? 0 : weight / voyage.Vessel.CapacityWeight * 100;
                var volumePercent = voyage.Vessel.CapacityVolume == 0 ? 0 : volume / voyage.Vessel.CapacityVolume * 100;
                return Math.Min(100, Math.Max(weightPercent, volumePercent));
            })
        }).OrderByDescending(x => x.Percent).Take(12).ToList();
        var profitability = voyages.Select(voyage =>
        {
            var revenue = voyage.Bookings.Where(x => x.Status != "Cancelled" && x.Invoice?.PaymentStatus == "Paid").Sum(x => x.Invoice!.Amount);
            var vesselMaintenance = maintenance.Where(x => x.VesselID == voyage.VesselID && (x.ScheduledDate ?? x.RequestDate) >= voyage.DepartureDate && (x.ScheduledDate ?? x.RequestDate) <= voyage.ArrivalDate).Sum(x => x.Cost);
            return new ReportRow
            {
                Label = $"{voyage.Route.OriginPort.Name} to {voyage.Route.DestinationPort.Name}",
                Detail = $"{voyage.Vessel.Name} · {voyage.Vessel.OperatorCompany} · revenue less recorded maintenance",
                Amount = revenue - vesselMaintenance,
                Date = voyage.DepartureDate
            };
        }).Take(30).ToList();
        var vesselCertificateData = await db.VesselCertificates.AsNoTracking().Include(x => x.Vessel)
            .Where(x => x.ExpiryDate <= now.AddDays(90)).Select(x => new { x.Vessel.Name, x.Vessel.OperatorCompany, x.CertificateType, x.ExpiryDate }).ToListAsync();
        var vesselCertificates = vesselCertificateData.Select(x => new ReportRow
        {
            Label = x.Name,
            Detail = $"{x.CertificateType} · {x.OperatorCompany}",
            Amount = (decimal)(x.ExpiryDate.Date - now.Date).TotalDays,
            Date = x.ExpiryDate
        }).ToList();
        var crewCertificateData = await db.Certifications.AsNoTracking().Include(x => x.CrewMember)
            .Where(x => x.ExpiryDate <= now.AddDays(90)).Select(x => new { x.CrewMember.FullName, x.CertificationName, x.ExpiryDate }).ToListAsync();
        var crewCertificates = crewCertificateData.Select(x => new ReportRow
        {
            Label = x.FullName,
            Detail = x.CertificationName,
            Amount = (decimal)(x.ExpiryDate.Date - now.Date).TotalDays,
            Date = x.ExpiryDate
        }).ToList();
        var overdue = await db.Invoices.AsNoTracking().Where(x => x.PaymentStatus != "Paid" && x.DueDate < now && x.Booking.Status != "Cancelled")
            .Include(x => x.Booking).ThenInclude(x => x.Customer).ThenInclude(x => x.User)
            .Select(x => new ReportRow
            {
                Label = x.Booking.Customer.User.FullName,
                Detail = $"{x.Booking.Voyage.Route.RouteName} · {x.Booking.Voyage.Vessel.OperatorCompany}",
                Amount = x.Amount,
                Date = x.DueDate
            }).OrderBy(x => x.Date).ToListAsync();
        var roster = await db.CrewAssignments.AsNoTracking().Include(x => x.CrewMember)
            .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
            .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
            .Include(x => x.Voyage).ThenInclude(x => x.Vessel)
            .OrderBy(x => x.Voyage.DepartureDate).Select(x => new ReportRow
            {
                Label = x.CrewMember.FullName,
                Detail = $"{x.Role} · {x.Voyage.Route.OriginPort.Name} to {x.Voyage.Route.DestinationPort.Name} · {x.Voyage.Vessel.OperatorCompany}",
                Amount = x.HoursWorked,
                Date = x.Voyage.DepartureDate
            }).ToListAsync();
        var claims = claimSummary.Select(x => new ReportRow
        {
            Label = x.Status,
            Detail = $"{x.ClaimType} · {x.OperatorCompany}",
            Amount = x.Count,
            Date = null
        }).ToList();
        return new ReportsWorkspace
        {
            ActiveVessels = await db.Vessels.CountAsync(x => x.Status == "Active"),
            ScheduledVoyages = await db.Voyages.CountAsync(x => x.Status == "Scheduled" || x.Status == "Boarding"),
            OpenClaims = await db.CargoClaims.CountAsync(x => x.Status == "Submitted" || x.Status == "UnderReview"),
            OverdueInvoices = overdue.Count,
            Revenue = await db.Invoices.Where(x => x.PaymentStatus == "Paid" && x.Booking.Status != "Cancelled").Select(x => (decimal?)x.Amount).SumAsync() ?? 0,
            MaintenanceCost = maintenanceCosts.Sum(x => x.Amount),
            RevenueByRoute = new ChartSeries { Name = "Paid revenue", Labels = routeRevenue.Select(x => $"{x.RouteName} · {x.OperatorCompany}").ToList(), Values = routeRevenue.Select(x => x.Amount).ToList() },
            VesselUtilization = new ChartSeries { Name = "Average cargo capacity used (%)", Labels = utilization.Select(x => $"{x.Name} · {x.OperatorCompany}").ToList(), Values = utilization.Select(x => decimal.Round(x.Percent, 1)).ToList() },
            MaintenanceByVessel = new ChartSeries { Name = "Maintenance cost", Labels = maintenanceCosts.Select(x => $"{x.Name} · {x.OperatorCompany}").ToList(), Values = maintenanceCosts.Select(x => x.Amount).ToList() },
            ClaimsByStatus = new ChartSeries { Name = "Claims", Labels = claimCounts.Select(x => $"{x.Status} · {x.OperatorCompany}").ToList(), Values = claimCounts.Select(x => (decimal)x.Count).ToList() },
            VoyageProfitability = profitability,
            ExpiringCertificates = vesselCertificates.Concat(crewCertificates).OrderBy(x => x.Date).ToList(),
            OverdueInvoiceRows = overdue,
            CrewRoster = roster,
            ClaimSummary = claims
        };
    }
}
