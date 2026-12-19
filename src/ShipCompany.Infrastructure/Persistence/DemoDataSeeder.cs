using ShipCompany.Domain.Entities;

namespace ShipCompany.Infrastructure.Persistence;

public static class DemoDataSeeder
{
    public static void Seed(ShipCompanyDbContext db)
    {
        if (db.Users.Any())
        {
            return;
        }

        var admin = new User { UserName = "admin", Email = "admin@shipcompany.com", PasswordHash = "$2a$10$wJ7rijqAnykYRm6ubFwNV.oHVYSPgwc.iPZ/Ri6Dt8ZmrjX1avHGe", FullName = "Captain Adel Mansour", PhoneNumber = "+201000000001", IsActive = true, CreatedAt = DateTime.UtcNow };
        var customer = new User { UserName = "customer01", Email = "customer01@example.com", PasswordHash = "$2a$10$EonJ0V9qZeySMPwFHcTxg.VAp6QPMy1KAPE.3lRBhc6nq.eBl7pwe", FullName = "Ahmed El-Sayed", PhoneNumber = "+201000000100", IsActive = true, CreatedAt = DateTime.UtcNow };
        var agent = new User { UserName = "agent01", Email = "agent01@shipcompany.com", PasswordHash = "$2a$10$5OzJ7w8Wa8Qyw9ZoQj6/BuQ0qsr2w7QVtB0u4c8LRywNw66bjdIjC", FullName = "Hany Rashad", PhoneNumber = "+201000000200", IsActive = true, CreatedAt = DateTime.UtcNow };
        var manager = new User { UserName = "manager01", Email = "manager01@shipcompany.com", PasswordHash = "$2a$10$wroU.vWELXYWnUdaJF7CS.5nIbL1.yH916ze1V5QNB2FfBqFQtgTy", FullName = "Dina El-Masry", PhoneNumber = "+201000000300", IsActive = true, CreatedAt = DateTime.UtcNow };
        db.Users.AddRange(admin, customer, agent, manager);
        db.SaveChanges();
        db.Admins.Add(new Admin { UserId = admin.UserId, IsFirstAdmin = true, CreatedOn = DateTime.UtcNow });
        db.Customers.Add(new Customer { UserId = customer.UserId, CustomerType = "Shipper", CompanyName = "Ahmed El-Sayed Trading Co.", City = "Alexandria", Country = "Egypt" });
        db.CrewManagers.Add(new CrewManager { UserId = manager.UserId, Department = "Crew Operations", OfficeLocation = "Alexandria" });
        db.SaveChanges();

        var alexandria = new Port { Name = "Alexandria", City = "Alexandria", Country = "Egypt", Latitude = 31.2001m, Longitude = 29.9187m };
        var portSaid = new Port { Name = "Port Said", City = "Port Said", Country = "Egypt", Latitude = 31.2653m, Longitude = 32.3019m };
        var damietta = new Port { Name = "Damietta", City = "Damietta", Country = "Egypt", Latitude = 31.4175m, Longitude = 31.8144m };
        var suez = new Port { Name = "Suez", City = "Suez", Country = "Egypt", Latitude = 29.9668m, Longitude = 32.5498m };
        var aqaba = new Port { Name = "Aqaba", City = "Aqaba", Country = "Jordan", Latitude = 29.5320m, Longitude = 35.0063m };
        var jeddah = new Port { Name = "Jeddah", City = "Jeddah", Country = "Saudi Arabia", Latitude = 21.4858m, Longitude = 39.1925m };
        var piraeus = new Port { Name = "Piraeus", City = "Athens", Country = "Greece", Latitude = 37.9420m, Longitude = 23.6466m };
        var rotterdam = new Port { Name = "Rotterdam", City = "Rotterdam", Country = "Netherlands", Latitude = 51.9477m, Longitude = 4.1417m };
        db.Ports.AddRange(alexandria, portSaid, damietta, suez, aqaba, jeddah, piraeus, rotterdam);
        db.PortAgents.Add(new PortAgent { UserId = agent.UserId, JobTitle = "Port Operations Agent", ShiftType = "Day", StartDate = DateTime.UtcNow.Date.AddYears(-1), PortId = alexandria.PortId });
        db.SaveChanges();
        db.PortFacilities.AddRange(
            new PortFacility { PortId = alexandria.PortId, Facility = "Container Terminal" },
            new PortFacility { PortId = alexandria.PortId, Facility = "Warehouse" },
            new PortFacility { PortId = portSaid.PortId, Facility = "Container Terminal" },
            new PortFacility { PortId = rotterdam.PortId, Facility = "Crane" },
            new PortFacility { PortId = jeddah.PortId, Facility = "Warehouse" });

        var containerShip = new VesselType { Name = "Container Ship", Description = "Cellular container vessels." };
        var bulkCarrier = new VesselType { Name = "Bulk Carrier", Description = "Dry bulk cargo." };
        var tanker = new VesselType { Name = "Tanker", Description = "Liquid cargo." };
        var generalCargo = new VesselType { Name = "General Cargo", Description = "General break-bulk." };
        db.VesselTypes.AddRange(containerShip, bulkCarrier, tanker, generalCargo);
        db.SaveChanges();

        var northernStar = new Vessel { IMOCode = "IMO 9078237", Name = "MV Northern Star", CapacityTons = 42500, CapacityVolumeM3 = 68850, BuildYear = 2008, Status = "Active", VesselTypeId = containerShip.VesselTypeId, RegisteredByAdminID = admin.UserId, RegisteredOn = DateTime.UtcNow };
        var cedarPoint = new Vessel { IMOCode = "IMO 9078374", Name = "MV Cedar Point", CapacityTons = 18200, CapacityVolumeM3 = 29484, BuildYear = 2001, Status = "Active", VesselTypeId = generalCargo.VesselTypeId, RegisteredByAdminID = admin.UserId, RegisteredOn = DateTime.UtcNow };
        var redSeaPioneer = new Vessel { IMOCode = "IMO 9078785", Name = "MV Red Sea Pioneer", CapacityTons = 47800, CapacityVolumeM3 = 77436, BuildYear = 2004, Status = "In Port", VesselTypeId = tanker.VesselTypeId, RegisteredByAdminID = admin.UserId, RegisteredOn = DateTime.UtcNow };
        db.Vessels.AddRange(northernStar, cedarPoint, redSeaPioneer);
        db.SaveChanges();
        db.VesselCertificates.AddRange(
            new VesselCertificate { VesselId = northernStar.VesselId, CertificateType = "SOLAS", Insurer = "DNV", IssueDate = DateTime.UtcNow.Date.AddYears(-2), ExpiryDate = DateTime.UtcNow.Date.AddDays(25) },
            new VesselCertificate { VesselId = cedarPoint.VesselId, CertificateType = "MARPOL", Insurer = "Lloyd's Register", IssueDate = DateTime.UtcNow.Date.AddYears(-1), ExpiryDate = DateTime.UtcNow.Date.AddYears(3) });

        var northernEuropeExpress = new Route { Name = "Northern Europe Express", DistanceNauticalMiles = 3200, OriginPortId = alexandria.PortId, DestinationPortId = rotterdam.PortId, DefinedByAdminID = admin.UserId };
        var easternMedLoop = new Route { Name = "Eastern Mediterranean Loop", DistanceNauticalMiles = 980, OriginPortId = damietta.PortId, DestinationPortId = piraeus.PortId, DefinedByAdminID = admin.UserId };
        var redSeaShuttle = new Route { Name = "Red Sea Shuttle", DistanceNauticalMiles = 1350, OriginPortId = suez.PortId, DestinationPortId = jeddah.PortId, DefinedByAdminID = admin.UserId };
        db.Routes.AddRange(northernEuropeExpress, easternMedLoop, redSeaShuttle);
        db.RouteStops.Add(new RouteStop { RouteId = northernEuropeExpress.RouteId, PortId = piraeus.PortId, StopOrder = 1 });
        db.SaveChanges();

        var voyages = new List<Voyage>
        {
            new Voyage { RouteId = northernEuropeExpress.RouteId, VesselId = northernStar.VesselId, ScheduledByAdminID = admin.UserId, DepartureDate = DateTime.UtcNow.Date.AddDays(5), ArrivalDate = DateTime.UtcNow.Date.AddDays(20), Status = "Scheduled", DepartureApproved = false, ScheduledOn = DateTime.UtcNow },
            new Voyage { RouteId = easternMedLoop.RouteId, VesselId = cedarPoint.VesselId, ScheduledByAdminID = admin.UserId, DepartureDate = DateTime.UtcNow.Date.AddDays(3), ArrivalDate = DateTime.UtcNow.Date.AddDays(8), Status = "Scheduled", DepartureApproved = true, ScheduledOn = DateTime.UtcNow },
            new Voyage { RouteId = redSeaShuttle.RouteId, VesselId = redSeaPioneer.VesselId, ScheduledByAdminID = admin.UserId, DepartureDate = DateTime.UtcNow.Date.AddDays(-4), ArrivalDate = DateTime.UtcNow.Date.AddDays(5), Status = "In Transit", DepartureApproved = true, ScheduledOn = DateTime.UtcNow.AddDays(-10) },
            new Voyage { RouteId = easternMedLoop.RouteId, VesselId = northernStar.VesselId, ScheduledByAdminID = admin.UserId, DepartureDate = DateTime.UtcNow.Date.AddDays(-30), ArrivalDate = DateTime.UtcNow.Date.AddDays(-24), Status = "Completed", DepartureApproved = true, ScheduledOn = DateTime.UtcNow.AddDays(-40) },
            new Voyage { RouteId = redSeaShuttle.RouteId, VesselId = cedarPoint.VesselId, ScheduledByAdminID = admin.UserId, DepartureDate = DateTime.UtcNow.Date.AddDays(-2), ArrivalDate = DateTime.UtcNow.Date.AddDays(6), Status = "Delayed", DepartureApproved = false, ScheduledOn = DateTime.UtcNow.AddDays(-8) },
        };
        db.Voyages.AddRange(voyages);
        db.SaveChanges();

        var booking1 = new Booking { CustomerId = customer.UserId, VoyageId = voyages[0].VoyageId, BookingDate = DateTime.UtcNow.Date.AddDays(-1), CutoffDate = DateTime.UtcNow.Date.AddDays(3), Status = "Confirmed", CancellationFee = 500, BookedOn = DateTime.UtcNow };
        var booking2 = new Booking { CustomerId = customer.UserId, VoyageId = voyages[1].VoyageId, BookingDate = DateTime.UtcNow.Date.AddDays(-2), CutoffDate = DateTime.UtcNow.Date.AddDays(1), Status = "Pending", CancellationFee = 300, BookedOn = DateTime.UtcNow };
        var booking3 = new Booking { CustomerId = customer.UserId, VoyageId = voyages[2].VoyageId, BookingDate = DateTime.UtcNow.Date.AddDays(-10), CutoffDate = DateTime.UtcNow.Date.AddDays(-6), Status = "Completed", CancellationFee = 0, BookedOn = DateTime.UtcNow.AddDays(-10) };
        db.Bookings.AddRange(booking1, booking2, booking3);
        db.SaveChanges();

        var shipment1 = new Shipment { BookingId = booking1.BookingId, HandledByAgentID = agent.UserId, CargoType = "Agricultural produce", Weight = 1200, Volume = 1800, ContainerCount = 4, Status = "Received", CustomsStatus = "Pending", HandledOn = DateTime.UtcNow };
        var shipment2 = new Shipment { BookingId = booking3.BookingId, HandledByAgentID = agent.UserId, CargoType = "Textiles", Weight = 2400, Volume = 3100, ContainerCount = 8, Status = "In Transit", CustomsStatus = "Cleared", CustomsDocument = "EG-EXP-2026-0142", HandledOn = DateTime.UtcNow.AddDays(-9) };
        db.Shipments.AddRange(shipment1, shipment2);
        db.Containers.AddRange(
            new Container { ContainerNumber = "MSCU-441001", Size = "20ft", ContainerType = "Dry", Status = "At Yard", YardLocation = "A-12" },
            new Container { ContainerNumber = "MSCU-441002", Size = "40ft HC", ContainerType = "Dry", Status = "In Transit", ShipmentId = shipment2.ShipmentId, AssignedOn = DateTime.UtcNow.AddDays(-9) },
            new Container { ContainerNumber = "MSCU-441003", Size = "20ft", ContainerType = "Reefer", Status = "Empty" });
        db.SaveChanges();

        db.Invoices.AddRange(
            new Invoice { BookingId = booking1.BookingId, Amount = 45000, IssueDate = DateTime.UtcNow.Date.AddDays(-1), DueDate = DateTime.UtcNow.Date.AddDays(29), PaymentStatus = "Unpaid" },
            new Invoice { BookingId = booking2.BookingId, Amount = 18500, IssueDate = DateTime.UtcNow.Date.AddDays(-2), DueDate = DateTime.UtcNow.Date.AddDays(-1), PaymentStatus = "Partial", PaymentMethod = "Bank Transfer", PaymentDate = DateTime.UtcNow.Date.AddDays(-1) },
            new Invoice { BookingId = booking3.BookingId, Amount = 72000, IssueDate = DateTime.UtcNow.Date.AddDays(-10), DueDate = DateTime.UtcNow.Date.AddDays(-3), PaymentStatus = "Paid", PaymentMethod = "Letter of Credit", PaymentDate = DateTime.UtcNow.Date.AddDays(-5) });
        db.CargoClaims.AddRange(
            new CargoClaim { CustomerId = customer.UserId, ShipmentId = shipment2.ShipmentId, ClaimType = "Damage", Description = "Two pallets arrived damaged after heavy weather.", ClaimDate = DateTime.UtcNow.Date.AddDays(-3), Status = "Under Review" },
            new CargoClaim { CustomerId = customer.UserId, ShipmentId = shipment1.ShipmentId, ClaimType = "Shortage", Description = "Short delivery on the last pallet.", ClaimDate = DateTime.UtcNow.Date.AddDays(-1), Status = "Open" });
        db.SaveChanges();

        var captain = new CrewMember { RegisteredByManagerID = manager.UserId, FullName = "Mohamed Hassan", Position = "Captain", PhoneNumber = "+201010000001", Salary = 9500, HireDate = DateTime.UtcNow.Date.AddYears(-3), Status = "Active", RegisteredOn = DateTime.UtcNow };
        var chiefOfficer = new CrewMember { RegisteredByManagerID = manager.UserId, FullName = "Ahmed Mostafa", Position = "Chief Officer", PhoneNumber = "+201010000002", Salary = 7200, HireDate = DateTime.UtcNow.Date.AddYears(-2), Status = "Active", RegisteredOn = DateTime.UtcNow };
        var bosun = new CrewMember { RegisteredByManagerID = manager.UserId, FullName = "Mona Adel", Position = "Bosun", PhoneNumber = "+201010000003", Salary = 4800, HireDate = DateTime.UtcNow.Date.AddYears(-1), Status = "On Leave", RegisteredOn = DateTime.UtcNow };
        db.CrewMembers.AddRange(captain, chiefOfficer, bosun);
        db.SaveChanges();
        db.Certifications.AddRange(
            new Certification { CrewMemberId = captain.CrewMemberId, CertificationName = "Master Certificate", IssueDate = DateTime.UtcNow.Date.AddYears(-3), ExpiryDate = DateTime.UtcNow.Date.AddYears(2) },
            new Certification { CrewMemberId = chiefOfficer.CrewMemberId, CertificationName = "Officer of the Watch", IssueDate = DateTime.UtcNow.Date.AddYears(-2), ExpiryDate = DateTime.UtcNow.Date.AddDays(20) });
        db.CrewAssignments.AddRange(
            new CrewAssignment { CrewMemberId = captain.CrewMemberId, VoyageId = voyages[0].VoyageId, Role = "Captain", AssignedOn = DateTime.UtcNow.Date.AddDays(5), HoursWorked = 8 },
            new CrewAssignment { CrewMemberId = chiefOfficer.CrewMemberId, VoyageId = voyages[0].VoyageId, Role = "Chief Officer", AssignedOn = DateTime.UtcNow.Date.AddDays(5), HoursWorked = 9.5m });

        db.MaintenanceRecords.AddRange(
            new MaintenanceRecord { VesselId = cedarPoint.VesselId, ReviewedByAdminID = admin.UserId, Description = "Main engine turbocharger overhaul.", RequestDate = DateTime.UtcNow.Date.AddDays(-2), ScheduledDate = DateTime.UtcNow.Date.AddDays(4), Cost = 48000, Status = "Scheduled" },
            new MaintenanceRecord { VesselId = northernStar.VesselId, ReviewedByAdminID = admin.UserId, Description = "Hull cleaning and anti-fouling repaint.", RequestDate = DateTime.UtcNow.Date.AddDays(-20), ScheduledDate = DateTime.UtcNow.Date.AddDays(-18), CompletionDate = DateTime.UtcNow.Date.AddDays(-12), Cost = 26000, Status = "Completed", ReviewedOn = DateTime.UtcNow.AddDays(-11) });
        db.PortIncidents.AddRange(
            new PortIncident { ReportedByAgentID = agent.UserId, PortId = alexandria.PortId, ShipmentId = shipment2.ShipmentId, IncidentType = "Weather", Description = "Rough seas shifted two containers; lashings restored.", IncidentDate = DateTime.UtcNow.Date.AddDays(-2), Severity = "Medium" },
            new PortIncident { ReportedByAgentID = agent.UserId, PortId = portSaid.PortId, IncidentType = "Mechanical", Description = "Crane fault at container terminal; backup crane online.", IncidentDate = DateTime.UtcNow.Date.AddDays(-1), Severity = "Low" });
        db.SaveChanges();
    }
}
