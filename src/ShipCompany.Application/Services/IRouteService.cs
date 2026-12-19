using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Application.Services;

public interface IRouteService
{
    Task<IReadOnlyList<RouteListRow>> ListRoutesAsync(CancellationToken cancellationToken = default);
    Task<Route?> GetRouteAsync(int routeId, CancellationToken cancellationToken = default);
    Task SaveRouteAsync(Route route, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RouteStopRow>> ListStopsAsync(int routeId, CancellationToken cancellationToken = default);
    Task AddStopAsync(int routeId, int portId, int stopOrder, CancellationToken cancellationToken = default);
    Task RemoveStopAsync(int routeId, int portId, int stopOrder, CancellationToken cancellationToken = default);
}
