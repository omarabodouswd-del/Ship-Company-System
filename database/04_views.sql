SET NOCOUNT ON;
GO
CREATE OR ALTER VIEW [dbo].[v_VoyageUtilization]
AS
SELECT v.[VoyageId], v.[VoyageCode], v.[VesselId], ve.[Name] AS [VesselName],
    r.[Name] AS [RouteName], v.[DepartureDate], v.[ArrivalDate], v.[Status],
    ve.[CapacityTons], ve.[CapacityVolumeM3],
    ISNULL(load.[LoadTons], 0) AS [LoadTons],
    ISNULL(load.[LoadVolumeM3], 0) AS [LoadVolumeM3],
    CAST(ISNULL(load.[LoadTons], 0) / ve.[CapacityTons] * 100 AS DECIMAL(5,2)) AS [UtilizationPercent],
    CAST(ISNULL(load.[LoadVolumeM3], 0) / ve.[CapacityVolumeM3] * 100 AS DECIMAL(5,2)) AS [VolumeUtilizationPercent]
FROM [dbo].[Voyage] v
INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = v.[VesselId]
INNER JOIN [dbo].[Route] r ON r.[RouteId] = v.[RouteId]
LEFT JOIN (
    SELECT s.[VoyageId], SUM(s.[WeightTons]) AS [LoadTons], SUM(s.[VolumeM3]) AS [LoadVolumeM3]
    FROM [dbo].[Shipment] s
    GROUP BY s.[VoyageId]) load ON load.[VoyageId] = v.[VoyageId];
GO
CREATE OR ALTER VIEW [dbo].[v_VoyageProfitability]
AS
SELECT v.[VoyageId], v.[VoyageCode], ve.[Name] AS [VesselName], r.[Name] AS [RouteName],
    v.[DepartureDate], v.[ArrivalDate], v.[Status],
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
    GROUP BY ve2.[VesselId]) vcost ON vcost.[VesselId] = v.[VesselId];
GO
CREATE OR ALTER VIEW [dbo].[v_RevenueByRoutePeriod]
AS
SELECT r.[RouteId], r.[Name] AS [RouteName], YEAR(i.[IssueDate]) AS [ReportYear],
    MONTH(i.[IssueDate]) AS [ReportMonth], i.[Currency],
    SUM(i.[TotalAmount]) AS [RevenueAmount], SUM(i.[PaidAmount]) AS [CollectedAmount],
    COUNT(i.[InvoiceId]) AS [InvoiceCount]
FROM [dbo].[Invoice] i
INNER JOIN [dbo].[Booking] b ON b.[BookingId] = i.[BookingId]
INNER JOIN [dbo].[Voyage] v ON v.[VoyageId] = b.[VoyageId]
INNER JOIN [dbo].[Route] r ON r.[RouteId] = v.[RouteId]
WHERE i.[Status] <> 'Cancelled'
GROUP BY r.[RouteId], r.[Name], YEAR(i.[IssueDate]), MONTH(i.[IssueDate]), i.[Currency];
GO
CREATE OR ALTER VIEW [dbo].[v_MaintenanceCostPerVessel]
AS
SELECT ve.[VesselId], ve.[Name] AS [VesselName], vt.[Name] AS [VesselType],
    COUNT(m.[MaintenanceId]) AS [MaintenanceCount],
    ISNULL(SUM(m.[Cost]), 0) AS [TotalCost],
    ISNULL(SUM(CASE WHEN m.[Status] = 'InProgress' THEN m.[Cost] ELSE 0 END), 0) AS [InProgressCost],
    SUM(CASE WHEN m.[Status] = 'InProgress' THEN 1 ELSE 0 END) AS [InProgressCount],
    SUM(CASE WHEN m.[Status] = 'Scheduled' THEN 1 ELSE 0 END) AS [ScheduledCount]
