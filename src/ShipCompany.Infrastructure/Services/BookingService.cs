using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public sealed class BookingService : IBookingService
{
    private readonly ShipCompanyDbContext _db;

    public BookingService(ShipCompanyDbContext db)
    {
        _db = db;
    }

    private IQueryable<VoyageListRow> VoyageRows()
    {
        return _db.Voyages.AsNoTracking()
            .Join(_db.Routes, v => v.RouteId, r => r.RouteId, (v, r) => new { v, r })
            .Join(_db.Vessels, x => x.v.VesselId, s => s.VesselId, (x, s) => new { x.v, x.r, s })
            .Join(_db.Ports, x => x.r.OriginPortId, p => p.PortId, (x, p) => new { x.v, x.r, x.s, Origin = p })
            .Join(_db.Ports, x => x.r.DestinationPortId, p => p.PortId, (x, p) => new { x.v, x.r, x.s, x.Origin, Destination = p })
            .Select(x => new VoyageListRow(
                x.v.VoyageId,
                x.s.Name,
                x.r.Name,
                x.Origin.Name,
                x.Destination.Name,
                x.v.DepartureDate,
                x.v.ArrivalDate,
                x.v.Status,
                x.v.DepartureApproved,
                x.s.CapacityTons,
                x.s.CapacityVolumeM3,
                _db.Shipments
                    .Where(sh => _db.Bookings.Any(b => b.BookingId == sh.BookingId && b.VoyageId == x.v.VoyageId))
                    .Sum(sh => (decimal?)sh.Weight) ?? 0,
                _db.Shipments
                    .Where(sh => _db.Bookings.Any(b => b.BookingId == sh.BookingId && b.VoyageId == x.v.VoyageId))
                    .Sum(sh => (decimal?)sh.Volume) ?? 0));
    }

    public async Task<IReadOnlyList<VoyageListRow>> ListVoyagesAsync(CancellationToken cancellationToken = default)
    {
        return await VoyageRows()
            .OrderBy(v => v.DepartureDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<VoyageListRow>> SearchVoyagesAsync(string? origin, string? destination, DateTime? departure, CancellationToken cancellationToken = default)
    {
        var query = VoyageRows();
        if (!string.IsNullOrWhiteSpace(origin))
        {
            var term = origin.Trim().ToLower();
            query = query.Where(v => v.OriginPort.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(destination))
        {
            var term = destination.Trim().ToLower();
            query = query.Where(v => v.DestinationPort.ToLower().Contains(term));
        }

        if (departure is not null)
        {
            var day = departure.Value.Date;
            query = query.Where(v => v.DepartureDate == day);
        }

        return await query.OrderBy(v => v.DepartureDate).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<BookingListRow>> ListBookingsAsync(int? customerId, CancellationToken cancellationToken = default)
    {
        var query = _db.Bookings.AsNoTracking()
            .Join(_db.Customers, b => b.CustomerId, c => c.UserId, (b, c) => new { b, c })
            .Join(_db.Users, x => x.c.UserId, u => u.UserId, (x, u) => new { x.b, u })
            .Join(_db.Voyages, x => x.b.VoyageId, v => v.VoyageId, (x, v) => new { x.b, x.u, v })
            .Join(_db.Vessels, x => x.v.VesselId, s => s.VesselId, (x, s) => new { x.b, x.u, x.v, s })
            .Join(_db.Routes, x => x.v.RouteId, r => r.RouteId, (x, r) => new { x.b, x.u, x.s, r });
        if (customerId is > 0)
        {
            query = query.Where(x => x.b.CustomerId == customerId);
        }

        return await query
            .OrderByDescending(x => x.b.BookedOn)
            .Select(x => new BookingListRow(
                x.b.BookingId,
                x.b.CustomerId,
                x.u.FullName,
                x.b.VoyageId,
                x.s.Name,
                x.r.Name,
                x.b.BookingDate,
                x.b.CutoffDate,
                x.b.Status,
                x.b.CancellationFee,
                x.b.BookedOn))
            .ToListAsync(cancellationToken);
    }

    public async Task<BookingListRow?> GetBookingRowAsync(int bookingId, CancellationToken cancellationToken = default)
    {
        var rows = await ListBookingsAsync(null, cancellationToken);
        return rows.FirstOrDefault(b => b.BookingId == bookingId);
    }

    public async Task<Booking> RegisterBookingAsync(int customerId, int voyageId, DateTime bookingDate, DateTime cutoffDate, CancellationToken cancellationToken = default)
    {
        if (!await _db.Customers.AnyAsync(c => c.UserId == customerId, cancellationToken))
        {
            throw new InvalidOperationException("Customer not found.");
        }

        var voyage = await _db.Voyages.FirstOrDefaultAsync(v => v.VoyageId == voyageId, cancellationToken)
            ?? throw new InvalidOperationException("Voyage not found.");

        var day = bookingDate.Date;
        var cutoff = cutoffDate.Date;
        if (day > voyage.DepartureDate.Date || day > cutoff)
        {
            throw new InvalidOperationException("Booking must be created by its cutoff and before departure.");
        }

        var booking = new Booking
        {
            CustomerId = customerId,
            VoyageId = voyageId,
            BookingDate = day,
            CutoffDate = cutoff,
            Status = "Pending",
            CancellationFee = 0,
            BookedOn = DateTime.UtcNow
        };
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync(cancellationToken);
        return booking;
    }

    public async Task CancelBookingAsync(int bookingId, CancellationToken cancellationToken = default)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.BookingId == bookingId, cancellationToken)
            ?? throw new InvalidOperationException("Booking not found.");
        if (booking.Status is not ("Pending" or "Confirmed"))
        {
            throw new InvalidOperationException("Only pending or confirmed bookings can be cancelled.");
        }

        booking.Status = "Cancelled";
        await _db.SaveChangesAsync(cancellationToken);
    }
}
