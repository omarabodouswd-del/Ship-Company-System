using ShipCompany.Application.Models;

namespace ShipCompany.Application.Contracts;

public interface IAccountService
{
    Task<AuthenticatedUser?> AuthenticateAsync(string username, string password);
    Task<OperationResult> RegisterCustomerAsync(CustomerSignUpForm form);
    Task<OperationResult> ChangePasswordAsync(int userId, PasswordChangeForm form);
}

public interface IInitialAdminProvisioner
{
    Task EnsureExistsAsync(CancellationToken cancellationToken = default);
}

public interface IAdminService
{
    Task<AdminOverview> GetOverviewAsync();
    Task<FleetWorkspace> GetFleetAsync();
    Task<NetworkWorkspace> GetNetworkAsync();
    Task<ClaimsWorkspace> GetClaimsAsync();
    Task<AccountsWorkspace> GetAccountsAsync();
    Task<AdminRequestsWorkspace> GetRequestsAsync(int page);
    Task<AdminRequestDetailsViewModel?> GetRequestDetailsAsync(int bookingId);
    Task<AdminCustomerProfileViewModel?> GetCustomerProfileAsync(int customerId);
    Task<OperationResult> UpdateBookingStatusAsync(AdminBookingStatusForm form);
    Task<OperationResult> UpdateShipmentStatusAsync(AdminShipmentStatusForm form);
    Task<OperationResult> SaveVesselTypeAsync(VesselTypeForm form);
    Task<OperationResult> DeleteVesselTypeAsync(int typeId);
    Task<OperationResult> SaveVesselAsync(VesselForm form, int adminId);
    Task<OperationResult> DeleteVesselAsync(int vesselId);
    Task<OperationResult> SaveCertificateAsync(CertificateForm form);
    Task<OperationResult> DeleteCertificateAsync(int certificateId);
    Task<OperationResult> SaveMaintenanceAsync(MaintenanceForm form, int adminId);
    Task<OperationResult> DeleteMaintenanceAsync(int maintenanceId);
    Task<OperationResult> ReviewMaintenanceAsync(MaintenanceReviewForm form, int adminId);
    Task<OperationResult> SavePortAsync(PortForm form);
    Task<OperationResult> DeletePortAsync(int portId);
    Task<OperationResult> SaveRouteAsync(RouteForm form, int adminId);
    Task<OperationResult> DeleteRouteAsync(int routeId);
    Task<OperationResult> SaveRouteStopAsync(RouteStopForm form);
    Task<OperationResult> DeleteRouteStopAsync(int routeId, int portId, int stopOrder);
    Task<OperationResult> SaveVoyageAsync(VoyageForm form, int adminId);
    Task<OperationResult> DeleteVoyageAsync(int voyageId);
    Task<OperationResult> ResolveClaimAsync(ClaimResolutionForm form, int adminId);
    Task<OperationResult> DeleteClaimAsync(int claimId);
    Task<OperationResult> SaveAccountAsync(AccountForm form, int adminId);
    Task<OperationResult> ResetAccountPasswordAsync(AdminPasswordResetForm form);
    Task<OperationResult> DeleteAccountAsync(int userId, int adminId);
}

public interface ICustomerService
{
    Task<CustomerWorkspace> GetWorkspaceAsync(int customerId, VoyageSearchForm search);
    Task<OperationResult> SaveProfileAsync(int customerId, CustomerProfileForm form);
    Task<OperationResult> SaveBookingAsync(int customerId, BookingForm form);
    Task<OperationResult> CancelBookingAsync(int customerId, int bookingId);
    Task<OperationResult> PayInvoiceAsync(int customerId, PaymentForm form);
    Task<OperationResult> SaveClaimAsync(int customerId, ClaimForm form);
    Task<OperationResult> DeleteClaimAsync(int customerId, int claimId);
}

public interface IPortAgentService
{
    Task<PortAgentWorkspace> GetWorkspaceAsync(int agentId);
    Task<OperationResult> UpdateShipmentAsync(int agentId, ShipmentOperationForm form);
    Task<OperationResult> SaveContainerAsync(int agentId, ContainerForm form);
    Task<OperationResult> DeleteContainerAsync(int agentId, int containerId);
    Task<OperationResult> SaveIncidentAsync(int agentId, IncidentForm form);
    Task<OperationResult> DeleteIncidentAsync(int agentId, int incidentId);
}

public interface ICrewManagerService
{
    Task<CrewManagerWorkspace> GetWorkspaceAsync(int managerId);
    Task<OperationResult> SaveCrewMemberAsync(int managerId, CrewMemberForm form);
    Task<OperationResult> DeleteCrewMemberAsync(int managerId, int crewId);
    Task<OperationResult> SaveCertificationAsync(int managerId, CertificationForm form);
    Task<OperationResult> DeleteCertificationAsync(int managerId, int certificationId);
    Task<OperationResult> SaveAssignmentAsync(int managerId, CrewAssignmentForm form);
    Task<OperationResult> RecordWorkHoursAsync(int managerId, WorkHourForm form);
    Task<OperationResult> DeleteAssignmentAsync(int managerId, int crewId, int voyageId);
}

public interface IReportService
{
    Task<ReportsWorkspace> GetReportsAsync();
}
