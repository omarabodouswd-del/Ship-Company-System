USE [ShipCompany]
GO
CREATE OR ALTER PROCEDURE dbo.usp_SaveVesselType
    @TypeID INT = NULL,
    @TypeName NVARCHAR(80),
    @Description NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @TypeID IS NULL
    BEGIN
        INSERT dbo.VESSEL_TYPE (TypeName, Description) VALUES (@TypeName, @Description);
        SET @TypeID = CONVERT(INT, SCOPE_IDENTITY());
    END
    ELSE
    BEGIN
        UPDATE dbo.VESSEL_TYPE SET TypeName = @TypeName, Description = @Description WHERE TypeID = @TypeID;
        IF @@ROWCOUNT = 0 THROW 51100, 'Vessel type was not found.', 1;
    END
    SELECT TypeID, TypeName, Description FROM dbo.VESSEL_TYPE WHERE TypeID = @TypeID;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_DeleteVesselType
    @TypeID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.VESSEL_TYPE WHERE TypeID = @TypeID;
    IF @@ROWCOUNT = 0 THROW 51101, 'Vessel type was not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_SaveVessel
    @VesselID INT = NULL,
    @IMONumber NVARCHAR(12),
    @Name NVARCHAR(120),
    @OperatorCompany NVARCHAR(150),
    @CapacityWeight DECIMAL(18,2),
    @CapacityVolume DECIMAL(18,2),
    @YearBuilt INT,
    @Status NVARCHAR(30),
    @TypeID INT,
    @RegisteredByAdminID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF @CapacityWeight <= 0 OR @CapacityVolume <= 0 THROW 51102, 'Vessel capacities must be positive.', 1;
    IF @Status NOT IN ('Active','Maintenance','Retired') THROW 51103, 'Vessel status is not supported.', 1;
    IF @VesselID IS NULL
    BEGIN
        INSERT dbo.VESSEL (IMONumber, Name, OperatorCompany, CapacityWeight, CapacityVolume, YearBuilt, Status, TypeID, RegisteredByAdminID, RegisteredOn)
        VALUES (@IMONumber, @Name, @OperatorCompany, @CapacityWeight, @CapacityVolume, @YearBuilt, @Status, @TypeID, @RegisteredByAdminID, SYSUTCDATETIME());
        SET @VesselID = CONVERT(INT, SCOPE_IDENTITY());
    END
    ELSE
    BEGIN
        UPDATE dbo.VESSEL SET IMONumber = @IMONumber, Name = @Name, OperatorCompany = @OperatorCompany, CapacityWeight = @CapacityWeight, CapacityVolume = @CapacityVolume,
            YearBuilt = @YearBuilt, Status = @Status, TypeID = @TypeID WHERE VesselID = @VesselID;
        IF @@ROWCOUNT = 0 THROW 51104, 'Vessel was not found.', 1;
    END
    SELECT VesselID, IMONumber, Name, OperatorCompany, CapacityWeight, CapacityVolume, YearBuilt, Status, TypeID FROM dbo.VESSEL WHERE VesselID = @VesselID;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_DeleteVessel
    @VesselID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.VESSEL WHERE VesselID = @VesselID;
    IF @@ROWCOUNT = 0 THROW 51105, 'Vessel was not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_SavePort
    @PortID INT = NULL,
    @Name NVARCHAR(120),
    @Country NVARCHAR(80),
    @City NVARCHAR(80),
    @Latitude DECIMAL(9,6),
    @Longitude DECIMAL(9,6)
