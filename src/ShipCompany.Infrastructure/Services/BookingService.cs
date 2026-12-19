using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public class BookingService : IBookingService
{
    private readonly ShipCompanyDbContext _db;

    public BookingService(ShipCompanyDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<VoyageListRow>> ListVoyagesAsync(CancellationToken cancellationToken = default)
    {
        var rows = await (
            from v in _db.Voyages.AsNoTracking()
            join r in _db.Routes.AsNoTracking() on v.RouteId equals r.RouteId
            join ves in _db.Vessels.AsNoTracking() on v.VesselId equals ves.VesselId
            join op in _db.Ports.AsNoTracking() on r.OriginPortId equals op.PortId
            join dp in _db.Ports.AsNoTracking() on r.DestinationPortId equals dp.PortId
            orderby v.DepartureDate
            select new VoyageListRow(v.VoyageId, v.VoyageCode, ves.Name, r.Name, op.Name, dp.Name, v.DepartureDate, v.ArrivalDate, v.Status, ves.CapacityTons, ves.CapacityVolumeM3, 0m, 0m)
            ).ToListAsync(cancellationToken);

        var reserved = await ReservedCapacityAsync(rows.Select(r => r.VoyageId), cancellationToken);
        return rows.Select(r => r with
        {
            BookedTons = reserved.TryGetValue(r.VoyageId, out var usage) ? usage.Tons : 0m,
            BookedVolumeM3 = reserved.TryGetValue(r.VoyageId, out var volumeUsage) ? volumeUsage.M3 : 0m
        }).ToList();
    }

    public async Task<IReadOnlyList<VoyageListRow>> SearchVoyagesAsync(string? origin, string? destination, DateTime? departure, CancellationToken cancellationToken = default)
    {
        var rows = await (
            from v in _db.Voyages.AsNoTracking()
            join r in _db.Routes.AsNoTracking() on v.RouteId equals r.RouteId
            join ves in _db.Vessels.AsNoTracking() on v.VesselId equals ves.VesselId
            join op in _db.Ports.AsNoTracking() on r.OriginPortId equals op.PortId
            join dp in _db.Ports.AsNoTracking() on r.DestinationPortId equals dp.PortId
            orderby v.DepartureDate
            select new VoyageListRow(v.VoyageId, v.VoyageCode, ves.Name, r.Name, op.Name, dp.Name, v.DepartureDate, v.ArrivalDate, v.Status, ves.CapacityTons, ves.CapacityVolumeM3, 0m, 0m)
            ).ToListAsync(cancellationToken);

        var reserved = await ReservedCapacityAsync(rows.Select(r => r.VoyageId), cancellationToken);
        var originFilter = origin?.Trim().ToLower();
        var destinationFilter = destination?.Trim().ToLower();
        return rows
            .Where(r => (string.IsNullOrEmpty(originFilter) || r.OriginPort.ToLower().Contains(originFilter))
                && (string.IsNullOrEmpty(destinationFilter) || r.DestinationPort.ToLower().Contains(destinationFilter))
                && (departure == null || r.DepartureDate.Date == departure.Value.Date))
            .Select(r => r with
            {
                BookedTons = reserved.TryGetValue(r.VoyageId, out var usage) ? usage.Tons : 0m,
                BookedVolumeM3 = reserved.TryGetValue(r.VoyageId, out var volumeUsage) ? volumeUsage.M3 : 0m
            })
            .ToList();
    }

    public async Task<IReadOnlyList<BookingListRow>> ListBookingsAsync(int? customerId, CancellationToken cancellationToken = default)
    {
        var query =
            from b in _db.Bookings.AsNoTracking()
            join c in _db.Customers.AsNoTracking() on b.CustomerId equals c.UserId
            join u in _db.Users.AsNoTracking() on c.UserId equals u.UserId
            join v in _db.Voyages.AsNoTracking() on b.VoyageId equals v.VoyageId
            join ves in _db.Vessels.AsNoTracking() on v.VesselId equals ves.VesselId
            where customerId == null || b.CustomerId == customerId
            orderby b.BookingDate descending, b.BookingId descending
            select new BookingListRow(b.BookingId, b.BookingCode, u.FullName, v.VoyageCode, ves.Name, b.BookingDate, b.TotalWeightTons, b.TotalVolumeM3, b.Status, b.Notes);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<BookingListRow?> GetBookingRowAsync(int bookingId, CancellationToken cancellationToken = default)
    {
        var query =
            from b in _db.Bookings.AsNoTracking()
            join c in _db.Customers.AsNoTracking() on b.CustomerId equals c.UserId
            join u in _db.Users.AsNoTracking() on c.UserId equals u.UserId
            join v in _db.Voyages.AsNoTracking() on b.VoyageId equals v.VoyageId
            join ves in _db.Vessels.AsNoTracking() on v.VesselId equals ves.VesselId
            where b.BookingId == bookingId
            select new BookingListRow(b.BookingId, b.BookingCode, u.FullName, v.VoyageCode, ves.Name, b.BookingDate, b.TotalWeightTons, b.TotalVolumeM3, b.Status, b.Notes);

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Booking> RegisterBookingAsync(int customerId, int voyageId, decimal totalWeightTons, decimal totalVolumeM3, string? notes, CancellationToken cancellationToken = default)
    {
        if (totalWeightTons <= 0 || totalVolumeM3 <= 0)
        {
            throw new InvalidOperationException("Booking weight and volume must be positive.");
        }

        var customerExists = await _db.Customers.AnyAsync(c => c.UserId == customerId, cancellationToken);
        if (!customerExists)
        {
            throw new InvalidOperationException("Customer not found.");
        }

        var voyage = await (
            from v in _db.Voyages
            join ves in _db.Vessels on v.VesselId equals ves.VesselId
            where v.VoyageId == voyageId
            select new { v.Status, ves.CapacityTons, ves.CapacityVolumeM3 }
            ).FirstOrDefaultAsync(cancellationToken);

        if (voyage is null)
        {
            throw new InvalidOperationException("Voyage not found.");
        }

        if (voyage.Status != "Scheduled" && voyage.Status != "Loading")
        {
            throw new InvalidOperationException("Bookings are only accepted for scheduled or loading voyages.");
        }

        var reserved = await ReservedCapacityAsync(new[] { voyageId }, cancellationToken);
        reserved.TryGetValue(voyageId, out var usage);
        var reservedTons = usage.Tons;
        var reservedM3 = usage.M3;

        if (reservedTons + totalWeightTons > voyage.CapacityTons)
        {
            throw new InvalidOperationException("Booking weight would exceed the vessel capacity for this voyage.");
        }

        if (reservedM3 + totalVolumeM3 > voyage.CapacityVolumeM3)
        {
            throw new InvalidOperationException("Booking volume would exceed the vessel capacity for this voyage.");
        }

        var now = DateTime.UtcNow;
        var nextSequence = (await _db.Bookings.MaxAsync(b => (int?)b.BookingId, cancellationToken) ?? 0) + 1;
        var booking = new Booking
        {
            BookingCode = $"BK-{now:yyyy}-{nextSequence:00000}",
            CustomerId = customerId,
            VoyageId = voyageId,
            BookingDate = now,
            TotalWeightTons = totalWeightTons,
            TotalVolumeM3 = totalVolumeM3,
            Status = "Pending",
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync(cancellationToken);
        return booking;
    }

    public async Task CancelBookingAsync(int bookingId, CancellationToken cancellationToken = default)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.BookingId == bookingId, cancellationToken)
            ?? throw new InvalidOperationException("Booking not found.");

        if (booking.Status is "Shipped" or "Delivered" or "Cancelled")
        {
            throw new InvalidOperationException("Invalid booking status transition.");
        }

        booking.Status = "Cancelled";
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task<Dictionary<int, (decimal Tons, decimal M3)>> ReservedCapacityAsync(IEnumerable<int> voyageIds, CancellationToken cancellationToken)
    {
        var ids = voyageIds.ToList();
        var rows = await _db.Bookings.AsNoTracking()
            .Where(b => ids.Contains(b.VoyageId) && b.Status != "Cancelled")
            .GroupBy(b => b.VoyageId)
            .Select(g => new { g.Key, Tons = g.Sum(b => b.TotalWeightTons), M3 = g.Sum(b => b.TotalVolumeM3) })
            .ToListAsync(cancellationToken);

        return rows.ToDictionary(r => r.Key, r => (r.Tons, r.M3));
    }
}
