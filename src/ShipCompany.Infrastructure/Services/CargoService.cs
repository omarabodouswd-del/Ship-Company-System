using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public class CargoService : ICargoService
{
    private static readonly Dictionary<string, string[]> ShipmentTransitions = new()
    {
        ["Pending"] = new[] { "InTransit", "Cancelled" },
        ["InTransit"] = new[] { "Delivered", "Delayed", "Lost", "Cancelled" },
        ["Delayed"] = new[] { "InTransit", "Delivered", "Lost", "Cancelled" }
    };

    private readonly ShipCompanyDbContext _db;

    public CargoService(ShipCompanyDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ShipmentListRow>> ListShipmentsAsync(int? customerId, CancellationToken cancellationToken = default)
    {
        var query =
            from s in _db.Shipments.AsNoTracking()
            join b in _db.Bookings.AsNoTracking() on s.BookingId equals b.BookingId
            join c in _db.Customers.AsNoTracking() on b.CustomerId equals c.UserId
            join u in _db.Users.AsNoTracking() on c.UserId equals u.UserId
            join v in _db.Voyages.AsNoTracking() on s.VoyageId equals v.VoyageId
            where customerId == null || b.CustomerId == customerId
            orderby s.ShipmentId descending
            select new ShipmentListRow(s.ShipmentId, s.ShipmentCode, b.BookingId, b.BookingCode, v.VoyageCode, u.FullName, s.Description, s.WeightTons, s.VolumeM3, s.Status);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<ShipmentListRow?> GetShipmentRowAsync(int shipmentId, CancellationToken cancellationToken = default)
    {
        return (await ListShipmentsAsync(null, cancellationToken)).FirstOrDefault(s => s.ShipmentId == shipmentId);
    }

    public async Task SaveShipmentAsync(Shipment shipment, CancellationToken cancellationToken = default)
    {
        if (shipment.WeightTons <= 0 || shipment.VolumeM3 <= 0)
        {
            throw new InvalidOperationException("Shipment weight and volume must be positive.");
        }

        var booking = await _db.Bookings.AsNoTracking().FirstOrDefaultAsync(b => b.BookingId == shipment.BookingId, cancellationToken)
            ?? throw new InvalidOperationException("Booking not found.");

        if (booking.VoyageId != shipment.VoyageId)
        {
            throw new InvalidOperationException("Shipment voyage must match the booking voyage.");
        }

        if (shipment.Status is not ("Pending" or "InTransit" or "Delivered" or "Delayed" or "Lost" or "Cancelled"))
        {
            throw new InvalidOperationException("Unknown shipment status.");
        }

        if (await _db.Shipments.AnyAsync(s => s.ShipmentCode == shipment.ShipmentCode && s.ShipmentId != shipment.ShipmentId, cancellationToken))
        {
            throw new InvalidOperationException("A shipment with this code already exists.");
        }

        var vesselCapacity = await (
            from v in _db.Voyages.AsNoTracking()
            join ves in _db.Vessels.AsNoTracking() on v.VesselId equals ves.VesselId
            where v.VoyageId == shipment.VoyageId
            select new { ves.CapacityTons, ves.CapacityVolumeM3 }
            ).FirstOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException("Voyage not found.");

        var load = await _db.Shipments.AsNoTracking()
            .Where(s => s.VoyageId == shipment.VoyageId && s.ShipmentId != shipment.ShipmentId && s.Status != "Cancelled")
            .GroupBy(s => 1)
            .Select(g => new { Tons = g.Sum(s => s.WeightTons), M3 = g.Sum(s => s.VolumeM3) })
            .FirstOrDefaultAsync(cancellationToken);
        var loadTons = (load?.Tons ?? 0m) + shipment.WeightTons;
        var loadM3 = (load?.M3 ?? 0m) + shipment.VolumeM3;

        if (loadTons >= vesselCapacity.CapacityTons)
        {
            throw new InvalidOperationException("Shipment cargo weight would reach or exceed the vessel capacity for this voyage.");
        }

        if (loadM3 >= vesselCapacity.CapacityVolumeM3)
        {
            throw new InvalidOperationException("Shipment cargo volume would reach or exceed the vessel capacity for this voyage.");
        }

        if (shipment.ShipmentId == 0)
        {
            _db.Shipments.Add(shipment);
        }
        else
        {
            _db.Shipments.Update(shipment);
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task TransitionShipmentAsync(int shipmentId, string toStatus, CancellationToken cancellationToken = default)
    {
        var shipment = await _db.Shipments.FirstOrDefaultAsync(s => s.ShipmentId == shipmentId, cancellationToken)
            ?? throw new InvalidOperationException("Shipment not found.");

        if (!ShipmentTransitions.TryGetValue(shipment.Status, out var next) || !next.Contains(toStatus))
        {
            throw new InvalidOperationException("Invalid shipment status transition.");
        }

        shipment.Status = toStatus;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ContainerListRow>> ListContainersAsync(CancellationToken cancellationToken = default)
    {
        var query =
            from c in _db.Containers.AsNoTracking()
            join s in _db.Shipments.AsNoTracking() on c.CurrentShipmentId equals s.ShipmentId into sj
            from s in sj.DefaultIfEmpty()
            orderby c.ContainerCode
            select new ContainerListRow(c.ContainerId, c.ContainerCode, c.ContainerType, c.MaxWeightTons, c.Status, s != null ? s.ShipmentCode : null);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<Container?> GetContainerAsync(int containerId, CancellationToken cancellationToken = default)
    {
        return await _db.Containers.AsNoTracking().FirstOrDefaultAsync(c => c.ContainerId == containerId, cancellationToken);
    }

    public async Task SaveContainerAsync(Container container, CancellationToken cancellationToken = default)
    {
        if (container.MaxWeightTons <= 0)
        {
            throw new InvalidOperationException("Container max weight must be positive.");
        }

        if (container.ContainerType is not ("20ft Standard" or "40ft Standard" or "40ft High Cube" or "Reefer" or "Open Top"))
        {
            throw new InvalidOperationException("Unknown container type.");
        }

        if (container.Status is not ("Empty" or "Loading" or "InTransit" or "AtPort" or "UnderMaintenance"))
        {
            throw new InvalidOperationException("Unknown container status.");
        }

        if (await _db.Containers.AnyAsync(c => c.ContainerCode == container.ContainerCode && c.ContainerId != container.ContainerId, cancellationToken))
        {
            throw new InvalidOperationException("A container with this code already exists.");
        }

        if (container.CurrentShipmentId is int shipmentId && !await _db.Shipments.AnyAsync(s => s.ShipmentId == shipmentId, cancellationToken))
        {
            throw new InvalidOperationException("Shipment not found.");
        }

        if (container.ContainerId == 0)
        {
            _db.Containers.Add(container);
        }
        else
        {
            _db.Containers.Update(container);
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ClaimListRow>> ListClaimsAsync(int? customerId, CancellationToken cancellationToken = default)
    {
        var query =
            from cl in _db.CargoClaims.AsNoTracking()
            join s in _db.Shipments.AsNoTracking() on cl.ShipmentId equals s.ShipmentId
            join b in _db.Bookings.AsNoTracking() on s.BookingId equals b.BookingId
            where customerId == null || b.CustomerId == customerId
            orderby cl.CargoClaimId descending
            select new ClaimListRow(cl.CargoClaimId, cl.ClaimCode, s.ShipmentCode, cl.ClaimDate, cl.ClaimAmount, cl.Description, cl.Status, cl.ResolutionDate);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<ClaimListRow?> GetClaimRowAsync(int cargoClaimId, CancellationToken cancellationToken = default)
    {
        return (await ListClaimsAsync(null, cancellationToken)).FirstOrDefault(c => c.CargoClaimId == cargoClaimId);
    }

    public async Task SubmitClaimAsync(CargoClaim claim, CancellationToken cancellationToken = default)
    {
        if (claim.ClaimAmount <= 0)
        {
            throw new InvalidOperationException("Claim amount must be positive.");
        }

        if (claim.ClaimDate > DateTime.UtcNow.Date)
        {
            throw new InvalidOperationException("Claim date cannot be in the future.");
        }

        if (!await _db.Shipments.AnyAsync(s => s.ShipmentId == claim.ShipmentId, cancellationToken))
        {
            throw new InvalidOperationException("Shipment not found.");
        }

        var now = DateTime.UtcNow;
        var nextSequence = (await _db.CargoClaims.MaxAsync(c => (int?)c.CargoClaimId, cancellationToken) ?? 0) + 1;
        claim.ClaimCode = $"CLM-{now:yyyy}-{nextSequence:00000}";
        claim.Status = "Submitted";
        claim.ResolutionDate = null;
        _db.CargoClaims.Add(claim);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DecideClaimAsync(int cargoClaimId, string decision, CancellationToken cancellationToken = default)
    {
        var claim = await _db.CargoClaims.FirstOrDefaultAsync(c => c.CargoClaimId == cargoClaimId, cancellationToken)
            ?? throw new InvalidOperationException("Claim not found.");

        switch (decision)
        {
            case "StartReview":
                if (claim.Status != "Submitted")
                {
                    throw new InvalidOperationException("Only submitted claims can start review.");
                }

                claim.Status = "UnderReview";
                break;
            case "Approve":
                if (claim.Status != "UnderReview")
                {
                    throw new InvalidOperationException("Only claims under review can be approved.");
                }

                claim.Status = "Approved";
                claim.ResolutionDate = DateTime.UtcNow.Date;
                break;
            case "Reject":
                if (claim.Status is not ("Submitted" or "UnderReview"))
                {
                    throw new InvalidOperationException("Only submitted or reviewing claims can be rejected.");
                }

                claim.Status = "Rejected";
                claim.ResolutionDate = DateTime.UtcNow.Date;
                break;
            case "Settle":
                if (claim.Status != "Approved")
                {
                    throw new InvalidOperationException("Only approved claims can be settled.");
                }

                claim.Status = "Settled";
                claim.ResolutionDate = DateTime.UtcNow.Date;
                break;
            default:
                throw new InvalidOperationException("Unknown claim decision.");
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}
