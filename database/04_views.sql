SET NOCOUNT ON;
GO
CREATE OR ALTER VIEW [dbo].[v_VoyageUtilization]
AS
SELECT v.[VoyageId], v.[VoyageCode], v.[VesselId], ve.[Name] AS [VesselName],
    r.[Name] AS [RouteName], v.[DepartureDate], v.[ArrivalDate], v.[Status],
    ve.[CapacityTons],
    ISNULL((SELECT SUM(s.[WeightTons]) FROM [dbo].[Shipment] s WHERE s.[VoyageId] = v.[VoyageId]), 0) AS [LoadTons],
    CAST(ISNULL((SELECT SUM(s.[WeightTons]) FROM [dbo].[Shipment] s WHERE s.[VoyageId] = v.[VoyageId]), 0) / ve.[CapacityTons] * 100 AS DECIMAL(5,2)) AS [UtilizationPercent]
FROM [dbo].[Voyage] v
INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = v.[VesselId]
INNER JOIN [dbo].[Route] r ON r.[RouteId] = v.[RouteId];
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
    po.[Name] AS [HomePort], ve.[CapacityTons],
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
