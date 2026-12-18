SET NOCOUNT ON;

DECLARE @OriginPortId INT = NULL;
DECLARE @DestinationPortId INT = NULL;
DECLARE @FromDate DATE = '2026-12-01';
DECLARE @ToDate DATE = '2026-12-31';

SELECT v.[VoyageId], v.[VoyageCode], po.[Name] AS [OriginPort], pd.[Name] AS [DestinationPort],
    ve.[Name] AS [VesselName], v.[DepartureDate], v.[ArrivalDate], v.[Status],
    ve.[CapacityTons] - ISNULL(load.[LoadTons], 0) AS [RemainingTons],
    ve.[CapacityVolumeM3] - ISNULL(load.[LoadVolumeM3], 0) AS [RemainingVolumeM3]
FROM [dbo].[Voyage] v
INNER JOIN [dbo].[Route] r ON r.[RouteId] = v.[RouteId]
INNER JOIN [dbo].[Port] po ON po.[PortId] = r.[OriginPortId]
INNER JOIN [dbo].[Port] pd ON pd.[PortId] = r.[DestinationPortId]
INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = v.[VesselId]
LEFT JOIN (
    SELECT s.[VoyageId], SUM(s.[WeightTons]) AS [LoadTons], SUM(s.[VolumeM3]) AS [LoadVolumeM3]
    FROM [dbo].[Shipment] s
    GROUP BY s.[VoyageId]) load ON load.[VoyageId] = v.[VoyageId]
WHERE (@OriginPortId IS NULL OR r.[OriginPortId] = @OriginPortId)
  AND (@DestinationPortId IS NULL OR r.[DestinationPortId] = @DestinationPortId)
  AND v.[DepartureDate] >= @FromDate
  AND v.[DepartureDate] <= @ToDate
  AND v.[Status] IN ('Scheduled', 'Loading')
  AND ISNULL(load.[LoadTons], 0) < ve.[CapacityTons]
  AND ISNULL(load.[LoadVolumeM3], 0) < ve.[CapacityVolumeM3]
ORDER BY v.[DepartureDate];

DECLARE @HistoryCustomerId INT = 4;
DECLARE @HistoryAsOf DATETIME2 = '2026-12-18T00:00:00';

SELECT b.[BookingCode], v.[VoyageCode], r.[Name] AS [RouteName], b.[BookingDate],
    b.[TotalWeightTons], b.[TotalVolumeM3], b.[Status],
    CASE WHEN b.[Status] IN ('Pending', 'Confirmed', 'Loading') THEN N'Current' ELSE N'History' END AS [BookingKind]
FROM [dbo].[Booking] b
INNER JOIN [dbo].[Voyage] v ON v.[VoyageId] = b.[VoyageId]
INNER JOIN [dbo].[Route] r ON r.[RouteId] = v.[RouteId]
WHERE b.[CustomerId] = @HistoryCustomerId
  AND b.[BookingDate] <= @HistoryAsOf
ORDER BY b.[BookingDate] DESC;

DECLARE @TrackCustomerId INT = NULL;
DECLARE @TrackReference NVARCHAR(30) = NULL;
DECLARE @TrackContainerCode NVARCHAR(20) = NULL;

SELECT s.[ShipmentCode], b.[BookingCode], cu.[CompanyName], ve.[Name] AS [VesselName],
    r.[Name] AS [RouteName], s.[Description], s.[WeightTons], s.[VolumeM3], s.[Status],
    ct.[ContainerCode]
FROM [dbo].[Shipment] s
INNER JOIN [dbo].[Booking] b ON b.[BookingId] = s.[BookingId]
INNER JOIN [dbo].[Customer] cu ON cu.[UserId] = b.[CustomerId]
INNER JOIN [dbo].[Voyage] v ON v.[VoyageId] = s.[VoyageId]
INNER JOIN [dbo].[Route] r ON r.[RouteId] = v.[RouteId]
INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = v.[VesselId]
LEFT JOIN [dbo].[Container] ct ON ct.[CurrentShipmentId] = s.[ShipmentId]
WHERE (@TrackCustomerId IS NULL OR b.[CustomerId] = @TrackCustomerId)
  AND (@TrackReference IS NULL OR s.[ShipmentCode] = @TrackReference OR b.[BookingCode] = @TrackReference)
  AND (@TrackContainerCode IS NULL OR ct.[ContainerCode] = @TrackContainerCode)
