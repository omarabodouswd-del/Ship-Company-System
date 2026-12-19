using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Application.Services;

public interface IBookingService
{
    Task<IReadOnlyList<VoyageListRow>> ListVoyagesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VoyageListRow>> SearchVoyagesAsync(string? origin, string? destination, DateTime? departure, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BookingListRow>> ListBookingsAsync(int? customerId, CancellationToken cancellationToken = default);
    Task<BookingListRow?> GetBookingRowAsync(int bookingId, CancellationToken cancellationToken = default);
    Task<Booking> RegisterBookingAsync(int customerId, int voyageId, decimal totalWeightTons, decimal totalVolumeM3, string? notes, CancellationToken cancellationToken = default);
    Task CancelBookingAsync(int bookingId, CancellationToken cancellationToken = default);
}
