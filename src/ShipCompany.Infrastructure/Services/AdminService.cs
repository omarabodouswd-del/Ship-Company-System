using System.Data;
using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Contracts;
using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Data;

namespace ShipCompany.Infrastructure.Services;

public sealed class AdminService(ShipCompanyDbContext db) : IAdminService
{
    public async Task<AdminOverview> GetOverviewAsync()
    {
        var now = DateTime.UtcNow;
        return new AdminOverview
        {
            VesselCount = await db.Vessels.CountAsync(x => x.Status == "Active"),
            ScheduledVoyageCount = await db.Voyages.CountAsync(x => x.Status == "Scheduled" || x.Status == "Boarding"),
            OpenClaimCount = await db.CargoClaims.CountAsync(x => x.Status == "Submitted" || x.Status == "UnderReview"),
            OverdueInvoiceCount = await db.Invoices.CountAsync(x => x.PaymentStatus != "Paid" && x.DueDate < now && x.Booking.Status != "Cancelled"),
            Revenue = await db.Invoices.Where(x => x.PaymentStatus == "Paid" && x.Booking.Status != "Cancelled").Select(x => (decimal?)x.Amount).SumAsync() ?? 0,
            MaintenanceCost = await db.MaintenanceRecords.Select(x => (decimal?)x.Cost).SumAsync() ?? 0
        };
    }

    public async Task<FleetWorkspace> GetFleetAsync()
    {
        return new FleetWorkspace
        {
            VesselTypes = await db.VesselTypes.AsNoTracking().OrderBy(x => x.TypeName).ToListAsync(),
            Vessels = await db.Vessels.AsNoTracking().Include(x => x.VesselType).OrderBy(x => x.Name).ToListAsync(),
            OperatorCompanies = await db.Vessels.AsNoTracking().Select(x => x.OperatorCompany).Distinct().OrderBy(x => x).ToListAsync(),
            Certificates = await db.VesselCertificates.AsNoTracking().Include(x => x.Vessel).OrderBy(x => x.ExpiryDate).ToListAsync(),
            MaintenanceRecords = await db.MaintenanceRecords.AsNoTracking().Include(x => x.Vessel).Include(x => x.ReviewedByAdmin).ThenInclude(x => x!.User).OrderByDescending(x => x.RequestDate).ToListAsync()
        };
    }

    public async Task<NetworkWorkspace> GetNetworkAsync()
    {
        return new NetworkWorkspace
        {
            Ports = await db.Ports.AsNoTracking().Include(x => x.Facilities).OrderBy(x => x.Name).ToListAsync(),
            Routes = await db.Routes.AsNoTracking().Include(x => x.OriginPort).Include(x => x.DestinationPort)
                .Include(x => x.Voyages).ThenInclude(x => x.Vessel).OrderBy(x => x.RouteName).ToListAsync(),
            RouteStops = await db.RouteStops.AsNoTracking().Include(x => x.Route).ThenInclude(x => x.Voyages).ThenInclude(x => x.Vessel)
                .Include(x => x.Port).OrderBy(x => x.RouteID).ThenBy(x => x.StopOrder).ToListAsync(),
            Voyages = await db.Voyages.AsNoTracking().Include(x => x.Route).ThenInclude(x => x.OriginPort).Include(x => x.Route).ThenInclude(x => x.DestinationPort).Include(x => x.Vessel).OrderBy(x => x.DepartureDate).ToListAsync(),
            Vessels = await db.Vessels.AsNoTracking().OrderBy(x => x.Name).ToListAsync()
        };
    }

    public async Task<ClaimsWorkspace> GetClaimsAsync()
    {
        return new ClaimsWorkspace
        {
            Claims = await db.CargoClaims.AsNoTracking()
                .Include(x => x.Customer).ThenInclude(x => x.User)
                .Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .Include(x => x.ResolvedByAdmin).ThenInclude(x => x!.User)
                .OrderByDescending(x => x.ClaimDate)
                .ToListAsync()
        };
    }

    public async Task<AccountsWorkspace> GetAccountsAsync()
    {
        var users = await db.Users.AsNoTracking()
            .Include(x => x.Admin)
            .Include(x => x.Customer)
            .Include(x => x.PortAgent).ThenInclude(x => x!.Port)
            .Include(x => x.CrewManager)
            .OrderBy(x => x.FullName)
            .ToListAsync();
        var accounts = users.Select(x => new AccountRow
        {
            UserID = x.UserID,
            Username = x.Username,
            FullName = x.FullName,
            Email = x.Email,
            Phone = x.Phone,
            Role = GetRole(x),
            PortID = x.PortAgent?.PortID,
            PortName = x.PortAgent?.Port.Name,
            JobTitle = x.PortAgent?.JobTitle,
            ShiftType = x.PortAgent?.ShiftType,
            StartDate = x.PortAgent?.StartDate,
            Department = x.CrewManager?.Department,
            OfficeLocation = x.CrewManager?.OfficeLocation,
            CustomerType = x.Customer?.CustomerType,
            CompanyName = x.Customer?.CompanyName,
            TaxNumber = x.Customer?.TaxNumber,
            Street = x.Customer?.Street,
            City = x.Customer?.City,
            Country = x.Customer?.Country,
            IsFirstAdmin = x.Admin?.IsFirstAdmin ?? false
        }).ToList();
        return new AccountsWorkspace
        {
            Accounts = accounts,
            Ports = await db.Ports.AsNoTracking().OrderBy(x => x.Name).ToListAsync()
        };
    }