ORDER BY s.[ShipmentCode];

SELECT v.[VoyageCode], ve.[Name] AS [VesselName], r.[Name] AS [RouteName],
    v.[DepartureDate], v.[ArrivalDate], v.[Status],
    ve.[CapacityTons], ve.[CapacityVolumeM3],
    ISNULL(load.[LoadTons], 0) AS [LoadTons],
    ISNULL(load.[LoadVolumeM3], 0) AS [LoadVolumeM3],
    CAST(ISNULL(load.[LoadTons], 0) / ve.[CapacityTons] * 100 AS DECIMAL(5,2)) AS [UtilizationPercent]
FROM [dbo].[Voyage] v
INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = v.[VesselId]
INNER JOIN [dbo].[Route] r ON r.[RouteId] = v.[RouteId]
LEFT JOIN (
    SELECT s.[VoyageId], SUM(s.[WeightTons]) AS [LoadTons], SUM(s.[VolumeM3]) AS [LoadVolumeM3]
    FROM [dbo].[Shipment] s
    GROUP BY s.[VoyageId]) load ON load.[VoyageId] = v.[VoyageId]
ORDER BY [UtilizationPercent] DESC, v.[DepartureDate];

SELECT v.[VoyageCode], ve.[Name] AS [VesselName], r.[Name] AS [RouteName],
    ISNULL(rev.[Revenue], 0) AS [Revenue],
    ISNULL(vcost.[AllocatedMaintenanceCost], 0) AS [AllocatedMaintenanceCost],
    ISNULL(rev.[Revenue], 0) - ISNULL(vcost.[AllocatedMaintenanceCost], 0) AS [Profit],
    CASE WHEN ISNULL(rev.[Revenue], 0) = 0 THEN NULL
         ELSE CAST((ISNULL(rev.[Revenue], 0) - ISNULL(vcost.[AllocatedMaintenanceCost], 0)) / rev.[Revenue] * 100 AS DECIMAL(5,2)) END AS [MarginPercent]
FROM [dbo].[Voyage] v
INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = v.[VesselId]
INNER JOIN [dbo].[Route] r ON r.[RouteId] = v.[RouteId]
LEFT JOIN (
    SELECT b.[VoyageId], SUM(i.[TotalAmount]) AS [Revenue]
    FROM [dbo].[Booking] b
    INNER JOIN [dbo].[Invoice] i ON i.[BookingId] = b.[BookingId]
    WHERE i.[Status] <> 'Cancelled'
    GROUP BY b.[VoyageId]) rev ON rev.[VoyageId] = v.[VoyageId]
LEFT JOIN (
    SELECT ve2.[VesselId],
        CAST(SUM(m.[Cost]) / NULLIF((SELECT COUNT(*) FROM [dbo].[Voyage] vx WHERE vx.[VesselId] = ve2.[VesselId] AND vx.[Status] <> 'Cancelled'), 0) AS DECIMAL(14,2)) AS [AllocatedMaintenanceCost]
    FROM [dbo].[Vessel] ve2
    LEFT JOIN [dbo].[Maintenance] m ON m.[VesselId] = ve2.[VesselId] AND m.[Status] <> 'Cancelled'
    GROUP BY ve2.[VesselId]) vcost ON vcost.[VesselId] = v.[VesselId]
ORDER BY [Profit] DESC;

DECLARE @RevenueFromDate DATE = '2026-01-01';
DECLARE @RevenueToDate DATE = '2026-12-31';

SELECT r.[Name] AS [RouteName], YEAR(i.[IssueDate]) AS [ReportYear], MONTH(i.[IssueDate]) AS [ReportMonth],
    i.[Currency], SUM(i.[TotalAmount]) AS [RevenueAmount], COUNT(i.[InvoiceId]) AS [InvoiceCount]
FROM [dbo].[Invoice] i
INNER JOIN [dbo].[Booking] b ON b.[BookingId] = i.[BookingId]
INNER JOIN [dbo].[Voyage] v ON v.[VoyageId] = b.[VoyageId]
INNER JOIN [dbo].[Route] r ON r.[RouteId] = v.[RouteId]
WHERE i.[Status] <> 'Cancelled'
  AND i.[IssueDate] >= @RevenueFromDate
  AND i.[IssueDate] <= @RevenueToDate
GROUP BY r.[Name], YEAR(i.[IssueDate]), MONTH(i.[IssueDate]), i.[Currency]
ORDER BY [RouteName], [ReportYear], [ReportMonth];

