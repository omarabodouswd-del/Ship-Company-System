SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

DROP TABLE IF EXISTS [dbo].[WorkHour];
DROP TABLE IF EXISTS [dbo].[Incident];
DROP TABLE IF EXISTS [dbo].[CargoClaim];
DROP TABLE IF EXISTS [dbo].[VesselCertificate];
DROP TABLE IF EXISTS [dbo].[Maintenance];
DROP TABLE IF EXISTS [dbo].[Payment];
DROP TABLE IF EXISTS [dbo].[Invoice];
DROP TABLE IF EXISTS [dbo].[Container];
DROP TABLE IF EXISTS [dbo].[Shipment];
DROP TABLE IF EXISTS [dbo].[Booking];
DROP TABLE IF EXISTS [dbo].[VoyageAssignment];
DROP TABLE IF EXISTS [dbo].[CrewCertification];
DROP TABLE IF EXISTS [dbo].[CrewMember];
DROP TABLE IF EXISTS [dbo].[Voyage];
DROP TABLE IF EXISTS [dbo].[RouteStop];
DROP TABLE IF EXISTS [dbo].[Route];
DROP TABLE IF EXISTS [dbo].[Vessel];
DROP TABLE IF EXISTS [dbo].[CrewManager];
DROP TABLE IF EXISTS [dbo].[PortAgent];
DROP TABLE IF EXISTS [dbo].[Customer];
DROP TABLE IF EXISTS [dbo].[Admin];
DROP TABLE IF EXISTS [dbo].[Port];
DROP TABLE IF EXISTS [dbo].[VesselType];
DROP TABLE IF EXISTS [dbo].[User];

CREATE TABLE [dbo].[User] (
[UserId] INT IDENTITY(1,1) NOT NULL,
[UserName] NVARCHAR(50) NOT NULL,
[Email] NVARCHAR(120) NOT NULL,
[PasswordHash] NVARCHAR(200) NOT NULL,
[FullName] NVARCHAR(120) NOT NULL,
[PhoneNumber] NVARCHAR(20) NULL,
[IsActive] BIT NOT NULL,
[MustChangePassword] BIT NOT NULL,
[CreatedAt] DATETIME2 NOT NULL,
CONSTRAINT [PK_User] PRIMARY KEY ([UserId]),
CONSTRAINT [UQ_User_UserName] UNIQUE ([UserName]),
CONSTRAINT [UQ_User_Email] UNIQUE ([Email]),
CONSTRAINT [DF_User_IsActive] DEFAULT (1) FOR [IsActive],
CONSTRAINT [DF_User_MustChangePassword] DEFAULT (0) FOR [MustChangePassword],
CONSTRAINT [DF_User_CreatedAt] DEFAULT (SYSUTCDATETIME()) FOR [CreatedAt],
CONSTRAINT [CK_User_IsActive] CHECK ([IsActive] IN (0, 1)),
CONSTRAINT [CK_User_MustChangePassword] CHECK ([MustChangePassword] IN (0, 1))
);

CREATE TABLE [dbo].[VesselType] (
[VesselTypeId] INT IDENTITY(1,1) NOT NULL,
[Name] NVARCHAR(60) NOT NULL,
CONSTRAINT [PK_VesselType] PRIMARY KEY ([VesselTypeId]),
CONSTRAINT [UQ_VesselType_Name] UNIQUE ([Name])
);

CREATE TABLE [dbo].[Port] (
[PortId] INT IDENTITY(1,1) NOT NULL,
[Name] NVARCHAR(100) NOT NULL,
[City] NVARCHAR(80) NOT NULL,
[Country] NVARCHAR(80) NOT NULL,
[Code] NVARCHAR(10) NOT NULL,
CONSTRAINT [PK_Port] PRIMARY KEY ([PortId]),
CONSTRAINT [UQ_Port_Code] UNIQUE ([Code]),
CONSTRAINT [UQ_Port_Name_City] UNIQUE ([Name], [City])
);

