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
            WHERE s.[Status] <> 'Cancelled'
            GROUP BY s.[VoyageId]) agg ON agg.[VoyageId] = i.[VoyageId]
        WHERE agg.[LoadTons] >= ve.[CapacityTons])
    BEGIN
        THROW 52005, N'Shipment cargo weight would reach or exceed the vessel capacity for this voyage.', 1;
    END
    IF EXISTS (
        SELECT 1
        FROM INSERTED i
        INNER JOIN [dbo].[Voyage] v ON v.[VoyageId] = i.[VoyageId]
        INNER JOIN [dbo].[Vessel] ve ON ve.[VesselId] = v.[VesselId]
        INNER JOIN (
            SELECT s.[VoyageId], SUM(s.[VolumeM3]) AS [LoadVolumeM3]
            FROM [dbo].[Shipment] s
            WHERE s.[Status] <> 'Cancelled'
            GROUP BY s.[VoyageId]) agg ON agg.[VoyageId] = i.[VoyageId]
        WHERE agg.[LoadVolumeM3] >= ve.[CapacityVolumeM3])
    BEGIN
        THROW 52006, N'Shipment cargo volume would reach or exceed the vessel capacity for this voyage.', 1;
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
            WHEN inv.[Status] = 'Cancelled' THEN inv.[Status]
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
        inv.[Status] = CASE WHEN inv.[Status] = 'Cancelled' THEN inv.[Status] WHEN inv.[Status] = 'Overdue' THEN 'Overdue' ELSE 'Unpaid' END
    FROM [dbo].[Invoice] inv
    INNER JOIN (SELECT [InvoiceId] FROM DELETED) gone ON gone.[InvoiceId] = inv.[InvoiceId]
    WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Payment] p WHERE p.[InvoiceId] = inv.[InvoiceId]);
END
GO
CREATE OR ALTER TRIGGER [dbo].[trg_Voyage_StatusTransition]
ON [dbo].[Voyage]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM INSERTED i
        INNER JOIN DELETED d ON d.[VoyageId] = i.[VoyageId]
        WHERE d.[Status] <> i.[Status]
          AND NOT EXISTS (
              SELECT 1
              FROM (VALUES (N'Scheduled', N'Loading'), (N'Scheduled', N'InTransit'), (N'Scheduled', N'Delayed'), (N'Scheduled', N'Cancelled'),
                           (N'Loading', N'InTransit'), (N'Loading', N'Delayed'), (N'Loading', N'Cancelled'),
                           (N'InTransit', N'Completed'), (N'InTransit', N'Delayed'),
                           (N'Delayed', N'InTransit'), (N'Delayed', N'Completed'), (N'Delayed', N'Cancelled'))
                  AS t([FromStatus], [ToStatus])
              WHERE t.[FromStatus] = d.[Status] AND t.[ToStatus] = i.[Status]))
    BEGIN
        THROW 52010, N'Invalid voyage status transition.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER [dbo].[trg_Booking_StatusTransition]
ON [dbo].[Booking]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM INSERTED i
        INNER JOIN DELETED d ON d.[BookingId] = i.[BookingId]
        WHERE d.[Status] <> i.[Status]
          AND NOT EXISTS (
              SELECT 1
              FROM (VALUES (N'Pending', N'Confirmed'), (N'Pending', N'Cancelled'),
                           (N'Confirmed', N'Loading'), (N'Confirmed', N'Shipped'), (N'Confirmed', N'Cancelled'),
                           (N'Loading', N'Shipped'), (N'Loading', N'Cancelled'),
                           (N'Shipped', N'Delivered'))
                  AS t([FromStatus], [ToStatus])
              WHERE t.[FromStatus] = d.[Status] AND t.[ToStatus] = i.[Status]))
    BEGIN
        THROW 52011, N'Invalid booking status transition.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER [dbo].[trg_Shipment_StatusTransition]
ON [dbo].[Shipment]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM INSERTED i
        INNER JOIN DELETED d ON d.[ShipmentId] = i.[ShipmentId]
        WHERE d.[Status] <> i.[Status]
          AND NOT EXISTS (
              SELECT 1
              FROM (VALUES (N'Pending', N'InTransit'), (N'Pending', N'Cancelled'),
                           (N'InTransit', N'Delivered'), (N'InTransit', N'Delayed'), (N'InTransit', N'Lost'), (N'InTransit', N'Cancelled'),
                           (N'Delayed', N'InTransit'), (N'Delayed', N'Delivered'), (N'Delayed', N'Lost'), (N'Delayed', N'Cancelled'))
                  AS t([FromStatus], [ToStatus])
              WHERE t.[FromStatus] = d.[Status] AND t.[ToStatus] = i.[Status]))
    BEGIN
        THROW 52012, N'Invalid shipment status transition.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER [dbo].[trg_Invoice_StatusTransition]
ON [dbo].[Invoice]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM INSERTED i
        INNER JOIN DELETED d ON d.[InvoiceId] = i.[InvoiceId]
        WHERE d.[Status] <> i.[Status]
          AND NOT EXISTS (
              SELECT 1
              FROM (VALUES (N'Unpaid', N'PartiallyPaid'), (N'Unpaid', N'FullyPaid'), (N'Unpaid', N'Overdue'), (N'Unpaid', N'Cancelled'),
                           (N'PartiallyPaid', N'Unpaid'), (N'PartiallyPaid', N'FullyPaid'), (N'PartiallyPaid', N'Overdue'), (N'PartiallyPaid', N'Cancelled'),
                           (N'FullyPaid', N'Unpaid'), (N'FullyPaid', N'PartiallyPaid'), (N'FullyPaid', N'Overdue'),
                           (N'Overdue', N'Unpaid'), (N'Overdue', N'PartiallyPaid'), (N'Overdue', N'FullyPaid'))
                  AS t([FromStatus], [ToStatus])
              WHERE t.[FromStatus] = d.[Status] AND t.[ToStatus] = i.[Status]))
    BEGIN
        THROW 52013, N'Invalid invoice status transition.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER [dbo].[trg_CargoClaim_StatusTransition]
ON [dbo].[CargoClaim]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM INSERTED i
        INNER JOIN DELETED d ON d.[CargoClaimId] = i.[CargoClaimId]
        WHERE d.[Status] <> i.[Status]
          AND NOT EXISTS (
              SELECT 1
              FROM (VALUES (N'Submitted', N'UnderReview'), (N'Submitted', N'Rejected'),
                           (N'UnderReview', N'Approved'), (N'UnderReview', N'Rejected'),
                           (N'Approved', N'Settled'))
                  AS t([FromStatus], [ToStatus])
              WHERE t.[FromStatus] = d.[Status] AND t.[ToStatus] = i.[Status]))
    BEGIN
        THROW 52014, N'Invalid cargo claim status transition.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER [dbo].[trg_Maintenance_StatusTransition]
ON [dbo].[Maintenance]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM INSERTED i
        INNER JOIN DELETED d ON d.[MaintenanceId] = i.[MaintenanceId]
        WHERE d.[Status] <> i.[Status]
          AND NOT EXISTS (
              SELECT 1
              FROM (VALUES (N'Scheduled', N'InProgress'), (N'Scheduled', N'Completed'), (N'Scheduled', N'Cancelled'),
                           (N'InProgress', N'Completed'), (N'InProgress', N'Cancelled'))
                  AS t([FromStatus], [ToStatus])
              WHERE t.[FromStatus] = d.[Status] AND t.[ToStatus] = i.[Status]))
    BEGIN
        THROW 52015, N'Invalid maintenance status transition.', 1;
    END
END
GO
