using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public sealed class RouteService : IRouteService
{
    private readonly ShipCompanyDbContext _db;

    public RouteService(ShipCompanyDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<RouteListRow>> ListRoutesAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Routes.AsNoTracking()
            .Join(_db.Ports, r => r.OriginPortId, p => p.PortId, (r, p) => new { r, Origin = p })
            .Join(_db.Ports, x => x.r.DestinationPortId, p => p.PortId, (x, p) => new { x.r, x.Origin, Destination = p })
            .OrderBy(x => x.r.Name)
            .Select(x => new RouteListRow(
                x.r.RouteId,
                x.r.Name,
                x.Origin.Name,
                x.Destination.Name,
                x.r.DistanceNauticalMiles))
            .ToListAsync(cancellationToken);
    }

    public async Task<Route?> GetRouteAsync(int routeId, CancellationToken cancellationToken = default)
    {
        return await _db.Routes.AsNoTracking().FirstOrDefaultAsync(r => r.RouteId == routeId, cancellationToken);
    }

    public async Task SaveRouteAsync(Route route, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(route.Name))
        {
            throw new InvalidOperationException("The route name is required.");
        }

        if (route.OriginPortId == route.DestinationPortId)
        {
            throw new InvalidOperationException("The origin and destination ports must be different.");
        }

        if (route.DistanceNauticalMiles <= 0)
        {
            throw new InvalidOperationException("The distance must be greater than 0.");
        }

        if (!await _db.Ports.AnyAsync(p => p.PortId == route.OriginPortId, cancellationToken) ||
            !await _db.Ports.AnyAsync(p => p.PortId == route.DestinationPortId, cancellationToken))
        {
            throw new InvalidOperationException("Port not found.");
        }

        if (!await _db.Admins.AnyAsync(a => a.UserId == route.DefinedByAdminID, cancellationToken))
        {
            throw new InvalidOperationException("Admin not found.");
        }

        if (await _db.Routes.AnyAsync(r => r.Name == route.Name && r.RouteId != route.RouteId, cancellationToken))
        {
            throw new InvalidOperationException("A route with that name already exists.");
        }

        if (route.RouteId == 0)
        {
            _db.Routes.Add(route);
        }
        else
        {
            var existing = await _db.Routes.FirstOrDefaultAsync(r => r.RouteId == route.RouteId, cancellationToken)
                ?? throw new InvalidOperationException("Route not found.");
            existing.Name = route.Name;
            existing.DistanceNauticalMiles = route.DistanceNauticalMiles;
            existing.OriginPortId = route.OriginPortId;
            existing.DestinationPortId = route.DestinationPortId;
            existing.DefinedByAdminID = route.DefinedByAdminID;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RouteStopRow>> ListStopsAsync(int routeId, CancellationToken cancellationToken = default)
    {
        return await _db.RouteStops.AsNoTracking()
            .Where(s => s.RouteId == routeId)
            .Join(_db.Ports, s => s.PortId, p => p.PortId, (s, p) => new { s, p })
            .OrderBy(x => x.s.StopOrder)
            .Select(x => new RouteStopRow(x.s.RouteId, x.s.PortId, x.p.Name, x.s.StopOrder))
            .ToListAsync(cancellationToken);
    }

    public async Task AddStopAsync(int routeId, int portId, int stopOrder, CancellationToken cancellationToken = default)
    {
        if (!await _db.Routes.AnyAsync(r => r.RouteId == routeId, cancellationToken))
        {
            throw new InvalidOperationException("Route not found.");
        }

        if (!await _db.Ports.AnyAsync(p => p.PortId == portId, cancellationToken))
        {
            throw new InvalidOperationException("Port not found.");
        }

        if (stopOrder <= 0)
        {
            throw new InvalidOperationException("The stop order must be greater than 0.");
        }

        if (await _db.RouteStops.AnyAsync(s => s.RouteId == routeId && s.StopOrder == stopOrder, cancellationToken))
        {
            throw new InvalidOperationException("That stop order is already used on this route.");
        }

        _db.RouteStops.Add(new RouteStop { RouteId = routeId, PortId = portId, StopOrder = stopOrder });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveStopAsync(int routeId, int portId, int stopOrder, CancellationToken cancellationToken = default)
    {
        var stop = await _db.RouteStops.FirstOrDefaultAsync(s => s.RouteId == routeId && s.PortId == portId && s.StopOrder == stopOrder, cancellationToken)
            ?? throw new InvalidOperationException("Route stop not found.");
        _db.RouteStops.Remove(stop);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