CREATE TABLE [dbo].[Admin] (
[UserId] INT NOT NULL,
[Title] NVARCHAR(60) NULL,
CONSTRAINT [PK_Admin] PRIMARY KEY ([UserId]),
CONSTRAINT [FK_Admin_User] FOREIGN KEY ([UserId]) REFERENCES [dbo].[User] ([UserId])
);

CREATE TABLE [dbo].[Customer] (
[UserId] INT NOT NULL,
[CompanyName] NVARCHAR(120) NOT NULL,
[Address] NVARCHAR(200) NULL,
CONSTRAINT [PK_Customer] PRIMARY KEY ([UserId]),
CONSTRAINT [FK_Customer_User] FOREIGN KEY ([UserId]) REFERENCES [dbo].[User] ([UserId])
);

CREATE TABLE [dbo].[PortAgent] (
[UserId] INT NOT NULL,
[CompanyName] NVARCHAR(120) NOT NULL,
[PortId] INT NOT NULL,
CONSTRAINT [PK_PortAgent] PRIMARY KEY ([UserId]),
CONSTRAINT [FK_PortAgent_User] FOREIGN KEY ([UserId]) REFERENCES [dbo].[User] ([UserId]),
CONSTRAINT [FK_PortAgent_Port] FOREIGN KEY ([PortId]) REFERENCES [dbo].[Port] ([PortId])
);

CREATE TABLE [dbo].[CrewManager] (
[UserId] INT NOT NULL,
[Department] NVARCHAR(80) NULL,
CONSTRAINT [PK_CrewManager] PRIMARY KEY ([UserId]),
CONSTRAINT [FK_CrewManager_User] FOREIGN KEY ([UserId]) REFERENCES [dbo].[User] ([UserId])
);

CREATE TABLE [dbo].[Vessel] (
[VesselId] INT IDENTITY(1,1) NOT NULL,
[Name] NVARCHAR(100) NOT NULL,
[IMOCode] NVARCHAR(20) NOT NULL,
[VesselTypeId] INT NOT NULL,
[CapacityTons] DECIMAL(12,2) NOT NULL,
[CapacityVolumeM3] DECIMAL(12,2) NOT NULL,
[BuildYear] INT NOT NULL,
[Status] NVARCHAR(20) NOT NULL,
[HomePortId] INT NOT NULL,
CONSTRAINT [PK_Vessel] PRIMARY KEY ([VesselId]),
CONSTRAINT [UQ_Vessel_Name] UNIQUE ([Name]),
CONSTRAINT [UQ_Vessel_IMOCode] UNIQUE ([IMOCode]),
CONSTRAINT [DF_Vessel_Status] DEFAULT (N'Active') FOR [Status],
CONSTRAINT [CK_Vessel_CapacityTons] CHECK ([CapacityTons] > 0),
CONSTRAINT [CK_Vessel_CapacityVolumeM3] CHECK ([CapacityVolumeM3] > 0),
CONSTRAINT [CK_Vessel_BuildYear] CHECK ([BuildYear] BETWEEN 1990 AND 2026),
CONSTRAINT [CK_Vessel_Status] CHECK ([Status] IN ('Active', 'UnderMaintenance', 'Retired')),
CONSTRAINT [FK_Vessel_VesselType] FOREIGN KEY ([VesselTypeId]) REFERENCES [dbo].[VesselType] ([VesselTypeId]),
CONSTRAINT [FK_Vessel_Port] FOREIGN KEY ([HomePortId]) REFERENCES [dbo].[Port] ([PortId])
);

