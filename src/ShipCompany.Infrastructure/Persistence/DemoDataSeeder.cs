using ShipCompany.Domain.Entities;

namespace ShipCompany.Infrastructure.Persistence;

public static class DemoDataSeeder
{
    private const string DemoPasswordHash = "$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu";

    public static void Seed(ShipCompanyDbContext db)
    {
        if (db.Users.Any())
        {
            return;
        }

        var admin = new User { UserName = "admin01", Email = "admin01@example.com", PasswordHash = DemoPasswordHash, FullName = "Operations Admin", PhoneNumber = "01000000001", IsActive = true, MustChangePassword = false, CreatedAt = DateTime.UtcNow };
        var customer1 = new User { UserName = "customer01", Email = "customer01@example.com", PasswordHash = DemoPasswordHash, FullName = "Nile Delta Trading", PhoneNumber = "01110137137", IsActive = true, MustChangePassword = false, CreatedAt = DateTime.UtcNow };
        var customer2 = new User { UserName = "customer02", Email = "customer02@example.com", PasswordHash = DemoPasswordHash, FullName = "Suez Logistics Group", PhoneNumber = "01210274274", IsActive = true, MustChangePassword = false, CreatedAt = DateTime.UtcNow };
        var customer3 = new User { UserName = "customer03", Email = "customer03@example.com", PasswordHash = DemoPasswordHash, FullName = "Delta Agro Export", PhoneNumber = "01510411411", IsActive = true, MustChangePassword = false, CreatedAt = DateTime.UtcNow };
        var crewManager = new User { UserName = "crewmanager01", Email = "crewmanager01@example.com", PasswordHash = DemoPasswordHash, FullName = "Crew Operations", PhoneNumber = "01000000002", IsActive = true, MustChangePassword = false, CreatedAt = DateTime.UtcNow };
        var portAgent = new User { UserName = "portagent01", Email = "portagent01@example.com", PasswordHash = DemoPasswordHash, FullName = "Alexandria Port Services", PhoneNumber = "01000000003", IsActive = true, MustChangePassword = false, CreatedAt = DateTime.UtcNow };
        db.Users.AddRange(admin, customer1, customer2, customer3, crewManager, portAgent);
        db.SaveChanges();
        db.Admins.Add(new Admin { UserId = admin.UserId });
        db.Customers.AddRange(
            new Customer { UserId = customer1.UserId, CompanyName = "Nile Delta Trading" },
            new Customer { UserId = customer2.UserId, CompanyName = "Suez Logistics Group" },
            new Customer { UserId = customer3.UserId, CompanyName = "Delta Agro Export" });
        db.CrewManagers.Add(new CrewManager { UserId = crewManager.UserId });
        db.SaveChanges();

        var alexandria = new Port { Name = "Alexandria", City = "Alexandria", Country = "Egypt", Code = "EGALY" };
        var portSaid = new Port { Name = "Port Said", City = "Port Said", Country = "Egypt", Code = "EGPSD" };
        var damietta = new Port { Name = "Damietta", City = "Damietta", Country = "Egypt", Code = "EGDAM" };
        var suez = new Port { Name = "Suez", City = "Suez", Country = "Egypt", Code = "EGSUZ" };
        var aqaba = new Port { Name = "Aqaba", City = "Aqaba", Country = "Jordan", Code = "JOAQJ" };
        var jeddah = new Port { Name = "Jeddah", City = "Jeddah", Country = "Saudi Arabia", Code = "SAJED" };
        var piraeus = new Port { Name = "Piraeus", City = "Athens", Country = "Greece", Code = "GRPIR" };
        var rotterdam = new Port { Name = "Rotterdam", City = "Rotterdam", Country = "Netherlands", Code = "NLRTM" };
        var hamburg = new Port { Name = "Hamburg", City = "Hamburg", Country = "Germany", Code = "DEHAM" };
        var singapore = new Port { Name = "Singapore", City = "Singapore", Country = "Singapore", Code = "SGSIN" };
        db.Ports.AddRange(alexandria, portSaid, damietta, suez, aqaba, jeddah, piraeus, rotterdam, hamburg, singapore);
        var containerShip = new VesselType { Name = "Container Ship" };
        var bulkCarrier = new VesselType { Name = "Bulk Carrier" };
        var tanker = new VesselType { Name = "Tanker" };
        var roro = new VesselType { Name = "Ro-Ro" };
        var generalCargo = new VesselType { Name = "General Cargo" };
        var reefer = new VesselType { Name = "Reefer Vessel" };
        db.VesselTypes.AddRange(containerShip, bulkCarrier, tanker, roro, generalCargo, reefer);
        db.PortAgents.Add(new PortAgent { UserId = portAgent.UserId, CompanyName = "Alexandria Port Services", PortId = alexandria.PortId });
        db.SaveChanges();

        var northernStar = new Vessel { Name = "MV Northern Star", IMOCode = "IMO 9078237", VesselTypeId = containerShip.VesselTypeId, CapacityTons = 42500, CapacityVolumeM3 = 68850, BuildYear = 2008, Status = "Active", HomePortId = rotterdam.PortId };
        var cedarPoint = new Vessel { Name = "MV Cedar Point", IMOCode = "IMO 9078374", VesselTypeId = generalCargo.VesselTypeId, CapacityTons = 18200, CapacityVolumeM3 = 29484, BuildYear = 2001, Status = "Active", HomePortId = alexandria.PortId };
        var harborLight = new Vessel { Name = "MV Harbor Light", IMOCode = "IMO 9078511", VesselTypeId = containerShip.VesselTypeId, CapacityTons = 38750, CapacityVolumeM3 = 62775, BuildYear = 2002, Status = "Active", HomePortId = portSaid.PortId };
        var deltaQueen = new Vessel { Name = "MV Delta Queen", IMOCode = "IMO 9078648", VesselTypeId = bulkCarrier.VesselTypeId, CapacityTons = 51300, CapacityVolumeM3 = 83106, BuildYear = 2003, Status = "Active", HomePortId = damietta.PortId };
        var redSeaPioneer = new Vessel { Name = "MV Red Sea Pioneer", IMOCode = "IMO 9078785", VesselTypeId = tanker.VesselTypeId, CapacityTons = 47800, CapacityVolumeM3 = 77436, BuildYear = 2004, Status = "Active", HomePortId = suez.PortId };
        var nileBreeze = new Vessel { Name = "MV Nile Breeze", IMOCode = "IMO 9078922", VesselTypeId = generalCargo.VesselTypeId, CapacityTons = 16400, CapacityVolumeM3 = 26568, BuildYear = 2001, Status = "Active", HomePortId = alexandria.PortId };
        db.Vessels.AddRange(northernStar, cedarPoint, harborLight, deltaQueen, redSeaPioneer, nileBreeze);
        db.SaveChanges();

        var northernEuropeExpress = new Route { Name = "Northern Europe Express", OriginPortId = alexandria.PortId, DestinationPortId = rotterdam.PortId, DistanceNauticalMiles = 3200, EstimatedDurationHours = 340, IsActive = true };
        var easternMedLoop = new Route { Name = "Eastern Mediterranean Loop", OriginPortId = damietta.PortId, DestinationPortId = piraeus.PortId, DistanceNauticalMiles = 980, EstimatedDurationHours = 120, IsActive = true };
        var redSeaShuttle = new Route { Name = "Red Sea Shuttle", OriginPortId = suez.PortId, DestinationPortId = jeddah.PortId, DistanceNauticalMiles = 1350, EstimatedDurationHours = 160, IsActive = true };
        var gulfSingaporeLine = new Route { Name = "Gulf Singapore Line", OriginPortId = jeddah.PortId, DestinationPortId = singapore.PortId, DistanceNauticalMiles = 3400, EstimatedDurationHours = 380, IsActive = true };
        var levantFeeder = new Route { Name = "Levant Feeder", OriginPortId = alexandria.PortId, DestinationPortId = aqaba.PortId, DistanceNauticalMiles = 620, EstimatedDurationHours = 80, IsActive = true };
        var northAfricaBridge = new Route { Name = "North Africa Bridge", OriginPortId = alexandria.PortId, DestinationPortId = hamburg.PortId, DistanceNauticalMiles = 2100, EstimatedDurationHours = 240, IsActive = true };
        db.Routes.AddRange(northernEuropeExpress, easternMedLoop, redSeaShuttle, gulfSingaporeLine, levantFeeder, northAfricaBridge);
        db.RouteStops.AddRange(
            new RouteStop { RouteId = northernEuropeExpress.RouteId, StopOrder = 1, PortId = piraeus.PortId },
            new RouteStop { RouteId = northernEuropeExpress.RouteId, StopOrder = 2, PortId = hamburg.PortId },
            new RouteStop { RouteId = gulfSingaporeLine.RouteId, StopOrder = 1, PortId = singapore.PortId });
        db.SaveChanges();

        var voyages = new List<Voyage>
        {
            new Voyage { VoyageCode = "VOY-2026-0001", RouteId = northernEuropeExpress.RouteId, VesselId = northernStar.VesselId, DepartureDate = DateTime.UtcNow.Date.AddDays(5), ArrivalDate = DateTime.UtcNow.Date.AddDays(20), Status = "Scheduled" },
            new Voyage { VoyageCode = "VOY-2026-0002", RouteId = easternMedLoop.RouteId, VesselId = harborLight.VesselId, DepartureDate = DateTime.UtcNow.Date.AddDays(3), ArrivalDate = DateTime.UtcNow.Date.AddDays(8), Status = "Loading" },
            new Voyage { VoyageCode = "VOY-2026-0003", RouteId = redSeaShuttle.RouteId, VesselId = redSeaPioneer.VesselId, DepartureDate = DateTime.UtcNow.Date.AddDays(7), ArrivalDate = DateTime.UtcNow.Date.AddDays(14), Status = "Scheduled" },
            new Voyage { VoyageCode = "VOY-2026-0004", RouteId = levantFeeder.RouteId, VesselId = nileBreeze.VesselId, DepartureDate = DateTime.UtcNow.Date.AddDays(2), ArrivalDate = DateTime.UtcNow.Date.AddDays(6), Status = "Loading" },
            new Voyage { VoyageCode = "VOY-2026-0005", RouteId = northAfricaBridge.RouteId, VesselId = cedarPoint.VesselId, DepartureDate = DateTime.UtcNow.Date.AddDays(10), ArrivalDate = DateTime.UtcNow.Date.AddDays(22), Status = "Scheduled" },
            new Voyage { VoyageCode = "VOY-2026-0006", RouteId = gulfSingaporeLine.RouteId, VesselId = deltaQueen.VesselId, DepartureDate = DateTime.UtcNow.Date.AddDays(-4), ArrivalDate = DateTime.UtcNow.Date.AddDays(12), Status = "InTransit" },
            new Voyage { VoyageCode = "VOY-2026-0007", RouteId = easternMedLoop.RouteId, VesselId = northernStar.VesselId, DepartureDate = DateTime.UtcNow.Date.AddDays(-12), ArrivalDate = DateTime.UtcNow.Date.AddDays(-6), Status = "Completed" },
            new Voyage { VoyageCode = "VOY-2026-0008", RouteId = redSeaShuttle.RouteId, VesselId = harborLight.VesselId, DepartureDate = DateTime.UtcNow.Date.AddDays(-2), ArrivalDate = DateTime.UtcNow.Date.AddDays(5), Status = "InTransit" },
        };
        db.Voyages.AddRange(voyages);
        db.SaveChanges();

        var booking1 = new Booking { BookingCode = "BK-2026-00001", CustomerId = customer1.UserId, VoyageId = voyages[0].VoyageId, BookingDate = DateTime.UtcNow.Date.AddDays(-1), TotalWeightTons = 1200, TotalVolumeM3 = 1800, Status = "Confirmed" };
        var booking2 = new Booking { BookingCode = "BK-2026-00002", CustomerId = customer2.UserId, VoyageId = voyages[1].VoyageId, BookingDate = DateTime.UtcNow.Date.AddDays(-2), TotalWeightTons = 800, TotalVolumeM3 = 1100, Status = "Pending" };
        var booking3 = new Booking { BookingCode = "BK-2026-00003", CustomerId = customer3.UserId, VoyageId = voyages[5].VoyageId, BookingDate = DateTime.UtcNow.Date.AddDays(-8), TotalWeightTons = 2400, TotalVolumeM3 = 3100, Status = "Shipped" };
        db.Bookings.AddRange(booking1, booking2, booking3);
        db.SaveChanges();

        var shipment1 = new Shipment { ShipmentCode = "SHP-2026-0001", BookingId = booking1.BookingId, VoyageId = voyages[0].VoyageId, WeightTons = 1200, VolumeM3 = 1800, Status = "Pending" };
        var shipment2 = new Shipment { ShipmentCode = "SHP-2026-0002", BookingId = booking3.BookingId, VoyageId = voyages[5].VoyageId, WeightTons = 2400, VolumeM3 = 3100, Status = "InTransit" };
        db.Shipments.AddRange(shipment1, shipment2);
        db.Containers.AddRange(
            new Container { ContainerCode = "MSCU-441001", ContainerType = "20ft Standard", Status = "Empty" },
            new Container { ContainerCode = "MSCU-441002", ContainerType = "40ft High Cube", Status = "InTransit", CurrentShipmentId = shipment2.ShipmentId },
            new Container { ContainerCode = "MSCU-441003", ContainerType = "Reefer", Status = "UnderMaintenance" });
        db.SaveChanges();

        var invoice1 = new Invoice { InvoiceCode = "INV-2026-0001", BookingId = booking1.BookingId, IssueDate = DateTime.UtcNow.Date.AddDays(-1), DueDate = DateTime.UtcNow.Date.AddDays(29), TotalAmount = 45000, PaidAmount = 20000, Currency = "USD", Status = "PartiallyPaid" };
        var invoice2 = new Invoice { InvoiceCode = "INV-2026-0002", BookingId = booking3.BookingId, IssueDate = DateTime.UtcNow.Date.AddDays(-8), DueDate = DateTime.UtcNow.Date.AddDays(-3), TotalAmount = 72000, PaidAmount = 72000, Currency = "USD", Status = "FullyPaid" };
        var invoice3 = new Invoice { InvoiceCode = "INV-2026-0003", BookingId = booking2.BookingId, IssueDate = DateTime.UtcNow.Date.AddDays(-2), DueDate = DateTime.UtcNow.Date.AddDays(-1), TotalAmount = 18500, PaidAmount = 0, Currency = "EUR", Status = "Unpaid" };
        db.Invoices.AddRange(invoice1, invoice2, invoice3);
        db.Payments.AddRange(
            new Payment { PaymentCode = "PMT-2026-0001", InvoiceId = invoice1.InvoiceId, PaymentDate = DateTime.UtcNow.Date.AddDays(-1), Amount = 20000, Method = "BankTransfer" },
            new Payment { PaymentCode = "PMT-2026-0002", InvoiceId = invoice2.InvoiceId, PaymentDate = DateTime.UtcNow.Date.AddDays(-5), Amount = 72000, Method = "Cash" });
        db.CargoClaims.AddRange(
            new CargoClaim { ClaimCode = "CLM-2026-0001", ShipmentId = shipment2.ShipmentId, ClaimDate = DateTime.UtcNow.Date.AddDays(-3), ClaimAmount = 3200, Description = "Two pallets arrived damaged after heavy weather.", Status = "UnderReview" },
            new CargoClaim { ClaimCode = "CLM-2026-0002", ShipmentId = shipment1.ShipmentId, ClaimDate = DateTime.UtcNow.Date.AddDays(-1), ClaimAmount = 950, Description = "Short delivery on the last pallet.", Status = "Submitted" });
        db.SaveChanges();

        var captain = new CrewMember { FullName = "Mohamed Hassan", Nationality = "Egyptian", Position = "Captain", HireDate = DateTime.UtcNow.Date.AddYears(-3), PhoneNumber = "01010000000", Status = "Active" };
        var chiefOfficer = new CrewMember { FullName = "Ahmed Mostafa", Nationality = "Filipino", Position = "Chief Officer", HireDate = DateTime.UtcNow.Date.AddYears(-2), PhoneNumber = "01110137137", Status = "Active" };
        var secondOfficer = new CrewMember { FullName = "Sara Ibrahim", Nationality = "Greek", Position = "Second Officer", HireDate = DateTime.UtcNow.Date.AddYears(-2), PhoneNumber = "01210274274", Status = "Active" };
        var bosun = new CrewMember { FullName = "Mona Adel", Nationality = "Indian", Position = "Bosun", HireDate = DateTime.UtcNow.Date.AddYears(-1), PhoneNumber = "01510411411", Status = "OnLeave" };
        var ableSeaman = new CrewMember { FullName = "Khaled Farouk", Nationality = "Ukrainian", Position = "Able Seaman", HireDate = DateTime.UtcNow.Date.AddYears(-1), PhoneNumber = "01010548548", Status = "Active" };
        db.CrewMembers.AddRange(captain, chiefOfficer, secondOfficer, bosun, ableSeaman);
        db.SaveChanges();
        db.CrewCertifications.AddRange(
            new CrewCertification { CrewMemberId = captain.CrewMemberId, CertificationName = "Master Certificate", CertificationCode = "MST-2023-0141", IssuingAuthority = "Egyptian Maritime Authority", IssueDate = DateTime.UtcNow.Date.AddYears(-3), ExpiryDate = DateTime.UtcNow.Date.AddYears(2) },
            new CrewCertification { CrewMemberId = chiefOfficer.CrewMemberId, CertificationName = "Officer of the Watch", CertificationCode = "OOW-2024-0233", IssuingAuthority = "Filipino Maritime Authority", IssueDate = DateTime.UtcNow.Date.AddYears(-2), ExpiryDate = DateTime.UtcNow.Date.AddDays(20) },
            new CrewCertification { CrewMemberId = secondOfficer.CrewMemberId, CertificationName = "GMDSS", CertificationCode = "GMDSS-2024-0088", IssuingAuthority = "Hellenic Coast Guard", IssueDate = DateTime.UtcNow.Date.AddYears(-1), ExpiryDate = DateTime.UtcNow.Date.AddYears(3) });
        db.VoyageAssignments.AddRange(
            new VoyageAssignment { VoyageId = voyages[0].VoyageId, CrewMemberId = captain.CrewMemberId, AssignedRole = "Captain", AssignmentStart = DateTime.UtcNow.Date.AddDays(5), AssignmentEnd = DateTime.UtcNow.Date.AddDays(20) },
            new VoyageAssignment { VoyageId = voyages[0].VoyageId, CrewMemberId = chiefOfficer.CrewMemberId, AssignedRole = "Chief Officer", AssignmentStart = DateTime.UtcNow.Date.AddDays(5), AssignmentEnd = DateTime.UtcNow.Date.AddDays(20) },
            new VoyageAssignment { VoyageId = voyages[1].VoyageId, CrewMemberId = secondOfficer.CrewMemberId, AssignedRole = "Second Officer", AssignmentStart = DateTime.UtcNow.Date.AddDays(3), AssignmentEnd = DateTime.UtcNow.Date.AddDays(8) });
        db.Maintenances.AddRange(
            new Maintenance { VesselId = cedarPoint.VesselId, MaintenanceType = "Engine", Description = "Main engine turbocharger overhaul.", StartDate = DateTime.UtcNow.Date.AddDays(4), EndDate = DateTime.UtcNow.Date.AddDays(9), Cost = 48000, Status = "Scheduled" },
            new Maintenance { VesselId = harborLight.VesselId, MaintenanceType = "Hull", Description = "Hull cleaning and anti-fouling repaint.", StartDate = DateTime.UtcNow.Date.AddDays(-2), EndDate = DateTime.UtcNow.Date.AddDays(3), Cost = 26000, Status = "InProgress" },
            new Maintenance { VesselId = nileBreeze.VesselId, MaintenanceType = "Safety", Description = "Life raft inspection and recertification.", StartDate = DateTime.UtcNow.Date.AddDays(-20), EndDate = DateTime.UtcNow.Date.AddDays(-18), Cost = 7500, Status = "Completed" });
        db.VesselCertificates.AddRange(
            new VesselCertificate { VesselId = northernStar.VesselId, CertificateName = "Safety Management Certificate", CertificateCode = "VC-2023-0001", IssuingAuthority = "DNV", IssueDate = DateTime.UtcNow.Date.AddYears(-2), ExpiryDate = DateTime.UtcNow.Date.AddDays(25) },
            new VesselCertificate { VesselId = harborLight.VesselId, CertificateName = "Load Line Certificate", CertificateCode = "VC-2024-0007", IssuingAuthority = "Lloyd's Register", IssueDate = DateTime.UtcNow.Date.AddYears(-1), ExpiryDate = DateTime.UtcNow.Date.AddYears(3) });
        db.Incidents.AddRange(
            new Incident { IncidentCode = "INC-2026-0001", VesselId = redSeaPioneer.VesselId, VoyageId = voyages[7].VoyageId, IncidentDate = DateTime.UtcNow.AddDays(-2), IncidentType = "Weather", Severity = "Medium", Description = "Rough seas shifted two containers; lashings restored.", IsResolved = true },
            new Incident { IncidentCode = "INC-2026-0002", VesselId = harborLight.VesselId, IncidentDate = DateTime.UtcNow.AddDays(-1), IncidentType = "Mechanical", Severity = "Low", Description = "Auxiliary generator fault; backup generator online.", IsResolved = false });
        db.WorkHours.AddRange(
            new WorkHour { CrewMemberId = captain.CrewMemberId, WorkDate = DateTime.UtcNow.Date, HoursWorked = 8, TaskDescription = "Bridge watch and passage planning." },
            new WorkHour { CrewMemberId = chiefOfficer.CrewMemberId, WorkDate = DateTime.UtcNow.Date, HoursWorked = 9.5m, TaskDescription = "Cargo securing checks." },
            new WorkHour { CrewMemberId = ableSeaman.CrewMemberId, WorkDate = DateTime.UtcNow.Date.AddDays(-1), HoursWorked = 8, TaskDescription = "Deck maintenance." });
        db.SaveChanges();
    }
}
