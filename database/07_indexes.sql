SET NOCOUNT ON;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Voyage_VesselId_DepartureDate' AND object_id = OBJECT_ID(N'dbo.Voyage'))
    CREATE INDEX [IX_Voyage_VesselId_DepartureDate] ON [dbo].[Voyage] ([VesselId], [DepartureDate]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Voyage_DepartureDate' AND object_id = OBJECT_ID(N'dbo.Voyage'))
    CREATE INDEX [IX_Voyage_DepartureDate] ON [dbo].[Voyage] ([DepartureDate]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Voyage_Status' AND object_id = OBJECT_ID(N'dbo.Voyage'))
    CREATE INDEX [IX_Voyage_Status] ON [dbo].[Voyage] ([Status]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Voyage_RouteId' AND object_id = OBJECT_ID(N'dbo.Voyage'))
    CREATE INDEX [IX_Voyage_RouteId] ON [dbo].[Voyage] ([RouteId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Booking_CustomerId' AND object_id = OBJECT_ID(N'dbo.Booking'))
    CREATE INDEX [IX_Booking_CustomerId] ON [dbo].[Booking] ([CustomerId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Booking_VoyageId' AND object_id = OBJECT_ID(N'dbo.Booking'))
    CREATE INDEX [IX_Booking_VoyageId] ON [dbo].[Booking] ([VoyageId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Booking_Status' AND object_id = OBJECT_ID(N'dbo.Booking'))
    CREATE INDEX [IX_Booking_Status] ON [dbo].[Booking] ([Status]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Booking_BookingDate' AND object_id = OBJECT_ID(N'dbo.Booking'))
    CREATE INDEX [IX_Booking_BookingDate] ON [dbo].[Booking] ([BookingDate]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Shipment_BookingId' AND object_id = OBJECT_ID(N'dbo.Shipment'))
    CREATE INDEX [IX_Shipment_BookingId] ON [dbo].[Shipment] ([BookingId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Shipment_VoyageId' AND object_id = OBJECT_ID(N'dbo.Shipment'))
    CREATE INDEX [IX_Shipment_VoyageId] ON [dbo].[Shipment] ([VoyageId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Shipment_Status' AND object_id = OBJECT_ID(N'dbo.Shipment'))
    CREATE INDEX [IX_Shipment_Status] ON [dbo].[Shipment] ([Status]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Container_CurrentShipmentId' AND object_id = OBJECT_ID(N'dbo.Container'))
    CREATE INDEX [IX_Container_CurrentShipmentId] ON [dbo].[Container] ([CurrentShipmentId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Container_Status' AND object_id = OBJECT_ID(N'dbo.Container'))
    CREATE INDEX [IX_Container_Status] ON [dbo].[Container] ([Status]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Invoice_BookingId' AND object_id = OBJECT_ID(N'dbo.Invoice'))
    CREATE INDEX [IX_Invoice_BookingId] ON [dbo].[Invoice] ([BookingId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Invoice_Status_DueDate' AND object_id = OBJECT_ID(N'dbo.Invoice'))
    CREATE INDEX [IX_Invoice_Status_DueDate] ON [dbo].[Invoice] ([Status], [DueDate]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Invoice_IssueDate' AND object_id = OBJECT_ID(N'dbo.Invoice'))
    CREATE INDEX [IX_Invoice_IssueDate] ON [dbo].[Invoice] ([IssueDate]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Payment_InvoiceId' AND object_id = OBJECT_ID(N'dbo.Payment'))
    CREATE INDEX [IX_Payment_InvoiceId] ON [dbo].[Payment] ([InvoiceId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Payment_PaymentDate' AND object_id = OBJECT_ID(N'dbo.Payment'))
    CREATE INDEX [IX_Payment_PaymentDate] ON [dbo].[Payment] ([PaymentDate]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Maintenance_VesselId' AND object_id = OBJECT_ID(N'dbo.Maintenance'))
    CREATE INDEX [IX_Maintenance_VesselId] ON [dbo].[Maintenance] ([VesselId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Maintenance_Status' AND object_id = OBJECT_ID(N'dbo.Maintenance'))
    CREATE INDEX [IX_Maintenance_Status] ON [dbo].[Maintenance] ([Status]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Maintenance_StartDate' AND object_id = OBJECT_ID(N'dbo.Maintenance'))
    CREATE INDEX [IX_Maintenance_StartDate] ON [dbo].[Maintenance] ([StartDate]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VesselCertificate_VesselId' AND object_id = OBJECT_ID(N'dbo.VesselCertificate'))
    CREATE INDEX [IX_VesselCertificate_VesselId] ON [dbo].[VesselCertificate] ([VesselId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VesselCertificate_ExpiryDate' AND object_id = OBJECT_ID(N'dbo.VesselCertificate'))
    CREATE INDEX [IX_VesselCertificate_ExpiryDate] ON [dbo].[VesselCertificate] ([ExpiryDate]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CrewCertification_CrewMemberId' AND object_id = OBJECT_ID(N'dbo.CrewCertification'))
    CREATE INDEX [IX_CrewCertification_CrewMemberId] ON [dbo].[CrewCertification] ([CrewMemberId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CrewCertification_ExpiryDate' AND object_id = OBJECT_ID(N'dbo.CrewCertification'))
    CREATE INDEX [IX_CrewCertification_ExpiryDate] ON [dbo].[CrewCertification] ([ExpiryDate]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VoyageAssignment_VoyageId' AND object_id = OBJECT_ID(N'dbo.VoyageAssignment'))
    CREATE INDEX [IX_VoyageAssignment_VoyageId] ON [dbo].[VoyageAssignment] ([VoyageId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VoyageAssignment_CrewMemberId' AND object_id = OBJECT_ID(N'dbo.VoyageAssignment'))
    CREATE INDEX [IX_VoyageAssignment_CrewMemberId] ON [dbo].[VoyageAssignment] ([CrewMemberId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CargoClaim_ShipmentId' AND object_id = OBJECT_ID(N'dbo.CargoClaim'))
    CREATE INDEX [IX_CargoClaim_ShipmentId] ON [dbo].[CargoClaim] ([ShipmentId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CargoClaim_Status' AND object_id = OBJECT_ID(N'dbo.CargoClaim'))
    CREATE INDEX [IX_CargoClaim_Status] ON [dbo].[CargoClaim] ([Status]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CargoClaim_ClaimDate' AND object_id = OBJECT_ID(N'dbo.CargoClaim'))
    CREATE INDEX [IX_CargoClaim_ClaimDate] ON [dbo].[CargoClaim] ([ClaimDate]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Incident_VesselId' AND object_id = OBJECT_ID(N'dbo.Incident'))
    CREATE INDEX [IX_Incident_VesselId] ON [dbo].[Incident] ([VesselId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Incident_VoyageId' AND object_id = OBJECT_ID(N'dbo.Incident'))
    CREATE INDEX [IX_Incident_VoyageId] ON [dbo].[Incident] ([VoyageId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Incident_IncidentDate' AND object_id = OBJECT_ID(N'dbo.Incident'))
    CREATE INDEX [IX_Incident_IncidentDate] ON [dbo].[Incident] ([IncidentDate]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_WorkHour_WorkDate' AND object_id = OBJECT_ID(N'dbo.WorkHour'))
    CREATE INDEX [IX_WorkHour_WorkDate] ON [dbo].[WorkHour] ([WorkDate]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Port_Name' AND object_id = OBJECT_ID(N'dbo.Port'))
    CREATE INDEX [IX_Port_Name] ON [dbo].[Port] ([Name]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Vessel_Name' AND object_id = OBJECT_ID(N'dbo.Vessel'))
    CREATE INDEX [IX_Vessel_Name] ON [dbo].[Vessel] ([Name]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Vessel_VesselTypeId' AND object_id = OBJECT_ID(N'dbo.Vessel'))
    CREATE INDEX [IX_Vessel_VesselTypeId] ON [dbo].[Vessel] ([VesselTypeId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Vessel_HomePortId' AND object_id = OBJECT_ID(N'dbo.Vessel'))
    CREATE INDEX [IX_Vessel_HomePortId] ON [dbo].[Vessel] ([HomePortId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Route_OriginPortId' AND object_id = OBJECT_ID(N'dbo.Route'))
    CREATE INDEX [IX_Route_OriginPortId] ON [dbo].[Route] ([OriginPortId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Route_DestinationPortId' AND object_id = OBJECT_ID(N'dbo.Route'))
    CREATE INDEX [IX_Route_DestinationPortId] ON [dbo].[Route] ([DestinationPortId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_RouteStop_PortId' AND object_id = OBJECT_ID(N'dbo.RouteStop'))
    CREATE INDEX [IX_RouteStop_PortId] ON [dbo].[RouteStop] ([PortId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PortAgent_PortId' AND object_id = OBJECT_ID(N'dbo.PortAgent'))
    CREATE INDEX [IX_PortAgent_PortId] ON [dbo].[PortAgent] ([PortId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Customer_CompanyName' AND object_id = OBJECT_ID(N'dbo.Customer'))
    CREATE INDEX [IX_Customer_CompanyName] ON [dbo].[Customer] ([CompanyName]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CrewMember_FullName' AND object_id = OBJECT_ID(N'dbo.CrewMember'))
    CREATE INDEX [IX_CrewMember_FullName] ON [dbo].[CrewMember] ([FullName]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CrewMember_Position' AND object_id = OBJECT_ID(N'dbo.CrewMember'))
    CREATE INDEX [IX_CrewMember_Position] ON [dbo].[CrewMember] ([Position]);