CREATE TABLE [dbo].[Route] (
[RouteId] INT IDENTITY(1,1) NOT NULL,
[Name] NVARCHAR(120) NOT NULL,
[OriginPortId] INT NOT NULL,
[DestinationPortId] INT NOT NULL,
[DistanceNauticalMiles] DECIMAL(10,2) NOT NULL,
[EstimatedDurationHours] INT NOT NULL,
[IsActive] BIT NOT NULL,
CONSTRAINT [PK_Route] PRIMARY KEY ([RouteId]),
CONSTRAINT [UQ_Route_Name] UNIQUE ([Name]),
CONSTRAINT [DF_Route_IsActive] DEFAULT (1) FOR [IsActive],
CONSTRAINT [CK_Route_Distance] CHECK ([DistanceNauticalMiles] > 0),
CONSTRAINT [CK_Route_Duration] CHECK ([EstimatedDurationHours] > 0),
CONSTRAINT [CK_Route_PortsDiffer] CHECK ([OriginPortId] <> [DestinationPortId]),
CONSTRAINT [FK_Route_OriginPort] FOREIGN KEY ([OriginPortId]) REFERENCES [dbo].[Port] ([PortId]),
CONSTRAINT [FK_Route_DestinationPort] FOREIGN KEY ([DestinationPortId]) REFERENCES [dbo].[Port] ([PortId])
);

CREATE TABLE [dbo].[RouteStop] (
[RouteStopId] INT IDENTITY(1,1) NOT NULL,
[RouteId] INT NOT NULL,
[PortId] INT NOT NULL,
[StopOrder] INT NOT NULL,
CONSTRAINT [PK_RouteStop] PRIMARY KEY ([RouteStopId]),
CONSTRAINT [UQ_RouteStop_Route_Order] UNIQUE ([RouteId], [StopOrder]),
CONSTRAINT [CK_RouteStop_StopOrder] CHECK ([StopOrder] >= 1),
CONSTRAINT [FK_RouteStop_Route] FOREIGN KEY ([RouteId]) REFERENCES [dbo].[Route] ([RouteId]),
CONSTRAINT [FK_RouteStop_Port] FOREIGN KEY ([PortId]) REFERENCES [dbo].[Port] ([PortId])
);

CREATE TABLE [dbo].[Voyage] (
[VoyageId] INT IDENTITY(1,1) NOT NULL,
[VoyageCode] NVARCHAR(30) NOT NULL,
[RouteId] INT NOT NULL,
[VesselId] INT NOT NULL,
[DepartureDate] DATETIME2 NOT NULL,
[ArrivalDate] DATETIME2 NOT NULL,
[Status] NVARCHAR(20) NOT NULL,
CONSTRAINT [PK_Voyage] PRIMARY KEY ([VoyageId]),
CONSTRAINT [UQ_Voyage_VoyageCode] UNIQUE ([VoyageCode]),
CONSTRAINT [DF_Voyage_Status] DEFAULT (N'Scheduled') FOR [Status],
CONSTRAINT [CK_Voyage_Dates] CHECK ([ArrivalDate] > [DepartureDate]),
CONSTRAINT [CK_Voyage_Status] CHECK ([Status] IN ('Scheduled', 'Loading', 'InTransit', 'Completed', 'Cancelled', 'Delayed')),
CONSTRAINT [FK_Voyage_Route] FOREIGN KEY ([RouteId]) REFERENCES [dbo].[Route] ([RouteId]),
CONSTRAINT [FK_Voyage_Vessel] FOREIGN KEY ([VesselId]) REFERENCES [dbo].[Vessel] ([VesselId])
);

CREATE TABLE [dbo].[CrewMember] (
[CrewMemberId] INT IDENTITY(1,1) NOT NULL,
[FullName] NVARCHAR(120) NOT NULL,
[Nationality] NVARCHAR(60) NOT NULL,
[Position] NVARCHAR(60) NOT NULL,
[HireDate] DATE NOT NULL,
[PhoneNumber] NVARCHAR(20) NULL,
[Status] NVARCHAR(20) NOT NULL,
CONSTRAINT [PK_CrewMember] PRIMARY KEY ([CrewMemberId]),
CONSTRAINT [DF_CrewMember_Status] DEFAULT (N'Active') FOR [Status],
CONSTRAINT [CK_CrewMember_Status] CHECK ([Status] IN ('Active', 'OnLeave', 'Inactive'))
);

