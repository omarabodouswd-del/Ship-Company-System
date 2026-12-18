SET NOCOUNT ON;
DECLARE @asOf DATE = '2026-12-18';

SELECT v.[VoyageCode], ve.[Name] AS [VesselName], r.[Name] AS [RouteName],
    v.[DepartureDate], v.[ArrivalDate], v.[Status],
    ve.[CapacityTons],
    ISNULL((SELECT SUM(s.[WeightTons]) FROM [dbo].[Shipment] s WHERE s.[VoyageId] = v.[VoyageId]), 0) AS [LoadTons],
    CAST(ISNULL((SELECT SUM(s.[WeightTons]) FROM [dbo].[Shipment] s WHERE s.[VoyageId] = v.[VoyageId]), 0) / ve.[CapacityTons] * 100 AS DECIMAL(5,2)) AS [UtilizationPercent]
FROM [dbo].[Voyage] v
INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = v.[VesselId]
INNER JOIN [dbo].[Route] r ON r.[RouteId] = v.[RouteId]
ORDER BY [UtilizationPercent] DESC, v.[DepartureDate];

SELECT c.[FullName], cc.[CertificationName], cc.[CertificationCode], cc.[IssuingAuthority],
    cc.[IssueDate], cc.[ExpiryDate], DATEDIFF(DAY, @asOf, cc.[ExpiryDate]) AS [DaysToExpiry]
FROM [dbo].[CrewCertification] cc
INNER JOIN [dbo].[CrewMember] c ON c.[CrewMemberId] = cc.[CrewMemberId]
WHERE cc.[ExpiryDate] >= @asOf AND cc.[ExpiryDate] <= DATEADD(DAY, 30, @asOf)
ORDER BY cc.[ExpiryDate];

SELECT c.[FullName], cc.[CertificationName], cc.[CertificationCode], cc.[ExpiryDate]
FROM [dbo].[CrewCertification] cc
INNER JOIN [dbo].[CrewMember] c ON c.[CrewMemberId] = cc.[CrewMemberId]
WHERE cc.[ExpiryDate] < @asOf
ORDER BY cc.[ExpiryDate] DESC;

SELECT ve.[Name] AS [VesselName], vc.[CertificateName], vc.[CertificateCode], vc.[IssuingAuthority],
    vc.[ExpiryDate], DATEDIFF(DAY, @asOf, vc.[ExpiryDate]) AS [DaysToExpiry]
FROM [dbo].[VesselCertificate] vc
INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = vc.[VesselId]
WHERE vc.[ExpiryDate] <= DATEADD(DAY, 30, @asOf)
ORDER BY vc.[ExpiryDate];

SELECT i.[InvoiceCode], cu.[CompanyName], b.[BookingCode], i.[IssueDate], i.[DueDate],
    i.[Currency], i.[TotalAmount], i.[PaidAmount], i.[TotalAmount] - i.[PaidAmount] AS [OutstandingAmount], i.[Status]
FROM [dbo].[Invoice] i
INNER JOIN [dbo].[Booking] b ON b.[BookingId] = i.[BookingId]
INNER JOIN [dbo].[Customer] cu ON cu.[UserId] = b.[CustomerId]
WHERE i.[PaidAmount] < i.[TotalAmount] AND i.[Status] <> 'Cancelled'
ORDER BY i.[DueDate];

SELECT i.[InvoiceCode], i.[TotalAmount], i.[PaidAmount],
    ISNULL(SUM(p.[Amount]), 0) AS [PaymentTotal], COUNT(p.[PaymentId]) AS [PaymentCount]
FROM [dbo].[Invoice] i
LEFT JOIN [dbo].[Payment] p ON p.[InvoiceId] = i.[InvoiceId]
GROUP BY i.[InvoiceId], i.[InvoiceCode], i.[TotalAmount], i.[PaidAmount]
ORDER BY i.[InvoiceCode];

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

SELECT a.[VoyageCode] AS [FirstVoyage], b.[VoyageCode] AS [SecondVoyage], a.[VesselId]
FROM [dbo].[Voyage] a
INNER JOIN [dbo].[Voyage] b ON b.[VesselId] = a.[VesselId] AND b.[VoyageId] > a.[VoyageId]
WHERE a.[DepartureDate] < b.[ArrivalDate] AND b.[DepartureDate] < a.[ArrivalDate]
ORDER BY a.[VesselId];

SELECT b.[Status], COUNT(*) AS [BookingCount], SUM(b.[TotalWeightTons]) AS [TotalWeightTons]
FROM [dbo].[Booking] b
GROUP BY b.[Status]
ORDER BY [BookingCount] DESC;

SELECT cc.[Status], COUNT(*) AS [ClaimCount], SUM(cc.[ClaimAmount]) AS [TotalClaimAmount]
FROM [dbo].[CargoClaim] cc
GROUP BY cc.[Status]
ORDER BY [ClaimCount] DESC;

SELECT i.[Severity], COUNT(*) AS [IncidentCount], SUM(CASE WHEN i.[IsResolved] = 1 THEN 1 ELSE 0 END) AS [ResolvedCount]
FROM [dbo].[Incident] i
GROUP BY i.[Severity]
ORDER BY [IncidentCount] DESC;

SELECT c.[FullName], c.[Position], COUNT(w.[WorkHourId]) AS [DaysLogged], SUM(w.[HoursWorked]) AS [TotalHours]
FROM [dbo].[CrewMember] c
LEFT JOIN [dbo].[WorkHour] w ON w.[CrewMemberId] = c.[CrewMemberId]
GROUP BY c.[CrewMemberId], c.[FullName], c.[Position]
ORDER BY [TotalHours] DESC;

SELECT ct.[Status], COUNT(*) AS [ContainerCount]
FROM [dbo].[Container] ct
GROUP BY ct.[Status]
ORDER BY [ContainerCount] DESC;

SELECT ve.[Name] AS [VesselName], COUNT(m.[MaintenanceId]) AS [MaintenanceCount],
    SUM(m.[Cost]) AS [TotalCost], SUM(CASE WHEN m.[Status] = 'InProgress' THEN 1 ELSE 0 END) AS [InProgressCount]
FROM [dbo].[Vessel] ve
LEFT JOIN [dbo].[Maintenance] m ON m.[VesselId] = ve.[VesselId]
GROUP BY ve.[VesselId], ve.[Name]
ORDER BY [TotalCost] DESC;

SELECT TOP (10) cu.[CompanyName], COUNT(i.[InvoiceId]) AS [InvoiceCount],
    SUM(i.[TotalAmount]) AS [BilledAmount], i.[Currency]
FROM [dbo].[Customer] cu
INNER JOIN [dbo].[Booking] b ON b.[CustomerId] = cu.[UserId]
INNER JOIN [dbo].[Invoice] i ON i.[BookingId] = b.[BookingId]
GROUP BY cu.[UserId], cu.[CompanyName], i.[Currency]
ORDER BY [BilledAmount] DESC;

SELECT r.[Name] AS [RouteName], po.[Name] AS [OriginPort], pd.[Name] AS [DestinationPort],
    rs.[StopOrder], ps.[Name] AS [StopPort]
FROM [dbo].[Route] r
INNER JOIN [dbo].[Port] po ON po.[PortId] = r.[OriginPortId]
INNER JOIN [dbo].[Port] pd ON pd.[PortId] = r.[DestinationPortId]
INNER JOIN [dbo].[RouteStop] rs ON rs.[RouteId] = r.[RouteId]
INNER JOIN [dbo].[Port] ps ON ps.[PortId] = rs.[PortId]
ORDER BY r.[Name], rs.[StopOrder];