    public async Task<AdminRequestsWorkspace> GetRequestsAsync(int page)
    {
        const int pageSize = 25;
        var totalRequests = await db.Bookings.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalRequests / (double)pageSize));
        var currentPage = Math.Clamp(page, 1, totalPages);
        var bookings = await db.Bookings.AsNoTracking()
            .Include(x => x.Customer).ThenInclude(x => x.User)
            .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
            .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
            .Include(x => x.Voyage).ThenInclude(x => x.Vessel)
            .Include(x => x.Shipments)
            .Include(x => x.Invoice)
            .OrderByDescending(x => x.BookedOn).ThenByDescending(x => x.BookingID)
            .Skip((currentPage - 1) * pageSize).Take(pageSize)
            .ToListAsync();
        var bookingIds = bookings.Select(x => x.BookingID).ToArray();
        var claimCounts = bookingIds.Length == 0
            ? new Dictionary<int, int>()
            : await db.CargoClaims.AsNoTracking()
                .Where(x => bookingIds.Contains(x.Shipment.BookingID))
                .GroupBy(x => x.Shipment.BookingID)
                .Select(group => new { BookingID = group.Key, Count = group.Count() })
                .ToDictionaryAsync(x => x.BookingID, x => x.Count);

        return new AdminRequestsWorkspace
        {
            Requests = bookings.Select(x => MapAdminBookingRow(x, claimCounts.GetValueOrDefault(x.BookingID))).ToList(),
            Page = currentPage,
            TotalPages = totalPages,
            TotalRequests = totalRequests
        };
    }

    public async Task<AdminRequestDetailsViewModel?> GetRequestDetailsAsync(int bookingId)
    {
        var booking = await db.Bookings.AsNoTracking()
            .Include(x => x.Customer).ThenInclude(x => x.User)
            .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
            .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
            .Include(x => x.Voyage).ThenInclude(x => x.Vessel)
            .Include(x => x.Shipments).ThenInclude(x => x.HandledByAgent).ThenInclude(x => x!.User)
            .Include(x => x.Invoice)
            .SingleOrDefaultAsync(x => x.BookingID == bookingId);
        if (booking is null) return null;

        var shipmentIds = booking.Shipments.Select(x => x.ShipmentID).ToArray();
        var claims = shipmentIds.Length == 0
            ? new List<CargoClaim>()
            : await db.CargoClaims.AsNoTracking().Where(x => shipmentIds.Contains(x.ShipmentID))
                .Include(x => x.Shipment)
                .Include(x => x.ResolvedByAdmin).ThenInclude(x => x!.User)
                .OrderByDescending(x => x.ClaimDate).ToListAsync();
        var incidents = shipmentIds.Length == 0
            ? new List<PortIncident>()
            : await db.PortIncidents.AsNoTracking()
                .Where(x => x.ShipmentID.HasValue && shipmentIds.Contains(x.ShipmentID.Value))
                .Include(x => x.Port)
                .Include(x => x.Shipment)
                .Include(x => x.ReportedByAgent).ThenInclude(x => x!.User)
                .OrderByDescending(x => x.IncidentDate).ToListAsync();

        return new AdminRequestDetailsViewModel
        {
            Booking = MapAdminBookingRow(booking, claims.Count),
            Shipments = booking.Shipments.Select(x => MapAdminShipmentRow(x, booking)).ToList(),
            Invoice = booking.Invoice is null ? null : MapAdminInvoiceRow(booking.Invoice),
            Claims = claims.Select(MapAdminClaimRow).ToList(),
            Incidents = incidents.Select(MapAdminIncidentRow).ToList(),
            StatusHistory = BuildCustomerStatusHistory(new[] { booking }, claims, incidents)
        };
    }

    public async Task<AdminCustomerProfileViewModel?> GetCustomerProfileAsync(int customerId)
    {
        var customer = await db.Customers.AsNoTracking().Where(x => x.UserID == customerId)
            .Select(x => new
            {
                x.UserID,
                x.CustomerType,
                x.CompanyName,
                x.TaxNumber,
                x.Street,
                x.City,
                x.Country,
                x.User.Username,
                x.User.FullName,
                x.User.Email,
                x.User.Phone
            })
            .SingleOrDefaultAsync();
        if (customer is null) return null;

        var bookings = await db.Bookings.AsNoTracking().Where(x => x.CustomerID == customerId)
            .Include(x => x.Customer).ThenInclude(x => x.User)
            .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
            .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
            .Include(x => x.Voyage).ThenInclude(x => x.Vessel)
            .Include(x => x.Shipments).ThenInclude(x => x.HandledByAgent).ThenInclude(x => x!.User)
            .Include(x => x.Invoice)
            .OrderByDescending(x => x.BookedOn).ThenByDescending(x => x.BookingID)
            .ToListAsync();
        var shipmentIds = bookings.SelectMany(x => x.Shipments).Select(x => x.ShipmentID).ToArray();
        var claims = await db.CargoClaims.AsNoTracking().Where(x => x.CustomerID == customerId)
            .Include(x => x.Shipment)
            .Include(x => x.ResolvedByAdmin).ThenInclude(x => x!.User)
            .OrderByDescending(x => x.ClaimDate).ToListAsync();
        var incidents = shipmentIds.Length == 0
            ? new List<PortIncident>()
            : await db.PortIncidents.AsNoTracking()
                .Where(x => x.ShipmentID.HasValue && shipmentIds.Contains(x.ShipmentID.Value))
                .Include(x => x.Port)
                .Include(x => x.Shipment)
                .Include(x => x.ReportedByAgent).ThenInclude(x => x!.User)
                .OrderByDescending(x => x.IncidentDate).ToListAsync();
        var allShipments = bookings.SelectMany(x => x.Shipments.Select(shipment => new { Shipment = shipment, Booking = x })).ToList();
        var invoices = bookings.Where(x => x.Invoice is not null).Select(x => x.Invoice!).ToList();

        return new AdminCustomerProfileViewModel
        {
            CustomerID = customer.UserID,
            Username = customer.Username,
            FullName = customer.FullName,
            Email = customer.Email,
            Phone = customer.Phone,
            CustomerType = customer.CustomerType,
            CompanyName = customer.CompanyName,
            TaxNumber = customer.TaxNumber,
            Street = customer.Street,
            City = customer.City,
            Country = customer.Country,
            Bookings = bookings.Select(x => MapAdminBookingRow(x, claims.Count(claim => claim.Shipment.BookingID == x.BookingID))).ToList(),
            Shipments = allShipments.Select(x => MapAdminShipmentRow(x.Shipment, x.Booking)).ToList(),
            Invoices = invoices.Select(MapAdminInvoiceRow).ToList(),
            Claims = claims.Select(MapAdminClaimRow).ToList(),
            Incidents = incidents.Select(MapAdminIncidentRow).ToList(),
            StatusHistory = BuildCustomerStatusHistory(bookings, claims, incidents)
        };
    }

    public async Task<OperationResult> UpdateBookingStatusAsync(AdminBookingStatusForm form)
    {
        if (form.Status is not "Pending" and not "Confirmed" and not "Cancelled" and not "Completed")
            return Invalid("Choose a supported booking state.");
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var booking = await db.Bookings.Include(x => x.Invoice).SingleOrDefaultAsync(x => x.BookingID == form.BookingID);
            if (booking is null) return Missing("Booking");
            if (form.Status == "Cancelled" && booking.Invoice?.PaymentStatus == "Paid")
                return OperationResult.Failed("Conflict", "Booking status was not updated", "A paid booking cannot be cancelled because the schema has no refund transaction record.");
            booking.Status = form.Status;
            var persistError = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Booking request status was not saved");
            if (persistError is not null) return persistError;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Booking request status was not saved");
            if (commitError is not null) return commitError;
            var saved = await db.Bookings.AsNoTracking()
                .Include(x => x.Customer).ThenInclude(x => x.User)
                .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleAsync(x => x.BookingID == form.BookingID);
            return Success("Booking status updated", "The booking status was committed and reloaded from SQL Server.", new Dictionary<string, string>
            {
                ["Customer"] = saved.Customer.User.FullName,
                ["Route"] = $"{saved.Voyage.Route.OriginPort.Name} to {saved.Voyage.Route.DestinationPort.Name}",
                ["Vessel"] = saved.Voyage.Vessel.Name,
                ["Status"] = saved.Status
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Booking request status was not saved");
        }
    }

    public async Task<OperationResult> UpdateShipmentStatusAsync(AdminShipmentStatusForm form)
    {
        if (form.Status is not "Booked" and not "ReadyForLoading" and not "Loaded" and not "InTransit" and not "Unloaded" and not "Delivered" and not "Delayed" and not "Damaged")
            return Invalid("Choose a supported shipment state.");
        if (form.CustomsStatus is not "Pending" and not "Cleared" and not "Held")
            return Invalid("Choose a supported customs state.");
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var shipment = await db.Shipments.SingleOrDefaultAsync(x => x.ShipmentID == form.ShipmentID && x.BookingID == form.BookingID);
            if (shipment is null) return Missing("Shipment");
            shipment.Status = form.Status;
            shipment.CustomsStatus = form.CustomsStatus;
            var persistError = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Shipment status was not saved");
            if (persistError is not null) return persistError;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Shipment status was not saved");
            if (commitError is not null) return commitError;
            var saved = await db.Shipments.AsNoTracking()
                .Include(x => x.Booking).ThenInclude(x => x.Customer).ThenInclude(x => x.User)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleAsync(x => x.ShipmentID == form.ShipmentID && x.BookingID == form.BookingID);
            return Success("Shipment status updated", "The shipment and customs statuses were committed and reloaded from SQL Server.", new Dictionary<string, string>
            {
                ["Customer"] = saved.Booking.Customer.User.FullName,
                ["Cargo"] = saved.CargoType,
                ["Route"] = $"{saved.Booking.Voyage.Route.OriginPort.Name} to {saved.Booking.Voyage.Route.DestinationPort.Name}",
                ["Vessel"] = saved.Booking.Voyage.Vessel.Name,
                ["Shipment status"] = saved.Status,
                ["Customs status"] = saved.CustomsStatus
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Shipment status was not saved");
        }
    }

    public async Task<OperationResult> SaveVesselTypeAsync(VesselTypeForm form)
    {
        try
        {
            var item = form.TypeID.HasValue ? await db.VesselTypes.FindAsync(form.TypeID.Value) : null;
            if (form.TypeID.HasValue && item is null) return Missing("Vessel type");
            item ??= new VesselType();
            item.TypeName = form.TypeName.Trim();
            item.Description = NullIfEmpty(form.Description);
            if (!form.TypeID.HasValue) db.VesselTypes.Add(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Vessel type was not saved");
            if (persistError1 is not null) return persistError1;
            var saved = await db.VesselTypes.AsNoTracking().SingleAsync(x => x.TypeID == item.TypeID);
            return Success("Vessel type saved", saved.TypeName, new Dictionary<string, string> { ["Vessel type"] = saved.TypeName, ["Description"] = saved.Description ?? "Not supplied" });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Vessel type was not saved");
        }
    }

    public async Task<OperationResult> DeleteVesselTypeAsync(int typeId)
    {
        try
        {
            var item = await db.VesselTypes.FindAsync(typeId);
            if (item is null) return Missing("Vessel type");
            db.VesselTypes.Remove(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Vessel type was not removed");
            if (persistError1 is not null) return persistError1;
            var deleteVerification = await DatabaseErrorTranslator.VerifyDeletedAsync(db.VesselTypes.AsNoTracking(), x => x.TypeID == typeId, "Vessel type was not removed");
            if (deleteVerification is not null) return deleteVerification;
            return Success("Vessel type removed", item.TypeName, new Dictionary<string, string> { ["Removed"] = item.TypeName });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Vessel type was not removed");
        }
    }

    public async Task<OperationResult> SaveVesselAsync(VesselForm form, int adminId)
    {
        try
        {
            var item = form.VesselID.HasValue ? await db.Vessels.FindAsync(form.VesselID.Value) : null;
            if (form.VesselID.HasValue && item is null) return Missing("Vessel");
            if (!await db.VesselTypes.AnyAsync(x => x.TypeID == form.TypeID)) return Missing("Vessel type");
            if (form.Status is not "Active" and not "Maintenance" and not "Retired") return Invalid("Vessel status is not supported.");
            item ??= new Vessel { RegisteredByAdminID = adminId, RegisteredOn = DateTime.UtcNow };
            item.IMONumber = form.IMONumber.Trim();
            item.Name = form.Name.Trim();
            item.OperatorCompany = form.OperatorCompany.Trim();
            item.CapacityWeight = form.CapacityWeight;
            item.CapacityVolume = form.CapacityVolume;
            item.YearBuilt = form.YearBuilt;
            item.Status = form.Status;
            item.TypeID = form.TypeID;
            if (!form.VesselID.HasValue) db.Vessels.Add(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Vessel was not saved");
            if (persistError1 is not null) return persistError1;
            var saved = await db.Vessels.AsNoTracking().Include(x => x.VesselType).SingleAsync(x => x.VesselID == item.VesselID);
            return Success("Vessel saved", saved.Name, new Dictionary<string, string>
            {
                ["Vessel"] = saved.Name,
                ["IMO / synthetic ID"] = saved.IMONumber,
                ["Operator"] = saved.OperatorCompany,
                ["Type"] = saved.VesselType.TypeName,
                ["Status"] = saved.Status
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Vessel was not saved");
        }
    }

    public async Task<OperationResult> DeleteVesselAsync(int vesselId)
    {
        try
        {
            var item = await db.Vessels.FindAsync(vesselId);
            if (item is null) return Missing("Vessel");
            db.Vessels.Remove(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Vessel was not removed");
            if (persistError1 is not null) return persistError1;
            var deleteVerification = await DatabaseErrorTranslator.VerifyDeletedAsync(db.Vessels.AsNoTracking(), x => x.VesselID == vesselId, "Vessel was not removed");
            if (deleteVerification is not null) return deleteVerification;
            return Success("Vessel removed", item.Name, new Dictionary<string, string>
            {
                ["Removed"] = item.Name,
                ["IMO / synthetic ID"] = item.IMONumber,
                ["Operator"] = item.OperatorCompany
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Vessel was not removed");
        }
    }

    public async Task<OperationResult> SaveCertificateAsync(CertificateForm form)
    {
        try
        {
            if (form.IssueDate == default || form.ExpiryDate == default) return Invalid("Certificate issue and expiry dates are required.");
            if (form.ExpiryDate.Date < form.IssueDate.Date) return Invalid("The expiry date must be on or after the issue date.");
            var item = form.CertificateID.HasValue ? await db.VesselCertificates.FindAsync(form.CertificateID.Value) : null;
            if (form.CertificateID.HasValue && item is null) return Missing("Vessel certificate");
            if (!await db.Vessels.AnyAsync(x => x.VesselID == form.VesselID)) return Missing("Vessel");
            item ??= new VesselCertificate();
            item.VesselID = form.VesselID;
            item.CertificateType = form.CertificateType.Trim();
            item.Insurer = form.Insurer.Trim();
            item.IssueDate = form.IssueDate.Date;
            item.ExpiryDate = form.ExpiryDate.Date;
            if (!form.CertificateID.HasValue) db.VesselCertificates.Add(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Vessel certificate was not saved");
            if (persistError1 is not null) return persistError1;
            var saved = await db.VesselCertificates.AsNoTracking().Include(x => x.Vessel).SingleAsync(x => x.CertificateID == item.CertificateID);
            return Success("Vessel certificate saved", saved.CertificateType, new Dictionary<string, string>
            {
                ["Vessel"] = $"{saved.Vessel.Name} · {saved.Vessel.IMONumber}",
                ["Operator"] = saved.Vessel.OperatorCompany,
                ["Certificate"] = saved.CertificateType,
                ["Expiry"] = saved.ExpiryDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Vessel certificate was not saved");
        }
    }

    public async Task<OperationResult> DeleteCertificateAsync(int certificateId)
    {
        try
        {
            var item = await db.VesselCertificates.Include(x => x.Vessel).SingleOrDefaultAsync(x => x.CertificateID == certificateId);
            if (item is null) return Missing("Vessel certificate");
            var summary = new Dictionary<string, string>
            {
                ["Vessel"] = $"{item.Vessel.Name} · {item.Vessel.IMONumber}",
                ["Operator"] = item.Vessel.OperatorCompany,
                ["Certificate"] = item.CertificateType
            };
            db.VesselCertificates.Remove(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Vessel certificate was not removed");
            if (persistError1 is not null) return persistError1;
            var deleteVerification = await DatabaseErrorTranslator.VerifyDeletedAsync(db.VesselCertificates.AsNoTracking(), x => x.CertificateID == certificateId, "Vessel certificate was not removed");
            if (deleteVerification is not null) return deleteVerification;
            return Success("Vessel certificate removed", item.CertificateType, summary);
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Vessel certificate was not removed");
        }
    }

    public async Task<OperationResult> SaveMaintenanceAsync(MaintenanceForm form, int adminId)
    {
        try
        {
            if (form.RequestDate == default) return Invalid("A maintenance request date is required.");
            if ((form.ScheduledDate.HasValue && form.ScheduledDate.Value.Date < form.RequestDate.Date)
                || (form.CompletionDate.HasValue && form.CompletionDate.Value.Date < form.RequestDate.Date)
                || (form.ScheduledDate.HasValue && form.CompletionDate.HasValue && form.CompletionDate.Value.Date < form.ScheduledDate.Value.Date))
            {
                return Invalid("Scheduled and completion dates cannot precede the request date or scheduled work.");
            }
            if (form.Status is not "Requested" and not "Approved" and not "Rejected" and not "Scheduled" and not "InProgress" and not "Completed" and not "Rescheduled") return Invalid("Maintenance status is not supported.");
            var item = form.MaintenanceID.HasValue ? await db.MaintenanceRecords.FindAsync(form.MaintenanceID.Value) : null;
            if (form.MaintenanceID.HasValue && item is null) return Missing("Maintenance record");
            if (!await db.Vessels.AnyAsync(x => x.VesselID == form.VesselID)) return Missing("Vessel");
            item ??= new MaintenanceRecord { ReviewedByAdminID = null, ReviewedOn = null };
            item.VesselID = form.VesselID;
            item.Description = form.Description.Trim();
            item.RequestDate = form.RequestDate.Date;
            item.ScheduledDate = form.ScheduledDate?.Date;
            item.CompletionDate = form.CompletionDate?.Date;
            item.Cost = form.Cost;
            item.Status = form.Status;
            if (form.Status == "Requested")
            {
                item.ReviewedByAdminID = null;
                item.ReviewedOn = null;
            }
            else
            {
                item.ReviewedByAdminID = adminId;
                item.ReviewedOn = DateTime.UtcNow;
            }
            if (!form.MaintenanceID.HasValue) db.MaintenanceRecords.Add(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Maintenance record was not saved");
            if (persistError1 is not null) return persistError1;
            var saved = await db.MaintenanceRecords.AsNoTracking().Include(x => x.Vessel).SingleAsync(x => x.MaintenanceID == item.MaintenanceID);
            return Success("Maintenance record saved", saved.Vessel.Name, new Dictionary<string, string>
            {
                ["Vessel"] = $"{saved.Vessel.Name} · {saved.Vessel.IMONumber}",
                ["Operator"] = saved.Vessel.OperatorCompany,
                ["Status"] = saved.Status,
                ["Cost"] = saved.Cost.ToString("N2", System.Globalization.CultureInfo.InvariantCulture)
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Maintenance record was not saved");
        }
    }

    public async Task<OperationResult> DeleteMaintenanceAsync(int maintenanceId)
    {
        try
        {
            var item = await db.MaintenanceRecords.Include(x => x.Vessel).SingleOrDefaultAsync(x => x.MaintenanceID == maintenanceId);
            if (item is null) return Missing("Maintenance record");
            var summary = new Dictionary<string, string>
            {
                ["Vessel"] = $"{item.Vessel.Name} · {item.Vessel.IMONumber}",
                ["Operator"] = item.Vessel.OperatorCompany,
                ["Status"] = item.Status
            };
            db.MaintenanceRecords.Remove(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Maintenance record was not removed");
            if (persistError1 is not null) return persistError1;
            var deleteVerification = await DatabaseErrorTranslator.VerifyDeletedAsync(db.MaintenanceRecords.AsNoTracking(), x => x.MaintenanceID == maintenanceId, "Maintenance record was not removed");
            if (deleteVerification is not null) return deleteVerification;
            return Success("Maintenance record removed", item.Vessel.Name, summary);
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Maintenance record was not removed");
        }
    }

    public async Task<OperationResult> ReviewMaintenanceAsync(MaintenanceReviewForm form, int adminId)
    {
        try
        {
            var item = await db.MaintenanceRecords.Include(x => x.Vessel).SingleOrDefaultAsync(x => x.MaintenanceID == form.MaintenanceID);
            if (item is null) return Missing("Maintenance record");
            if (form.Status is not "Approved" and not "Rejected" and not "Scheduled" and not "InProgress" and not "Completed" and not "Rescheduled") return Invalid("Choose an approved, rejected, scheduled, in-progress, completed, or rescheduled state.");
            if ((form.Status is "Scheduled" or "Rescheduled") && !form.ScheduledDate.HasValue) return Invalid("A scheduled date is required for this maintenance decision.");
            if (form.Status == "Completed" && !form.CompletionDate.HasValue) return Invalid("A completion date is required to close the maintenance record.");
            if (form.ScheduledDate.HasValue && form.ScheduledDate.Value.Date < item.RequestDate.Date) return Invalid("The scheduled date cannot precede the request date.");
            if (form.CompletionDate.HasValue && form.CompletionDate.Value.Date < item.RequestDate.Date) return Invalid("The completion date cannot precede the request date.");
            var scheduledDate = form.ScheduledDate?.Date ?? item.ScheduledDate?.Date;
            if (form.CompletionDate.HasValue && scheduledDate.HasValue && form.CompletionDate.Value.Date < scheduledDate.Value) return Invalid("The completion date cannot precede the scheduled date.");
            item.Status = form.Status;
            if (form.ScheduledDate.HasValue) item.ScheduledDate = form.ScheduledDate.Value.Date;
            if (form.CompletionDate.HasValue) item.CompletionDate = form.CompletionDate.Value.Date;
            item.Cost = form.Cost;
            item.ReviewedByAdminID = adminId;
            item.ReviewedOn = DateTime.UtcNow;
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Maintenance decision was not saved");
            if (persistError1 is not null) return persistError1;
            var saved = await db.MaintenanceRecords.AsNoTracking().Include(x => x.Vessel).SingleAsync(x => x.MaintenanceID == item.MaintenanceID);
            return Success("Maintenance decision saved", saved.Status, new Dictionary<string, string>
            {
                ["Vessel"] = $"{saved.Vessel.Name} · {saved.Vessel.IMONumber}",
                ["Operator"] = saved.Vessel.OperatorCompany,
                ["Decision"] = saved.Status,
                ["Review date"] = saved.ReviewedOn?.ToString("u", System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Maintenance decision was not saved");
        }
    }

    public async Task<OperationResult> SavePortAsync(PortForm form)
    {
        try
        {
            var item = form.PortID.HasValue ? await db.Ports.Include(x => x.Facilities).SingleOrDefaultAsync(x => x.PortID == form.PortID.Value) : null;
            if (form.PortID.HasValue && item is null) return Missing("Port");
            item ??= new Port();
            item.Name = form.Name.Trim();
            item.Country = form.Country.Trim();
            item.City = form.City.Trim();
            item.Latitude = form.Latitude;
            item.Longitude = form.Longitude;
            var requestedFacilities = form.Facilities.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            if (requestedFacilities.Any(x => x.Length > 100)) return Invalid("Each port facility must be 100 characters or fewer.");
            if (!form.PortID.HasValue)
            {
                foreach (var facility in requestedFacilities) item.Facilities.Add(new PortFacility { Port = item, Facility = facility });
                db.Ports.Add(item);
            }
            else
            {
                var existingFacilities = item.Facilities.ToList();
                foreach (var facility in existingFacilities.Where(existing => !requestedFacilities.Contains(existing.Facility, StringComparer.OrdinalIgnoreCase)))
                {
                    db.PortFacilities.Remove(facility);
                }
                foreach (var facility in requestedFacilities.Where(requested => existingFacilities.All(existing => !string.Equals(existing.Facility, requested, StringComparison.OrdinalIgnoreCase))))
                {
                    item.Facilities.Add(new PortFacility { Port = item, Facility = facility });
                }
            }
            await using var transaction = await db.Database.BeginTransactionAsync();
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Port was not saved");
            if (persistError1 is not null) return persistError1;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Port was not saved");
            if (commitError is not null) return commitError;
            var saved = await db.Ports.AsNoTracking().Include(x => x.Facilities).SingleAsync(x => x.PortID == item.PortID);
            return Success("Port saved", saved.Name, new Dictionary<string, string>
            {
                ["Port"] = $"{saved.Name}, {saved.Country}",
                ["Facilities"] = string.Join(", ", saved.Facilities.Select(x => x.Facility))
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Port was not saved");
        }
    }

    public async Task<OperationResult> DeletePortAsync(int portId)
    {
        try
        {
            var item = await db.Ports.FindAsync(portId);
            if (item is null) return Missing("Port");
            db.Ports.Remove(item);
            await using var transaction = await db.Database.BeginTransactionAsync();
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Port was not removed");
            if (persistError1 is not null) return persistError1;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Port was not removed");
            if (commitError is not null) return commitError;
            var deleteVerification = await DatabaseErrorTranslator.VerifyDeletedAsync(db.Ports.AsNoTracking(), x => x.PortID == portId, "Port was not removed");
            if (deleteVerification is not null) return deleteVerification;
            return Success("Port removed", item.Name, new Dictionary<string, string> { ["Removed"] = $"{item.Name}, {item.Country}" });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Port was not removed");
        }
    }

    public async Task<OperationResult> SaveRouteAsync(RouteForm form, int adminId)
    {
        try
        {
            if (form.OriginPortID == form.DestinationPortID) return Invalid("Origin and destination must be different ports.");
            if (!await db.Ports.AnyAsync(x => x.PortID == form.OriginPortID) || !await db.Ports.AnyAsync(x => x.PortID == form.DestinationPortID)) return Missing("Port");
            var item = form.RouteID.HasValue ? await db.Routes.FindAsync(form.RouteID.Value) : null;
            if (form.RouteID.HasValue && item is null) return Missing("Route");
            item ??= new Route { DefinedByAdminID = adminId };
            item.RouteName = form.RouteName.Trim();
            item.DistanceNM = form.DistanceNM;
            item.OriginPortID = form.OriginPortID;
            item.DestinationPortID = form.DestinationPortID;
            if (!form.RouteID.HasValue) db.Routes.Add(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Route was not saved");
            if (persistError1 is not null) return persistError1;
            var saved = await db.Routes.AsNoTracking().Include(x => x.OriginPort).Include(x => x.DestinationPort).SingleAsync(x => x.RouteID == item.RouteID);
            return Success("Route saved", saved.RouteName, new Dictionary<string, string>
            {
                ["Route"] = saved.RouteName,
                ["Origin"] = saved.OriginPort.Name,
                ["Destination"] = saved.DestinationPort.Name,
                ["Distance"] = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:N0} nautical miles", saved.DistanceNM)
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Route was not saved");
        }
    }

    public async Task<OperationResult> DeleteRouteAsync(int routeId)
    {
        try
        {
            var item = await db.Routes.FindAsync(routeId);
            if (item is null) return Missing("Route");
            db.Routes.Remove(item);
            await using var transaction = await db.Database.BeginTransactionAsync();
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Route was not removed");
            if (persistError1 is not null) return persistError1;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Route was not removed");
            if (commitError is not null) return commitError;
            var deleteVerification = await DatabaseErrorTranslator.VerifyDeletedAsync(db.Routes.AsNoTracking(), x => x.RouteID == routeId, "Route was not removed");
            if (deleteVerification is not null) return deleteVerification;
            return Success("Route removed", item.RouteName, new Dictionary<string, string> { ["Removed"] = item.RouteName });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Route was not removed");
        }
    }

    public async Task<OperationResult> SaveRouteStopAsync(RouteStopForm form)
    {
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var route = await db.Routes.SingleOrDefaultAsync(x => x.RouteID == form.RouteID);
            if (route is null) return Missing("Route");
            var port = await db.Ports.SingleOrDefaultAsync(x => x.PortID == form.PortID);
            if (port is null) return Missing("Port");
            if (port.PortID == route.OriginPortID || port.PortID == route.DestinationPortID) return Invalid("An origin or destination port cannot also be an intermediate stop.");
            var existing = await db.RouteStops.SingleOrDefaultAsync(x => x.RouteID == form.RouteID && x.StopOrder == form.StopOrder);
            if (existing is not null && existing.PortID != form.PortID)
            {
                db.RouteStops.Remove(existing);
                var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Route stop was not saved");
                if (persistError1 is not null) return persistError1;
            }
            if (existing is null || existing.PortID != form.PortID)
            {
                db.RouteStops.Add(new RouteStop { RouteID = form.RouteID, PortID = form.PortID, StopOrder = form.StopOrder });
            }
            var persistError2 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Route stop was not saved");
            if (persistError2 is not null) return persistError2;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Route stop was not saved");
            if (commitError is not null) return commitError;
            var saved = await db.RouteStops.AsNoTracking().Include(x => x.Route).Include(x => x.Port)
                .SingleAsync(x => x.RouteID == form.RouteID && x.PortID == form.PortID && x.StopOrder == form.StopOrder);
            return Success("Route stop saved", saved.Port.Name, new Dictionary<string, string>
            {
                ["Route"] = saved.Route.RouteName,
                ["Intermediate port"] = saved.Port.Name,
                ["Stop order"] = saved.StopOrder.ToString(System.Globalization.CultureInfo.InvariantCulture)
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Route stop was not saved");
        }
    }

    public async Task<OperationResult> DeleteRouteStopAsync(int routeId, int portId, int stopOrder)
    {
        try
        {
            var item = await db.RouteStops.Include(x => x.Route).Include(x => x.Port).SingleOrDefaultAsync(x => x.RouteID == routeId && x.PortID == portId && x.StopOrder == stopOrder);
            if (item is null) return Missing("Route stop");
            var summary = new Dictionary<string, string> { ["Route"] = item.Route.RouteName, ["Port"] = item.Port.Name, ["Stop order"] = item.StopOrder.ToString(System.Globalization.CultureInfo.InvariantCulture) };
            db.RouteStops.Remove(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Route stop was not removed");
            if (persistError1 is not null) return persistError1;
            var deleteVerification = await DatabaseErrorTranslator.VerifyDeletedAsync(db.RouteStops.AsNoTracking(), x => x.RouteID == routeId && x.PortID == portId && x.StopOrder == stopOrder, "Route stop was not removed");
            if (deleteVerification is not null) return deleteVerification;
            return Success("Route stop removed", item.Port.Name, summary);
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Route stop was not removed");
        }
    }

    public async Task<OperationResult> SaveVoyageAsync(VoyageForm form, int adminId)
    {
        try
        {
            if (form.DepartureDate == default || form.ArrivalDate == default || form.ArrivalDate <= form.DepartureDate) return Invalid("A valid departure and a later arrival date are required.");
            if (form.Status is not "Scheduled" and not "Boarding" and not "InTransit" and not "Arrived" and not "Completed" and not "Cancelled") return Invalid("Voyage status is not supported.");
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            if (!await db.Routes.AnyAsync(x => x.RouteID == form.RouteID)) return Missing("Route");
            var vessel = await db.Vessels.SingleOrDefaultAsync(x => x.VesselID == form.VesselID);
            if (vessel is null) return Missing("Vessel");
            var currentId = form.VoyageID ?? 0;
            var hasOverlap = await db.Voyages.AnyAsync(x => x.VesselID == form.VesselID && x.VoyageID != currentId && x.Status != "Cancelled" && form.DepartureDate < x.ArrivalDate && form.ArrivalDate > x.DepartureDate);
            if (hasOverlap) return OperationResult.Failed("Conflict", "Voyage not scheduled", "This vessel already has a voyage during the selected dates.");
            var item = form.VoyageID.HasValue ? await db.Voyages.SingleOrDefaultAsync(x => x.VoyageID == form.VoyageID.Value) : null;
            if (form.VoyageID.HasValue && item is null) return Missing("Voyage");
            if (item is not null)
            {
                var cargo = await db.Shipments.Where(x => x.Booking.VoyageID == item.VoyageID && x.Booking.Status != "Cancelled").GroupBy(x => x.Booking.VoyageID)
                    .Select(x => new { Weight = x.Sum(y => y.Weight), Volume = x.Sum(y => y.Volume) }).SingleOrDefaultAsync();
                if (cargo is not null && (cargo.Weight > vessel.CapacityWeight || cargo.Volume > vessel.CapacityVolume)) return OperationResult.Failed("Conflict", "Voyage not updated", "The selected vessel cannot carry the cargo currently booked on this voyage.");
                if (item.RouteID != form.RouteID || item.VesselID != form.VesselID || item.DepartureDate != form.DepartureDate || item.ArrivalDate != form.ArrivalDate)
                {
                    item.VerifiedByAgentID = null;
                    item.VerifiedOn = null;
                    item.DepartureApproved = false;
                }
            }
            item ??= new Voyage { ScheduledByAdminID = adminId, ScheduledOn = DateTime.UtcNow };
            item.RouteID = form.RouteID;
            item.VesselID = form.VesselID;
            item.DepartureDate = form.DepartureDate;
            item.ArrivalDate = form.ArrivalDate;
            item.Status = form.Status;
            if (!form.VoyageID.HasValue) db.Voyages.Add(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Voyage was not saved");
            if (persistError1 is not null) return persistError1;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Voyage was not saved");
            if (commitError is not null) return commitError;
            var saved = await db.Voyages.AsNoTracking().Include(x => x.Route).ThenInclude(x => x.OriginPort).Include(x => x.Route).ThenInclude(x => x.DestinationPort).Include(x => x.Vessel).SingleAsync(x => x.VoyageID == item.VoyageID);
            return Success("Voyage saved", saved.Vessel.Name, new Dictionary<string, string>
            {
                ["Vessel"] = $"{saved.Vessel.Name} · {saved.Vessel.IMONumber}",
                ["Operator"] = saved.Vessel.OperatorCompany,
                ["Route"] = $"{saved.Route.OriginPort.Name} to {saved.Route.DestinationPort.Name}",
                ["Departure"] = saved.DepartureDate.ToString("O", System.Globalization.CultureInfo.InvariantCulture),
                ["Arrival"] = saved.ArrivalDate.ToString("O", System.Globalization.CultureInfo.InvariantCulture),
                ["Status"] = saved.Status
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Voyage was not saved");
        }
    }

    public async Task<OperationResult> DeleteVoyageAsync(int voyageId)
    {
        try
        {
            var item = await db.Voyages.Include(x => x.Vessel).SingleOrDefaultAsync(x => x.VoyageID == voyageId);
            if (item is null) return Missing("Voyage");
            db.Voyages.Remove(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Voyage was not removed");
            if (persistError1 is not null) return persistError1;
            var deleteVerification = await DatabaseErrorTranslator.VerifyDeletedAsync(db.Voyages.AsNoTracking(), x => x.VoyageID == voyageId, "Voyage was not removed");
            if (deleteVerification is not null) return deleteVerification;
            return Success("Voyage removed", item.Vessel.Name, new Dictionary<string, string>
            {
                ["Vessel"] = $"{item.Vessel.Name} · {item.Vessel.IMONumber}",
                ["Operator"] = item.Vessel.OperatorCompany,
                ["Departure"] = item.DepartureDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Voyage was not removed");
        }
    }

    public async Task<OperationResult> ResolveClaimAsync(ClaimResolutionForm form, int adminId)
    {
        if (form.Status is not "Submitted" and not "UnderReview" and not "Approved" and not "Rejected" and not "Resolved")
        {
            return Invalid("Choose a supported claim state: Submitted, Under review, Approved, Rejected, or Resolved.");
        }

        var requiresResolution = form.Status is "Approved" or "Rejected" or "Resolved";
        if (requiresResolution && string.IsNullOrWhiteSpace(form.Resolution))
        {
            return OperationResult.Failed(
                "Validation",
                "Cargo claim was not updated",
                $"A resolution note is required for the {form.Status} decision. No claim fields were changed. Return to claims, reselect this decision, enter a note, and resubmit.");
        }

        try
        {
            await using (var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable))
            {
                var item = await db.CargoClaims.SingleOrDefaultAsync(x => x.ClaimID == form.ClaimID);
                if (item is null) return Missing("Cargo claim");

                item.Status = form.Status;
                item.Resolution = requiresResolution ? NullIfEmpty(form.Resolution) : null;
                item.ResolvedByAdminID = requiresResolution ? adminId : null;
                item.ResolvedOn = requiresResolution ? DateTime.UtcNow : null;

                var persistError = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Cargo claim was not updated");
                if (persistError is not null) return persistError;
                var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Cargo claim was not updated");
                if (commitError is not null) return commitError;
            }

            var saved = await db.CargoClaims.AsNoTracking().Include(x => x.Customer).ThenInclude(x => x.User)
                .Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .Include(x => x.ResolvedByAdmin).ThenInclude(x => x!.User)
                .SingleAsync(x => x.ClaimID == form.ClaimID);
            var decisionLabel = saved.Status == "UnderReview" ? "Under review" : saved.Status;
            return Success("Cargo claim updated", $"The {decisionLabel} decision was committed and reloaded from SQL Server.", new Dictionary<string, string>
            {
                ["Customer"] = saved.Customer.User.FullName,
                ["Claim type"] = saved.ClaimType,
                ["Route"] = $"{saved.Shipment.Booking.Voyage.Route.OriginPort.Name} to {saved.Shipment.Booking.Voyage.Route.DestinationPort.Name}",
                ["Vessel"] = $"{saved.Shipment.Booking.Voyage.Vessel.Name} · {saved.Shipment.Booking.Voyage.Vessel.IMONumber}",
                ["Operator"] = saved.Shipment.Booking.Voyage.Vessel.OperatorCompany,
                ["Decision"] = decisionLabel,
                ["Resolution note"] = string.IsNullOrWhiteSpace(saved.Resolution) ? "Not recorded" : "Recorded",
                ["Reviewed by"] = saved.ResolvedByAdmin?.User.FullName ?? "Not assigned",
                ["Resolved on"] = saved.ResolvedOn?.ToString("u", System.Globalization.CultureInfo.InvariantCulture) ?? "Not resolved"
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Cargo claim was not updated");
        }
    }

    public async Task<OperationResult> DeleteClaimAsync(int claimId)
    {
        try
        {
            var item = await db.CargoClaims.Include(x => x.Customer).ThenInclude(x => x.User)
                .Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleOrDefaultAsync(x => x.ClaimID == claimId);
            if (item is null) return Missing("Cargo claim");
            var summary = new Dictionary<string, string>
            {
                ["Customer"] = item.Customer.User.FullName,
                ["Claim type"] = item.ClaimType,
                ["Route"] = $"{item.Shipment.Booking.Voyage.Route.OriginPort.Name} to {item.Shipment.Booking.Voyage.Route.DestinationPort.Name}",
                ["Vessel"] = $"{item.Shipment.Booking.Voyage.Vessel.Name} · {item.Shipment.Booking.Voyage.Vessel.IMONumber}",
                ["Operator"] = item.Shipment.Booking.Voyage.Vessel.OperatorCompany
            };
            db.CargoClaims.Remove(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Cargo claim was not removed");
            if (persistError1 is not null) return persistError1;
            var deleteVerification = await DatabaseErrorTranslator.VerifyDeletedAsync(db.CargoClaims.AsNoTracking(), x => x.ClaimID == claimId, "Cargo claim was not removed");
            if (deleteVerification is not null) return deleteVerification;
            return Success("Cargo claim removed", item.Customer.User.FullName, summary);

        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Cargo claim was not removed");
        }
    }

    public async Task<OperationResult> SaveAccountAsync(AccountForm form, int adminId)
    {
        try
        {
            if (form.Role is not "Admin" and not "Customer" and not "PortAgent" and not "CrewManager") return Invalid("Choose one of the four documented account roles.");
            var isNew = !form.UserID.HasValue;
            if (isNew && string.IsNullOrWhiteSpace(form.Password)) return Invalid("A password of at least 12 characters is required for a new account.");
            if (!string.IsNullOrWhiteSpace(form.Password) && form.Password.Length < 12) return Invalid("Passwords must contain at least 12 characters.");
            if (form.Role == "Customer" && form.CustomerType is not "Individual" and not "Company") return Invalid("Choose an individual or company customer type.");
            if (form.Role == "Customer" && form.CustomerType == "Company" && string.IsNullOrWhiteSpace(form.CompanyName)) return Invalid("A company name is required for a company customer.");
            if (form.Role == "PortAgent" && (!form.PortID.HasValue || !await db.Ports.AnyAsync(x => x.PortID == form.PortID.Value))) return Missing("Port");
            var user = form.UserID.HasValue
                ? await db.Users.Include(x => x.Admin).Include(x => x.Customer).Include(x => x.PortAgent).Include(x => x.CrewManager).SingleOrDefaultAsync(x => x.UserID == form.UserID.Value)
                : null;
            if (form.UserID.HasValue && user is null) return Missing("Account");
            if (user is not null && GetRole(user) != form.Role) return OperationResult.Failed("Conflict", "Account role was not changed", "Account roles cannot be changed after creation. Create a new account with the required role.");
            user ??= new User();
            user.Username = form.Username.Trim();
            user.FullName = form.FullName.Trim();
            user.Email = form.Email.Trim();
            user.Phone = NullIfEmpty(form.Phone);
            if (!string.IsNullOrWhiteSpace(form.Password)) user.Password = BCrypt.Net.BCrypt.HashPassword(form.Password, 12);
            if (form.Role == "Admin")
            {
                if (user.Admin is null)
                {
                    user.Admin = new Admin { User = user, IsFirstAdmin = false, CreatedOn = DateTime.UtcNow, CreatedByAdminID = adminId };
                }
            }
            else if (form.Role == "Customer")
            {
                user.Customer ??= new Customer { User = user };
                user.Customer.CustomerType = form.CustomerType ?? "Individual";
                user.Customer.CompanyName = NullIfEmpty(form.CompanyName);
                user.Customer.TaxNumber = NullIfEmpty(form.TaxNumber);
                user.Customer.Street = NullIfEmpty(form.Street);
                user.Customer.City = NullIfEmpty(form.City);
                user.Customer.Country = NullIfEmpty(form.Country);
            }
            else if (form.Role == "PortAgent")
            {
                user.PortAgent ??= new PortAgent { User = user };
                user.PortAgent.JobTitle = string.IsNullOrWhiteSpace(form.JobTitle) ? "Port Agent" : form.JobTitle.Trim();
                user.PortAgent.ShiftType = form.ShiftType is "Day" or "Night" or "Rotating" ? form.ShiftType : "Day";
                user.PortAgent.StartDate = form.StartDate?.Date ?? DateTime.UtcNow.Date;
                user.PortAgent.PortID = form.PortID!.Value;
            }
            else
            {
                user.CrewManager ??= new CrewManager { User = user };
                user.CrewManager.Department = string.IsNullOrWhiteSpace(form.Department) ? "Crew Operations" : form.Department.Trim();
                user.CrewManager.OfficeLocation = NullIfEmpty(form.OfficeLocation);
            }
            if (isNew) db.Users.Add(user);
            await using var transaction = await db.Database.BeginTransactionAsync();
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Account was not saved");
            if (persistError1 is not null) return persistError1;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Account was not saved");
            if (commitError is not null) return commitError;
            var saved = await db.Users.AsNoTracking().Include(x => x.Admin).Include(x => x.Customer)
                .Include(x => x.PortAgent).Include(x => x.CrewManager).SingleAsync(x => x.UserID == user.UserID);
            return Success("Account saved", saved.FullName, new Dictionary<string, string>
            {
                ["Account"] = saved.FullName,
                ["Username"] = saved.Username,
                ["Role"] = GetRole(saved),
                ["Email"] = saved.Email
            });

        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Account was not saved");
        }
    }

    public async Task<OperationResult> ResetAccountPasswordAsync(AdminPasswordResetForm form)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(form.NewPassword) || form.NewPassword.Length < 12)
            {
                return Invalid("Passwords must contain at least 12 characters.");
            }
            if (!string.Equals(form.NewPassword, form.ConfirmPassword, StringComparison.Ordinal))
            {
                return Invalid("The password confirmation does not match.");
            }

            var account = await db.Users.SingleOrDefaultAsync(x => x.UserID == form.UserID);
            if (account is null) return Missing("Account");
            account.Password = BCrypt.Net.BCrypt.HashPassword(form.NewPassword, 12);
            var persistError = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Password was not reset");
            if (persistError is not null) return persistError;

            var saved = await db.Users.AsNoTracking()
                .Where(x => x.UserID == form.UserID)
                .Select(x => new { x.FullName, x.Password })
                .SingleOrDefaultAsync();
            if (saved is null || !BCrypt.Net.BCrypt.Verify(form.NewPassword, saved.Password))
            {
                return OperationResult.Failed("Failure", "Password reset was not confirmed", "SQL Server did not return a valid password hash for the account. Reload the accounts list before retrying.");
            }

            return Success("Password reset", "The password change was saved and verified from SQL Server.", new Dictionary<string, string>
            {
                ["Account"] = saved.FullName,
                ["Password"] = "Updated"
            });

        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Password was not reset");
        }
    }

    public async Task<OperationResult> DeleteAccountAsync(int userId, int adminId)
    {
        try
        {
            if (userId == adminId) return OperationResult.Failed("Conflict", "Account was not deleted", "You cannot delete the account currently in use.");
            var user = await db.Users.Include(x => x.Admin).Include(x => x.Customer).Include(x => x.PortAgent).Include(x => x.CrewManager).SingleOrDefaultAsync(x => x.UserID == userId);
            if (user is null) return Missing("Account");
            if (user.Admin?.IsFirstAdmin == true) return OperationResult.Failed("Conflict", "Account was not deleted", "The first administrator is protected from deletion.");
            var role = GetRole(user);
            var summary = new Dictionary<string, string> { ["Account"] = user.FullName, ["Role"] = role };
            db.Users.Remove(user);
            await using var transaction = await db.Database.BeginTransactionAsync();
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Account was not removed");
            if (persistError1 is not null) return persistError1;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Account was not removed");
            if (commitError is not null) return commitError;
            var deleteVerification = await DatabaseErrorTranslator.VerifyDeletedAsync(db.Users.AsNoTracking(), x => x.UserID == userId, "Account was not removed");
            if (deleteVerification is not null) return deleteVerification;
            return Success("Account removed", user.FullName, summary);

        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Account was not removed");
        }
    }

    private static AdminBookingRow MapAdminBookingRow(Booking booking, int claimCount) => new()
    {
        BookingID = booking.BookingID,
        CustomerID = booking.CustomerID,
        CustomerName = booking.Customer.User.FullName,
        Username = booking.Customer.User.Username,
        Email = booking.Customer.User.Email,
        Phone = booking.Customer.User.Phone,
        CustomerType = booking.Customer.CustomerType,
        CompanyName = booking.Customer.CompanyName,
        TaxNumber = booking.Customer.TaxNumber,
        Street = booking.Customer.Street,
        City = booking.Customer.City,
        Country = booking.Customer.Country,
        RouteID = booking.Voyage.Route.RouteID,
        RouteName = booking.Voyage.Route.RouteName,
        OriginPortID = booking.Voyage.Route.OriginPortID,
        OriginPortName = booking.Voyage.Route.OriginPort.Name,
        DestinationPortID = booking.Voyage.Route.DestinationPortID,
        DestinationPortName = booking.Voyage.Route.DestinationPort.Name,
        VesselName = booking.Voyage.Vessel.Name,
        VesselNumber = booking.Voyage.Vessel.IMONumber,
        OperatorCompany = booking.Voyage.Vessel.OperatorCompany,
        DepartureDate = booking.Voyage.DepartureDate,
        ArrivalDate = booking.Voyage.ArrivalDate,
        BookingDate = booking.BookingDate,
        BookedOn = booking.BookedOn,
        CutoffDate = booking.CutoffDate,
        BookingStatus = booking.Status,
        CancellationFee = booking.CancellationFee,
        CargoTypes = booking.Shipments.Select(x => x.CargoType).ToList(),
        ShipmentCount = booking.Shipments.Count,
        InvoiceStatus = booking.Invoice?.PaymentStatus,
        InvoiceAmount = booking.Invoice?.Amount,
        ClaimCount = claimCount
    };

    private static AdminShipmentRow MapAdminShipmentRow(Shipment shipment, Booking booking) => new()
    {
        ShipmentID = shipment.ShipmentID,
        BookingID = booking.BookingID,
        CargoType = shipment.CargoType,
        Weight = shipment.Weight,
        Volume = shipment.Volume,
        ContainerCount = shipment.ContainerCount,
        Status = shipment.Status,
        CustomsStatus = shipment.CustomsStatus,
        CustomsDocument = shipment.CustomsDocument,
        HandledOn = shipment.HandledOn,
        HandledBy = shipment.HandledByAgent?.User.FullName,
        RouteID = booking.Voyage.Route.RouteID,
        RouteName = booking.Voyage.Route.RouteName,
        OriginPortID = booking.Voyage.Route.OriginPortID,
        OriginPortName = booking.Voyage.Route.OriginPort.Name,
        DestinationPortID = booking.Voyage.Route.DestinationPortID,
        DestinationPortName = booking.Voyage.Route.DestinationPort.Name,
        VesselName = booking.Voyage.Vessel.Name,
        DepartureDate = booking.Voyage.DepartureDate
    };

    private static AdminInvoiceRow MapAdminInvoiceRow(Invoice invoice) => new()
    {
        InvoiceID = invoice.InvoiceID,
        BookingID = invoice.BookingID,
        Amount = invoice.Amount,
        IssueDate = invoice.IssueDate,
        DueDate = invoice.DueDate,
        PaymentStatus = invoice.PaymentStatus,
        PaymentMethod = invoice.PaymentMethod,
        PaymentDate = invoice.PaymentDate
    };

    private static AdminClaimRow MapAdminClaimRow(CargoClaim claim) => new()
    {
        ClaimID = claim.ClaimID,
        BookingID = claim.Shipment.BookingID,
        ShipmentID = claim.ShipmentID,
        CargoType = claim.Shipment.CargoType,
        ClaimType = claim.ClaimType,
        Description = claim.Description,
        ClaimDate = claim.ClaimDate,
        Status = claim.Status,
        Resolution = claim.Resolution,
        ResolvedOn = claim.ResolvedOn,
        ResolvedBy = claim.ResolvedByAdmin?.User.FullName
    };

    private static AdminIncidentRow MapAdminIncidentRow(PortIncident incident) => new()
    {
        IncidentID = incident.IncidentID,
        ShipmentID = incident.ShipmentID,
        BookingID = incident.Shipment?.BookingID,
        IncidentType = incident.IncidentType,
        Description = incident.Description,
        IncidentDate = incident.IncidentDate,
        Severity = incident.Severity,
        PortID = incident.PortID,
        PortName = incident.Port.Name,
        CargoType = incident.Shipment?.CargoType,
        ReportedBy = incident.ReportedByAgent.User.FullName
    };

    private static IReadOnlyList<CustomerStatusHistoryEntry> BuildCustomerStatusHistory(
        IEnumerable<Booking> bookings,
        IEnumerable<CargoClaim> claims,
        IEnumerable<PortIncident> incidents)
    {
        var history = new List<CustomerStatusHistoryEntry>();
        foreach (var booking in bookings)
        {
            if (booking.BookedOn != default)
            {
                history.Add(new CustomerStatusHistoryEntry
                {
                    OccurredOn = booking.BookedOn,
                    EventKey = "Booking request received",
                    Reference = booking.Voyage.Route.RouteName,
                    ReferenceRouteID = booking.Voyage.Route.RouteID,
                    ReferenceOriginPortID = booking.Voyage.Route.OriginPortID,
                    ReferenceDestinationPortID = booking.Voyage.Route.DestinationPortID
                });
            }
            if (booking.Invoice is not null)
            {
                history.Add(new CustomerStatusHistoryEntry
                {
                    OccurredOn = booking.Invoice.IssueDate,
                    EventKey = "Invoice issued",
                    Reference = booking.Voyage.Route.RouteName,
                    ReferenceRouteID = booking.Voyage.Route.RouteID,
                    ReferenceOriginPortID = booking.Voyage.Route.OriginPortID,
                    ReferenceDestinationPortID = booking.Voyage.Route.DestinationPortID
                });
                if (booking.Invoice.PaymentDate.HasValue)
                {
                    history.Add(new CustomerStatusHistoryEntry
                    {
                        OccurredOn = booking.Invoice.PaymentDate.Value,
                        EventKey = "Payment recorded",
                        StatusKey = booking.Invoice.PaymentStatus,
                        Reference = booking.Voyage.Route.RouteName,
                        ReferenceRouteID = booking.Voyage.Route.RouteID,
                        ReferenceOriginPortID = booking.Voyage.Route.OriginPortID,
                        ReferenceDestinationPortID = booking.Voyage.Route.DestinationPortID
                    });
                }
            }
            foreach (var shipment in booking.Shipments.Where(x => x.HandledOn.HasValue))
            {
                history.Add(new CustomerStatusHistoryEntry
                {
                    OccurredOn = shipment.HandledOn!.Value,
                    EventKey = "Shipment status recorded",
                    StatusKey = shipment.Status,
                    Reference = shipment.CargoType
                });
            }
        }
        foreach (var claim in claims)
        {
            history.Add(new CustomerStatusHistoryEntry
            {
                OccurredOn = claim.ClaimDate,
                EventKey = "Cargo claim submitted",
                StatusKey = "Submitted",
                Reference = claim.ClaimType
            });
            if (claim.ResolvedOn.HasValue)
            {
                history.Add(new CustomerStatusHistoryEntry
                {
                    OccurredOn = claim.ResolvedOn.Value,
                    EventKey = "Claim decision recorded",
                    StatusKey = claim.Status,
                    Reference = claim.ClaimType
                });
            }
        }
        foreach (var incident in incidents)
        {
            history.Add(new CustomerStatusHistoryEntry
            {
                OccurredOn = incident.IncidentDate,
                EventKey = "Shipment incident reported",
                Reference = incident.IncidentType
            });
        }
        return history.OrderByDescending(x => x.OccurredOn).ToList();
    }

    private static string GetRole(User user)
    {
        if (user.Admin is not null) return "Admin";
        if (user.Customer is not null) return "Customer";
        if (user.PortAgent is not null) return "PortAgent";
        if (user.CrewManager is not null) return "CrewManager";
        return "Unassigned";
    }

    private static OperationResult Success(string title, string message, IReadOnlyDictionary<string, string> summary) => OperationResult.Succeeded(title, message, summary);
    private static OperationResult Missing(string entity) => OperationResult.Failed("Failure", $"{entity} was not found", "Reload the workspace and try again.");
    private static OperationResult Invalid(string message) => OperationResult.Failed("Validation", "The change was not saved", message);
    private static OperationResult Conflict(string entity, string message) => OperationResult.Failed("Conflict", $"{entity} change was not saved", message);
    private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