CREATE TABLE [dbo].[CrewCertification] (
[CrewCertificationId] INT IDENTITY(1,1) NOT NULL,
[CrewMemberId] INT NOT NULL,
[CertificationName] NVARCHAR(100) NOT NULL,
[CertificationCode] NVARCHAR(40) NOT NULL,
[IssuingAuthority] NVARCHAR(100) NOT NULL,
[IssueDate] DATE NOT NULL,
[ExpiryDate] DATE NOT NULL,
CONSTRAINT [PK_CrewCertification] PRIMARY KEY ([CrewCertificationId]),
CONSTRAINT [UQ_CrewCertification_Code] UNIQUE ([CertificationCode]),
CONSTRAINT [CK_CrewCertification_Dates] CHECK ([ExpiryDate] > [IssueDate]),
CONSTRAINT [FK_CrewCertification_CrewMember] FOREIGN KEY ([CrewMemberId]) REFERENCES [dbo].[CrewMember] ([CrewMemberId])
);

CREATE TABLE [dbo].[VoyageAssignment] (
[VoyageAssignmentId] INT IDENTITY(1,1) NOT NULL,
[VoyageId] INT NOT NULL,
[CrewMemberId] INT NOT NULL,
[AssignedRole] NVARCHAR(60) NOT NULL,
[AssignmentStart] DATE NOT NULL,
[AssignmentEnd] DATE NOT NULL,
CONSTRAINT [PK_VoyageAssignment] PRIMARY KEY ([VoyageAssignmentId]),
CONSTRAINT [UQ_VoyageAssignment_Voyage_Crew] UNIQUE ([VoyageId], [CrewMemberId]),
CONSTRAINT [CK_VoyageAssignment_Dates] CHECK ([AssignmentEnd] >= [AssignmentStart]),
CONSTRAINT [FK_VoyageAssignment_Voyage] FOREIGN KEY ([VoyageId]) REFERENCES [dbo].[Voyage] ([VoyageId]),
CONSTRAINT [FK_VoyageAssignment_CrewMember] FOREIGN KEY ([CrewMemberId]) REFERENCES [dbo].[CrewMember] ([CrewMemberId])
);

CREATE TABLE [dbo].[Booking] (
[BookingId] INT IDENTITY(1,1) NOT NULL,
[BookingCode] NVARCHAR(30) NOT NULL,
[CustomerId] INT NOT NULL,
[VoyageId] INT NOT NULL,
[BookingDate] DATETIME2 NOT NULL,
[TotalWeightTons] DECIMAL(12,2) NOT NULL,
[TotalVolumeM3] DECIMAL(12,2) NOT NULL,
[Status] NVARCHAR(20) NOT NULL,
[Notes] NVARCHAR(500) NULL,
CONSTRAINT [PK_Booking] PRIMARY KEY ([BookingId]),
CONSTRAINT [UQ_Booking_BookingCode] UNIQUE ([BookingCode]),
CONSTRAINT [DF_Booking_Status] DEFAULT (N'Pending') FOR [Status],
CONSTRAINT [CK_Booking_TotalWeightTons] CHECK ([TotalWeightTons] > 0),
CONSTRAINT [CK_Booking_TotalVolumeM3] CHECK ([TotalVolumeM3] > 0),
CONSTRAINT [CK_Booking_Status] CHECK ([Status] IN ('Pending', 'Confirmed', 'Loading', 'Shipped', 'Delivered', 'Cancelled')),
CONSTRAINT [FK_Booking_Customer] FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customer] ([UserId]),
CONSTRAINT [FK_Booking_Voyage] FOREIGN KEY ([VoyageId]) REFERENCES [dbo].[Voyage] ([VoyageId])
);