AS
BEGIN
    SET NOCOUNT ON;
    IF @Latitude NOT BETWEEN -90 AND 90 OR @Longitude NOT BETWEEN -180 AND 180 THROW 51106, 'Port coordinates are invalid.', 1;
    IF @PortID IS NULL
    BEGIN
        INSERT dbo.PORT (Name, Country, City, Latitude, Longitude) VALUES (@Name, @Country, @City, @Latitude, @Longitude);
        SET @PortID = CONVERT(INT, SCOPE_IDENTITY());
    END
    ELSE
    BEGIN
        UPDATE dbo.PORT SET Name = @Name, Country = @Country, City = @City, Latitude = @Latitude, Longitude = @Longitude WHERE PortID = @PortID;
        IF @@ROWCOUNT = 0 THROW 51107, 'Port was not found.', 1;
    END
    SELECT PortID, Name, Country, City, Latitude, Longitude FROM dbo.PORT WHERE PortID = @PortID;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_DeletePort
    @PortID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.PORT WHERE PortID = @PortID;
    IF @@ROWCOUNT = 0 THROW 51108, 'Port was not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_SaveRoute
    @RouteID INT = NULL,
    @RouteName NVARCHAR(120),
    @DistanceNM DECIMAL(12,2),
    @OriginPortID INT,
    @DestinationPortID INT,
    @DefinedByAdminID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF @DistanceNM <= 0 OR @OriginPortID = @DestinationPortID THROW 51109, 'Route distance and port selection are invalid.', 1;
    IF @RouteID IS NULL
    BEGIN
        INSERT dbo.ROUTE (RouteName, DistanceNM, OriginPortID, DestinationPortID, DefinedByAdminID)
        VALUES (@RouteName, @DistanceNM, @OriginPortID, @DestinationPortID, @DefinedByAdminID);
        SET @RouteID = CONVERT(INT, SCOPE_IDENTITY());
    END
    ELSE
    BEGIN
        UPDATE dbo.ROUTE SET RouteName = @RouteName, DistanceNM = @DistanceNM, OriginPortID = @OriginPortID, DestinationPortID = @DestinationPortID WHERE RouteID = @RouteID;
        IF @@ROWCOUNT = 0 THROW 51110, 'Route was not found.', 1;
    END
    SELECT RouteID, RouteName, DistanceNM, OriginPortID, DestinationPortID FROM dbo.ROUTE WHERE RouteID = @RouteID;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_DeleteRoute
    @RouteID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.ROUTE WHERE RouteID = @RouteID;
    IF @@ROWCOUNT = 0 THROW 51111, 'Route was not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_SaveRouteStop
    @RouteID INT,
    @PortID INT,
    @StopOrder INT