SELECT ve.[VesselId], ve.[Name] AS [VesselName], COUNT(m.[MaintenanceId]) AS [MaintenanceCount],
    SUM(m.[Cost]) AS [TotalCost], SUM(CASE WHEN m.[Status] = 'InProgress' THEN 1 ELSE 0 END) AS [InProgressCount],
    SUM(CASE WHEN m.[Status] = 'Scheduled' THEN 1 ELSE 0 END) AS [ScheduledCount]
FROM [dbo].[Vessel] ve
LEFT JOIN [dbo].[Maintenance] m ON m.[VesselId] = ve.[VesselId] AND m.[Status] <> 'Cancelled'
GROUP BY ve.[VesselId], ve.[Name]
ORDER BY [TotalCost] DESC;

DECLARE @RosterFromDate DATE = '2026-12-01';
DECLARE @RosterToDate DATE = '2026-12-31';

SELECT c.[CrewMemberId], c.[FullName], c.[Position], c.[Nationality], c.[Status],
    COUNT(va.[VoyageAssignmentId]) AS [AssignmentCountInPeriod],
    CASE WHEN COUNT(va.[VoyageAssignmentId]) = 0 THEN 1 ELSE 0 END AS [IsAvailableInPeriod]
FROM [dbo].[CrewMember] c
LEFT JOIN [dbo].[VoyageAssignment] va ON va.[CrewMemberId] = c.[CrewMemberId]
    AND va.[AssignmentStart] <= @RosterToDate
    AND va.[AssignmentEnd] >= @RosterFromDate
GROUP BY c.[CrewMemberId], c.[FullName], c.[Position], c.[Nationality], c.[Status]
ORDER BY [IsAvailableInPeriod] DESC, c.[Position], c.[FullName];

SELECT ve.[Name] AS [VesselName], vc.[CertificateName], vc.[CertificateCode], vc.[IssuingAuthority],
    vc.[IssueDate], vc.[ExpiryDate], DATEDIFF(DAY, @RosterFromDate, vc.[ExpiryDate]) AS [DaysToExpiry]
FROM [dbo].[VesselCertificate] vc
INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = vc.[VesselId]
WHERE vc.[ExpiryDate] <= DATEADD(DAY, 30, @RosterFromDate)
ORDER BY vc.[ExpiryDate];

SELECT c.[FullName], c.[Position], cc.[CertificationName], cc.[CertificationCode],
    cc.[IssuingAuthority], cc.[IssueDate], cc.[ExpiryDate],
    DATEDIFF(DAY, @RosterFromDate, cc.[ExpiryDate]) AS [DaysToExpiry]
FROM [dbo].[CrewCertification] cc
INNER JOIN [dbo].[CrewMember] c ON c.[CrewMemberId] = cc.[CrewMemberId]
WHERE cc.[ExpiryDate] <= DATEADD(DAY, 30, @RosterFromDate)
ORDER BY cc.[ExpiryDate];

DECLARE @OverdueAsOf DATE = '2026-12-18';

SELECT i.[InvoiceCode], cu.[CompanyName], b.[BookingCode], i.[IssueDate], i.[DueDate],
    i.[Currency], i.[TotalAmount], i.[PaidAmount], i.[TotalAmount] - i.[PaidAmount] AS [OutstandingAmount], i.[Status]
FROM [dbo].[Invoice] i
INNER JOIN [dbo].[Booking] b ON b.[BookingId] = i.[BookingId]
INNER JOIN [dbo].[Customer] cu ON cu.[UserId] = b.[CustomerId]
WHERE (i.[DueDate] < @OverdueAsOf AND i.[PaidAmount] < i.[TotalAmount] AND i.[Status] <> 'Cancelled')
   OR (i.[PaidAmount] > 0 AND i.[PaidAmount] < i.[TotalAmount] AND i.[Status] = 'PartiallyPaid')
ORDER BY i.[DueDate];

SELECT p.[PaymentCode], i.[InvoiceCode], p.[PaymentDate], p.[Amount], p.[Method], p.[Reference]
FROM [dbo].[Payment] p
INNER JOIN [dbo].[Invoice] i ON i.[InvoiceId] = p.[InvoiceId]
WHERE p.[PaymentDate] >= @OverdueAsOf
ORDER BY p.[PaymentDate] DESC;

