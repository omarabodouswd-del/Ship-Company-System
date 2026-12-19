using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Application.Services;

public interface ICargoService
{
    Task<IReadOnlyList<ShipmentListRow>> ListShipmentsAsync(int? customerId, CancellationToken cancellationToken = default);
    Task<ShipmentListRow?> GetShipmentRowAsync(int shipmentId, CancellationToken cancellationToken = default);
    Task SaveShipmentAsync(Shipment shipment, CancellationToken cancellationToken = default);
    Task TransitionShipmentAsync(int shipmentId, string toStatus, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ContainerListRow>> ListContainersAsync(CancellationToken cancellationToken = default);
    Task<Container?> GetContainerAsync(int containerId, CancellationToken cancellationToken = default);
    Task SaveContainerAsync(Container container, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ClaimListRow>> ListClaimsAsync(int? customerId, CancellationToken cancellationToken = default);
    Task<ClaimListRow?> GetClaimRowAsync(int cargoClaimId, CancellationToken cancellationToken = default);
    Task SubmitClaimAsync(CargoClaim claim, CancellationToken cancellationToken = default);
    Task DecideClaimAsync(int cargoClaimId, string decision, string? resolution, CancellationToken cancellationToken = default);
}
