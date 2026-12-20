using System.Data;
using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Contracts;
using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Data;

namespace ShipCompany.Infrastructure.Services;

public sealed class CustomerService(ShipCompanyDbContext db) : ICustomerService
{
    public async Task<CustomerWorkspace> GetWorkspaceAsync(int customerId, VoyageSearchForm search)
    {
        var now = DateTime.UtcNow;
        var earliestBookableDeparture = now.AddDays(2);
        await db.Invoices.Where(x => x.Booking.CustomerID == customerId && x.PaymentStatus == "Unpaid" && x.DueDate < now && x.Booking.Status != "Cancelled")
            .ExecuteUpdateAsync(update => update.SetProperty(x => x.PaymentStatus, "Overdue"));
        var profile = await db.Customers.AsNoTracking()
            .Where(x => x.UserID == customerId)
            .Select(x => new CustomerProfileViewModel
            {
                Username = x.User.Username,
                FullName = x.User.FullName,
                Email = x.User.Email,
                Phone = x.User.Phone,
                CustomerType = x.CustomerType,
                CompanyName = x.CompanyName,
                TaxNumber = x.TaxNumber,
                Street = x.Street,
                City = x.City,
                Country = x.Country
            })
            .SingleOrDefaultAsync();
        IQueryable<Voyage> voyages = db.Voyages.AsNoTracking()
            .Include(x => x.Route).ThenInclude(x => x.OriginPort)
            .Include(x => x.Route).ThenInclude(x => x.DestinationPort)
            .Include(x => x.Vessel)
            .Where(x => (x.Status == "Scheduled" || x.Status == "Boarding") && x.DepartureDate > earliestBookableDeparture && x.Vessel.Status == "Active"
                && (db.Shipments.Where(s => s.Booking.VoyageID == x.VoyageID && s.Booking.Status != "Cancelled").Select(s => (decimal?)s.Weight).Sum() ?? 0) < x.Vessel.CapacityWeight
                && (db.Shipments.Where(s => s.Booking.VoyageID == x.VoyageID && s.Booking.Status != "Cancelled").Select(s => (decimal?)s.Volume).Sum() ?? 0) < x.Vessel.CapacityVolume);
        if (search.OriginPortID.HasValue) voyages = voyages.Where(x => x.Route.OriginPortID == search.OriginPortID.Value);
        if (search.DestinationPortID.HasValue) voyages = voyages.Where(x => x.Route.DestinationPortID == search.DestinationPortID.Value);
        if (search.DepartureOn.HasValue)
        {
            var day = search.DepartureOn.Value.Date;
            voyages = voyages.Where(x => x.DepartureDate.Date == day);
        }
        return new CustomerWorkspace
        {
            Profile = profile,
            Search = search,
            Ports = await db.Ports.AsNoTracking().OrderBy(x => x.Name).ToListAsync(),
            SearchResults = await voyages.OrderBy(x => x.DepartureDate).ToListAsync(),
            Bookings = await db.Bookings.AsNoTracking()
                .Where(x => x.CustomerID == customerId)
                .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Voyage).ThenInclude(x => x.Vessel)
                .Include(x => x.Invoice)
                .Include(x => x.Shipments)
                .OrderByDescending(x => x.BookedOn).ToListAsync(),
            Shipments = await db.Shipments.AsNoTracking()
                .Where(x => x.Booking.CustomerID == customerId)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .Include(x => x.Containers)
                .OrderByDescending(x => x.Booking.BookedOn).ToListAsync(),
            Invoices = await db.Invoices.AsNoTracking()
                .Where(x => x.Booking.CustomerID == customerId)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .OrderByDescending(x => x.IssueDate).ToListAsync(),
            Claims = await db.CargoClaims.AsNoTracking()
                .Where(x => x.CustomerID == customerId)
                .Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .OrderByDescending(x => x.ClaimDate).ToListAsync()
        };
    }

    public async Task<OperationResult> SaveProfileAsync(int customerId, CustomerProfileForm form)
    {
        if (form.CustomerType is not "Individual" and not "Company") return Invalid("Choose an individual or company account type.");
        if (string.IsNullOrWhiteSpace(form.FullName) || string.IsNullOrWhiteSpace(form.Email)) return Invalid("Full name and email are required.");
        if (form.CustomerType == "Company" && string.IsNullOrWhiteSpace(form.CompanyName)) return Invalid("A company name is required for a company account.");
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var customer = await db.Customers.Include(x => x.User).SingleOrDefaultAsync(x => x.UserID == customerId);
            if (customer is null) return Missing("Customer profile");
            if (customer.User is null) return OperationResult.Failed("Failure", "Profile was not saved", "The customer account is missing its linked user record. Contact the system administrator.");
            customer.User.FullName = form.FullName.Trim();
            customer.User.Email = form.Email.Trim();
            customer.User.Phone = NullIfEmpty(form.Phone);
            customer.CustomerType = form.CustomerType;
            customer.CompanyName = NullIfEmpty(form.CompanyName);
            customer.TaxNumber = NullIfEmpty(form.TaxNumber);
            customer.Street = NullIfEmpty(form.Street);
            customer.City = NullIfEmpty(form.City);
            customer.Country = NullIfEmpty(form.Country);
            var persistError = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Profile was not saved");
            if (persistError is not null) return persistError;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Profile was not saved");
            if (commitError is not null) return commitError;
            var saved = await db.Customers.AsNoTracking().Include(x => x.User).SingleOrDefaultAsync(x => x.UserID == customerId);
            if (saved is null || saved.User is null || saved.UserID != saved.User.UserID)
            {
                return OperationResult.Failed("Failure", "Profile was saved but not confirmed", "SQL Server did not return the linked customer and user profile after saving. Reload the workspace before retrying.");
            }
            return OperationResult.Succeeded("Profile updated", "Your customer and contact details were committed and reloaded from SQL Server.", new Dictionary<string, string>
            {
                ["Account"] = saved.User.FullName,
                ["Email"] = saved.User.Email,
                ["Account type"] = saved.CustomerType
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Profile was not saved");
        }
    }

    public async Task<OperationResult> SaveBookingAsync(int customerId, BookingForm form)
    {
        try
        {
            if (form.BookingDate == default) return Invalid("A requested booking date is required.");
            if (form.BookingDate.Date > DateTime.UtcNow.Date) return Invalid("The requested booking date cannot be in the future.");
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var voyage = await db.Voyages.Include(x => x.Vessel).Include(x => x.Route).ThenInclude(x => x.OriginPort).Include(x => x.Route).ThenInclude(x => x.DestinationPort)
                .SingleOrDefaultAsync(x => x.VoyageID == form.VoyageID);
            if (voyage is null) return Missing("Voyage");
            if (voyage.Vessel is null || voyage.Route is null) return OperationResult.Failed("Failure", "Booking was not saved", "The selected voyage is missing its route or vessel details. Choose another sailing or contact the system administrator.");
            if ((voyage.Status is not "Scheduled" and not "Boarding") || voyage.DepartureDate <= DateTime.UtcNow || voyage.Vessel.Status != "Active") return OperationResult.Failed("Conflict", "Booking was not saved", "The selected voyage is no longer available for booking.");
            var cutoffDate = voyage.DepartureDate.AddDays(-2);
            if (cutoffDate <= DateTime.UtcNow) return OperationResult.Failed("Conflict", "Booking was not saved", "The booking window has closed for the selected voyage.");
            if (form.BookingDate.Date > cutoffDate.Date) return Invalid("The requested booking date is after the voyage booking cutoff.");
            var booking = form.BookingID.HasValue
                ? await db.Bookings.Include(x => x.Shipments).Include(x => x.Invoice).SingleOrDefaultAsync(x => x.BookingID == form.BookingID.Value && x.CustomerID == customerId)
                : null;
            if (form.BookingID.HasValue && booking is null) return Missing("Booking");
            if (booking is not null && (booking.Status == "Cancelled" || booking.CutoffDate <= DateTime.UtcNow)) return OperationResult.Failed("Conflict", "Booking was not changed", "The booking is cancelled or has passed its modification cutoff.");
            if (booking?.Invoice?.PaymentStatus == "Paid") return OperationResult.Failed("Conflict", "Booking was not changed", "A paid booking cannot be modified. Submit a claim if the cargo needs review.");
            var currentShipment = booking?.Shipments.FirstOrDefault();
            var excludedBookingId = booking?.BookingID ?? 0;
            var currentWeight = await db.Shipments.Where(x => x.Booking.VoyageID == voyage.VoyageID && x.BookingID != excludedBookingId && x.Booking.Status != "Cancelled")
                .Select(x => (decimal?)x.Weight).SumAsync() ?? 0;
            var currentVolume = await db.Shipments.Where(x => x.Booking.VoyageID == voyage.VoyageID && x.BookingID != excludedBookingId && x.Booking.Status != "Cancelled")
                .Select(x => (decimal?)x.Volume).SumAsync() ?? 0;
            if (currentWeight + form.Weight > voyage.Vessel.CapacityWeight || currentVolume + form.Volume > voyage.Vessel.CapacityVolume)
            {
                return OperationResult.Failed("Conflict", "Booking exceeds vessel capacity", "The requested cargo weight or volume exceeds the remaining capacity on this voyage.");
            }

            var isNew = booking is null;
            if (isNew)
            {
                booking = new Booking
                {
                    CustomerID = customerId,
                    VoyageID = voyage.VoyageID,
                    BookingDate = form.BookingDate.Date,
                    CutoffDate = cutoffDate,
                    BookedOn = DateTime.UtcNow,
                    Status = "Pending",
                    CancellationFee = 0
                };
                currentShipment = new Shipment
                {
                    CargoType = form.CargoType.Trim(),
                    Weight = form.Weight,
                    Volume = form.Volume,
                    ContainerCount = form.ContainerCount,
                    Status = "Booked",
                    CustomsStatus = "Pending"
                };
                booking.Shipments.Add(currentShipment);
                booking.Invoice = new Invoice
                {
                    Amount = form.InvoiceAmount,
                    IssueDate = DateTime.UtcNow.Date,
                    DueDate = DateTime.UtcNow.Date.AddDays(30),
                    PaymentStatus = "Unpaid"
                };
                db.Bookings.Add(booking);
            }
            else
            {
                booking!.VoyageID = voyage.VoyageID;
                booking.BookingDate = form.BookingDate.Date;
                booking.CutoffDate = cutoffDate;
                booking.Status = "Pending";
                if (currentShipment is null)
                {
                    currentShipment = new Shipment { BookingID = booking.BookingID, Status = "Booked", CustomsStatus = "Pending" };
                    booking.Shipments.Add(currentShipment);
                }
                currentShipment.CargoType = form.CargoType.Trim();
                currentShipment.Weight = form.Weight;
                currentShipment.Volume = form.Volume;
                currentShipment.ContainerCount = form.ContainerCount;
                if (booking.Invoice is null)
                {
                    booking.Invoice = new Invoice
                    {
                        Amount = form.InvoiceAmount,
                        IssueDate = DateTime.UtcNow.Date,
                        DueDate = DateTime.UtcNow.Date.AddDays(30),
                        PaymentStatus = "Unpaid"
                    };
                }
                else
                {
                    booking.Invoice.Amount = form.InvoiceAmount;
                }
            }
            var persistError = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Booking was not saved");
            if (persistError is not null) return persistError;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Booking was not saved");
            if (commitError is not null) return commitError;
            var saved = await db.Bookings.AsNoTracking().Include(x => x.Shipments).Include(x => x.Invoice)
                .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleAsync(x => x.BookingID == booking!.BookingID && x.CustomerID == customerId);
            var savedShipment = saved.Shipments.FirstOrDefault();
            var savedInvoice = saved.Invoice;
            if (savedShipment is null || savedInvoice is null)
            {
                return OperationResult.Failed("Failure", "Booking was saved but not fully confirmed", "SQL Server did not return the related shipment and invoice after commit. Reload the workspace before retrying.");
            }
            return OperationResult.Succeeded(isNew ? "Booking request submitted" : "Booking updated", "Booking, shipment, and invoice details were committed and reloaded from SQL Server.", new Dictionary<string, string>
            {
                ["Route"] = RouteLabel(saved.Voyage?.Route),
                ["Operator"] = OperatorLabel(saved.Voyage?.Vessel),
                ["Vessel"] = VesselLabel(saved.Voyage?.Vessel),
                ["Departure"] = DepartureLabel(saved.Voyage),
                ["Cargo"] = savedShipment.CargoType,
                ["Weight"] = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:N2} t", savedShipment.Weight),
                ["Volume"] = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:N2} m³", savedShipment.Volume),
                ["Invoice amount"] = savedInvoice.Amount.ToString("N2", System.Globalization.CultureInfo.InvariantCulture)
            });

        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Booking was not saved");
        }
    }

    public async Task<OperationResult> CancelBookingAsync(int customerId, int bookingId)
    {
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var item = await db.Bookings.Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Voyage).ThenInclude(x => x.Vessel)
                .Include(x => x.Invoice)
                .SingleOrDefaultAsync(x => x.BookingID == bookingId && x.CustomerID == customerId);
            if (item is null) return Missing("Booking");
            if (item.Status == "Cancelled") return OperationResult.Failed("Conflict", "Booking was not changed", "This booking is already cancelled.");
            if (item.Invoice?.PaymentStatus == "Paid") return OperationResult.Failed("Conflict", "Booking was not cancelled", "A paid booking cannot be cancelled because the documented schema has no refund transaction record.");
            if (item.CutoffDate <= DateTime.UtcNow) return OperationResult.Failed("Conflict", "Booking was not cancelled", "The booking cutoff has passed.");
            item.Status = "Cancelled";
            item.CancellationFee = 0;
            var persistError = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Booking was not cancelled");
            if (persistError is not null) return persistError;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Booking was not cancelled");
            if (commitError is not null) return commitError;
            var saved = await db.Bookings.AsNoTracking().Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleAsync(x => x.BookingID == bookingId && x.CustomerID == customerId);
            return OperationResult.Succeeded("Booking cancelled", "The booking status was committed and reloaded from SQL Server.", new Dictionary<string, string>
            {
                ["Route"] = RouteLabel(saved.Voyage?.Route),
                ["Vessel"] = VesselLabel(saved.Voyage?.Vessel),
                ["Operator"] = OperatorLabel(saved.Voyage?.Vessel),
                ["Status"] = saved.Status
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Booking was not cancelled");
        }
    }

    public async Task<OperationResult> PayInvoiceAsync(int customerId, PaymentForm form)
    {
        if (form.PaymentMethod is not "Card" and not "BankTransfer" and not "Cash") return Invalid("Choose card, bank transfer, or cash as the recorded payment method.");
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var item = await db.Invoices.Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleOrDefaultAsync(x => x.InvoiceID == form.InvoiceID && x.Booking.CustomerID == customerId);
            if (item is null) return Missing("Invoice");
            if (item.Booking.Status == "Cancelled") return OperationResult.Failed("Conflict", "Invoice was not changed", "Payment cannot be recorded on a cancelled booking.");
            if (item.PaymentStatus == "Paid") return OperationResult.Failed("Conflict", "Invoice was not changed", "This invoice is already marked as paid.");
            item.PaymentStatus = "Paid";
            item.PaymentMethod = form.PaymentMethod;
            item.PaymentDate = DateTime.UtcNow;
            var persistError = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Invoice payment was not recorded");
            if (persistError is not null) return persistError;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Invoice payment was not recorded");
            if (commitError is not null) return commitError;
            var saved = await db.Invoices.AsNoTracking().Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleAsync(x => x.InvoiceID == item.InvoiceID && x.Booking.CustomerID == customerId);
            return OperationResult.Succeeded("Payment recorded", "The invoice payment status and method were committed and reloaded from SQL Server.", new Dictionary<string, string>
            {
                ["Route"] = RouteLabel(saved.Booking?.Voyage?.Route),
                ["Vessel"] = VesselLabel(saved.Booking?.Voyage?.Vessel),
                ["Operator"] = OperatorLabel(saved.Booking?.Voyage?.Vessel),
                ["Amount"] = saved.Amount.ToString("N2", System.Globalization.CultureInfo.InvariantCulture),
                ["Status"] = saved.PaymentStatus,
                ["Method"] = saved.PaymentMethod ?? string.Empty,
                ["Paid on"] = saved.PaymentDate?.ToString("u", System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Invoice payment was not recorded");
        }
    }

    public async Task<OperationResult> SaveClaimAsync(int customerId, ClaimForm form)
    {
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var shipment = await db.Shipments.Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleOrDefaultAsync(x => x.ShipmentID == form.ShipmentID && x.Booking.CustomerID == customerId);
            if (shipment is null) return Missing("Shipment");
            var claim = form.ClaimID.HasValue
                ? await db.CargoClaims.SingleOrDefaultAsync(x => x.ClaimID == form.ClaimID.Value && x.CustomerID == customerId)
                : null;
            if (form.ClaimID.HasValue && claim is null) return Missing("Cargo claim");
            if (claim is not null && claim.Status != "Submitted") return OperationResult.Failed("Conflict", "Cargo claim was not changed", "Only a submitted claim can be edited.");
            claim ??= new CargoClaim { CustomerID = customerId, ClaimDate = DateTime.UtcNow, Status = "Submitted" };
            claim.ShipmentID = shipment.ShipmentID;
            claim.ClaimType = form.ClaimType.Trim();
            claim.Description = form.Description.Trim();
            if (!form.ClaimID.HasValue) db.CargoClaims.Add(claim);
            var persistError = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Cargo claim was not saved");
            if (persistError is not null) return persistError;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Cargo claim was not saved");
            if (commitError is not null) return commitError;
            var saved = await db.CargoClaims.AsNoTracking().Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleAsync(x => x.ClaimID == claim.ClaimID && x.CustomerID == customerId);
            return OperationResult.Succeeded("Cargo claim submitted", "Your claim was saved and is visible to the fleet administrator.", new Dictionary<string, string>
            {
                ["Claim type"] = saved.ClaimType,
                ["Shipment"] = saved.Shipment?.CargoType ?? "Cargo details unavailable",
                ["Route"] = RouteLabel(saved.Shipment?.Booking?.Voyage?.Route),
                ["Vessel"] = VesselLabel(saved.Shipment?.Booking?.Voyage?.Vessel),
                ["Operator"] = OperatorLabel(saved.Shipment?.Booking?.Voyage?.Vessel),
                ["Status"] = saved.Status
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Cargo claim was not saved");
        }
    }

    public async Task<OperationResult> DeleteClaimAsync(int customerId, int claimId)
    {
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var claim = await db.CargoClaims
                .Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Shipment).ThenInclude(x => x.Booking).ThenInclude(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleOrDefaultAsync(x => x.ClaimID == claimId && x.CustomerID == customerId);
            if (claim is null) return Missing("Cargo claim");
            if (claim.Status != "Submitted") return OperationResult.Failed("Conflict", "Cargo claim was not removed", "Only a submitted claim can be withdrawn.");
            var summary = new Dictionary<string, string>
            {
                ["Claim type"] = claim.ClaimType,
                ["Route"] = RouteLabel(claim.Shipment?.Booking?.Voyage?.Route),
                ["Vessel"] = VesselLabel(claim.Shipment?.Booking?.Voyage?.Vessel),
                ["Operator"] = OperatorLabel(claim.Shipment?.Booking?.Voyage?.Vessel),
                ["Status"] = claim.Status
            };
            db.CargoClaims.Remove(claim);
            var persistError = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Cargo claim was not withdrawn");
            if (persistError is not null) return persistError;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Cargo claim was not withdrawn");
            if (commitError is not null) return commitError;
            var deleteVerification = await DatabaseErrorTranslator.VerifyDeletedAsync(db.CargoClaims.AsNoTracking(), x => x.ClaimID == claimId && x.CustomerID == customerId, "Cargo claim was not withdrawn");
            if (deleteVerification is not null) return deleteVerification;
            return OperationResult.Succeeded("Cargo claim withdrawn", "The submitted claim was removed from SQL Server.", summary);
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Cargo claim was not withdrawn");
        }
    }

    private static OperationResult Missing(string entity) => OperationResult.Failed("Failure", $"{entity} was not found", "Reload the workspace and try again.");
    private static OperationResult Invalid(string message) => OperationResult.Failed("Validation", "The change was not saved", message);
    private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static string RouteLabel(Route? route)
    {
        var origin = route?.OriginPort?.Name;
        var destination = route?.DestinationPort?.Name;
        return !string.IsNullOrWhiteSpace(origin) && !string.IsNullOrWhiteSpace(destination)
            ? $"{origin} to {destination}"
            : route?.RouteName ?? "Route details unavailable";
    }
    private static string VesselLabel(Vessel? vessel) => vessel?.Name ?? "Vessel details unavailable";
    private static string OperatorLabel(Vessel? vessel) => string.IsNullOrWhiteSpace(vessel?.OperatorCompany) ? "Operator not listed" : vessel.OperatorCompany;
    private static string DepartureLabel(Voyage? voyage) => voyage is null ? "Departure date unavailable" : voyage.DepartureDate.ToString("O", System.Globalization.CultureInfo.InvariantCulture);
}
