using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public sealed class CargoService : ICargoService
{
    private static readonly string[] ShipmentStatuses = { "Received", "Loaded", "In Transit", "Discharged", "Delivered", "Held" };

    private static readonly Dictionary<string, string[]> ShipmentTransitions = new()
    {
        ["Received"] = new[] { "Loaded", "Held" },
        ["Loaded"] = new[] { "In Transit", "Held" },
        ["In Transit"] = new[] { "Discharged", "Held" },
        ["Discharged"] = new[] { "Delivered", "Held" },
        ["Held"] = new[] { "Received" }
    };

    private static readonly string[] ContainerSizes = { "20ft", "40ft", "40ft HC" };
    private static readonly string[] ContainerTypes = { "Dry", "Reefer", "Open Top", "Flat Rack", "Tank" };
    private static readonly string[] ContainerStatuses = { "At Yard", "Loaded", "In Transit", "Discharged", "Empty" };
    private static readonly string[] ClaimStatuses = { "Open", "Under Review", "Resolved", "Rejected" };

    private readonly ShipCompanyDbContext _db;

    public CargoService(ShipCompanyDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ShipmentListRow>> ListShipmentsAsync(int? customerId, CancellationToken cancellationToken = default)
    {
        var query = _db.Shipments.AsNoTracking()
            .Join(_db.Bookings, s => s.BookingId, b => b.BookingId, (s, b) => new { s, b })
            .Join(_db.Customers, x => x.b.CustomerId, c => c.UserId, (x, c) => new { x.s, x.b, c })
            .Join(_db.Users, x => x.c.UserId, u => u.UserId, (x, u) => new { x.s, x.b, u });
        if (customerId is > 0)
        {
            query = query.Where(x => x.b.CustomerId == customerId);
        }

        return await query
            .OrderByDescending(x => x.s.HandledOn)
            .Select(x => new ShipmentListRow(
                x.s.ShipmentId,
                x.s.BookingId,
                x.u.FullName,
                x.b.VoyageId,
                x.s.CargoType,
                x.s.Weight,
                x.s.Volume,
                x.s.ContainerCount,
                x.s.Status,
                x.s.CustomsStatus,
                x.s.CustomsDocument,
                "",
                x.s.HandledOn))
            .ToListAsync(cancellationToken);
    }

    public async Task<ShipmentListRow?> GetShipmentRowAsync(int shipmentId, CancellationToken cancellationToken = default)
    {
        var rows = await ListShipmentsAsync(null, cancellationToken);
        return rows.FirstOrDefault(s => s.ShipmentId == shipmentId);
    }

    public async Task SaveShipmentAsync(Shipment shipment, CancellationToken cancellationToken = default)
    {
        if (!await _db.Bookings.AnyAsync(b => b.BookingId == shipment.BookingId, cancellationToken))
        {
            throw new InvalidOperationException("Booking not found.");
        }

        if (!await _db.PortAgents.AnyAsync(a => a.UserId == shipment.HandledByAgentID, cancellationToken))
        {
            throw new InvalidOperationException("A handling port agent is required.");
        }

        if (string.IsNullOrWhiteSpace(shipment.CargoType))
        {
            throw new InvalidOperationException("The cargo type is required.");
        }

        if (shipment.Weight <= 0)
        {
            throw new InvalidOperationException("Shipment weight must be greater than 0.");
        }

        if (shipment.Volume <= 0)
        {
            throw new InvalidOperationException("Shipment volume must be greater than 0.");
        }

        if (shipment.ContainerCount <= 0)
        {
            throw new InvalidOperationException("Container count must be greater than 0.");
        }

        if (!ShipmentStatuses.Contains(shipment.Status))
        {
            throw new InvalidOperationException("Unknown shipment status.");
        }

        await EnsureCapacityAsync(shipment, cancellationToken);

        if (shipment.ShipmentId == 0)
        {
            shipment.HandledOn = DateTime.UtcNow;
            _db.Shipments.Add(shipment);
        }
        else
        {
            var existing = await _db.Shipments.FirstOrDefaultAsync(s => s.ShipmentId == shipment.ShipmentId, cancellationToken)
                ?? throw new InvalidOperationException("Shipment not found.");
            existing.BookingId = shipment.BookingId;
            existing.HandledByAgentID = shipment.HandledByAgentID;
            existing.CargoType = shipment.CargoType;
            existing.Weight = shipment.Weight;
            existing.Volume = shipment.Volume;
            existing.ContainerCount = shipment.ContainerCount;
            existing.Status = shipment.Status;
            existing.CustomsStatus = shipment.CustomsStatus;
            existing.CustomsDocument = shipment.CustomsDocument;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureCapacityAsync(Shipment shipment, CancellationToken cancellationToken)
    {
        var booking = await _db.Bookings.AsNoTracking().FirstAsync(b => b.BookingId == shipment.BookingId, cancellationToken);
        var voyageId = booking.VoyageId;
        var vessel = await _db.Voyages.AsNoTracking()
            .Where(v => v.VoyageId == voyageId)
            .Join(_db.Vessels, v => v.VesselId, s => s.VesselId, (v, s) => s)
            .FirstAsync(cancellationToken);

        var totals = await _db.Shipments.AsNoTracking()
            .Where(s => s.ShipmentId != shipment.ShipmentId
                && s.Status != "Delivered"
                && _db.Bookings.Any(b => b.BookingId == s.BookingId && b.VoyageId == voyageId))
            .GroupBy(s => 1)
            .Select(g => new
            {
                Weight = g.Sum(s => (decimal?)s.Weight) ?? 0,
                Volume = g.Sum(s => (decimal?)s.Volume) ?? 0
            })
            .FirstOrDefaultAsync(cancellationToken);
        var weight = (totals?.Weight ?? 0) + shipment.Weight;
        var volume = (totals?.Volume ?? 0) + shipment.Volume;
        if (weight > vessel.CapacityTons || volume > vessel.CapacityVolumeM3)
        {
            throw new InvalidOperationException("Capacity exceeded: shipment weight/volume exceeds vessel capacity.");
        }
    }

    public async Task TransitionShipmentAsync(int shipmentId, string toStatus, CancellationToken cancellationToken = default)
    {
        var shipment = await _db.Shipments.FirstOrDefaultAsync(s => s.ShipmentId == shipmentId, cancellationToken)
            ?? throw new InvalidOperationException("Shipment not found.");

        if (!ShipmentStatuses.Contains(toStatus))
        {
            throw new InvalidOperationException("Unknown shipment status.");
        }

        if (!ShipmentTransitions.TryGetValue(shipment.Status, out var allowed) || !allowed.Contains(toStatus))
        {
            throw new InvalidOperationException("Invalid shipment status transition.");
        }

        shipment.Status = toStatus;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ContainerListRow>> ListContainersAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Containers.AsNoTracking()
            .GroupJoin(_db.Shipments, c => c.ShipmentId, s => s.ShipmentId, (c, s) => new { c, s = s.FirstOrDefault() })
            .OrderBy(x => x.c.ContainerNumber)
            .Select(x => new ContainerListRow(
                x.c.ContainerId,
                x.c.ContainerNumber,
                x.c.Size,
                x.c.ContainerType,
                x.c.Status,
                x.c.YardLocation,
                x.c.ShipmentId,
                x.s == null ? null : "Shipment " + x.s.ShipmentId + " · " + x.s.CargoType,
                x.c.AssignedOn))
            .ToListAsync(cancellationToken);
    }

    public async Task<Container?> GetContainerAsync(int containerId, CancellationToken cancellationToken = default)
    {
        return await _db.Containers.AsNoTracking().FirstOrDefaultAsync(c => c.ContainerId == containerId, cancellationToken);
    }

    public async Task SaveContainerAsync(Container container, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(container.ContainerNumber))
        {
            throw new InvalidOperationException("The container number is required.");
        }

        if (!ContainerSizes.Contains(container.Size))
        {
            throw new InvalidOperationException("Unknown container size.");
        }

        if (!ContainerTypes.Contains(container.ContainerType))
        {
            throw new InvalidOperationException("Unknown container type.");
        }

        if (!ContainerStatuses.Contains(container.Status))
        {
            throw new InvalidOperationException("Unknown container status.");
        }

        if (container.ShipmentId is > 0 && !await _db.Shipments.AnyAsync(s => s.ShipmentId == container.ShipmentId, cancellationToken))
        {
            throw new InvalidOperationException("Shipment not found.");
        }

        if (await _db.Containers.AnyAsync(c => c.ContainerNumber == container.ContainerNumber && c.ContainerId != container.ContainerId, cancellationToken))
        {
            throw new InvalidOperationException("That container number is already registered.");
        }

        if (container.ContainerId == 0)
        {
            container.AssignedOn = container.ShipmentId is > 0 ? DateTime.UtcNow : null;
            _db.Containers.Add(container);
        }
        else
        {
            var existing = await _db.Containers.FirstOrDefaultAsync(c => c.ContainerId == container.ContainerId, cancellationToken)
                ?? throw new InvalidOperationException("Container not found.");
            existing.ContainerNumber = container.ContainerNumber;
            existing.Size = container.Size;
            existing.ContainerType = container.ContainerType;
            existing.Status = container.Status;
            existing.YardLocation = container.YardLocation;
            existing.ShipmentId = container.ShipmentId;
            existing.AssignedOn = container.ShipmentId is > 0 ? (existing.AssignedOn ?? DateTime.UtcNow) : null;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ClaimListRow>> ListClaimsAsync(int? customerId, CancellationToken cancellationToken = default)
    {
        var query = _db.CargoClaims.AsNoTracking()
            .Join(_db.Customers, c => c.CustomerId, cu => cu.UserId, (c, cu) => new { c, cu })
            .Join(_db.Users, x => x.cu.UserId, u => u.UserId, (x, u) => new { x.c, u });
        if (customerId is > 0)
        {
            query = query.Where(x => x.c.CustomerId == customerId);
        }

        return await query
            .OrderByDescending(x => x.c.ClaimDate)
            .Select(x => new ClaimListRow(
                x.c.ClaimId,
                x.c.CustomerId,
                x.u.FullName,
                x.c.ShipmentId,
                x.c.ClaimType,
                x.c.ClaimDate,
                x.c.Description,
                x.c.Status,
                x.c.Resolution,
                x.c.ResolvedOn))
            .ToListAsync(cancellationToken);
    }

    public async Task<ClaimListRow?> GetClaimRowAsync(int cargoClaimId, CancellationToken cancellationToken = default)
    {
        var rows = await ListClaimsAsync(null, cancellationToken);
        return rows.FirstOrDefault(c => c.ClaimId == cargoClaimId);
    }

    public async Task SubmitClaimAsync(CargoClaim claim, CancellationToken cancellationToken = default)
    {
        if (!await _db.Customers.AnyAsync(c => c.UserId == claim.CustomerId, cancellationToken))
        {
            throw new InvalidOperationException("Customer not found.");
        }

        if (!await _db.Shipments.AnyAsync(s => s.ShipmentId == claim.ShipmentId, cancellationToken))
        {
            throw new InvalidOperationException("Shipment not found.");
        }

        if (string.IsNullOrWhiteSpace(claim.ClaimType))
        {
            throw new InvalidOperationException("The claim type is required.");
        }

        if (claim.ClaimDate == default)
        {
            throw new InvalidOperationException("The claim date is required.");
        }

        claim.Status = "Open";
        _db.CargoClaims.Add(claim);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DecideClaimAsync(int cargoClaimId, string decision, string? resolution, CancellationToken cancellationToken = default)
    {
        var claim = await _db.CargoClaims.FirstOrDefaultAsync(c => c.ClaimId == cargoClaimId, cancellationToken)
            ?? throw new InvalidOperationException("Claim not found.");

        var target = (decision ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "review" => "Under Review",
            "resolve" => "Resolved",
            "reject" => "Rejected",
            _ => throw new InvalidOperationException("Invalid claim status transition.")
        };

        var allowed = claim.Status switch
        {
            "Open" => new[] { "Under Review", "Resolved", "Rejected" },
            "Under Review" => new[] { "Resolved", "Rejected" },
            _ => Array.Empty<string>()
        };
        if (!allowed.Contains(target))
        {
            throw new InvalidOperationException("Invalid claim status transition.");
        }

        if (!ClaimStatuses.Contains(target))
        {
            throw new InvalidOperationException("Unknown claim status.");
        }

        claim.Status = target;
        if (target is "Resolved" or "Rejected")
        {
            claim.Resolution = resolution;
            claim.ResolvedOn = DateTime.UtcNow.Date;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}