CREATE TABLE [dbo].[Shipment] (
[ShipmentId] INT IDENTITY(1,1) NOT NULL,
[ShipmentCode] NVARCHAR(30) NOT NULL,
[BookingId] INT NOT NULL,
[VoyageId] INT NOT NULL,
[Description] NVARCHAR(300) NULL,
[WeightTons] DECIMAL(12,2) NOT NULL,
[VolumeM3] DECIMAL(12,2) NOT NULL,
[Status] NVARCHAR(20) NOT NULL,
CONSTRAINT [PK_Shipment] PRIMARY KEY ([ShipmentId]),
CONSTRAINT [UQ_Shipment_ShipmentCode] UNIQUE ([ShipmentCode]),
CONSTRAINT [DF_Shipment_Status] DEFAULT (N'Pending') FOR [Status],
CONSTRAINT [CK_Shipment_WeightTons] CHECK ([WeightTons] > 0),
CONSTRAINT [CK_Shipment_VolumeM3] CHECK ([VolumeM3] > 0),
CONSTRAINT [CK_Shipment_Status] CHECK ([Status] IN ('Pending', 'InTransit', 'Delivered', 'Delayed', 'Lost', 'Cancelled')),
CONSTRAINT [FK_Shipment_Booking] FOREIGN KEY ([BookingId]) REFERENCES [dbo].[Booking] ([BookingId]),
CONSTRAINT [FK_Shipment_Voyage] FOREIGN KEY ([VoyageId]) REFERENCES [dbo].[Voyage] ([VoyageId])
);

CREATE TABLE [dbo].[Container] (
[ContainerId] INT IDENTITY(1,1) NOT NULL,
[ContainerCode] NVARCHAR(20) NOT NULL,
[ContainerType] NVARCHAR(30) NOT NULL,
[MaxWeightTons] DECIMAL(10,2) NOT NULL,
[Status] NVARCHAR(20) NOT NULL,
[CurrentShipmentId] INT NULL,
CONSTRAINT [PK_Container] PRIMARY KEY ([ContainerId]),
CONSTRAINT [UQ_Container_ContainerCode] UNIQUE ([ContainerCode]),
CONSTRAINT [DF_Container_Status] DEFAULT (N'Empty') FOR [Status],
CONSTRAINT [CK_Container_MaxWeightTons] CHECK ([MaxWeightTons] > 0),
CONSTRAINT [CK_Container_ContainerType] CHECK ([ContainerType] IN ('20ft Standard', '40ft Standard', '40ft High Cube', 'Reefer', 'Open Top')),
CONSTRAINT [CK_Container_Status] CHECK ([Status] IN ('Empty', 'Loading', 'InTransit', 'AtPort', 'UnderMaintenance')),
CONSTRAINT [FK_Container_Shipment] FOREIGN KEY ([CurrentShipmentId]) REFERENCES [dbo].[Shipment] ([ShipmentId])
);

CREATE TABLE [dbo].[Invoice] (
[InvoiceId] INT IDENTITY(1,1) NOT NULL,
[InvoiceCode] NVARCHAR(30) NOT NULL,
[BookingId] INT NOT NULL,
[IssueDate] DATE NOT NULL,
[DueDate] DATE NOT NULL,
[TotalAmount] DECIMAL(14,2) NOT NULL,
[PaidAmount] DECIMAL(14,2) NOT NULL,
[Currency] NVARCHAR(10) NOT NULL,
[Status] NVARCHAR(20) NOT NULL,
CONSTRAINT [PK_Invoice] PRIMARY KEY ([InvoiceId]),
CONSTRAINT [UQ_Invoice_InvoiceCode] UNIQUE ([InvoiceCode]),
CONSTRAINT [DF_Invoice_PaidAmount] DEFAULT (0) FOR [PaidAmount],
CONSTRAINT [DF_Invoice_Status] DEFAULT (N'Unpaid') FOR [Status],
CONSTRAINT [CK_Invoice_TotalAmount] CHECK ([TotalAmount] > 0),
CONSTRAINT [CK_Invoice_PaidAmount] CHECK ([PaidAmount] >= 0 AND [PaidAmount] <= [TotalAmount]),
CONSTRAINT [CK_Invoice_Dates] CHECK ([DueDate] >= [IssueDate]),
CONSTRAINT [CK_Invoice_Currency] CHECK ([Currency] IN ('EGP', 'USD', 'EUR')),
CONSTRAINT [CK_Invoice_Status] CHECK ([Status] IN ('Unpaid', 'PartiallyPaid', 'FullyPaid', 'Overdue', 'Cancelled')),
CONSTRAINT [FK_Invoice_Booking] FOREIGN KEY ([BookingId]) REFERENCES [dbo].[Booking] ([BookingId])
);