FROM [dbo].[Vessel] ve
INNER JOIN [dbo].[VesselType] vt ON vt.[VesselTypeId] = ve.[VesselTypeId]
LEFT JOIN [dbo].[Maintenance] m ON m.[VesselId] = ve.[VesselId] AND m.[Status] <> 'Cancelled'
GROUP BY ve.[VesselId], ve.[Name], vt.[Name];
GO
CREATE OR ALTER VIEW [dbo].[v_CrewRoster]
AS
SELECT c.[CrewMemberId], c.[FullName], c.[Position], c.[Nationality], c.[HireDate], c.[Status],
    (SELECT COUNT(*) FROM [dbo].[VoyageAssignment] va
     INNER JOIN [dbo].[Voyage] v ON v.[VoyageId] = va.[VoyageId]
     WHERE va.[CrewMemberId] = c.[CrewMemberId] AND v.[Status] IN ('Loading', 'InTransit', 'Delayed')) AS [ActiveAssignmentCount],
    (SELECT MIN(va.[AssignmentEnd]) FROM [dbo].[VoyageAssignment] va
     INNER JOIN [dbo].[Voyage] v ON v.[VoyageId] = va.[VoyageId]
     WHERE va.[CrewMemberId] = c.[CrewMemberId] AND v.[Status] IN ('Loading', 'InTransit', 'Delayed')) AS [ActiveAssignmentEndDate],
    CASE WHEN EXISTS (
        SELECT 1 FROM [dbo].[VoyageAssignment] va
        INNER JOIN [dbo].[Voyage] v ON v.[VoyageId] = va.[VoyageId]
        WHERE va.[CrewMemberId] = c.[CrewMemberId] AND v.[Status] IN ('Loading', 'InTransit', 'Delayed'))
        THEN 0 ELSE 1 END AS [IsAvailable]
FROM [dbo].[CrewMember] c;
GO
CREATE OR ALTER VIEW [dbo].[v_ExpiringCertificates]
AS
SELECT N'Crew' AS [OwnerKind], c.[FullName] AS [OwnerName], cc.[CertificationName] AS [CertificateName],
    cc.[CertificationCode] AS [CertificateCode], cc.[IssuingAuthority], cc.[IssueDate], cc.[ExpiryDate],
    DATEDIFF(DAY, CAST(SYSDATETIME() AS DATE), cc.[ExpiryDate]) AS [DaysToExpiry]
FROM [dbo].[CrewCertification] cc
INNER JOIN [dbo].[CrewMember] c ON c.[CrewMemberId] = cc.[CrewMemberId]
UNION ALL
SELECT N'Vessel' AS [OwnerKind], ve.[Name] AS [OwnerName], vc.[CertificateName],
    vc.[CertificateCode], vc.[IssuingAuthority], vc.[IssueDate], vc.[ExpiryDate],
    DATEDIFF(DAY, CAST(SYSDATETIME() AS DATE), vc.[ExpiryDate]) AS [DaysToExpiry]
FROM [dbo].[VesselCertificate] vc
INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = vc.[VesselId];
GO
CREATE OR ALTER VIEW [dbo].[v_InvoicePaymentSummary]
AS
SELECT i.[InvoiceId], i.[InvoiceCode], b.[BookingCode], cu.[CompanyName], cu.[UserId] AS [CustomerId],
    i.[IssueDate], i.[DueDate], i.[Currency], i.[TotalAmount], i.[PaidAmount],
    i.[TotalAmount] - i.[PaidAmount] AS [OutstandingAmount], i.[Status],
    ISNULL(pay.[PaymentTotal], 0) AS [PaymentTotal], ISNULL(pay.[PaymentCount], 0) AS [PaymentCount],
    pay.[LastPaymentDate]
FROM [dbo].[Invoice] i
INNER JOIN [dbo].[Booking] b ON b.[BookingId] = i.[BookingId]
INNER JOIN [dbo].[Customer] cu ON cu.[UserId] = b.[CustomerId]
LEFT JOIN (
    SELECT p.[InvoiceId], SUM(p.[Amount]) AS [PaymentTotal], COUNT(p.[PaymentId]) AS [PaymentCount],
        MAX(p.[PaymentDate]) AS [LastPaymentDate]
    FROM [dbo].[Payment] p
    GROUP BY p.[InvoiceId]) pay ON pay.[InvoiceId] = i.[InvoiceId];