AS
BEGIN
    SET NOCOUNT ON;
    IF @StopOrder < 1 THROW 51112, 'Route stop order must be positive.', 1;
    IF EXISTS (SELECT 1 FROM dbo.ROUTE WHERE RouteID = @RouteID AND (OriginPortID = @PortID OR DestinationPortID = @PortID))
        THROW 51113, 'An endpoint cannot be an intermediate route stop.', 1;
    IF EXISTS (SELECT 1 FROM dbo.ROUTE_STOP WHERE RouteID = @RouteID AND StopOrder = @StopOrder AND PortID <> @PortID)
        UPDATE dbo.ROUTE_STOP SET PortID = @PortID WHERE RouteID = @RouteID AND StopOrder = @StopOrder;
    ELSE IF NOT EXISTS (SELECT 1 FROM dbo.ROUTE_STOP WHERE RouteID = @RouteID AND PortID = @PortID AND StopOrder = @StopOrder)
        INSERT dbo.ROUTE_STOP (RouteID, PortID, StopOrder) VALUES (@RouteID, @PortID, @StopOrder);
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_DeleteRouteStop
    @RouteID INT,
    @PortID INT,
    @StopOrder INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.ROUTE_STOP WHERE RouteID = @RouteID AND PortID = @PortID AND StopOrder = @StopOrder;
    IF @@ROWCOUNT = 0 THROW 51114, 'Route stop was not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_ValidateVesselSchedule
    @VesselID INT,
    @DepartureDate DATETIME2(0),
    @ArrivalDate DATETIME2(0),
    @VoyageID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @ArrivalDate <= @DepartureDate THROW 51115, 'Arrival must follow departure.', 1;
    IF EXISTS
    (
        SELECT 1 FROM dbo.VOYAGE voyage
        WHERE voyage.VesselID = @VesselID
          AND voyage.Status <> 'Cancelled'
          AND (@VoyageID IS NULL OR voyage.VoyageID <> @VoyageID)
          AND @DepartureDate < voyage.ArrivalDate
          AND @ArrivalDate > voyage.DepartureDate
    ) THROW 51116, 'The vessel already has an overlapping voyage.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_ValidateVoyageCapacity
    @VoyageID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS
    (
        SELECT voyage.VoyageID
        FROM dbo.VOYAGE voyage
        INNER JOIN dbo.VESSEL vessel ON vessel.VesselID = voyage.VesselID
        INNER JOIN dbo.BOOKING booking ON booking.VoyageID = voyage.VoyageID AND booking.Status <> 'Cancelled'
        INNER JOIN dbo.SHIPMENT shipment ON shipment.BookingID = booking.BookingID
        WHERE voyage.VoyageID = @VoyageID
        GROUP BY voyage.VoyageID, vessel.CapacityWeight, vessel.CapacityVolume
        HAVING SUM(shipment.Weight) > vessel.CapacityWeight OR SUM(shipment.Volume) > vessel.CapacityVolume
    ) THROW 51117, 'Cargo exceeds the assigned vessel capacity.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_SaveVoyage
    @VoyageID INT = NULL,
    @RouteID INT,
    @VesselID INT,
    @ScheduledByAdminID INT,
    @DepartureDate DATETIME2(0),
    @ArrivalDate DATETIME2(0),
    @Status NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    EXEC dbo.usp_ValidateVesselSchedule @VesselID, @DepartureDate, @ArrivalDate, @VoyageID;
    IF @VoyageID IS NULL
    BEGIN
        INSERT dbo.VOYAGE (RouteID, VesselID, ScheduledByAdminID, DepartureDate, ArrivalDate, Status, DepartureApproved, ScheduledOn)
        VALUES (@RouteID, @VesselID, @ScheduledByAdminID, @DepartureDate, @ArrivalDate, @Status, 0, SYSUTCDATETIME());
        SET @VoyageID = CONVERT(INT, SCOPE_IDENTITY());
    END
    ELSE
    BEGIN
        UPDATE dbo.VOYAGE SET RouteID = @RouteID, VesselID = @VesselID, DepartureDate = @DepartureDate, ArrivalDate = @ArrivalDate,
            Status = @Status, VerifiedByAgentID = NULL, VerifiedOn = NULL, DepartureApproved = 0 WHERE VoyageID = @VoyageID;
        IF @@ROWCOUNT = 0 THROW 51118, 'Voyage was not found.', 1;
    END
    EXEC dbo.usp_ValidateVoyageCapacity @VoyageID;
    SELECT VoyageID, RouteID, VesselID, DepartureDate, ArrivalDate, Status, DepartureApproved FROM dbo.VOYAGE WHERE VoyageID = @VoyageID;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_DeleteVoyage
    @VoyageID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.VOYAGE WHERE VoyageID = @VoyageID;
    IF @@ROWCOUNT = 0 THROW 51119, 'Voyage was not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_SaveBooking
    @BookingID INT = NULL,
    @CustomerID INT,
    @VoyageID INT,
    @BookingDate DATETIME2(0),
    @CutoffDate DATETIME2(0),
    @Status NVARCHAR(30),
    @CancellationFee DECIMAL(18,2) = 0