CREATE TABLE [dbo].[Payment] (
[PaymentId] INT IDENTITY(1,1) NOT NULL,
[PaymentCode] NVARCHAR(30) NOT NULL,
[InvoiceId] INT NOT NULL,
[PaymentDate] DATETIME2 NOT NULL,
[Amount] DECIMAL(14,2) NOT NULL,
[Method] NVARCHAR(20) NOT NULL,
[Reference] NVARCHAR(60) NULL,
CONSTRAINT [PK_Payment] PRIMARY KEY ([PaymentId]),
CONSTRAINT [UQ_Payment_PaymentCode] UNIQUE ([PaymentCode]),
CONSTRAINT [CK_Payment_Amount] CHECK ([Amount] > 0),
CONSTRAINT [CK_Payment_Method] CHECK ([Method] IN ('Cash', 'BankTransfer', 'CreditCard', 'Cheque')),
CONSTRAINT [FK_Payment_Invoice] FOREIGN KEY ([InvoiceId]) REFERENCES [dbo].[Invoice] ([InvoiceId])
);

CREATE TABLE [dbo].[Maintenance] (
[MaintenanceId] INT IDENTITY(1,1) NOT NULL,
[VesselId] INT NOT NULL,
[MaintenanceType] NVARCHAR(60) NOT NULL,
[Description] NVARCHAR(500) NOT NULL,
[StartDate] DATE NOT NULL,
[EndDate] DATE NULL,
[Cost] DECIMAL(14,2) NOT NULL,
[Status] NVARCHAR(20) NOT NULL,
CONSTRAINT [PK_Maintenance] PRIMARY KEY ([MaintenanceId]),
CONSTRAINT [DF_Maintenance_Status] DEFAULT (N'Scheduled') FOR [Status],
CONSTRAINT [CK_Maintenance_Cost] CHECK ([Cost] >= 0),
CONSTRAINT [CK_Maintenance_Dates] CHECK ([EndDate] IS NULL OR [EndDate] >= [StartDate]),
CONSTRAINT [CK_Maintenance_MaintenanceType] CHECK ([MaintenanceType] IN ('Engine', 'Hull', 'Electrical', 'Safety', 'Docking', 'Other')),
CONSTRAINT [CK_Maintenance_Status] CHECK ([Status] IN ('Scheduled', 'InProgress', 'Completed', 'Cancelled')),
CONSTRAINT [FK_Maintenance_Vessel] FOREIGN KEY ([VesselId]) REFERENCES [dbo].[Vessel] ([VesselId])
);

CREATE TABLE [dbo].[VesselCertificate] (
[VesselCertificateId] INT IDENTITY(1,1) NOT NULL,
[VesselId] INT NOT NULL,
[CertificateName] NVARCHAR(100) NOT NULL,
[CertificateCode] NVARCHAR(40) NOT NULL,
[IssuingAuthority] NVARCHAR(100) NOT NULL,
[IssueDate] DATE NOT NULL,
[ExpiryDate] DATE NOT NULL,
CONSTRAINT [PK_VesselCertificate] PRIMARY KEY ([VesselCertificateId]),
CONSTRAINT [UQ_VesselCertificate_Code] UNIQUE ([CertificateCode]),
CONSTRAINT [CK_VesselCertificate_Dates] CHECK ([ExpiryDate] > [IssueDate]),
CONSTRAINT [FK_VesselCertificate_Vessel] FOREIGN KEY ([VesselId]) REFERENCES [dbo].[Vessel] ([VesselId])
);

