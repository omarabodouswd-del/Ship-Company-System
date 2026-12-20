USE [ShipCompany]
GO
CREATE OR ALTER VIEW dbo.vAvailableVoyages
AS
SELECT voyage.VoyageID, voyage.DepartureDate, voyage.ArrivalDate, route.RouteName,
       origin.Name AS OriginPort, destination.Name AS DestinationPort, vessel.Name AS VesselName,
       vessel.IMONumber AS VesselIdentifier, vessel.OperatorCompany, vessel.CapacityWeight, vessel.CapacityVolume,
       COALESCE(loads.WeightBooked, 0) AS WeightBooked,
       COALESCE(loads.VolumeBooked, 0) AS VolumeBooked
FROM dbo.VOYAGE voyage
INNER JOIN dbo.ROUTE route ON route.RouteID = voyage.RouteID
INNER JOIN dbo.PORT origin ON origin.PortID = route.OriginPortID
INNER JOIN dbo.PORT destination ON destination.PortID = route.DestinationPortID
INNER JOIN dbo.VESSEL vessel ON vessel.VesselID = voyage.VesselID
OUTER APPLY
(
    SELECT SUM(shipment.Weight) AS WeightBooked, SUM(shipment.Volume) AS VolumeBooked
    FROM dbo.BOOKING booking
    INNER JOIN dbo.SHIPMENT shipment ON shipment.BookingID = booking.BookingID
    WHERE booking.VoyageID = voyage.VoyageID AND booking.Status <> 'Cancelled'
) loads
WHERE voyage.Status IN ('Scheduled', 'Boarding')
  AND voyage.DepartureDate > SYSUTCDATETIME()
  AND COALESCE(loads.WeightBooked, 0) < vessel.CapacityWeight
  AND COALESCE(loads.VolumeBooked, 0) < vessel.CapacityVolume
GO
CREATE OR ALTER VIEW dbo.vVesselUtilization
AS
SELECT vessel.VesselID, vessel.Name, vessel.IMONumber AS VesselIdentifier, vessel.OperatorCompany,
       vessel.CapacityWeight, vessel.CapacityVolume, COUNT(DISTINCT voyage.VoyageID) AS VoyageCount,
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
LEFT JOIN dbo.VOYAGE voyage ON voyage.VesselID = vessel.VesselID AND voyage.Status <> 'Cancelled'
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
GO
CREATE OR ALTER VIEW dbo.vVoyageProfitability
AS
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
GO
CREATE OR ALTER VIEW dbo.vRevenueByRoute
AS
SELECT route.RouteID, route.RouteName, vessel.OperatorCompany, origin.Name AS OriginPort, destination.Name AS DestinationPort,
       SUM(invoice.Amount) AS PaidRevenue, COUNT(invoice.InvoiceID) AS PaidInvoiceCount,
       MIN(invoice.PaymentDate) AS FirstPaymentDate, MAX(invoice.PaymentDate) AS LatestPaymentDate
FROM dbo.INVOICE invoice
INNER JOIN dbo.BOOKING booking ON booking.BookingID = invoice.BookingID
INNER JOIN dbo.VOYAGE voyage ON voyage.VoyageID = booking.VoyageID
INNER JOIN dbo.ROUTE route ON route.RouteID = voyage.RouteID
INNER JOIN dbo.VESSEL vessel ON vessel.VesselID = voyage.VesselID
INNER JOIN dbo.PORT origin ON origin.PortID = route.OriginPortID
INNER JOIN dbo.PORT destination ON destination.PortID = route.DestinationPortID
WHERE invoice.PaymentStatus = 'Paid' AND booking.Status <> 'Cancelled'
GROUP BY route.RouteID, route.RouteName, vessel.OperatorCompany, origin.Name, destination.Name
GO
CREATE OR ALTER VIEW dbo.vMaintenanceCostByVessel
AS
SELECT vessel.VesselID, vessel.Name, vessel.IMONumber AS VesselIdentifier, vessel.OperatorCompany,
       COUNT(record.MaintenanceID) AS MaintenanceJobs, COALESCE(SUM(record.Cost), 0) AS TotalMaintenanceCost
FROM dbo.VESSEL vessel
LEFT JOIN dbo.MAINTENANCE_RECORD record ON record.VesselID = vessel.VesselID
GROUP BY vessel.VesselID, vessel.Name, vessel.IMONumber, vessel.OperatorCompany
GO
CREATE OR ALTER VIEW dbo.vCrewRoster
AS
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
GO
CREATE OR ALTER VIEW dbo.vExpiringCertificates
AS
SELECT 'Vessel' AS CertificateHolderType, vessel.Name AS HolderName, vessel.IMONumber AS VesselIdentifier,
       vessel.OperatorCompany, certificate.CertificateType AS CertificateName, certificate.ExpiryDate,
       DATEDIFF(day, CONVERT(date, SYSUTCDATETIME()), CONVERT(date, certificate.ExpiryDate)) AS DaysToExpiry
FROM dbo.VESSEL_CERTIFICATE certificate
INNER JOIN dbo.VESSEL vessel ON vessel.VesselID = certificate.VesselID
UNION ALL
SELECT 'Crew' AS CertificateHolderType, crew.FullName AS HolderName, CAST(NULL AS NVARCHAR(12)) AS VesselIdentifier,
       CAST(NULL AS NVARCHAR(150)) AS OperatorCompany, certification.CertificationName AS CertificateName, certification.ExpiryDate,
       DATEDIFF(day, CONVERT(date, SYSUTCDATETIME()), CONVERT(date, certification.ExpiryDate)) AS DaysToExpiry
FROM dbo.CERTIFICATION certification
INNER JOIN dbo.CREW_MEMBER crew ON crew.CrewID = certification.CrewID
GO
CREATE OR ALTER VIEW dbo.vOverdueInvoices
AS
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
WHERE invoice.PaymentStatus <> 'Paid' AND booking.Status <> 'Cancelled' AND invoice.DueDate < SYSUTCDATETIME()
GO
CREATE OR ALTER VIEW dbo.vClaimsSummary
AS
SELECT claim.Status, claim.ClaimType, vessel.OperatorCompany, COUNT(*) AS ClaimCount,
       MIN(claim.ClaimDate) AS FirstReported, MAX(claim.ClaimDate) AS MostRecent
FROM dbo.CARGO_CLAIM claim
INNER JOIN dbo.SHIPMENT shipment ON shipment.ShipmentID = claim.ShipmentID
INNER JOIN dbo.BOOKING booking ON booking.BookingID = shipment.BookingID
INNER JOIN dbo.VOYAGE voyage ON voyage.VoyageID = booking.VoyageID
INNER JOIN dbo.VESSEL vessel ON vessel.VesselID = voyage.VesselID
GROUP BY claim.Status, claim.ClaimType, vessel.OperatorCompany
GO
