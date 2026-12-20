using System.Data;
using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Contracts;
using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Data;

namespace ShipCompany.Infrastructure.Services;

public sealed class PortAgentService(ShipCompanyDbContext db) : IPortAgentService
{
    public async Task<PortAgentWorkspace> GetWorkspaceAsync(int agentId)
    {
        var agent = await db.PortAgents.AsNoTracking().Include(x => x.Port).ThenInclude(x => x.Facilities).SingleOrDefaultAsync(x => x.UserID == agentId);
        if (agent is null) throw new InvalidOperationException("The signed-in account is not assigned to a port.");
        var portId = agent.PortID;
        var schedule = db.Voyages.AsNoTracking()
            .Include(x => x.Route).ThenInclude(x => x.OriginPort)
            .Include(x => x.Route).ThenInclude(x => x.DestinationPort)
            .Include(x => x.Route).ThenInclude(x => x.Stops).ThenInclude(x => x.Port)
            .Include(x => x.Vessel)
            .Where(x => x.Status != "Cancelled" && (x.Route.OriginPortID == portId || x.Route.DestinationPortID == portId || x.Route.Stops.Any(s => s.PortID == portId)));
        var shipments = db.Shipments.AsNoTracking()
            .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
            .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
            .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.Stops)
            .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
            .Include(x => x.Containers)
            .Where(x => x.Booking.Status != "Cancelled" && x.Booking.Voyage.Status != "Cancelled"
                && (x.Booking.Voyage.Route.OriginPortID == portId || x.Booking.Voyage.Route.DestinationPortID == portId || x.Booking.Voyage.Route.Stops.Any(s => s.PortID == portId)));
        return new PortAgentWorkspace
        {
            Port = agent.Port,
            Schedule = await schedule.OrderBy(x => x.DepartureDate).ToListAsync(),
            Shipments = await shipments.OrderBy(x => x.Booking.Voyage.DepartureDate).ToListAsync(),
            Containers = await db.Containers.AsNoTracking().Include(x => x.Shipment).ThenInclude(x => x!.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route)
                .Include(x => x.Shipment).ThenInclude(x => x!.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .Where(x => x.Shipment != null && x.Shipment.Booking.Status != "Cancelled" && x.Shipment.Booking.Voyage.Status != "Cancelled"
                    && (x.Shipment.Booking.Voyage.Route.OriginPortID == portId || x.Shipment.Booking.Voyage.Route.DestinationPortID == portId || x.Shipment.Booking.Voyage.Route.Stops.Any(s => s.PortID == portId)))
                .OrderBy(x => x.ContainerNumber).ToListAsync(),
            Incidents = await db.PortIncidents.AsNoTracking().Include(x => x.Shipment).ThenInclude(x => x!.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .Where(x => x.PortID == portId).OrderByDescending(x => x.IncidentDate).ToListAsync()
        };
    }

    public async Task<OperationResult> UpdateShipmentAsync(int agentId, ShipmentOperationForm form)
    {
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var agent = await db.PortAgents.SingleOrDefaultAsync(x => x.UserID == agentId);
            if (agent is null) return OperationResult.Failed("AccessDenied", "Shipment was not changed", "The port agent has no assigned port.");
            var item = await db.Shipments.Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.Stops)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleOrDefaultAsync(x => x.ShipmentID == form.ShipmentID
                    && (x.Booking.Voyage.Route.OriginPortID == agent.PortID || x.Booking.Voyage.Route.DestinationPortID == agent.PortID
                        || x.Booking.Voyage.Route.Stops.Any(stop => stop.PortID == agent.PortID)));
            if (item is null) return Missing("Shipment");
            if (item.Booking.Status == "Cancelled" || item.Booking.Voyage.Status == "Cancelled") return OperationResult.Failed("Conflict", "Shipment was not changed", "Cargo attached to a cancelled booking or voyage cannot be updated.");
            if (!RouteIncludesPort(item.Booking.Voyage.Route, agent.PortID)) return OperationResult.Failed("AccessDenied", "Shipment was not changed", "This shipment is not scheduled through your assigned port.");
            if (form.Status is not "Booked" and not "ReadyForLoading" and not "Loaded" and not "InTransit" and not "Unloaded" and not "Delivered" and not "Delayed" and not "Damaged") return Invalid("Choose a supported cargo status.");
            if (form.CustomsStatus is not "Pending" and not "Cleared" and not "Held") return Invalid("Choose a supported customs status.");
            var voyage = item.Booking.Voyage;
            if (form.Status == "Loaded")
            {
                var weight = await db.Shipments.Where(x => x.Booking.VoyageID == voyage.VoyageID && x.Booking.Status != "Cancelled")
                    .Select(x => (decimal?)x.Weight).SumAsync() ?? 0;
                var volume = await db.Shipments.Where(x => x.Booking.VoyageID == voyage.VoyageID && x.Booking.Status != "Cancelled")
                    .Select(x => (decimal?)x.Volume).SumAsync() ?? 0;
                if (weight > voyage.Vessel.CapacityWeight || volume > voyage.Vessel.CapacityVolume)
                {
                    return OperationResult.Failed("Conflict", "Cargo not approved for departure", "The total cargo weight or volume exceeds this vessel's capacity.");
                }
            }
            item.Status = form.Status;
            item.CustomsStatus = form.CustomsStatus;
            item.CustomsDocument = NullIfEmpty(form.CustomsDocument);
            item.HandledByAgentID = agentId;
            item.HandledOn = DateTime.UtcNow;
            if (voyage.DepartureDate > DateTime.UtcNow && voyage.Status is "Scheduled" or "Boarding")
            {
                var otherCargoIsNotReady = await db.Shipments.AsNoTracking().AnyAsync(x => x.Booking.VoyageID == voyage.VoyageID
                    && x.Booking.Status != "Cancelled" && x.ShipmentID != item.ShipmentID
                    && (x.Status != "Loaded" || x.CustomsStatus != "Cleared"));
                if (item.Status == "Loaded" && item.CustomsStatus == "Cleared" && !otherCargoIsNotReady)
                {
                    voyage.VerifiedByAgentID = agentId;
                    voyage.VerifiedOn = DateTime.UtcNow;
                    voyage.DepartureApproved = true;
                }
                else
                {
                    voyage.VerifiedByAgentID = null;
                    voyage.VerifiedOn = null;
                    voyage.DepartureApproved = false;
                }
            }
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Shipment operation was not saved");
            if (persistError1 is not null) return persistError1;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Shipment operation was not saved");
            if (commitError is not null) return commitError;
            var saved = await db.Shipments.AsNoTracking().Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.Stops)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleAsync(x => x.ShipmentID == form.ShipmentID
                    && (x.Booking.Voyage.Route.OriginPortID == agent.PortID || x.Booking.Voyage.Route.DestinationPortID == agent.PortID
                        || x.Booking.Voyage.Route.Stops.Any(stop => stop.PortID == agent.PortID)));
            return OperationResult.Succeeded("Cargo operation recorded", "Shipment, handling agent, and customs state were refreshed from SQL Server.", new Dictionary<string, string>
            {
                ["Cargo"] = saved.CargoType,
                ["Origin"] = saved.Booking.Voyage.Route.OriginPort.Name,
                ["Vessel"] = $"{saved.Booking.Voyage.Vessel.Name} · {saved.Booking.Voyage.Vessel.IMONumber}",
                ["Operator"] = saved.Booking.Voyage.Vessel.OperatorCompany,
                ["Status"] = saved.Status,
                ["Customs"] = saved.CustomsStatus
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Shipment operation was not saved");
        }
    }

