SET NOCOUNT ON;
GO
CREATE OR ALTER TRIGGER [dbo].[trg_Voyage_NonOverlapping]
ON [dbo].[Voyage]
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM [dbo].[Voyage] v
        INNER JOIN INSERTED i ON i.[VesselId] = v.[VesselId] AND i.[VoyageId] <> v.[VoyageId]
        WHERE v.[Status] <> 'Cancelled'
          AND i.[Status] <> 'Cancelled'
          AND i.[DepartureDate] < v.[ArrivalDate]
          AND v.[DepartureDate] < i.[ArrivalDate])
    BEGIN
        THROW 52001, N'Voyage windows overlap for the same vessel.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER [dbo].[trg_VoyageAssignment_NonOverlapping]
ON [dbo].[VoyageAssignment]
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM [dbo].[VoyageAssignment] va
        INNER JOIN INSERTED i ON i.[CrewMemberId] = va.[CrewMemberId] AND i.[VoyageAssignmentId] <> va.[VoyageAssignmentId]
        INNER JOIN [dbo].[Voyage] v ON v.[VoyageId] = va.[VoyageId]
        WHERE v.[Status] <> 'Cancelled'
          AND i.[AssignmentStart] <= va.[AssignmentEnd]
          AND va.[AssignmentStart] <= i.[AssignmentEnd])
    BEGIN
        THROW 52002, N'Crew member has overlapping voyage assignments.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER [dbo].[trg_VoyageAssignment_CertificationCoverage]
ON [dbo].[VoyageAssignment]
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM INSERTED i
        WHERE NOT EXISTS (
            SELECT 1 FROM [dbo].[CrewCertification] cc
            WHERE cc.[CrewMemberId] = i.[CrewMemberId]
              AND cc.[IssueDate] <= i.[AssignmentStart]
              AND cc.[ExpiryDate] >= i.[AssignmentEnd]))
    BEGIN
        THROW 52003, N'Assignment requires a certification valid for its full window.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER [dbo].[trg_Payment_LimitToInvoice]
ON [dbo].[Payment]
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM INSERTED i
        INNER JOIN [dbo].[Invoice] inv ON inv.[InvoiceId] = i.[InvoiceId]
        INNER JOIN (
            SELECT p.[InvoiceId], SUM(p.[Amount]) AS [PaymentTotal]
            FROM [dbo].[Payment] p
            GROUP BY p.[InvoiceId]) agg ON agg.[InvoiceId] = i.[InvoiceId]
        WHERE agg.[PaymentTotal] > inv.[TotalAmount])
    BEGIN
        THROW 52004, N'Payments exceed the invoice total.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER [dbo].[trg_Payment_SynchronizeInvoice]
ON [dbo].[Payment]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE inv
    SET inv.[PaidAmount] = agg.[PaymentTotal],
        inv.[Status] = CASE
            WHEN inv.[Status] = 'Cancelled' THEN inv.[Status']
            WHEN agg.[PaymentTotal] >= inv.[TotalAmount] THEN 'FullyPaid'
            WHEN agg.[PaymentTotal] > 0 THEN 'PartiallyPaid'
            WHEN inv.[Status] = 'Overdue' THEN 'Overdue'
            ELSE 'Unpaid'
        END
    FROM [dbo].[Invoice] inv
    INNER JOIN (
        SELECT p.[InvoiceId], SUM(p.[Amount]) AS [PaymentTotal]
        FROM [dbo].[Payment] p
        INNER JOIN (
            SELECT [InvoiceId] FROM INSERTED
            UNION
            SELECT [InvoiceId] FROM DELETED) touched ON touched.[InvoiceId] = p.[InvoiceId]
        GROUP BY p.[InvoiceId]) agg ON agg.[InvoiceId] = inv.[InvoiceId];
    UPDATE inv
    SET inv.[PaidAmount] = 0,
        inv.[Status] = CASE WHEN inv.[Status] = 'Cancelled' THEN inv.[Status'] WHEN inv.[Status] = 'Overdue' THEN 'Overdue' ELSE 'Unpaid' END
    FROM [dbo].[Invoice] inv
    INNER JOIN (SELECT [InvoiceId] FROM DELETED) gone ON gone.[InvoiceId] = inv.[InvoiceId]
    WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Payment] p WHERE p.[InvoiceId] = inv.[InvoiceId]);
END
GO
CREATE OR ALTER TRIGGER [dbo].[trg_Shipment_VesselCapacity]
ON [dbo].[Shipment]
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM INSERTED i
        INNER JOIN [dbo].[Voyage] v ON v.[VoyageId] = i.[VoyageId]
        INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = v.[VesselId]
        INNER JOIN (
            SELECT s.[VoyageId], SUM(s.[WeightTons]) AS [LoadTons]
            FROM [dbo].[Shipment] s
            GROUP BY s.[VoyageId]) agg ON agg.[VoyageId] = i.[VoyageId]
        WHERE agg.[LoadTons] >= ve.[CapacityTons])
    BEGIN
        THROW 52005, N'Shipments would reach or exceed the vessel capacity for this voyage.', 1;
    END
END
GO
