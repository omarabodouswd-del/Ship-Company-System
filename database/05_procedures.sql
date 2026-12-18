SET NOCOUNT ON;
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
    DECLARE @TotalAmount DECIMAL(14,2);
    DECLARE @PaidAmount DECIMAL(14,2);
    DECLARE @InvoiceStatus NVARCHAR(20);
    SELECT @TotalAmount = [TotalAmount], @PaidAmount = [PaidAmount], @InvoiceStatus = [Status]
    FROM [dbo].[Invoice] WHERE [InvoiceId] = @InvoiceId;
    IF @TotalAmount IS NULL
    BEGIN
        THROW 51001, N'Invoice not found.', 1;
    END
    IF @InvoiceStatus = 'Cancelled'
    BEGIN
        THROW 51002, N'Payments are not accepted for cancelled invoices.', 1;
    END
    IF @Amount <= 0
    BEGIN
        THROW 51003, N'Payment amount must be positive.', 1;
    END
    IF @PaidAmount + @Amount > @TotalAmount
    BEGIN
        THROW 51004, N'Payment would exceed the invoice total.', 1;
    END
    DECLARE @NextCode NVARCHAR(30);
    SET @NextCode = CONCAT(N'PAY-', YEAR(@PaymentDate), N'-', RIGHT(CONCAT(N'00000', CAST((SELECT ISNULL(MAX([PaymentId]), 0) + 1 FROM [dbo].[Payment]) AS NVARCHAR(20))), 5));
    INSERT INTO [dbo].[Payment] ([PaymentCode], [InvoiceId], [PaymentDate], [Amount], [Method], [Reference])
    VALUES (@NextCode, @InvoiceId, @PaymentDate, @Amount, @Method, @Reference);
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
    DECLARE @VoyageStart DATE;
    DECLARE @VoyageEnd DATE;
    SELECT @VoyageStart = CAST([DepartureDate] AS DATE), @VoyageEnd = CAST([ArrivalDate] AS DATE)
    FROM [dbo].[Voyage] WHERE [VoyageId] = @VoyageId;
    IF @VoyageStart IS NULL
    BEGIN
        THROW 51011, N'Voyage not found.', 1;
    END
    IF @AssignmentEnd < @AssignmentStart
    BEGIN
        THROW 51012, N'Assignment end date must not precede the start date.', 1;
    END
    IF @AssignmentStart < @VoyageStart OR @AssignmentEnd > @VoyageEnd
    BEGIN
        THROW 51013, N'Assignment window must fall inside the voyage window.', 1;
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
        THROW 51014, N'Crew member already has an overlapping assignment.', 1;
    END
    IF NOT EXISTS (
        SELECT 1 FROM [dbo].[CrewCertification] cc
        WHERE cc.[CrewMemberId] = @CrewMemberId
          AND cc.[IssueDate] <= @AssignmentStart
          AND cc.[ExpiryDate] >= @AssignmentEnd)
    BEGIN
        THROW 51015, N'Crew member has no certification valid for the assignment window.', 1;
    END
    INSERT INTO [dbo].[VoyageAssignment] ([VoyageId], [CrewMemberId], [AssignedRole], [AssignmentStart], [AssignmentEnd])
    VALUES (@VoyageId, @CrewMemberId, @AssignedRole, @AssignmentStart, @AssignmentEnd);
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
        THROW 51021, N'Unknown voyage status.', 1;
    END
    IF NOT EXISTS (SELECT 1 FROM [dbo].[Voyage] WHERE [VoyageId] = @VoyageId)
    BEGIN
        THROW 51022, N'Voyage not found.', 1;
    END
    UPDATE [dbo].[Voyage] SET [Status] = @Status WHERE [VoyageId] = @VoyageId;
END
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_SettleClaim]
    @ClaimId INT,
    @Status NVARCHAR(20),
    @ResolutionDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    IF @Status NOT IN ('Submitted', 'UnderReview', 'Approved', 'Rejected', 'Settled')
    BEGIN
        THROW 51031, N'Unknown claim status.', 1;
    END
    IF NOT EXISTS (SELECT 1 FROM [dbo].[CargoClaim] WHERE [CargoClaimId] = @ClaimId)
    BEGIN
        THROW 51032, N'Claim not found.', 1;
    END
    IF @Status IN ('Approved', 'Rejected', 'Settled')
    BEGIN
        UPDATE [dbo].[CargoClaim] SET [Status] = @Status, [ResolutionDate] = @ResolutionDate WHERE [CargoClaimId] = @ClaimId;
    END
    ELSE
    BEGIN
        UPDATE [dbo].[CargoClaim] SET [Status] = @Status WHERE [CargoClaimId] = @ClaimId;
    END
END
GO
