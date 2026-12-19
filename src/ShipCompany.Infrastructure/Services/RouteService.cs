using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public class RouteService : IRouteService
{
    private readonly ShipCompanyDbContext _db;

    public RouteService(ShipCompanyDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<RouteListRow>> ListRoutesAsync(CancellationToken cancellationToken = default)
    {
        var query =
            from r in _db.Routes.AsNoTracking()
            join op in _db.Ports.AsNoTracking() on r.OriginPortId equals op.PortId
            join dp in _db.Ports.AsNoTracking() on r.DestinationPortId equals dp.PortId
            orderby r.Name
            select new RouteListRow(r.RouteId, r.Name, op.Name, dp.Name, r.DistanceNauticalMiles, r.EstimatedDurationHours, r.IsActive);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<Route?> GetRouteAsync(int routeId, CancellationToken cancellationToken = default)
    {
        return await _db.Routes.AsNoTracking().FirstOrDefaultAsync(r => r.RouteId == routeId, cancellationToken);
    }

    public async Task SaveRouteAsync(Route route, CancellationToken cancellationToken = default)
    {
        if (route.OriginPortId == route.DestinationPortId)
        {
            throw new InvalidOperationException("Origin and destination ports must differ.");
        }

        if (route.DistanceNauticalMiles <= 0 || route.EstimatedDurationHours <= 0)
        {
            throw new InvalidOperationException("Distance and duration must be positive.");
        }

        if (await _db.Routes.AnyAsync(r => r.Name == route.Name && r.RouteId != route.RouteId, cancellationToken))
        {
            throw new InvalidOperationException("A route with this name already exists.");
        }

        if (!await _db.Ports.AnyAsync(p => p.PortId == route.OriginPortId, cancellationToken) ||
            !await _db.Ports.AnyAsync(p => p.PortId == route.DestinationPortId, cancellationToken))
        {
            throw new InvalidOperationException("Port not found.");
        }

        if (route.RouteId == 0)
        {
            _db.Routes.Add(route);
        }
        else
        {
            _db.Routes.Update(route);
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RouteStopRow>> ListStopsAsync(int routeId, CancellationToken cancellationToken = default)
    {
        var query =
            from s in _db.RouteStops.AsNoTracking()
            join p in _db.Ports.AsNoTracking() on s.PortId equals p.PortId
            where s.RouteId == routeId
            orderby s.StopOrder
            select new RouteStopRow(s.RouteStopId, s.RouteId, p.Name, s.StopOrder);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task AddStopAsync(int routeId, int portId, int stopOrder, CancellationToken cancellationToken = default)
    {
        if (stopOrder < 1)
        {
            throw new InvalidOperationException("Stop order must be at least 1.");
        }

        if (!await _db.Routes.AnyAsync(r => r.RouteId == routeId, cancellationToken))
        {
            throw new InvalidOperationException("Route not found.");
        }

        if (!await _db.Ports.AnyAsync(p => p.PortId == portId, cancellationToken))
        {
            throw new InvalidOperationException("Port not found.");
        }

        if (await _db.RouteStops.AnyAsync(s => s.RouteId == routeId && s.StopOrder == stopOrder, cancellationToken))
        {
            throw new InvalidOperationException("This route already has a stop at that position.");
        }

        _db.RouteStops.Add(new RouteStop { RouteId = routeId, PortId = portId, StopOrder = stopOrder });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveStopAsync(int routeStopId, CancellationToken cancellationToken = default)
    {
        var stop = await _db.RouteStops.FirstOrDefaultAsync(s => s.RouteStopId == routeStopId, cancellationToken)
            ?? throw new InvalidOperationException("Stop not found.");
        _db.RouteStops.Remove(stop);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