SELECT cl.[ClaimCode], s.[ShipmentCode], cu.[CompanyName], cl.[ClaimDate], cl.[ClaimAmount],
    cl.[Description], cl.[Status], cl.[ResolutionDate]
FROM [dbo].[CargoClaim] cl
INNER JOIN [dbo].[Shipment] s ON s.[ShipmentId] = cl.[ShipmentId]
INNER JOIN [dbo].[Booking] b ON b.[BookingId] = s.[BookingId]
INNER JOIN [dbo].[Customer] cu ON cu.[UserId] = b.[CustomerId]
WHERE cl.[Status] IN ('Submitted', 'UnderReview', 'Approved')
ORDER BY cl.[ClaimDate] DESC;

SELECT cl.[ClaimCode], s.[ShipmentCode], cu.[CompanyName], cl.[ClaimDate], cl.[ClaimAmount],
    cl.[Description], cl.[Status], cl.[ResolutionDate]
FROM [dbo].[CargoClaim] cl
INNER JOIN [dbo].[Shipment] s ON s.[ShipmentId] = cl.[ShipmentId]
INNER JOIN [dbo].[Booking] b ON b.[BookingId] = s.[BookingId]
INNER JOIN [dbo].[Customer] cu ON cu.[UserId] = b.[CustomerId]
WHERE cl.[Status] IN ('Rejected', 'Settled')
ORDER BY cl.[ResolutionDate] DESC;

SELECT po.[Name] AS [HomePort], i.[Severity], i.[IncidentType],
    COUNT(i.[IncidentId]) AS [IncidentCount],
    SUM(CASE WHEN i.[IsResolved] = 1 THEN 1 ELSE 0 END) AS [ResolvedCount],
    SUM(CASE WHEN i.[IsResolved] = 0 THEN 1 ELSE 0 END) AS [OpenCount]
FROM [dbo].[Incident] i
INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = i.[VesselId]
INNER JOIN [dbo].[Port] po ON po.[PortId] = ve.[HomePortId]
GROUP BY po.[Name], i.[Severity], i.[IncidentType]
ORDER BY [HomePort], [IncidentCount] DESC;

SELECT YEAR(i.[IncidentDate]) AS [ReportYear], i.[IncidentType], i.[Severity],
    COUNT(i.[IncidentId]) AS [IncidentCount]
FROM [dbo].[Incident] i
GROUP BY YEAR(i.[IncidentDate]), i.[IncidentType], i.[Severity]
ORDER BY [ReportYear], [IncidentCount] DESC;

SELECT i.[InvoiceCode], i.[TotalAmount], i.[PaidAmount],
    ISNULL(SUM(p.[Amount]), 0) AS [PaymentTotal], COUNT(p.[PaymentId]) AS [PaymentCount]
FROM [dbo].[Invoice] i
LEFT JOIN [dbo].[Payment] p ON p.[InvoiceId] = i.[InvoiceId]
GROUP BY i.[InvoiceId], i.[InvoiceCode], i.[TotalAmount], i.[PaidAmount]
ORDER BY i.[InvoiceCode];

SELECT a.[VoyageCode] AS [FirstVoyage], b.[VoyageCode] AS [SecondVoyage], a.[VesselId]
FROM [dbo].[Voyage] a
INNER JOIN [dbo].[Voyage] b ON b.[VesselId] = a.[VesselId] AND b.[VoyageId] > a.[VoyageId]
WHERE a.[Status] <> 'Cancelled' AND b.[Status] <> 'Cancelled'
  AND a.[DepartureDate] < b.[ArrivalDate] AND b.[DepartureDate] < a.[ArrivalDate]
ORDER BY a.[VesselId];

SELECT va.[VoyageAssignmentId], v.[VoyageCode], c.[FullName]
FROM [dbo].[VoyageAssignment] va
INNER JOIN [dbo].[Voyage] v ON v.[VoyageId] = va.[VoyageId]
INNER JOIN [dbo].[CrewMember] c ON c.[CrewMemberId] = va.[CrewMemberId]
WHERE NOT EXISTS (
    SELECT 1 FROM [dbo].[CrewCertification] cc
    WHERE cc.[CrewMemberId] = va.[CrewMemberId]
      AND cc.[IssueDate] <= va.[AssignmentStart]
      AND cc.[ExpiryDate] >= va.[AssignmentEnd])
ORDER BY va.[VoyageAssignmentId];