    public async Task<OperationResult> SaveContainerAsync(int agentId, ContainerForm form)
    {
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var agent = await db.PortAgents.SingleOrDefaultAsync(x => x.UserID == agentId);
            if (agent is null) return OperationResult.Failed("AccessDenied", "Container was not saved", "The port agent has no assigned port.");
            if (!form.ShipmentID.HasValue) return Invalid("Select a shipment on your assigned port route. The documented schema has no standalone container-port assignment.");
            var shipment = await db.Shipments.Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.Stops)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleOrDefaultAsync(x => x.ShipmentID == form.ShipmentID.Value
                    && (x.Booking.Voyage.Route.OriginPortID == agent.PortID || x.Booking.Voyage.Route.DestinationPortID == agent.PortID
                        || x.Booking.Voyage.Route.Stops.Any(stop => stop.PortID == agent.PortID)));
            if (shipment is null) return Missing("Shipment");
            if (shipment.Booking.Status == "Cancelled" || shipment.Booking.Voyage.Status == "Cancelled") return OperationResult.Failed("Conflict", "Container was not assigned", "A container cannot be assigned to a cancelled booking or voyage.");
            if (!RouteIncludesPort(shipment.Booking.Voyage.Route, agent.PortID)) return OperationResult.Failed("AccessDenied", "Container was not assigned", "This shipment is not scheduled through your assigned port.");
            var item = form.ContainerID.HasValue
                ? await db.Containers.Include(x => x.Shipment).ThenInclude(x => x!.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.Stops)
                    .SingleOrDefaultAsync(x => x.ContainerID == form.ContainerID.Value && x.Shipment != null
                        && (x.Shipment.Booking.Voyage.Route.OriginPortID == agent.PortID
                            || x.Shipment.Booking.Voyage.Route.DestinationPortID == agent.PortID
                            || x.Shipment.Booking.Voyage.Route.Stops.Any(stop => stop.PortID == agent.PortID)))
                : null;
            if (form.ContainerID.HasValue && item is null) return Missing("Container");
            if (item is not null && item.Shipment is null) return OperationResult.Failed("AccessDenied", "Container was not changed", "An unassigned container has no port ownership in the documented schema.");
            if (item?.Shipment is not null && (item.Shipment.Booking.Status == "Cancelled" || item.Shipment.Booking.Voyage.Status == "Cancelled")) return OperationResult.Failed("Conflict", "Container was not changed", "A container linked to a cancelled booking or voyage cannot be changed.");
            if (item?.Shipment is not null && !RouteIncludesPort(item.Shipment.Booking.Voyage.Route, agent.PortID)) return OperationResult.Failed("AccessDenied", "Container was not changed", "This container is assigned to another port's shipment.");
            if (form.Status is not "Available" and not "Assigned" and not "Loading" and not "InTransit" and not "Unloading" and not "Returned" and not "Damaged") return Invalid("Choose a supported container status.");
            item ??= new Container();
            item.ShipmentID = shipment.ShipmentID;
            item.ContainerNumber = form.ContainerNumber.Trim();
            item.Size = form.Size.Trim();
            item.ContainerType = form.ContainerType.Trim();
            item.Status = form.Status;
            item.YardLocation = NullIfEmpty(form.YardLocation);
            item.AssignedOn = DateTime.UtcNow;
            if (!form.ContainerID.HasValue) db.Containers.Add(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Container was not saved");
            if (persistError1 is not null) return persistError1;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Container was not saved");
            if (commitError is not null) return commitError;
            var saved = await db.Containers.AsNoTracking().Include(x => x.Shipment)
                .SingleAsync(x => x.ContainerID == item.ContainerID && x.ShipmentID == shipment.ShipmentID);
            return OperationResult.Succeeded("Container saved", "The container assignment and yard location were stored in SQL Server.", new Dictionary<string, string>
            {
                ["Container"] = saved.ContainerNumber,
                ["Status"] = saved.Status,
                ["Shipment"] = saved.Shipment?.CargoType ?? "Unassigned",
                ["Vessel"] = $"{shipment.Booking.Voyage.Vessel.Name} · {shipment.Booking.Voyage.Vessel.IMONumber}",
                ["Operator"] = shipment.Booking.Voyage.Vessel.OperatorCompany,
                ["Yard"] = saved.YardLocation ?? "Not recorded"
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Container was not saved");
        }
    }

    public async Task<OperationResult> DeleteContainerAsync(int agentId, int containerId)
    {
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var agent = await db.PortAgents.SingleOrDefaultAsync(x => x.UserID == agentId);
            if (agent is null) return OperationResult.Failed("AccessDenied", "Container was not removed", "The port agent has no assigned port.");
            var item = await db.Containers.Include(x => x.Shipment).ThenInclude(x => x!.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.Stops)
                .Include(x => x.Shipment).ThenInclude(x => x!.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleOrDefaultAsync(x => x.ContainerID == containerId && x.Shipment != null
                    && (x.Shipment.Booking.Voyage.Route.OriginPortID == agent.PortID
                        || x.Shipment.Booking.Voyage.Route.DestinationPortID == agent.PortID
                        || x.Shipment.Booking.Voyage.Route.Stops.Any(stop => stop.PortID == agent.PortID)));
            if (item is null) return Missing("Container");
            if (item.Shipment is null) return OperationResult.Failed("AccessDenied", "Container was not removed", "An unassigned container has no port ownership in the documented schema.");
            if (item.Shipment.Booking.Status == "Cancelled" || item.Shipment.Booking.Voyage.Status == "Cancelled") return OperationResult.Failed("Conflict", "Container was not removed", "A container linked to a cancelled booking or voyage cannot be changed.");
            if (!RouteIncludesPort(item.Shipment.Booking.Voyage.Route, agent.PortID)) return OperationResult.Failed("AccessDenied", "Container was not removed", "This container belongs to another port.");
            var summary = new Dictionary<string, string>
            {
                ["Container"] = item.ContainerNumber,
                ["Vessel"] = $"{item.Shipment.Booking.Voyage.Vessel.Name} · {item.Shipment.Booking.Voyage.Vessel.IMONumber}",
                ["Operator"] = item.Shipment.Booking.Voyage.Vessel.OperatorCompany,
                ["Status"] = item.Status
            };
            db.Containers.Remove(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Container was not removed");
            if (persistError1 is not null) return persistError1;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Container was not removed");
            if (commitError is not null) return commitError;
            var deleteVerification = await DatabaseErrorTranslator.VerifyDeletedAsync(db.Containers.AsNoTracking(), x => x.ContainerID == containerId, "Container was not removed");
            if (deleteVerification is not null) return deleteVerification;
            return OperationResult.Succeeded("Container removed", "The container record was removed from SQL Server.", summary);
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Container was not removed");
        }
    }

    public async Task<OperationResult> SaveIncidentAsync(int agentId, IncidentForm form)
    {
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var agent = await db.PortAgents.SingleOrDefaultAsync(x => x.UserID == agentId);
            if (agent is null) return OperationResult.Failed("AccessDenied", "Incident was not saved", "The port agent has no assigned port.");
            if (form.Severity is not "Low" and not "Medium" and not "High" and not "Critical") return Invalid("Choose a supported incident severity.");
            if (form.IncidentDate == default) return Invalid("An incident date is required.");
            if (form.IncidentDate > DateTime.UtcNow.AddMinutes(5)) return Invalid("An incident date cannot be in the future.");
            if (form.ShipmentID.HasValue)
            {
                var shipment = await db.Shipments.Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.Stops)
                    .SingleOrDefaultAsync(x => x.ShipmentID == form.ShipmentID.Value
                        && (x.Booking.Voyage.Route.OriginPortID == agent.PortID || x.Booking.Voyage.Route.DestinationPortID == agent.PortID
                            || x.Booking.Voyage.Route.Stops.Any(stop => stop.PortID == agent.PortID)));
                if (shipment is null) return Missing("Shipment");
                if (!RouteIncludesPort(shipment.Booking.Voyage.Route, agent.PortID)) return OperationResult.Failed("AccessDenied", "Incident was not saved", "The selected shipment is not scheduled through your assigned port.");
            }
            var item = form.IncidentID.HasValue
                ? await db.PortIncidents.SingleOrDefaultAsync(x => x.IncidentID == form.IncidentID.Value && x.ReportedByAgentID == agentId && x.PortID == agent.PortID)
                : null;
            if (form.IncidentID.HasValue && item is null) return Missing("Port incident");
            item ??= new PortIncident { ReportedByAgentID = agentId, PortID = agent.PortID };
            item.ShipmentID = form.ShipmentID;
            item.IncidentType = form.IncidentType.Trim();
            item.Description = form.Description.Trim();
            item.IncidentDate = form.IncidentDate;
            item.Severity = form.Severity;
            if (!form.IncidentID.HasValue) db.PortIncidents.Add(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Port incident was not saved");
            if (persistError1 is not null) return persistError1;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Port incident was not saved");
            if (commitError is not null) return commitError;
            var saved = await db.PortIncidents.AsNoTracking().Include(x => x.Port)
                .Include(x => x.Shipment).ThenInclude(x => x!.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleAsync(x => x.IncidentID == item.IncidentID && x.ReportedByAgentID == agentId && x.PortID == agent.PortID);
            return OperationResult.Succeeded("Port incident recorded", "The incident and reporter were saved to SQL Server.", new Dictionary<string, string>
            {
                ["Port"] = saved.Port.Name,
                ["Incident"] = saved.IncidentType,
                ["Vessel"] = saved.Shipment is null ? "No shipment linked" : $"{saved.Shipment.Booking.Voyage.Vessel.Name} · {saved.Shipment.Booking.Voyage.Vessel.IMONumber}",
                ["Operator"] = saved.Shipment?.Booking.Voyage.Vessel.OperatorCompany ?? "Not applicable",
                ["Severity"] = saved.Severity,
                ["Date"] = saved.IncidentDate.ToString("O", System.Globalization.CultureInfo.InvariantCulture)
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Port incident was not saved");
        }
    }

    public async Task<OperationResult> DeleteIncidentAsync(int agentId, int incidentId)
    {
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var agent = await db.PortAgents.SingleOrDefaultAsync(x => x.UserID == agentId);
            if (agent is null) return OperationResult.Failed("AccessDenied", "Port incident was not removed", "The port agent has no assigned port.");
            var item = await db.PortIncidents.Include(x => x.Port)
                .Include(x => x.Shipment).ThenInclude(x => x!.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleOrDefaultAsync(x => x.IncidentID == incidentId && x.ReportedByAgentID == agentId && x.PortID == agent.PortID);
            if (item is null) return Missing("Port incident");
            var summary = new Dictionary<string, string>
            {
                ["Port"] = item.Port.Name,
                ["Incident"] = item.IncidentType,
                ["Vessel"] = item.Shipment is null ? "No shipment linked" : $"{item.Shipment.Booking.Voyage.Vessel.Name} · {item.Shipment.Booking.Voyage.Vessel.IMONumber}",
                ["Operator"] = item.Shipment?.Booking.Voyage.Vessel.OperatorCompany ?? "Not applicable"
            };
            db.PortIncidents.Remove(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Port incident was not removed");
            if (persistError1 is not null) return persistError1;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Port incident was not removed");
            if (commitError is not null) return commitError;
            var deleteVerification = await DatabaseErrorTranslator.VerifyDeletedAsync(db.PortIncidents.AsNoTracking(), x => x.IncidentID == incidentId
                && x.ReportedByAgentID == agentId && x.PortID == agent.PortID, "Port incident was not removed");
            if (deleteVerification is not null) return deleteVerification;
            return OperationResult.Succeeded("Port incident removed", "The incident record was removed from SQL Server.", summary);
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Port incident was not removed");
        }
    }

    private static bool RouteIncludesPort(Route route, int portId) => route.OriginPortID == portId || route.DestinationPortID == portId || route.Stops.Any(x => x.PortID == portId);
    private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static OperationResult Missing(string entity) => OperationResult.Failed("Failure", $"{entity} was not found", "Reload the workspace and try again.");
    private static OperationResult Invalid(string message) => OperationResult.Failed("Validation", "The change was not saved", message);
}
