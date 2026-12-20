USE [ShipCompany]
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VESSEL_Type_Status' AND object_id = OBJECT_ID(N'dbo.VESSEL'))
    CREATE NONCLUSTERED INDEX IX_VESSEL_Type_Status ON dbo.VESSEL(TypeID, Status) INCLUDE (Name, IMONumber, CapacityWeight, CapacityVolume)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VESSEL_CERTIFICATE_Vessel_Expiry' AND object_id = OBJECT_ID(N'dbo.VESSEL_CERTIFICATE'))
    CREATE NONCLUSTERED INDEX IX_VESSEL_CERTIFICATE_Vessel_Expiry ON dbo.VESSEL_CERTIFICATE(VesselID, ExpiryDate) INCLUDE (CertificateType, Insurer)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_MAINTENANCE_RECORD_Vessel_RequestDate' AND object_id = OBJECT_ID(N'dbo.MAINTENANCE_RECORD'))
    CREATE NONCLUSTERED INDEX IX_MAINTENANCE_RECORD_Vessel_RequestDate ON dbo.MAINTENANCE_RECORD(VesselID, RequestDate) INCLUDE (Cost, Status, ScheduledDate)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_MAINTENANCE_RECORD_Status_ScheduledDate' AND object_id = OBJECT_ID(N'dbo.MAINTENANCE_RECORD'))
    CREATE NONCLUSTERED INDEX IX_MAINTENANCE_RECORD_Status_ScheduledDate ON dbo.MAINTENANCE_RECORD(Status, ScheduledDate)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PORT_AGENT_Port' AND object_id = OBJECT_ID(N'dbo.PORT_AGENT'))
    CREATE NONCLUSTERED INDEX IX_PORT_AGENT_Port ON dbo.PORT_AGENT(PortID)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ROUTE_Origin_Destination' AND object_id = OBJECT_ID(N'dbo.ROUTE'))
    CREATE NONCLUSTERED INDEX IX_ROUTE_Origin_Destination ON dbo.ROUTE(OriginPortID, DestinationPortID) INCLUDE (RouteName, DistanceNM)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ROUTE_STOP_Port' AND object_id = OBJECT_ID(N'dbo.ROUTE_STOP'))
    CREATE NONCLUSTERED INDEX IX_ROUTE_STOP_Port ON dbo.ROUTE_STOP(PortID, RouteID)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VOYAGE_Vessel_Departure_Arrival' AND object_id = OBJECT_ID(N'dbo.VOYAGE'))
    CREATE NONCLUSTERED INDEX IX_VOYAGE_Vessel_Departure_Arrival ON dbo.VOYAGE(VesselID, DepartureDate, ArrivalDate) INCLUDE (Status, RouteID)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VOYAGE_Route_Departure' AND object_id = OBJECT_ID(N'dbo.VOYAGE'))
    CREATE NONCLUSTERED INDEX IX_VOYAGE_Route_Departure ON dbo.VOYAGE(RouteID, DepartureDate) INCLUDE (ArrivalDate, VesselID, Status)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VOYAGE_Status_Departure' AND object_id = OBJECT_ID(N'dbo.VOYAGE'))
    CREATE NONCLUSTERED INDEX IX_VOYAGE_Status_Departure ON dbo.VOYAGE(Status, DepartureDate)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_BOOKING_Customer_BookedOn' AND object_id = OBJECT_ID(N'dbo.BOOKING'))
    CREATE NONCLUSTERED INDEX IX_BOOKING_Customer_BookedOn ON dbo.BOOKING(CustomerID, BookedOn DESC) INCLUDE (VoyageID, Status, CutoffDate)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_BOOKING_Voyage_Status' AND object_id = OBJECT_ID(N'dbo.BOOKING'))
    CREATE NONCLUSTERED INDEX IX_BOOKING_Voyage_Status ON dbo.BOOKING(VoyageID, Status)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_SHIPMENT_Booking_Status' AND object_id = OBJECT_ID(N'dbo.SHIPMENT'))
    CREATE NONCLUSTERED INDEX IX_SHIPMENT_Booking_Status ON dbo.SHIPMENT(BookingID, Status) INCLUDE (Weight, Volume, CustomsStatus)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_SHIPMENT_HandledByAgent' AND object_id = OBJECT_ID(N'dbo.SHIPMENT'))
    CREATE NONCLUSTERED INDEX IX_SHIPMENT_HandledByAgent ON dbo.SHIPMENT(HandledByAgentID, HandledOn)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CONTAINER_Shipment_Status' AND object_id = OBJECT_ID(N'dbo.CONTAINER'))
    CREATE NONCLUSTERED INDEX IX_CONTAINER_Shipment_Status ON dbo.CONTAINER(ShipmentID, Status) INCLUDE (ContainerNumber, YardLocation)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_INVOICE_PaymentStatus_DueDate' AND object_id = OBJECT_ID(N'dbo.INVOICE'))
    CREATE NONCLUSTERED INDEX IX_INVOICE_PaymentStatus_DueDate ON dbo.INVOICE(PaymentStatus, DueDate) INCLUDE (Amount, BookingID, PaymentDate)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CARGO_CLAIM_Customer_ClaimDate' AND object_id = OBJECT_ID(N'dbo.CARGO_CLAIM'))
    CREATE NONCLUSTERED INDEX IX_CARGO_CLAIM_Customer_ClaimDate ON dbo.CARGO_CLAIM(CustomerID, ClaimDate DESC) INCLUDE (ShipmentID, Status, ClaimType)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CARGO_CLAIM_Status_ClaimDate' AND object_id = OBJECT_ID(N'dbo.CARGO_CLAIM'))
    CREATE NONCLUSTERED INDEX IX_CARGO_CLAIM_Status_ClaimDate ON dbo.CARGO_CLAIM(Status, ClaimDate)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PORT_INCIDENT_Port_Date' AND object_id = OBJECT_ID(N'dbo.PORT_INCIDENT'))
    CREATE NONCLUSTERED INDEX IX_PORT_INCIDENT_Port_Date ON dbo.PORT_INCIDENT(PortID, IncidentDate DESC) INCLUDE (Severity, IncidentType, ShipmentID)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CREW_MEMBER_Manager_Status' AND object_id = OBJECT_ID(N'dbo.CREW_MEMBER'))
    CREATE NONCLUSTERED INDEX IX_CREW_MEMBER_Manager_Status ON dbo.CREW_MEMBER(RegisteredByManagerID, Status) INCLUDE (FullName, Rank, Salary)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CERTIFICATION_Crew_Expiry' AND object_id = OBJECT_ID(N'dbo.CERTIFICATION'))
    CREATE NONCLUSTERED INDEX IX_CERTIFICATION_Crew_Expiry ON dbo.CERTIFICATION(CrewID, ExpiryDate) INCLUDE (IssueDate, CertificationName)
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VOYAGE_ASSIGNMENT_Voyage' AND object_id = OBJECT_ID(N'dbo.VOYAGE_ASSIGNMENT'))
    CREATE NONCLUSTERED INDEX IX_VOYAGE_ASSIGNMENT_Voyage ON dbo.VOYAGE_ASSIGNMENT(VoyageID, CrewID) INCLUDE (Role, AssignedOn, HoursWorked)
GO