AS
BEGIN
    SET NOCOUNT ON;
    IF @CutoffDate < @BookingDate OR @CancellationFee < 0 THROW 51120, 'Booking dates or cancellation amount are invalid.', 1;
    IF @BookingID IS NULL
    BEGIN
        INSERT dbo.BOOKING (CustomerID, VoyageID, BookingDate, CutoffDate, Status, CancellationFee, BookedOn)
        VALUES (@CustomerID, @VoyageID, @BookingDate, @CutoffDate, @Status, @CancellationFee, SYSUTCDATETIME());
        SET @BookingID = CONVERT(INT, SCOPE_IDENTITY());
    END
    ELSE
    BEGIN
        UPDATE dbo.BOOKING SET VoyageID = @VoyageID, BookingDate = @BookingDate, CutoffDate = @CutoffDate, Status = @Status, CancellationFee = @CancellationFee
        WHERE BookingID = @BookingID AND CustomerID = @CustomerID;
        IF @@ROWCOUNT = 0 THROW 51121, 'Customer booking was not found.', 1;
    END
    SELECT BookingID, CustomerID, VoyageID, BookingDate, CutoffDate, Status, CancellationFee FROM dbo.BOOKING WHERE BookingID = @BookingID;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_DeleteBooking
    @BookingID INT,
    @CustomerID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.BOOKING WHERE BookingID = @BookingID AND CustomerID = @CustomerID;
    IF @@ROWCOUNT = 0 THROW 51122, 'Customer booking was not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_SaveShipment
    @ShipmentID INT = NULL,
    @BookingID INT,
    @HandledByAgentID INT = NULL,
    @CargoType NVARCHAR(100),
    @Weight DECIMAL(18,2),
    @Volume DECIMAL(18,2),
    @ContainerCount INT,
    @Status NVARCHAR(30),
    @CustomsStatus NVARCHAR(30),
    @CustomsDocument NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Weight <= 0 OR @Volume <= 0 OR @ContainerCount < 0 THROW 51123, 'Shipment weight, volume, and container count are invalid.', 1;
    IF @ShipmentID IS NULL
    BEGIN
        INSERT dbo.SHIPMENT (BookingID, HandledByAgentID, CargoType, Weight, Volume, ContainerCount, Status, CustomsStatus, CustomsDocument)
        VALUES (@BookingID, @HandledByAgentID, @CargoType, @Weight, @Volume, @ContainerCount, @Status, @CustomsStatus, @CustomsDocument);
        SET @ShipmentID = CONVERT(INT, SCOPE_IDENTITY());
    END
    ELSE
    BEGIN
        UPDATE dbo.SHIPMENT SET BookingID = @BookingID, HandledByAgentID = @HandledByAgentID, CargoType = @CargoType, Weight = @Weight,
            Volume = @Volume, ContainerCount = @ContainerCount, Status = @Status, CustomsStatus = @CustomsStatus, CustomsDocument = @CustomsDocument,
            HandledOn = CASE WHEN @HandledByAgentID IS NULL THEN HandledOn ELSE SYSUTCDATETIME() END WHERE ShipmentID = @ShipmentID;
        IF @@ROWCOUNT = 0 THROW 51124, 'Shipment was not found.', 1;
    END
    SELECT ShipmentID, BookingID, CargoType, Weight, Volume, Status, CustomsStatus, HandledOn FROM dbo.SHIPMENT WHERE ShipmentID = @ShipmentID;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_DeleteShipment
    @ShipmentID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.SHIPMENT WHERE ShipmentID = @ShipmentID;
    IF @@ROWCOUNT = 0 THROW 51125, 'Shipment was not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_SaveContainer
    @ContainerID INT = NULL,
    @ShipmentID INT = NULL,
    @ContainerNumber NVARCHAR(20),
    @Size NVARCHAR(20),
    @ContainerType NVARCHAR(40),
    @Status NVARCHAR(30),
    @YardLocation NVARCHAR(120) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @ContainerID IS NULL
    BEGIN
        INSERT dbo.CONTAINER (ShipmentID, ContainerNumber, Size, ContainerType, Status, YardLocation, AssignedOn)
        VALUES (@ShipmentID, @ContainerNumber, @Size, @ContainerType, @Status, @YardLocation, CASE WHEN @ShipmentID IS NULL THEN NULL ELSE SYSUTCDATETIME() END);
        SET @ContainerID = CONVERT(INT, SCOPE_IDENTITY());
    END
    ELSE
    BEGIN
        UPDATE dbo.CONTAINER SET ShipmentID = @ShipmentID, ContainerNumber = @ContainerNumber, Size = @Size, ContainerType = @ContainerType,
            Status = @Status, YardLocation = @YardLocation, AssignedOn = CASE WHEN @ShipmentID IS NULL THEN NULL ELSE SYSUTCDATETIME() END
        WHERE ContainerID = @ContainerID;
        IF @@ROWCOUNT = 0 THROW 51126, 'Container was not found.', 1;
    END
    SELECT ContainerID, ContainerNumber, ShipmentID, Status, YardLocation, AssignedOn FROM dbo.CONTAINER WHERE ContainerID = @ContainerID;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_DeleteContainer
    @ContainerID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.CONTAINER WHERE ContainerID = @ContainerID;
    IF @@ROWCOUNT = 0 THROW 51127, 'Container was not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_SaveInvoice
    @InvoiceID INT = NULL,
    @BookingID INT,
    @Amount DECIMAL(18,2),
    @IssueDate DATETIME2(0),
    @DueDate DATETIME2(0),
    @PaymentStatus NVARCHAR(30),
    @PaymentMethod NVARCHAR(30) = NULL,
    @PaymentDate DATETIME2(0) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Amount < 0 OR @DueDate < @IssueDate THROW 51128, 'Invoice amount or dates are invalid.', 1;
    IF @InvoiceID IS NULL
    BEGIN
        INSERT dbo.INVOICE (BookingID, Amount, IssueDate, DueDate, PaymentStatus, PaymentMethod, PaymentDate)
        VALUES (@BookingID, @Amount, @IssueDate, @DueDate, @PaymentStatus, @PaymentMethod, @PaymentDate);
        SET @InvoiceID = CONVERT(INT, SCOPE_IDENTITY());
    END
    ELSE
    BEGIN
        UPDATE dbo.INVOICE SET BookingID = @BookingID, Amount = @Amount, IssueDate = @IssueDate, DueDate = @DueDate,
            PaymentStatus = @PaymentStatus, PaymentMethod = @PaymentMethod, PaymentDate = @PaymentDate WHERE InvoiceID = @InvoiceID;
        IF @@ROWCOUNT = 0 THROW 51129, 'Invoice was not found.', 1;
    END
    SELECT InvoiceID, BookingID, Amount, IssueDate, DueDate, PaymentStatus, PaymentMethod, PaymentDate FROM dbo.INVOICE WHERE InvoiceID = @InvoiceID;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_RecordPayment
    @InvoiceID INT,
    @PaymentMethod NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    IF @PaymentMethod NOT IN ('Card','BankTransfer','Cash') THROW 51130, 'Payment method is not supported.', 1;
    UPDATE dbo.INVOICE SET PaymentStatus = 'Paid', PaymentMethod = @PaymentMethod, PaymentDate = SYSUTCDATETIME() WHERE InvoiceID = @InvoiceID AND PaymentStatus <> 'Paid';
    IF @@ROWCOUNT = 0 THROW 51131, 'Invoice was not found or is already paid.', 1;
    SELECT InvoiceID, Amount, PaymentStatus, PaymentMethod, PaymentDate FROM dbo.INVOICE WHERE InvoiceID = @InvoiceID;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_DeleteInvoice
    @InvoiceID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.INVOICE WHERE InvoiceID = @InvoiceID;
    IF @@ROWCOUNT = 0 THROW 51132, 'Invoice was not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_SaveCargoClaim
    @ClaimID INT = NULL,
    @CustomerID INT,
    @ShipmentID INT,
    @ResolvedByAdminID INT = NULL,
    @ClaimType NVARCHAR(50),
    @Description NVARCHAR(1500),
    @Status NVARCHAR(30),
    @Resolution NVARCHAR(1500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @ClaimID IS NULL
    BEGIN
        INSERT dbo.CARGO_CLAIM (CustomerID, ShipmentID, ClaimType, Description, ClaimDate, Status)
        VALUES (@CustomerID, @ShipmentID, @ClaimType, @Description, SYSUTCDATETIME(), 'Submitted');
        SET @ClaimID = CONVERT(INT, SCOPE_IDENTITY());
    END
    ELSE
    BEGIN
        UPDATE dbo.CARGO_CLAIM SET ShipmentID = @ShipmentID, ResolvedByAdminID = @ResolvedByAdminID,
            ClaimType = @ClaimType, Description = @Description, Status = @Status, Resolution = @Resolution,
            ResolvedOn = CASE WHEN @ResolvedByAdminID IS NULL THEN NULL ELSE SYSUTCDATETIME() END
        WHERE ClaimID = @ClaimID AND CustomerID = @CustomerID;
        IF @@ROWCOUNT = 0 THROW 51133, 'Customer claim was not found.', 1;
    END
    SELECT ClaimID, CustomerID, ShipmentID, ClaimType, Status, Resolution, ResolvedOn FROM dbo.CARGO_CLAIM WHERE ClaimID = @ClaimID;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_DeleteCargoClaim
    @ClaimID INT,
    @CustomerID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.CARGO_CLAIM WHERE ClaimID = @ClaimID AND (@CustomerID IS NULL OR CustomerID = @CustomerID);
    IF @@ROWCOUNT = 0 THROW 51134, 'Cargo claim was not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_SaveMaintenanceRecord
    @MaintenanceID INT = NULL,
    @VesselID INT,
    @ReviewedByAdminID INT = NULL,
    @Description NVARCHAR(1000),
    @RequestDate DATETIME2(0),
    @ScheduledDate DATETIME2(0) = NULL,
    @CompletionDate DATETIME2(0) = NULL,
    @Cost DECIMAL(18,2),
    @Status NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    IF @Cost < 0 OR (@ScheduledDate IS NOT NULL AND @ScheduledDate < @RequestDate) OR (@CompletionDate IS NOT NULL AND @CompletionDate < @RequestDate)
        THROW 51135, 'Maintenance dates or cost are invalid.', 1;
    IF @MaintenanceID IS NULL
    BEGIN
        INSERT dbo.MAINTENANCE_RECORD (VesselID, ReviewedByAdminID, Description, RequestDate, ScheduledDate, CompletionDate, Cost, Status, ReviewedOn)
        VALUES (@VesselID, @ReviewedByAdminID, @Description, @RequestDate, @ScheduledDate, @CompletionDate, @Cost, @Status,
                CASE WHEN @ReviewedByAdminID IS NULL THEN NULL ELSE SYSUTCDATETIME() END);
        SET @MaintenanceID = CONVERT(INT, SCOPE_IDENTITY());
    END
    ELSE
    BEGIN
        UPDATE dbo.MAINTENANCE_RECORD SET VesselID = @VesselID, ReviewedByAdminID = @ReviewedByAdminID, Description = @Description,
            RequestDate = @RequestDate, ScheduledDate = @ScheduledDate, CompletionDate = @CompletionDate, Cost = @Cost, Status = @Status,
            ReviewedOn = CASE WHEN @ReviewedByAdminID IS NULL THEN NULL ELSE SYSUTCDATETIME() END WHERE MaintenanceID = @MaintenanceID;
        IF @@ROWCOUNT = 0 THROW 51136, 'Maintenance record was not found.', 1;
    END
    SELECT MaintenanceID, VesselID, Description, RequestDate, ScheduledDate, CompletionDate, Cost, Status, ReviewedOn FROM dbo.MAINTENANCE_RECORD WHERE MaintenanceID = @MaintenanceID;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_DeleteMaintenanceRecord
    @MaintenanceID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.MAINTENANCE_RECORD WHERE MaintenanceID = @MaintenanceID;
    IF @@ROWCOUNT = 0 THROW 51137, 'Maintenance record was not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_SaveVesselCertificate
    @CertificateID INT = NULL,
    @VesselID INT,
    @CertificateType NVARCHAR(100),
    @Insurer NVARCHAR(150),
    @IssueDate DATETIME2(0),
    @ExpiryDate DATETIME2(0)
AS
BEGIN
    SET NOCOUNT ON;
    IF @ExpiryDate < @IssueDate THROW 51138, 'Certificate expiry must be on or after issue date.', 1;
    IF @CertificateID IS NULL
    BEGIN
        INSERT dbo.VESSEL_CERTIFICATE (VesselID, CertificateType, Insurer, IssueDate, ExpiryDate)
        VALUES (@VesselID, @CertificateType, @Insurer, @IssueDate, @ExpiryDate);
        SET @CertificateID = CONVERT(INT, SCOPE_IDENTITY());
    END
    ELSE
    BEGIN
        UPDATE dbo.VESSEL_CERTIFICATE SET VesselID = @VesselID, CertificateType = @CertificateType,
            Insurer = @Insurer, IssueDate = @IssueDate, ExpiryDate = @ExpiryDate WHERE CertificateID = @CertificateID;
        IF @@ROWCOUNT = 0 THROW 51139, 'Vessel certificate was not found.', 1;
    END
    SELECT CertificateID, VesselID, CertificateType, Insurer, IssueDate, ExpiryDate FROM dbo.VESSEL_CERTIFICATE WHERE CertificateID = @CertificateID;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_DeleteVesselCertificate
    @CertificateID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.VESSEL_CERTIFICATE WHERE CertificateID = @CertificateID;
    IF @@ROWCOUNT = 0 THROW 51140, 'Vessel certificate was not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_SaveCrewMember
    @CrewID INT = NULL,
    @RegisteredByManagerID INT,
    @FullName NVARCHAR(120),
    @Rank NVARCHAR(80),
    @Phone NVARCHAR(30),
    @Salary DECIMAL(18,2),
    @HireDate DATETIME2(0),
    @Status NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    IF @Salary < 0 THROW 51141, 'Crew salary cannot be negative.', 1;
    IF @CrewID IS NULL
    BEGIN
        INSERT dbo.CREW_MEMBER (RegisteredByManagerID, FullName, Rank, Phone, Salary, HireDate, Status, RegisteredOn)
        VALUES (@RegisteredByManagerID, @FullName, @Rank, @Phone, @Salary, @HireDate, @Status, SYSUTCDATETIME());
        SET @CrewID = CONVERT(INT, SCOPE_IDENTITY());
    END
    ELSE
    BEGIN
        UPDATE dbo.CREW_MEMBER SET FullName = @FullName, Rank = @Rank, Phone = @Phone, Salary = @Salary, HireDate = @HireDate, Status = @Status
        WHERE CrewID = @CrewID AND RegisteredByManagerID = @RegisteredByManagerID;
        IF @@ROWCOUNT = 0 THROW 51142, 'Crew member was not found.', 1;
    END
    SELECT CrewID, FullName, Rank, Phone, Salary, HireDate, Status FROM dbo.CREW_MEMBER WHERE CrewID = @CrewID;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_DeleteCrewMember
    @CrewID INT,
    @RegisteredByManagerID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.CREW_MEMBER WHERE CrewID = @CrewID AND RegisteredByManagerID = @RegisteredByManagerID;
    IF @@ROWCOUNT = 0 THROW 51143, 'Crew member was not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_SaveCertification
    @CertificationID INT = NULL,
    @CrewID INT,
    @CertificationName NVARCHAR(120),
    @IssueDate DATETIME2(0),
    @ExpiryDate DATETIME2(0)
AS
BEGIN
    SET NOCOUNT ON;
    IF @ExpiryDate < @IssueDate THROW 51144, 'Certification expiry must be on or after issue date.', 1;
    IF @CertificationID IS NULL
    BEGIN
        INSERT dbo.CERTIFICATION (CrewID, CertificationName, IssueDate, ExpiryDate) VALUES (@CrewID, @CertificationName, @IssueDate, @ExpiryDate);
        SET @CertificationID = CONVERT(INT, SCOPE_IDENTITY());
    END
    ELSE
    BEGIN
        UPDATE dbo.CERTIFICATION SET CrewID = @CrewID, CertificationName = @CertificationName, IssueDate = @IssueDate, ExpiryDate = @ExpiryDate
        WHERE CertificationID = @CertificationID;
        IF @@ROWCOUNT = 0 THROW 51145, 'Certification was not found.', 1;
    END
    SELECT CertificationID, CrewID, CertificationName, IssueDate, ExpiryDate FROM dbo.CERTIFICATION WHERE CertificationID = @CertificationID;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_DeleteCertification
    @CertificationID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.CERTIFICATION WHERE CertificationID = @CertificationID;
    IF @@ROWCOUNT = 0 THROW 51146, 'Certification was not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_ValidateCrewAssignment
    @CrewID INT,
    @VoyageID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @DepartureDate DATETIME2(0);
    DECLARE @ArrivalDate DATETIME2(0);
    SELECT @DepartureDate = DepartureDate, @ArrivalDate = ArrivalDate FROM dbo.VOYAGE WHERE VoyageID = @VoyageID;
    IF @DepartureDate IS NULL THROW 51147, 'Voyage was not found.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.CERTIFICATION WHERE CrewID = @CrewID AND IssueDate <= @DepartureDate AND ExpiryDate >= @DepartureDate)
        THROW 51148, 'Crew member has no certification valid on the voyage date.', 1;
    IF EXISTS
    (
        SELECT 1 FROM dbo.VOYAGE_ASSIGNMENT assignment
        INNER JOIN dbo.VOYAGE voyage ON voyage.VoyageID = assignment.VoyageID
        WHERE assignment.CrewID = @CrewID AND assignment.VoyageID <> @VoyageID AND voyage.Status <> 'Cancelled'
          AND voyage.DepartureDate < @ArrivalDate AND voyage.ArrivalDate > @DepartureDate
    ) THROW 51149, 'Crew member already has an overlapping voyage assignment.', 1;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_SaveCrewAssignment
    @CrewID INT,
    @VoyageID INT,
    @Role NVARCHAR(80),
    @AssignedOn DATETIME2(0),
    @HoursWorked DECIMAL(9,2)
AS
BEGIN
    SET NOCOUNT ON;
    IF @HoursWorked < 0 THROW 51150, 'Work hours cannot be negative.', 1;
    EXEC dbo.usp_ValidateCrewAssignment @CrewID, @VoyageID;
    IF EXISTS (SELECT 1 FROM dbo.VOYAGE_ASSIGNMENT WHERE CrewID = @CrewID AND VoyageID = @VoyageID)
        UPDATE dbo.VOYAGE_ASSIGNMENT SET Role = @Role, AssignedOn = @AssignedOn, HoursWorked = @HoursWorked WHERE CrewID = @CrewID AND VoyageID = @VoyageID;
    ELSE
        INSERT dbo.VOYAGE_ASSIGNMENT (CrewID, VoyageID, Role, AssignedOn, HoursWorked) VALUES (@CrewID, @VoyageID, @Role, @AssignedOn, @HoursWorked);
    SELECT CrewID, VoyageID, Role, AssignedOn, HoursWorked FROM dbo.VOYAGE_ASSIGNMENT WHERE CrewID = @CrewID AND VoyageID = @VoyageID;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_UpdateWorkHours
    @CrewID INT,
    @VoyageID INT,
    @HoursWorked DECIMAL(9,2)
AS
BEGIN
    SET NOCOUNT ON;
    IF @HoursWorked < 0 THROW 51151, 'Work hours cannot be negative.', 1;
    UPDATE dbo.VOYAGE_ASSIGNMENT SET HoursWorked = @HoursWorked WHERE CrewID = @CrewID AND VoyageID = @VoyageID;
    IF @@ROWCOUNT = 0 THROW 51152, 'Crew assignment was not found.', 1;
    SELECT CrewID, VoyageID, HoursWorked FROM dbo.VOYAGE_ASSIGNMENT WHERE CrewID = @CrewID AND VoyageID = @VoyageID;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_DeleteCrewAssignment
    @CrewID INT,
    @VoyageID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE dbo.VOYAGE_ASSIGNMENT WHERE CrewID = @CrewID AND VoyageID = @VoyageID;
    IF @@ROWCOUNT = 0 THROW 51153, 'Crew assignment was not found.', 1;
END
GO
