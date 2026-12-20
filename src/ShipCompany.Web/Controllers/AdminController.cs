using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Contracts;
using ShipCompany.Application.Models;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = "Admin")]
public sealed class AdminController(IAdminService admin, IReportService reports) : ResultControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Index() => View(await admin.GetOverviewAsync());

    [HttpGet]
    public async Task<IActionResult> Fleet() => View(await admin.GetFleetAsync());

    [HttpGet]
    public async Task<IActionResult> Network() => View(await admin.GetNetworkAsync());

    [HttpGet]
    public async Task<IActionResult> Claims() => View(await admin.GetClaimsAsync());

    [HttpGet]
    public async Task<IActionResult> Accounts() => View(await admin.GetAccountsAsync());

    [HttpGet]
    public async Task<IActionResult> Requests(int page = 1) => View(await admin.GetRequestsAsync(page));

    [HttpGet]
    public async Task<IActionResult> RequestDetails(int bookingId)
    {
        var request = await admin.GetRequestDetailsAsync(bookingId);
        return request is null ? NotFound() : View(request);
    }

    [HttpGet]
    public async Task<IActionResult> CustomerProfile(int customerId)
    {
        var profile = await admin.GetCustomerProfileAsync(customerId);
        return profile is null ? NotFound() : View(profile);
    }

    [HttpGet]
    public async Task<IActionResult> Reports() => View(await reports.GetReportsAsync());

    [HttpPost]
    public async Task<IActionResult> SaveVesselType(VesselTypeForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Vessel type was not saved", "/Admin/Fleet", "Return to fleet operations");
        return ShowResult(await admin.SaveVesselTypeAsync(form), "/Admin/Fleet", "Return to fleet operations");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteVesselType(int typeId) => ShowResult(await admin.DeleteVesselTypeAsync(typeId), "/Admin/Fleet", "Return to fleet operations");

    [HttpPost]
    public async Task<IActionResult> SaveVessel(VesselForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Vessel was not saved", "/Admin/Fleet", "Return to fleet operations");
        return ShowResult(await admin.SaveVesselAsync(form, CurrentUserId), "/Admin/Fleet", "Return to fleet operations");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteVessel(int vesselId) => ShowResult(await admin.DeleteVesselAsync(vesselId), "/Admin/Fleet", "Return to fleet operations");

    [HttpPost]
    public async Task<IActionResult> SaveCertificate(CertificateForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Vessel certificate was not saved", "/Admin/Fleet", "Return to fleet operations");
        return ShowResult(await admin.SaveCertificateAsync(form), "/Admin/Fleet", "Return to fleet operations");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCertificate(int certificateId) => ShowResult(await admin.DeleteCertificateAsync(certificateId), "/Admin/Fleet", "Return to fleet operations");

    [HttpPost]
    public async Task<IActionResult> SaveMaintenance(MaintenanceForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Maintenance record was not saved", "/Admin/Fleet", "Return to fleet operations");
        return ShowResult(await admin.SaveMaintenanceAsync(form, CurrentUserId), "/Admin/Fleet", "Return to fleet operations");
    }

    [HttpPost]
    public async Task<IActionResult> ReviewMaintenance(MaintenanceReviewForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Maintenance decision was not saved", "/Admin/Fleet", "Return to fleet operations");
        return ShowResult(await admin.ReviewMaintenanceAsync(form, CurrentUserId), "/Admin/Fleet", "Return to fleet operations");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteMaintenance(int maintenanceId) => ShowResult(await admin.DeleteMaintenanceAsync(maintenanceId), "/Admin/Fleet", "Return to fleet operations");

    [HttpPost]
    public async Task<IActionResult> SavePort(PortForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Port was not saved", "/Admin/Network", "Return to network operations");
        return ShowResult(await admin.SavePortAsync(form), "/Admin/Network", "Return to network operations");
    }

    [HttpPost]
    public async Task<IActionResult> DeletePort(int portId) => ShowResult(await admin.DeletePortAsync(portId), "/Admin/Network", "Return to network operations");

    [HttpPost]
    public async Task<IActionResult> SaveRoute(RouteForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Route was not saved", "/Admin/Network", "Return to network operations");
        return ShowResult(await admin.SaveRouteAsync(form, CurrentUserId), "/Admin/Network", "Return to network operations");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteRoute(int routeId) => ShowResult(await admin.DeleteRouteAsync(routeId), "/Admin/Network", "Return to network operations");

    [HttpPost]
    public async Task<IActionResult> SaveRouteStop(RouteStopForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Route stop was not saved", "/Admin/Network", "Return to network operations");
        return ShowResult(await admin.SaveRouteStopAsync(form), "/Admin/Network", "Return to network operations");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteRouteStop(int routeId, int portId, int stopOrder) => ShowResult(await admin.DeleteRouteStopAsync(routeId, portId, stopOrder), "/Admin/Network", "Return to network operations");

    [HttpPost]
    public async Task<IActionResult> SaveVoyage(VoyageForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Voyage was not saved", "/Admin/Network", "Return to network operations");
        return ShowResult(await admin.SaveVoyageAsync(form, CurrentUserId), "/Admin/Network", "Return to network operations");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteVoyage(int voyageId) => ShowResult(await admin.DeleteVoyageAsync(voyageId), "/Admin/Network", "Return to network operations");

    [HttpPost]
    public async Task<IActionResult> ResolveClaim(ClaimResolutionForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Cargo claim was not updated", "/Admin/Claims", "Return to claims");
        return ShowResult(await admin.ResolveClaimAsync(form, CurrentUserId), "/Admin/Claims", "Return to claims");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteClaim(int claimId) => ShowResult(await admin.DeleteClaimAsync(claimId), "/Admin/Claims", "Return to claims");

    [HttpPost]
    public async Task<IActionResult> UpdateBookingStatus(AdminBookingStatusForm form)
    {
        var returnUrl = Url.Action(nameof(RequestDetails), new { bookingId = form.BookingID }) ?? "/Admin/Requests";
        if (!ModelState.IsValid) return ShowValidation("Booking status was not updated", returnUrl, "Return to request details");
        return ShowResult(await admin.UpdateBookingStatusAsync(form), returnUrl, "Return to request details");
    }

    [HttpPost]
    public async Task<IActionResult> UpdateShipmentStatus(AdminShipmentStatusForm form)
    {
        var returnUrl = Url.Action(nameof(RequestDetails), new { bookingId = form.BookingID }) ?? "/Admin/Requests";
        if (!ModelState.IsValid) return ShowValidation("Shipment status was not updated", returnUrl, "Return to request details");
        return ShowResult(await admin.UpdateShipmentStatusAsync(form), returnUrl, "Return to request details");
    }

    [HttpPost]
    public async Task<IActionResult> SaveAccount(AccountForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Account was not saved", "/Admin/Accounts", "Return to accounts");
        return ShowResult(await admin.SaveAccountAsync(form, CurrentUserId), "/Admin/Accounts", "Return to accounts");
    }

    [HttpPost]
    public async Task<IActionResult> ResetAccountPassword(AdminPasswordResetForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Password was not reset", "/Admin/Accounts", "Return to accounts");
        return ShowResult(await admin.ResetAccountPasswordAsync(form), "/Admin/Accounts", "Reload accounts list");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteAccount(int userId) => ShowResult(await admin.DeleteAccountAsync(userId, CurrentUserId), "/Admin/Accounts", "Return to accounts");
}
