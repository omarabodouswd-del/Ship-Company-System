USE [ShipCompany]
GO
CREATE OR ALTER PROCEDURE dbo.usp_SearchAvailableVoyages
    @OriginPortID INT = NULL,
    @DestinationPortID INT = NULL,
    @DepartureAfter DATETIME2(0) = NULL,
    @DepartureBefore DATETIME2(0) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT v.VoyageID, v.DepartureDate, v.ArrivalDate, v.Status, r.RouteName, op.Name AS OriginPort, dp.Name AS DestinationPort,
           vessel.Name AS VesselName, vessel.IMONumber AS VesselIdentifier, vessel.OperatorCompany, vessel.CapacityWeight, vessel.CapacityVolume,
           COALESCE(loads.WeightBooked, 0) AS WeightBooked, COALESCE(loads.VolumeBooked, 0) AS VolumeBooked
    FROM dbo.VOYAGE v
    INNER JOIN dbo.ROUTE r ON r.RouteID = v.RouteID
    INNER JOIN dbo.PORT op ON op.PortID = r.OriginPortID
    INNER JOIN dbo.PORT dp ON dp.PortID = r.DestinationPortID
    INNER JOIN dbo.VESSEL vessel ON vessel.VesselID = v.VesselID
    OUTER APPLY
    (
        SELECT SUM(s.Weight) AS WeightBooked, SUM(s.Volume) AS VolumeBooked
        FROM dbo.BOOKING b
        INNER JOIN dbo.SHIPMENT s ON s.BookingID = b.BookingID
        WHERE b.VoyageID = v.VoyageID AND b.Status <> 'Cancelled'
    ) loads
    WHERE v.Status IN ('Scheduled', 'Boarding')
      AND v.DepartureDate > SYSUTCDATETIME()
      AND (@OriginPortID IS NULL OR r.OriginPortID = @OriginPortID)
      AND (@DestinationPortID IS NULL OR r.DestinationPortID = @DestinationPortID)
      AND (@DepartureAfter IS NULL OR v.DepartureDate >= @DepartureAfter)
      AND (@DepartureBefore IS NULL OR v.DepartureDate < DATEADD(day, 1, @DepartureBefore))
      AND COALESCE(loads.WeightBooked, 0) < vessel.CapacityWeight
      AND COALESCE(loads.VolumeBooked, 0) < vessel.CapacityVolume
    ORDER BY v.DepartureDate;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_TrackShipment
    @ShipmentID INT,
    @CustomerID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.ShipmentID, s.CargoType, s.Weight, s.Volume, s.Status, s.CustomsStatus, s.CustomsDocument, s.HandledOn,
           b.BookingDate, b.Status AS BookingStatus, v.DepartureDate, v.ArrivalDate, r.RouteName,
           origin.Name AS OriginPort, destination.Name AS DestinationPort,
           vessel.Name AS VesselName, vessel.IMONumber AS VesselIdentifier, vessel.OperatorCompany,
           c.ContainerNumber, c.Status AS ContainerStatus, c.YardLocation
    FROM dbo.SHIPMENT s
    INNER JOIN dbo.BOOKING b ON b.BookingID = s.BookingID
    INNER JOIN dbo.VOYAGE v ON v.VoyageID = b.VoyageID
    INNER JOIN dbo.ROUTE r ON r.RouteID = v.RouteID
    INNER JOIN dbo.PORT origin ON origin.PortID = r.OriginPortID
    INNER JOIN dbo.PORT destination ON destination.PortID = r.DestinationPortID
    INNER JOIN dbo.VESSEL vessel ON vessel.VesselID = v.VesselID
    LEFT JOIN dbo.CONTAINER c ON c.ShipmentID = s.ShipmentID
    WHERE s.ShipmentID = @ShipmentID AND b.CustomerID = @CustomerID
    ORDER BY c.ContainerNumber;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_GetVesselUtilization
    @FromDate DATETIME2(0) = NULL,
    @ToDate DATETIME2(0) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT vessel.VesselID, vessel.Name, vessel.IMONumber AS VesselIdentifier, vessel.OperatorCompany, vessel.CapacityWeight, vessel.CapacityVolume,
           COUNT(DISTINCT voyage.VoyageID) AS VoyageCount,
           COALESCE(SUM(loads.WeightBooked), 0) AS WeightBooked,
           COALESCE(SUM(loads.VolumeBooked), 0) AS VolumeBooked,
           CAST(COALESCE(AVG(utilization.WeightPercent), 0) AS DECIMAL(8,2)) AS WeightUtilizationPercent,
           CAST(COALESCE(AVG(utilization.VolumePercent), 0) AS DECIMAL(8,2)) AS VolumeUtilizationPercent,
           CAST(COALESCE(AVG(CASE
               WHEN voyage.VoyageID IS NULL THEN NULL
               WHEN utilization.WeightPercent >= utilization.VolumePercent THEN CASE WHEN utilization.WeightPercent > 100 THEN 100 ELSE utilization.WeightPercent END
               ELSE CASE WHEN utilization.VolumePercent > 100 THEN 100 ELSE utilization.VolumePercent END
           END), 0) AS DECIMAL(8,2)) AS AverageCargoUtilizationPercent
    FROM dbo.VESSEL vessel
    LEFT JOIN dbo.VOYAGE voyage ON voyage.VesselID = vessel.VesselID
      AND voyage.Status <> 'Cancelled'
      AND (@FromDate IS NULL OR voyage.DepartureDate >= @FromDate)
      AND (@ToDate IS NULL OR voyage.DepartureDate < DATEADD(day, 1, @ToDate))
    OUTER APPLY
    (
        SELECT SUM(shipment.Weight) AS WeightBooked, SUM(shipment.Volume) AS VolumeBooked
        FROM dbo.BOOKING booking
        INNER JOIN dbo.SHIPMENT shipment ON shipment.BookingID = booking.BookingID
        WHERE booking.VoyageID = voyage.VoyageID AND booking.Status <> 'Cancelled'
    ) loads
    CROSS APPLY
    (
        SELECT CASE WHEN voyage.VoyageID IS NULL THEN NULL ELSE COALESCE(loads.WeightBooked, 0) * 100.0 / NULLIF(vessel.CapacityWeight, 0) END AS WeightPercent,
               CASE WHEN voyage.VoyageID IS NULL THEN NULL ELSE COALESCE(loads.VolumeBooked, 0) * 100.0 / NULLIF(vessel.CapacityVolume, 0) END AS VolumePercent
    ) utilization
    GROUP BY vessel.VesselID, vessel.Name, vessel.IMONumber, vessel.OperatorCompany, vessel.CapacityWeight, vessel.CapacityVolume
    ORDER BY vessel.Name;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_GetVoyageProfitability
    @FromDate DATETIME2(0) = NULL,
    @ToDate DATETIME2(0) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT voyage.VoyageID, vessel.Name AS VesselName, vessel.IMONumber AS VesselIdentifier, vessel.OperatorCompany, route.RouteName,
           origin.Name AS OriginPort, destination.Name AS DestinationPort,
           voyage.DepartureDate, voyage.ArrivalDate,
           COALESCE(revenue.TotalRevenue, 0) AS PaidRevenue,
           COALESCE(maintenance.TotalMaintenanceCost, 0) AS RecordedMaintenanceCost,
           COALESCE(revenue.TotalRevenue, 0) - COALESCE(maintenance.TotalMaintenanceCost, 0) AS EstimatedProfit
    FROM dbo.VOYAGE voyage
    INNER JOIN dbo.VESSEL vessel ON vessel.VesselID = voyage.VesselID
    INNER JOIN dbo.ROUTE route ON route.RouteID = voyage.RouteID
    INNER JOIN dbo.PORT origin ON origin.PortID = route.OriginPortID
    INNER JOIN dbo.PORT destination ON destination.PortID = route.DestinationPortID
    OUTER APPLY
    (
        SELECT SUM(invoice.Amount) AS TotalRevenue
        FROM dbo.BOOKING booking
        INNER JOIN dbo.INVOICE invoice ON invoice.BookingID = booking.BookingID
        WHERE booking.VoyageID = voyage.VoyageID AND booking.Status <> 'Cancelled' AND invoice.PaymentStatus = 'Paid'
    ) revenue
    OUTER APPLY
    (
        SELECT SUM(record.Cost) AS TotalMaintenanceCost
        FROM dbo.MAINTENANCE_RECORD record
        WHERE record.VesselID = voyage.VesselID
          AND COALESCE(record.ScheduledDate, record.RequestDate) BETWEEN voyage.DepartureDate AND voyage.ArrivalDate
    ) maintenance
    WHERE voyage.Status <> 'Cancelled'
      AND (@FromDate IS NULL OR voyage.DepartureDate >= @FromDate)
      AND (@ToDate IS NULL OR voyage.DepartureDate < DATEADD(day, 1, @ToDate))
    ORDER BY voyage.DepartureDate;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_GetRevenueByRoute
    @FromDate DATETIME2(0),
    @ToDate DATETIME2(0)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT route.RouteID, route.RouteName, vessel.OperatorCompany, origin.Name AS OriginPort, destination.Name AS DestinationPort,
           SUM(invoice.Amount) AS PaidRevenue, COUNT(invoice.InvoiceID) AS PaidInvoiceCount
    FROM dbo.INVOICE invoice
    INNER JOIN dbo.BOOKING booking ON booking.BookingID = invoice.BookingID
    INNER JOIN dbo.VOYAGE voyage ON voyage.VoyageID = booking.VoyageID
    INNER JOIN dbo.ROUTE route ON route.RouteID = voyage.RouteID
    INNER JOIN dbo.VESSEL vessel ON vessel.VesselID = voyage.VesselID
    INNER JOIN dbo.PORT origin ON origin.PortID = route.OriginPortID
    INNER JOIN dbo.PORT destination ON destination.PortID = route.DestinationPortID
    WHERE invoice.PaymentStatus = 'Paid'
      AND booking.Status <> 'Cancelled'
      AND invoice.PaymentDate >= @FromDate
      AND invoice.PaymentDate < DATEADD(day, 1, @ToDate)
    GROUP BY route.RouteID, route.RouteName, vessel.OperatorCompany, origin.Name, destination.Name
    ORDER BY PaidRevenue DESC;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_GetMaintenanceCostByVessel
    @FromDate DATETIME2(0) = NULL,
    @ToDate DATETIME2(0) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT vessel.VesselID, vessel.Name, vessel.IMONumber AS VesselIdentifier, vessel.OperatorCompany, COUNT(record.MaintenanceID) AS MaintenanceJobs,
           COALESCE(SUM(record.Cost), 0) AS TotalCost
    FROM dbo.VESSEL vessel
    LEFT JOIN dbo.MAINTENANCE_RECORD record ON record.VesselID = vessel.VesselID
      AND (@FromDate IS NULL OR record.RequestDate >= @FromDate)
      AND (@ToDate IS NULL OR record.RequestDate < DATEADD(day, 1, @ToDate))
    GROUP BY vessel.VesselID, vessel.Name, vessel.IMONumber, vessel.OperatorCompany
    ORDER BY TotalCost DESC, vessel.Name;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_GetCrewRoster
    @VoyageID INT = NULL,
    @FromDate DATETIME2(0) = NULL,
    @ToDate DATETIME2(0) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT crew.FullName, crew.Rank, assignment.Role, assignment.AssignedOn, assignment.HoursWorked,
           voyage.DepartureDate, voyage.ArrivalDate, route.RouteName,
           origin.Name AS OriginPort, destination.Name AS DestinationPort,
           vessel.Name AS VesselName, vessel.IMONumber AS VesselIdentifier, vessel.OperatorCompany
    FROM dbo.VOYAGE_ASSIGNMENT assignment
    INNER JOIN dbo.CREW_MEMBER crew ON crew.CrewID = assignment.CrewID
    INNER JOIN dbo.VOYAGE voyage ON voyage.VoyageID = assignment.VoyageID
    INNER JOIN dbo.ROUTE route ON route.RouteID = voyage.RouteID
    INNER JOIN dbo.PORT origin ON origin.PortID = route.OriginPortID
    INNER JOIN dbo.PORT destination ON destination.PortID = route.DestinationPortID
    INNER JOIN dbo.VESSEL vessel ON vessel.VesselID = voyage.VesselID
    WHERE (@VoyageID IS NULL OR voyage.VoyageID = @VoyageID)
      AND (@FromDate IS NULL OR voyage.DepartureDate >= @FromDate)
      AND (@ToDate IS NULL OR voyage.DepartureDate < DATEADD(day, 1, @ToDate))
    ORDER BY voyage.DepartureDate, crew.Rank, crew.FullName;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_GetExpiringCertificates
    @DaysAhead INT = 90
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 'Vessel' AS CertificateHolderType, vessel.Name AS HolderName, vessel.IMONumber AS VesselIdentifier,
           vessel.OperatorCompany, certificate.CertificateType AS CertificateName, certificate.ExpiryDate,
           DATEDIFF(day, CONVERT(date, SYSUTCDATETIME()), CONVERT(date, certificate.ExpiryDate)) AS DaysToExpiry
    FROM dbo.VESSEL_CERTIFICATE certificate
    INNER JOIN dbo.VESSEL vessel ON vessel.VesselID = certificate.VesselID
    WHERE certificate.ExpiryDate < DATEADD(day, @DaysAhead, SYSUTCDATETIME())
    UNION ALL
    SELECT 'Crew' AS CertificateHolderType, crew.FullName AS HolderName, CAST(NULL AS NVARCHAR(12)) AS VesselIdentifier,
           CAST(NULL AS NVARCHAR(150)) AS OperatorCompany, certification.CertificationName AS CertificateName, certification.ExpiryDate,
           DATEDIFF(day, CONVERT(date, SYSUTCDATETIME()), CONVERT(date, certification.ExpiryDate)) AS DaysToExpiry
    FROM dbo.CERTIFICATION certification
    INNER JOIN dbo.CREW_MEMBER crew ON crew.CrewID = certification.CrewID
    WHERE certification.ExpiryDate < DATEADD(day, @DaysAhead, SYSUTCDATETIME())
    ORDER BY ExpiryDate;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_GetOverdueInvoices
    @AsOfDate DATETIME2(0) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @AsOfDate = COALESCE(@AsOfDate, SYSUTCDATETIME());
    SELECT invoice.InvoiceID, invoice.Amount, invoice.IssueDate, invoice.DueDate, invoice.PaymentStatus,
           customer.FullName AS CustomerName, route.RouteName, vessel.Name AS VesselName,
           vessel.IMONumber AS VesselIdentifier, vessel.OperatorCompany
    FROM dbo.INVOICE invoice
    INNER JOIN dbo.BOOKING booking ON booking.BookingID = invoice.BookingID
    INNER JOIN dbo.CUSTOMER customerProfile ON customerProfile.UserID = booking.CustomerID
    INNER JOIN dbo.[USER] customer ON customer.UserID = customerProfile.UserID
    INNER JOIN dbo.VOYAGE voyage ON voyage.VoyageID = booking.VoyageID
    INNER JOIN dbo.ROUTE route ON route.RouteID = voyage.RouteID
    INNER JOIN dbo.VESSEL vessel ON vessel.VesselID = voyage.VesselID
    WHERE invoice.PaymentStatus <> 'Paid' AND booking.Status <> 'Cancelled' AND invoice.DueDate < @AsOfDate
    ORDER BY invoice.DueDate;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_GetClaimsSummary
    @FromDate DATETIME2(0) = NULL,
    @ToDate DATETIME2(0) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT claim.Status, claim.ClaimType, vessel.OperatorCompany, COUNT(*) AS ClaimCount,
           MIN(claim.ClaimDate) AS FirstReported, MAX(claim.ClaimDate) AS MostRecent
    FROM dbo.CARGO_CLAIM claim
    INNER JOIN dbo.SHIPMENT shipment ON shipment.ShipmentID = claim.ShipmentID
    INNER JOIN dbo.BOOKING booking ON booking.BookingID = shipment.BookingID
    INNER JOIN dbo.VOYAGE voyage ON voyage.VoyageID = booking.VoyageID
    INNER JOIN dbo.VESSEL vessel ON vessel.VesselID = voyage.VesselID
    WHERE (@FromDate IS NULL OR claim.ClaimDate >= @FromDate)
      AND (@ToDate IS NULL OR claim.ClaimDate < DATEADD(day, 1, @ToDate))
    GROUP BY claim.Status, claim.ClaimType, vessel.OperatorCompany
    ORDER BY claim.Status, claim.ClaimType, vessel.OperatorCompany;
END
GO
