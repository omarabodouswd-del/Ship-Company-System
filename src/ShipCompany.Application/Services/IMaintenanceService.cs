using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Application.Services;

public interface IMaintenanceService
{
    Task<List<MaintenanceListRow>> ListMaintenanceAsync(int? vesselId, CancellationToken cancellationToken = default);
    Task<MaintenanceListRow?> GetMaintenanceRowAsync(int maintenanceId, CancellationToken cancellationToken = default);
    Task<Maintenance> SaveMaintenanceAsync(Maintenance maintenance, CancellationToken cancellationToken = default);
    Task ReviewMaintenanceAsync(int maintenanceId, string decision, DateTime? newStartDate, DateTime? newEndDate, CancellationToken cancellationToken = default);
}