GO
CREATE OR ALTER VIEW [dbo].[v_CertificationRegistry]
AS
SELECT N'Crew' AS [OwnerKind], c.[FullName] AS [OwnerName], cc.[CertificationName],
    cc.[CertificationCode], cc.[IssuingAuthority], cc.[IssueDate], cc.[ExpiryDate]
FROM [dbo].[CrewCertification] cc
INNER JOIN [dbo].[CrewMember] c ON c.[CrewMemberId] = cc.[CrewMemberId]
UNION ALL
SELECT N'Vessel' AS [OwnerKind], ve.[Name] AS [OwnerName], vc.[CertificateName],
    vc.[CertificateCode], vc.[IssuingAuthority], vc.[IssueDate], vc.[ExpiryDate]
FROM [dbo].[VesselCertificate] vc
INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = vc.[VesselId];
GO
CREATE OR ALTER VIEW [dbo].[v_FleetStatus]
AS
SELECT ve.[VesselId], ve.[Name], vt.[Name] AS [VesselType], ve.[IMOCode], ve.[Status],
    po.[Name] AS [HomePort], ve.[CapacityTons], ve.[CapacityVolumeM3],
    (SELECT COUNT(*) FROM [dbo].[Voyage] v WHERE v.[VesselId] = ve.[VesselId]) AS [VoyageCount],
    (SELECT COUNT(*) FROM [dbo].[Maintenance] m WHERE m.[VesselId] = ve.[VesselId] AND m.[Status] = 'InProgress') AS [MaintenanceInProgress]
FROM [dbo].[Vessel] ve
INNER JOIN [dbo].[VesselType] vt ON vt.[VesselTypeId] = ve.[VesselTypeId]
INNER JOIN [dbo].[Port] po ON po.[PortId] = ve.[HomePortId];
GO
CREATE OR ALTER VIEW [dbo].[v_CrewAssignmentSchedule]
AS
SELECT va.[VoyageAssignmentId], v.[VoyageCode], v.[Status] AS [VoyageStatus], ve.[Name] AS [VesselName],
    c.[FullName] AS [CrewName], c.[Position], va.[AssignedRole], va.[AssignmentStart], va.[AssignmentEnd]
FROM [dbo].[VoyageAssignment] va
INNER JOIN [dbo].[Voyage] v ON v.[VoyageId] = va.[VoyageId]
INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = v.[VesselId]
INNER JOIN [dbo].[CrewMember] c ON c.[CrewMemberId] = va.[CrewMemberId];
GO
CREATE OR ALTER VIEW [dbo].[v_ClaimOverview]
AS
SELECT cl.[ClaimCode], s.[ShipmentCode], cu.[CompanyName], cl.[ClaimDate], cl.[ClaimAmount],
    cl.[Status], cl.[ResolutionDate]
FROM [dbo].[CargoClaim] cl
INNER JOIN [dbo].[Shipment] s ON s.[ShipmentId] = cl.[ShipmentId]
INNER JOIN [dbo].[Booking] b ON b.[BookingId] = s.[BookingId]
INNER JOIN [dbo].[Customer] cu ON cu.[UserId] = b.[CustomerId];
GO
CREATE OR ALTER VIEW [dbo].[v_OutstandingInvoices]
AS
SELECT i.[InvoiceId], i.[InvoiceCode], b.[BookingCode], cu.[CompanyName], cu.[UserId] AS [CustomerId],
    i.[IssueDate], i.[DueDate], i.[Currency], i.[TotalAmount], i.[PaidAmount],
    i.[TotalAmount] - i.[PaidAmount] AS [OutstandingAmount], i.[Status]
FROM [dbo].[Invoice] i
INNER JOIN [dbo].[Booking] b ON b.[BookingId] = i.[BookingId]
INNER JOIN [dbo].[Customer] cu ON cu.[UserId] = b.[CustomerId]
WHERE i.[PaidAmount] < i.[TotalAmount] AND i.[Status] <> 'Cancelled';
GO