CREATE TABLE [dbo].[CargoClaim] (
[CargoClaimId] INT IDENTITY(1,1) NOT NULL,
[ClaimCode] NVARCHAR(30) NOT NULL,
[ShipmentId] INT NOT NULL,
[ClaimDate] DATE NOT NULL,
[ClaimAmount] DECIMAL(14,2) NOT NULL,
[Description] NVARCHAR(500) NOT NULL,
[Status] NVARCHAR(20) NOT NULL,
[ResolutionDate] DATE NULL,
CONSTRAINT [PK_CargoClaim] PRIMARY KEY ([CargoClaimId]),
CONSTRAINT [UQ_CargoClaim_ClaimCode] UNIQUE ([ClaimCode]),
CONSTRAINT [DF_CargoClaim_Status] DEFAULT (N'Submitted') FOR [Status],
CONSTRAINT [CK_CargoClaim_ClaimAmount] CHECK ([ClaimAmount] > 0),
CONSTRAINT [CK_CargoClaim_Status] CHECK ([Status] IN ('Submitted', 'UnderReview', 'Approved', 'Rejected', 'Settled')),
CONSTRAINT [CK_CargoClaim_ResolutionDate] CHECK ([ResolutionDate] IS NULL OR [ResolutionDate] >= [ClaimDate]),
CONSTRAINT [FK_CargoClaim_Shipment] FOREIGN KEY ([ShipmentId]) REFERENCES [dbo].[Shipment] ([ShipmentId])
);

CREATE TABLE [dbo].[Incident] (
[IncidentId] INT IDENTITY(1,1) NOT NULL,
[IncidentCode] NVARCHAR(30) NOT NULL,
[VesselId] INT NOT NULL,
[VoyageId] INT NULL,
[IncidentDate] DATETIME2 NOT NULL,
[IncidentType] NVARCHAR(60) NOT NULL,
[Severity] NVARCHAR(20) NOT NULL,
[Description] NVARCHAR(500) NOT NULL,
[IsResolved] BIT NOT NULL,
CONSTRAINT [PK_Incident] PRIMARY KEY ([IncidentId]),
CONSTRAINT [UQ_Incident_IncidentCode] UNIQUE ([IncidentCode]),
CONSTRAINT [DF_Incident_IsResolved] DEFAULT (0) FOR [IsResolved],
CONSTRAINT [CK_Incident_IncidentType] CHECK ([IncidentType] IN ('Collision', 'Fire', 'Mechanical', 'Weather', 'Security', 'Other')),
CONSTRAINT [CK_Incident_Severity] CHECK ([Severity] IN ('Low', 'Medium', 'High', 'Critical')),
CONSTRAINT [CK_Incident_IsResolved] CHECK ([IsResolved] IN (0, 1)),
CONSTRAINT [FK_Incident_Vessel] FOREIGN KEY ([VesselId]) REFERENCES [dbo].[Vessel] ([VesselId]),
CONSTRAINT [FK_Incident_Voyage] FOREIGN KEY ([VoyageId]) REFERENCES [dbo].[Voyage] ([VoyageId])
);

CREATE TABLE [dbo].[WorkHour] (
[WorkHourId] INT IDENTITY(1,1) NOT NULL,
[CrewMemberId] INT NOT NULL,
[WorkDate] DATE NOT NULL,
[HoursWorked] DECIMAL(4,2) NOT NULL,
[TaskDescription] NVARCHAR(300) NULL,
CONSTRAINT [PK_WorkHour] PRIMARY KEY ([WorkHourId]),
CONSTRAINT [UQ_WorkHour_CrewMember_WorkDate] UNIQUE ([CrewMemberId], [WorkDate]),
CONSTRAINT [CK_WorkHour_HoursWorked] CHECK ([HoursWorked] > 0 AND [HoursWorked] <= 24),
CONSTRAINT [FK_WorkHour_CrewMember] FOREIGN KEY ([CrewMemberId]) REFERENCES [dbo].[CrewMember] ([CrewMemberId])
);
