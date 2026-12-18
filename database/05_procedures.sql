SET NOCOUNT ON;
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_CheckVoyageOverlap]
    @VesselId INT,
    @DepartureDate DATETIME2,
    @ArrivalDate DATETIME2,
    @ExcludeVoyageId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @ArrivalDate <= @DepartureDate
    BEGIN
        THROW 51001, N'Arrival date must be later than the departure date.', 1;
    END
    IF EXISTS (
        SELECT 1 FROM [dbo].[Voyage] v
        WHERE v.[VesselId] = @VesselId
          AND v.[Status] <> 'Cancelled'
          AND (@ExcludeVoyageId IS NULL OR v.[VoyageId] <> @ExcludeVoyageId)
          AND @DepartureDate < v.[ArrivalDate]
          AND v.[DepartureDate] < @ArrivalDate)
    BEGIN
        THROW 51002, N'Vessel already has a voyage overlapping this window.', 1;
    END
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_CreateVoyage]
    @VoyageCode NVARCHAR(30),
    @RouteId INT,
    @VesselId INT,
    @DepartureDate DATETIME2,
    @ArrivalDate DATETIME2
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM [dbo].[Route] WHERE [RouteId] = @RouteId)
        BEGIN
            THROW 51011, N'Route not found.', 1;
        END
        IF NOT EXISTS (SELECT 1 FROM [dbo].[Vessel] WHERE [VesselId] = @VesselId)
        BEGIN
            THROW 51012, N'Vessel not found.', 1;
        END
        EXEC [dbo].[sp_CheckVoyageOverlap] @VesselId = @VesselId, @DepartureDate = @DepartureDate, @ArrivalDate = @ArrivalDate;
        INSERT INTO [dbo].[Voyage] ([VoyageCode], [RouteId], [VesselId], [DepartureDate], [ArrivalDate], [Status])
        VALUES (@VoyageCode, @RouteId, @VesselId, @DepartureDate, @ArrivalDate, N'Scheduled');
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_UpdateVoyage]
    @VoyageId INT,
    @RouteId INT,
    @VesselId INT,
    @DepartureDate DATETIME2,
    @ArrivalDate DATETIME2
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM [dbo].[Voyage] WHERE [VoyageId] = @VoyageId)
        BEGIN
            THROW 51021, N'Voyage not found.', 1;
        END
        EXEC [dbo].[sp_CheckVoyageOverlap] @VesselId = @VesselId, @DepartureDate = @DepartureDate, @ArrivalDate = @ArrivalDate, @ExcludeVoyageId = @VoyageId;
        UPDATE [dbo].[Voyage]
        SET [RouteId] = @RouteId, [VesselId] = @VesselId, [DepartureDate] = @DepartureDate, [ArrivalDate] = @ArrivalDate
        WHERE [VoyageId] = @VoyageId;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_UpdateVoyageStatus]
    @VoyageId INT,
    @Status NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    IF @Status NOT IN ('Scheduled', 'Loading', 'InTransit', 'Completed', 'Cancelled', 'Delayed')
    BEGIN
        THROW 51031, N'Unknown voyage status.', 1;
    END
    IF NOT EXISTS (SELECT 1 FROM [dbo].[Voyage] WHERE [VoyageId] = @VoyageId)
    BEGIN
        THROW 51032, N'Voyage not found.', 1;
    END
    UPDATE [dbo].[Voyage] SET [Status] = @Status WHERE [VoyageId] = @VoyageId;
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_ApproveDeparture]
    @VoyageId INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @VesselId INT;
    DECLARE @CurrentStatus NVARCHAR(20);
    DECLARE @CapacityTons DECIMAL(12,2);
    DECLARE @CapacityVolumeM3 DECIMAL(12,2);
    DECLARE @LoadTons DECIMAL(12,2);
    DECLARE @LoadVolumeM3 DECIMAL(12,2);
    SELECT @VesselId = v.[VesselId], @CurrentStatus = v.[Status],
        @CapacityTons = ve.[CapacityTons], @CapacityVolumeM3 = ve.[CapacityVolumeM3]
    FROM [dbo].[Voyage] v
    INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = v.[VesselId]
    WHERE v.[VoyageId] = @VoyageId;
    IF @VesselId IS NULL
    BEGIN
        THROW 51041, N'Voyage not found.', 1;
    END
    IF @CurrentStatus NOT IN ('Scheduled', 'Loading', 'Delayed')
    BEGIN
        THROW 51042, N'Departure can only be approved for scheduled, loading, or delayed voyages.', 1;
    END
    SELECT @LoadTons = ISNULL(SUM(s.[WeightTons]), 0), @LoadVolumeM3 = ISNULL(SUM(s.[VolumeM3]), 0)
    FROM [dbo].[Shipment] s
    WHERE s.[VoyageId] = @VoyageId AND s.[Status] <> 'Cancelled';
    IF @LoadTons >= @CapacityTons
    BEGIN
        THROW 51043, N'Cargo weight reaches or exceeds the vessel capacity.', 1;
    END
    IF @LoadVolumeM3 >= @CapacityVolumeM3
    BEGIN
        THROW 51044, N'Cargo volume reaches or exceeds the vessel capacity.', 1;
    END
    UPDATE [dbo].[Voyage] SET [Status] = N'InTransit' WHERE [VoyageId] = @VoyageId;
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_AssignCrew]
    @VoyageId INT,
    @CrewMemberId INT,
    @AssignedRole NVARCHAR(60),
    @AssignmentStart DATE,
    @AssignmentEnd DATE
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VoyageStart DATE;
        DECLARE @VoyageEnd DATE;
        SELECT @VoyageStart = CAST([DepartureDate] AS DATE), @VoyageEnd = CAST([ArrivalDate] AS DATE)
        FROM [dbo].[Voyage] WHERE [VoyageId] = @VoyageId;
        IF @VoyageStart IS NULL
        BEGIN
            THROW 51051, N'Voyage not found.', 1;
        END
        IF @AssignmentEnd < @AssignmentStart
        BEGIN
            THROW 51052, N'Assignment end date must not precede the start date.', 1;
        END
        IF @AssignmentStart < @VoyageStart OR @AssignmentEnd > @VoyageEnd
        BEGIN
            THROW 51053, N'Assignment window must fall inside the voyage window.', 1;
        END
        IF EXISTS (
            SELECT 1 FROM [dbo].[VoyageAssignment] va
            INNER JOIN [dbo].[Voyage] v ON v.[VoyageId] = va.[VoyageId]
            WHERE va.[CrewMemberId] = @CrewMemberId
              AND va.[VoyageId] <> @VoyageId
              AND v.[Status] <> 'Cancelled'
              AND va.[AssignmentStart] <= @AssignmentEnd
              AND va.[AssignmentEnd] >= @AssignmentStart)
        BEGIN
            THROW 51054, N'Crew member already has an overlapping assignment.', 1;
        END
        IF NOT EXISTS (
            SELECT 1 FROM [dbo].[CrewCertification] cc
            WHERE cc.[CrewMemberId] = @CrewMemberId
              AND cc.[IssueDate] <= @AssignmentStart
              AND cc.[ExpiryDate] >= @AssignmentEnd)
        BEGIN
            THROW 51055, N'Crew member has no certification valid for the assignment window.', 1;
        END
        INSERT INTO [dbo].[VoyageAssignment] ([VoyageId], [CrewMemberId], [AssignedRole], [AssignmentStart], [AssignmentEnd])
        VALUES (@VoyageId, @CrewMemberId, @AssignedRole, @AssignmentStart, @AssignmentEnd);
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_CreateBooking]
    @CustomerId INT,
    @VoyageId INT,
    @BookingDate DATETIME2,
    @TotalWeightTons DECIMAL(12,2),
    @TotalVolumeM3 DECIMAL(12,2),
    @Notes NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @CapacityTons DECIMAL(12,2);
        DECLARE @CapacityVolumeM3 DECIMAL(12,2);
        DECLARE @ReservedTons DECIMAL(12,2);
        DECLARE @ReservedVolumeM3 DECIMAL(12,2);
        DECLARE @VoyageStatus NVARCHAR(20);
        DECLARE @NextCode NVARCHAR(30);
        IF NOT EXISTS (SELECT 1 FROM [dbo].[Customer] WHERE [UserId] = @CustomerId)
        BEGIN
            THROW 51061, N'Customer not found.', 1;
        END
        SELECT @VoyageStatus = v.[Status], @CapacityTons = ve.[CapacityTons], @CapacityVolumeM3 = ve.[CapacityVolumeM3]
        FROM [dbo].[Voyage] v
        INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = v.[VesselId]
        WHERE v.[VoyageId] = @VoyageId;
        IF @VoyageStatus IS NULL
        BEGIN
            THROW 51062, N'Voyage not found.', 1;
        END
        IF @VoyageStatus NOT IN ('Scheduled', 'Loading')
        BEGIN
            THROW 51063, N'Bookings are only accepted for scheduled or loading voyages.', 1;
        END
        IF @TotalWeightTons <= 0 OR @TotalVolumeM3 <= 0
        BEGIN
            THROW 51064, N'Booking weight and volume must be positive.', 1;
        END
        SELECT @ReservedTons = ISNULL(SUM(b.[TotalWeightTons]), 0), @ReservedVolumeM3 = ISNULL(SUM(b.[TotalVolumeM3]), 0)
        FROM [dbo].[Booking] b
        WHERE b.[VoyageId] = @VoyageId AND b.[Status] <> 'Cancelled';
        IF @ReservedTons + @TotalWeightTons > @CapacityTons
        BEGIN
            THROW 51065, N'Booking weight would exceed the vessel capacity for this voyage.', 1;
        END
        IF @ReservedVolumeM3 + @TotalVolumeM3 > @CapacityVolumeM3
        BEGIN
            THROW 51066, N'Booking volume would exceed the vessel capacity for this voyage.', 1;
        END
        SET @NextCode = CONCAT(N'BK-', FORMAT(@BookingDate, 'yyyy'), N'-', RIGHT(CONCAT(N'00000', CAST((SELECT ISNULL(MAX([BookingId]), 0) + 1 FROM [dbo].[Booking]) AS NVARCHAR(20))), 5));
        INSERT INTO [dbo].[Booking] ([BookingCode], [CustomerId], [VoyageId], [BookingDate], [TotalWeightTons], [TotalVolumeM3], [Status], [Notes])
        VALUES (@NextCode, @CustomerId, @VoyageId, @BookingDate, @TotalWeightTons, @TotalVolumeM3, N'Pending', @Notes);
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_UpdateBookingStatus]
    @BookingId INT,
    @Status NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    IF @Status NOT IN ('Pending', 'Confirmed', 'Loading', 'Shipped', 'Delivered', 'Cancelled')
    BEGIN
        THROW 51071, N'Unknown booking status.', 1;
    END
    IF NOT EXISTS (SELECT 1 FROM [dbo].[Booking] WHERE [BookingId] = @BookingId)
    BEGIN
        THROW 51072, N'Booking not found.', 1;
    END
    UPDATE [dbo].[Booking] SET [Status] = @Status WHERE [BookingId] = @BookingId;
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_CreateInvoice]
    @BookingId INT,
    @IssueDate DATE,
    @DueDate DATE,
    @TotalAmount DECIMAL(14,2),
    @Currency NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @BookingStatus NVARCHAR(20);
        DECLARE @NextCode NVARCHAR(30);
        SELECT @BookingStatus = [Status] FROM [dbo].[Booking] WHERE [BookingId] = @BookingId;
        IF @BookingStatus IS NULL
        BEGIN
            THROW 51081, N'Booking not found.', 1;
        END
        IF @BookingStatus = 'Cancelled'
        BEGIN
            THROW 51082, N'Invoices cannot be created for cancelled bookings.', 1;
        END
        IF @TotalAmount <= 0
        BEGIN
            THROW 51083, N'Invoice total must be positive.', 1;
        END
        IF @DueDate < @IssueDate
        BEGIN
            THROW 51084, N'Due date must not precede the issue date.', 1;
        END
        IF @Currency NOT IN ('EGP', 'USD', 'EUR')
        BEGIN
            THROW 51085, N'Unknown currency.', 1;
        END
        SET @NextCode = CONCAT(N'INV-', FORMAT(@IssueDate, 'yyyy'), N'-', RIGHT(CONCAT(N'00000', CAST((SELECT ISNULL(MAX([InvoiceId]), 0) + 1 FROM [dbo].[Invoice]) AS NVARCHAR(20))), 5));
        INSERT INTO [dbo].[Invoice] ([InvoiceCode], [BookingId], [IssueDate], [DueDate], [TotalAmount], [PaidAmount], [Currency], [Status])
        VALUES (@NextCode, @BookingId, @IssueDate, @DueDate, @TotalAmount, 0, @Currency, N'Unpaid');
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_RecordPayment]
    @InvoiceId INT,
    @Amount DECIMAL(14,2),
    @PaymentDate DATETIME2,
    @Method NVARCHAR(20),
    @Reference NVARCHAR(60) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @TotalAmount DECIMAL(14,2);
        DECLARE @PaidAmount DECIMAL(14,2);
        DECLARE @InvoiceStatus NVARCHAR(20);
        DECLARE @NextCode NVARCHAR(30);
        SELECT @TotalAmount = [TotalAmount], @PaidAmount = [PaidAmount], @InvoiceStatus = [Status]
        FROM [dbo].[Invoice] WHERE [InvoiceId] = @InvoiceId;
        IF @TotalAmount IS NULL
        BEGIN
            THROW 51091, N'Invoice not found.', 1;
        END
        IF @InvoiceStatus = 'Cancelled'
        BEGIN
            THROW 51092, N'Payments are not accepted for cancelled invoices.', 1;
        END
        IF @Amount <= 0
        BEGIN
            THROW 51093, N'Payment amount must be positive.', 1;
        END
        IF @Method NOT IN ('Cash', 'BankTransfer', 'CreditCard', 'Cheque')
        BEGIN
            THROW 51094, N'Unknown payment method.', 1;
        END
        IF @PaidAmount + @Amount > @TotalAmount
        BEGIN
            THROW 51095, N'Payment would exceed the invoice total.', 1;
        END
        SET @NextCode = CONCAT(N'PAY-', FORMAT(@PaymentDate, 'yyyy'), N'-', RIGHT(CONCAT(N'00000', CAST((SELECT ISNULL(MAX([PaymentId]), 0) + 1 FROM [dbo].[Payment]) AS NVARCHAR(20))), 5));
        INSERT INTO [dbo].[Payment] ([PaymentCode], [InvoiceId], [PaymentDate], [Amount], [Method], [Reference])
        VALUES (@NextCode, @InvoiceId, @PaymentDate, @Amount, @Method, @Reference);
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_ReviewClaim]
    @ClaimId INT,
    @Decision NVARCHAR(20),
    @ResolutionDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CurrentStatus NVARCHAR(20);
    DECLARE @ClaimDate DATE;
    SELECT @CurrentStatus = [Status], @ClaimDate = [ClaimDate] FROM [dbo].[CargoClaim] WHERE [CargoClaimId] = @ClaimId;
    IF @CurrentStatus IS NULL
    BEGIN
        THROW 51101, N'Claim not found.', 1;
    END
    IF @Decision NOT IN ('StartReview', 'Approve', 'Reject', 'Settle')
    BEGIN
        THROW 51102, N'Unknown claim decision.', 1;
    END
    IF @Decision = 'StartReview' AND @CurrentStatus <> 'Submitted'
    BEGIN
        THROW 51103, N'Only submitted claims can start review.', 1;
    END
    IF @Decision = 'Approve' AND @CurrentStatus <> 'UnderReview'
    BEGIN
        THROW 51104, N'Only claims under review can be approved.', 1;
    END
    IF @Decision = 'Reject' AND @CurrentStatus NOT IN ('Submitted', 'UnderReview')
    BEGIN
        THROW 51105, N'Only submitted or reviewing claims can be rejected.', 1;
    END
    IF @Decision = 'Settle' AND @CurrentStatus <> 'Approved'
    BEGIN
        THROW 51106, N'Only approved claims can be settled.', 1;
    END
    IF @Decision = 'StartReview'
    BEGIN
        UPDATE [dbo].[CargoClaim] SET [Status] = N'UnderReview' WHERE [CargoClaimId] = @ClaimId;
    END
    ELSE IF @Decision = 'Approve'
    BEGIN
        UPDATE [dbo].[CargoClaim] SET [Status] = N'Approved', [ResolutionDate] = COALESCE(@ResolutionDate, @ClaimDate) WHERE [CargoClaimId] = @ClaimId;
    END
    ELSE IF @Decision = 'Reject'
    BEGIN
        UPDATE [dbo].[CargoClaim] SET [Status] = N'Rejected', [ResolutionDate] = COALESCE(@ResolutionDate, @ClaimDate) WHERE [CargoClaimId] = @ClaimId;
    END
    ELSE
    BEGIN
        UPDATE [dbo].[CargoClaim] SET [Status] = N'Settled', [ResolutionDate] = COALESCE(@ResolutionDate, @ClaimDate) WHERE [CargoClaimId] = @ClaimId;
    END
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_ReviewMaintenance]
    @MaintenanceId INT,
    @Decision NVARCHAR(20),
    @NewStartDate DATE = NULL,
    @NewEndDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CurrentStatus NVARCHAR(20);
    SELECT @CurrentStatus = [Status] FROM [dbo].[Maintenance] WHERE [MaintenanceId] = @MaintenanceId;
    IF @CurrentStatus IS NULL
    BEGIN
        THROW 51111, N'Maintenance record not found.', 1;
    END
    IF @Decision NOT IN ('Approve', 'Reject', 'Reschedule')
    BEGIN
        THROW 51112, N'Unknown maintenance decision.', 1;
    END
    IF @Decision = 'Approve'
    BEGIN
        IF @CurrentStatus <> 'Scheduled'
        BEGIN
            THROW 51113, N'Only scheduled maintenance can be approved.', 1;
        END
        UPDATE [dbo].[Maintenance] SET [Status] = N'InProgress' WHERE [MaintenanceId] = @MaintenanceId;
    END
    ELSE IF @Decision = 'Reject'
    BEGIN
        IF @CurrentStatus NOT IN ('Scheduled', 'InProgress')
        BEGIN
            THROW 51114, N'Only scheduled or in-progress maintenance can be rejected.', 1;
        END
        UPDATE [dbo].[Maintenance] SET [Status] = N'Cancelled' WHERE [MaintenanceId] = @MaintenanceId;
    END
    ELSE
    BEGIN
        IF @CurrentStatus <> 'Scheduled'
        BEGIN
            THROW 51115, N'Only scheduled maintenance can be rescheduled.', 1;
        END
        IF @NewStartDate IS NULL OR (@NewEndDate IS NOT NULL AND @NewEndDate < @NewStartDate)
        BEGIN
            THROW 51116, N'Reschedule requires a valid new date window.', 1;
        END
        UPDATE [dbo].[Maintenance] SET [StartDate] = @NewStartDate, [EndDate] = @NewEndDate WHERE [MaintenanceId] = @MaintenanceId;
    END
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_ReportVoyageUtilization]
    @FromDate DATE = NULL,
    @ToDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT v.[VoyageCode], ve.[Name] AS [VesselName], r.[Name] AS [RouteName],
        v.[DepartureDate], v.[ArrivalDate], v.[Status],
        ve.[CapacityTons], ISNULL(load.[LoadTons], 0) AS [LoadTons],
        CAST(ISNULL(load.[LoadTons], 0) / ve.[CapacityTons] * 100 AS DECIMAL(5,2)) AS [UtilizationPercent]
    FROM [dbo].[Voyage] v
    INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = v.[VesselId]
    INNER JOIN [dbo].[Route] r ON r.[RouteId] = v.[RouteId]
    LEFT JOIN (
        SELECT s.[VoyageId], SUM(s.[WeightTons]) AS [LoadTons]
        FROM [dbo].[Shipment] s
        GROUP BY s.[VoyageId]) load ON load.[VoyageId] = v.[VoyageId]
    WHERE (@FromDate IS NULL OR v.[DepartureDate] >= @FromDate)
      AND (@ToDate IS NULL OR v.[DepartureDate] <= @ToDate)
    ORDER BY [UtilizationPercent] DESC;
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_ReportVoyageProfitability]
    @FromDate DATE = NULL,
    @ToDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT vp.[VoyageCode], vp.[VesselName], vp.[RouteName], vp.[DepartureDate], vp.[Status],
        vp.[Revenue], vp.[AllocatedMaintenanceCost], vp.[Profit], vp.[MarginPercent]
    FROM [dbo].[v_VoyageProfitability] vp
    WHERE (@FromDate IS NULL OR vp.[DepartureDate] >= @FromDate)
      AND (@ToDate IS NULL OR vp.[DepartureDate] <= @ToDate)
    ORDER BY vp.[Profit] DESC;
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_ReportRevenueByRoute]
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT rp.[RouteName], rp.[ReportYear], rp.[ReportMonth], rp.[Currency],
        rp.[RevenueAmount], rp.[CollectedAmount], rp.[InvoiceCount]
    FROM [dbo].[v_RevenueByRoutePeriod] rp
    WHERE rp.[ReportYear] >= YEAR(@FromDate) AND rp.[ReportYear] <= YEAR(@ToDate)
    ORDER BY rp.[RouteName], rp.[ReportYear], rp.[ReportMonth];
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_ReportMaintenanceCosts]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [VesselName], [VesselType], [MaintenanceCount], [TotalCost], [InProgressCost],
        [InProgressCount], [ScheduledCount]
    FROM [dbo].[v_MaintenanceCostPerVessel]
    ORDER BY [TotalCost] DESC;
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_ReportCrewAvailability]
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.[FullName], c.[Position], c.[Nationality], c.[Status],
        COUNT(va.[VoyageAssignmentId]) AS [AssignmentCountInPeriod],
        CASE WHEN COUNT(va.[VoyageAssignmentId]) = 0 THEN 1 ELSE 0 END AS [IsAvailableInPeriod]
    FROM [dbo].[CrewMember] c
    LEFT JOIN [dbo].[VoyageAssignment] va ON va.[CrewMemberId] = c.[CrewMemberId]
        AND va.[AssignmentStart] <= @ToDate
        AND va.[AssignmentEnd] >= @FromDate
    GROUP BY c.[CrewMemberId], c.[FullName], c.[Position], c.[Nationality], c.[Status]
    ORDER BY [IsAvailableInPeriod] DESC, c.[Position], c.[FullName];
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_ReportExpiringCertificates]
    @WithinDays INT = 30
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [OwnerKind], [OwnerName], [CertificateName], [CertificateCode],
        [IssuingAuthority], [IssueDate], [ExpiryDate], [DaysToExpiry]
    FROM [dbo].[v_ExpiringCertificates]
    WHERE [DaysToExpiry] <= @WithinDays
    ORDER BY [ExpiryDate];
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_ReportOverdueInvoices]
    @AsOfDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [InvoiceCode], [CompanyName], [BookingCode], [IssueDate], [DueDate],
        [Currency], [TotalAmount], [PaidAmount], [OutstandingAmount], [Status]
    FROM [dbo].[v_InvoicePaymentSummary]
    WHERE [DueDate] < @AsOfDate AND [OutstandingAmount] > 0 AND [Status] <> 'Cancelled'
    ORDER BY [DueDate];
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_ReportClaimSummary]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT cl.[Status], COUNT(cl.[ClaimId]) AS [ClaimCount], SUM(cl.[ClaimAmount]) AS [TotalClaimAmount],
        SUM(CASE WHEN cl.[ResolutionDate] IS NOT NULL THEN 1 ELSE 0 END) AS [ResolvedCount]
    FROM [dbo].[CargoClaim] cl
    GROUP BY cl.[Status]
    ORDER BY [ClaimCount] DESC;
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_ReportIncidentSummary]
    @FromDate DATE = NULL,
    @ToDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT po.[Name] AS [HomePort], i.[Severity], i.[IncidentType],
        COUNT(i.[IncidentId]) AS [IncidentCount],
        SUM(CASE WHEN i.[IsResolved] = 1 THEN 1 ELSE 0 END) AS [ResolvedCount]
    FROM [dbo].[Incident] i
    INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = i.[VesselId]
    INNER JOIN [dbo].[Port] po ON po.[PortId] = ve.[HomePortId]
    WHERE (@FromDate IS NULL OR i.[IncidentDate] >= @FromDate)
      AND (@ToDate IS NULL OR i.[IncidentDate] <= @ToDate)
    GROUP BY po.[Name], i.[Severity], i.[IncidentType]
    ORDER BY [HomePort], [IncidentCount] DESC;
END
GO
