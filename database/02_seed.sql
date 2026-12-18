SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
BEGIN TRY
DELETE FROM [dbo].[WorkHour];
DELETE FROM [dbo].[Incident];
DELETE FROM [dbo].[CargoClaim];
DELETE FROM [dbo].[VesselCertificate];
DELETE FROM [dbo].[Maintenance];
DELETE FROM [dbo].[Payment];
DELETE FROM [dbo].[Invoice];
DELETE FROM [dbo].[Container];
DELETE FROM [dbo].[Shipment];
DELETE FROM [dbo].[Booking];
DELETE FROM [dbo].[VoyageAssignment];
DELETE FROM [dbo].[CrewCertification];
DELETE FROM [dbo].[CrewManager];
DELETE FROM [dbo].[PortAgent];
DELETE FROM [dbo].[Customer];
DELETE FROM [dbo].[Admin];
DELETE FROM [dbo].[Voyage];
DELETE FROM [dbo].[CrewMember];
DELETE FROM [dbo].[RouteStop];
DELETE FROM [dbo].[Route];
DELETE FROM [dbo].[Vessel];
DELETE FROM [dbo].[Port];
DELETE FROM [dbo].[VesselType];
DELETE FROM [dbo].[User];
SET IDENTITY_INSERT [dbo].[User] ON;
INSERT INTO [dbo].[User] ([UserId], [UserName], [Email], [PasswordHash], [FullName], [PhoneNumber], [IsActive], [MustChangePassword], [CreatedAt]) VALUES
(1, N'customer01', N'customer01@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Nile Delta Trading', N'01110137137', 1, 0, '2025-01-03T09:30:00'),
(2, N'customer02', N'customer02@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Suez Logistics Group', N'01210274274', 1, 0, '2025-01-04T09:30:00'),
(3, N'customer03', N'customer03@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Delta Agro Export', N'01510411411', 1, 0, '2025-01-05T09:30:00'),
(4, N'customer04', N'customer04@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Red Sea Freight Co.', N'01010548548', 1, 0, '2025-01-06T09:30:00'),
(5, N'customer05', N'customer05@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Cairo Marine Supplies', N'01110685685', 1, 0, '2025-01-07T09:30:00'),
(6, N'customer06', N'customer06@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Alexandria Textiles', N'01210822822', 1, 0, '2025-01-08T09:30:00'),
(7, N'customer07', N'customer07@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Giza Pharma Exports', N'01510959959', 1, 0, '2025-01-09T09:30:00'),
(8, N'customer08', N'customer08@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Port Said Electronics', N'01011097096', 1, 0, '2025-01-10T09:30:00'),
(9, N'customer09', N'customer09@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Heliopolis Foods', N'01111234233', 1, 0, '2025-01-11T09:30:00'),
(10, N'customer10', N'customer10@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Memphis Metals', N'01211371370', 1, 0, '2025-01-12T09:30:00');
INSERT INTO [dbo].[User] ([UserId], [UserName], [Email], [PasswordHash], [FullName], [PhoneNumber], [IsActive], [MustChangePassword], [CreatedAt]) VALUES
(11, N'customer11', N'customer11@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Luxor Handicrafts', N'01511508507', 1, 0, '2025-01-13T09:30:00'),
(12, N'customer12', N'customer12@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Aswan Cotton Co.', N'01011645644', 1, 0, '2025-01-14T09:30:00'),
(13, N'customer13', N'customer13@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Tanta Agri Foods', N'01111782781', 1, 0, '2025-01-15T09:30:00'),
(14, N'customer14', N'customer14@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Mansoura Dairy', N'01211919918', 1, 0, '2025-01-16T09:30:00'),
(15, N'customer15', N'customer15@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Zagazig Poultry', N'01512057055', 1, 0, '2025-01-17T09:30:00'),
(16, N'customer16', N'customer16@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Ismailia Chemicals', N'01012194192', 1, 0, '2025-01-18T09:30:00'),
(17, N'customer17', N'customer17@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Damietta Furniture', N'01112331329', 1, 0, '2025-01-19T09:30:00'),
(18, N'customer18', N'customer18@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Arish Timber', N'01212468466', 1, 0, '2025-01-20T09:30:00'),
(19, N'customer19', N'customer19@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Faiyum Ceramics', N'01512605603', 1, 0, '2025-01-21T09:30:00'),
(20, N'customer20', N'customer20@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Banha Plastics', N'01012742740', 1, 0, '2025-01-02T09:30:00');
INSERT INTO [dbo].[User] ([UserId], [UserName], [Email], [PasswordHash], [FullName], [PhoneNumber], [IsActive], [MustChangePassword], [CreatedAt]) VALUES
(21, N'customer21', N'customer21@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Shubra Trading', N'01112879877', 1, 0, '2025-01-03T09:30:00'),
(22, N'customer22', N'customer22@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Maadi Imports', N'01213017014', 1, 0, '2025-01-04T09:30:00'),
(23, N'customer23', N'customer23@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Nasr City Motors', N'01513154151', 1, 0, '2025-01-05T09:30:00'),
(24, N'customer24', N'customer24@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'October Steel', N'01013291288', 1, 0, '2025-01-06T09:30:00'),
(25, N'customer25', N'customer25@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Badr Logistics', N'01113428425', 1, 0, '2025-01-07T09:30:00'),
(26, N'customer26', N'customer26@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Zayed Medical', N'01213565562', 1, 0, '2025-01-08T09:30:00'),
(27, N'customer27', N'customer27@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Sphinx Packaging', N'01513702699', 1, 0, '2025-01-09T09:30:00'),
(28, N'customer28', N'customer28@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Horus Glass', N'01013839836', 1, 0, '2025-01-10T09:30:00'),
(29, N'customer29', N'customer29@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Anubis Minerals', N'01113976973', 1, 0, '2025-01-11T09:30:00'),
(30, N'customer30', N'customer30@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Lotus Shipping Supplies', N'01214114110', 1, 0, '2025-01-12T09:30:00');
INSERT INTO [dbo].[User] ([UserId], [UserName], [Email], [PasswordHash], [FullName], [PhoneNumber], [IsActive], [MustChangePassword], [CreatedAt]) VALUES
(31, N'customer31', N'customer31@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Papyrus Papers', N'01514251247', 1, 0, '2025-01-13T09:30:00'),
(32, N'customer32', N'customer32@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Cleopatra Cosmetics', N'01014388384', 1, 0, '2025-01-14T09:30:00'),
(33, N'customer33', N'customer33@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Nefertiti Textiles', N'01114525521', 1, 0, '2025-01-15T09:30:00'),
(34, N'customer34', N'customer34@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Ramses Engineering', N'01214662658', 1, 0, '2025-01-16T09:30:00'),
(35, N'customer35', N'customer35@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Thoth Software', N'01514799795', 1, 0, '2025-01-17T09:30:00'),
(36, N'customer36', N'customer36@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Bastet Leather', N'01014936932', 1, 0, '2025-01-18T09:30:00'),
(37, N'customer37', N'customer37@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Sobek Fisheries', N'01115074069', 1, 0, '2025-01-19T09:30:00'),
(38, N'customer38', N'customer38@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Ptah Ceramics', N'01215211206', 1, 0, '2025-01-20T09:30:00'),
(39, N'customer39', N'customer39@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Osiris Renewables', N'01515348343', 1, 0, '2025-01-21T09:30:00'),
(40, N'customer40', N'customer40@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Maat Consulting', N'01015485480', 1, 0, '2025-01-02T09:30:00');
INSERT INTO [dbo].[User] ([UserId], [UserName], [Email], [PasswordHash], [FullName], [PhoneNumber], [IsActive], [MustChangePassword], [CreatedAt]) VALUES
(41, N'agent01', N'agent01@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Port Agent 1', N'01120007919', 1, 0, '2025-01-05T10:07:00'),
(42, N'agent02', N'agent02@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Port Agent 2', N'01120015838', 1, 0, '2025-01-05T10:14:00'),
(43, N'agent03', N'agent03@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Port Agent 3', N'01120023757', 1, 0, '2025-01-05T10:21:00'),
(44, N'agent04', N'agent04@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Port Agent 4', N'01120031676', 1, 0, '2025-01-05T10:28:00'),
(45, N'agent05', N'agent05@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Port Agent 5', N'01120039595', 1, 0, '2025-01-05T10:35:00'),
(46, N'agent06', N'agent06@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Port Agent 6', N'01120047514', 1, 0, '2025-01-05T10:42:00'),
(47, N'crewmanager01', N'crewmanager01@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Crew Manager 1', N'01230006151', 1, 0, '2025-01-06T11:09:00'),
(48, N'crewmanager02', N'crewmanager02@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Crew Manager 2', N'01230012302', 1, 0, '2025-01-06T11:18:00'),
(49, N'crewmanager03', N'crewmanager03@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Crew Manager 3', N'01230018453', 1, 0, '2025-01-06T11:27:00'),
(50, N'crewmanager04', N'crewmanager04@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Crew Manager 4', N'01230024604', 1, 0, '2025-01-06T11:36:00');
INSERT INTO [dbo].[User] ([UserId], [UserName], [Email], [PasswordHash], [FullName], [PhoneNumber], [IsActive], [MustChangePassword], [CreatedAt]) VALUES
(51, N'crewmanager05', N'crewmanager05@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Crew Manager 5', N'01230030755', 1, 0, '2025-01-06T11:45:00'),
(51, N'admin01', N'admin01@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'System Administrator', N'01010000001', 1, 0, '2025-01-02T08:00:00'),
(52, N'admin02', N'admin02@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Operations Director', N'01010000002', 1, 0, '2025-01-03T08:15:00'),
(53, N'admin03', N'admin03@example.com', N'$2a$10$21Az31jo918diw3kfgp9n.DuBZp25YyuajuDqUj.EJiibpDIKEyFu', N'Compliance Manager', N'01010000003', 1, 1, '2026-12-01T08:30:00');
SET IDENTITY_INSERT [dbo].[User] OFF;
SET IDENTITY_INSERT [dbo].[VesselType] ON;
INSERT INTO [dbo].[VesselType] ([VesselTypeId], [Name]) VALUES
(1, N'Container Ship'),
(2, N'Bulk Carrier'),
(3, N'Tanker'),
(4, N'Ro-Ro'),
(5, N'General Cargo'),
(6, N'Reefer Vessel');
SET IDENTITY_INSERT [dbo].[VesselType] OFF;
SET IDENTITY_INSERT [dbo].[Port] ON;
INSERT INTO [dbo].[Port] ([PortId], [Name], [City], [Country], [Code]) VALUES
(1, N'Alexandria', N'Alexandria', N'Egypt', N'EGALY'),
(2, N'Port Said', N'Port Said', N'Egypt', N'EGPSD'),
(3, N'Damietta', N'Damietta', N'Egypt', N'EGDAM'),
(4, N'Suez', N'Suez', N'Egypt', N'EGSUZ'),
(5, N'Aqaba', N'Aqaba', N'Jordan', N'JOAQJ'),
(6, N'Jeddah', N'Jeddah', N'Saudi Arabia', N'SAJED'),
(7, N'Piraeus', N'Athens', N'Greece', N'GRPIR'),
(8, N'Rotterdam', N'Rotterdam', N'Netherlands', N'NLRTM'),
(9, N'Hamburg', N'Hamburg', N'Germany', N'DEHAM'),
(10, N'Singapore', N'Singapore', N'Singapore', N'SGSIN');
INSERT INTO [dbo].[Port] ([PortId], [Name], [City], [Country], [Code]) VALUES
(11, N'Dubai', N'Dubai', N'United Arab Emirates', N'AEDXB'),
(12, N'Mersin', N'Mersin', N'Turkey', N'TRMER'),
(13, N'Limassol', N'Limassol', N'Cyprus', N'CYLMS'),
(14, N'Izmir', N'Izmir', N'Turkey', N'TRIZM'),
(15, N'Abu Dhabi', N'Abu Dhabi', N'United Arab Emirates', N'AEAUH'),
(16, N'Barcelona', N'Barcelona', N'Spain', N'ESBCN');
SET IDENTITY_INSERT [dbo].[Port] OFF;
SET IDENTITY_INSERT [dbo].[Vessel] ON;
INSERT INTO [dbo].[Vessel] ([VesselId], [Name], [IMOCode], [VesselTypeId], [CapacityTons], [CapacityVolumeM3], [BuildYear], [Status], [HomePortId]) VALUES
(1, N'MV Northern Star', N'IMO 9078237', 1, 42500.00, 68850.00, 2008, N'Active', 8),
(2, N'MV Cedar Point', N'IMO 9078374', 5, 18200.00, 29484.00, 2001, N'Active', 1),
(3, N'MV Harbor Light', N'IMO 9078511', 1, 38750.00, 62775.00, 2002, N'Active', 2),
(4, N'MV Delta Queen', N'IMO 9078648', 2, 51300.00, 83106.00, 2003, N'Active', 3),
(5, N'MV Red Sea Pioneer', N'IMO 9078785', 3, 47800.00, 77436.00, 2004, N'Active', 4),
(6, N'MV Nile Breeze', N'IMO 9078922', 5, 16400.00, 26568.00, 2001, N'Active', 1),
(7, N'MV Suez Mariner', N'IMO 9079059', 1, 44200.00, 71604.00, 2002, N'Active', 2),
(8, N'MV Aegean Spirit', N'IMO 9079196', 4, 21600.00, 34992.00, 2007, N'Active', 7),
(9, N'MV Baltic Crown', N'IMO 9079333', 2, 55900.00, 90558.00, 2009, N'Active', 9),
(10, N'MV Pacific Dawn', N'IMO 9079470', 1, 49300.00, 79866.00, 2010, N'UnderMaintenance', 10);
INSERT INTO [dbo].[Vessel] ([VesselId], [Name], [IMOCode], [VesselTypeId], [CapacityTons], [CapacityVolumeM3], [BuildYear], [Status], [HomePortId]) VALUES
(11, N'MV Coral Bridge', N'IMO 9079607', 6, 12750.00, 20655.00, 2006, N'Active', 6),
(12, N'MV Atlas Carrier', N'IMO 9079744', 3, 53400.00, 86508.00, 2011, N'Active', 11),
(13, N'MV Orion Falcon', N'IMO 9079881', 1, 40100.00, 64962.00, 2008, N'Active', 8),
(14, N'MV Stella Voyager', N'IMO 9080018', 4, 23800.00, 38556.00, 2012, N'UnderMaintenance', 12),
(15, N'MV Kestrel Bay', N'IMO 9080155', 5, 14900.00, 24138.00, 2013, N'Retired', 13),
(16, N'MV Delta Feeder', N'IMO 9080292', 1, 2500.00, 4050.00, 2001, N'Active', 1);
SET IDENTITY_INSERT [dbo].[Vessel] OFF;
SET IDENTITY_INSERT [dbo].[Route] ON;
INSERT INTO [dbo].[Route] ([RouteId], [Name], [OriginPortId], [DestinationPortId], [DistanceNauticalMiles], [EstimatedDurationHours], [IsActive]) VALUES
(1, N'Northern Europe Express', 1, 8, 3200.00, 340, 1),
(2, N'Eastern Mediterranean Loop', 3, 7, 980.00, 120, 1),
(3, N'Red Sea Shuttle', 4, 11, 1350.00, 160, 1),
(4, N'Gulf Singapore Line', 11, 10, 3400.00, 380, 1),
(5, N'Levant Feeder', 1, 12, 620.00, 80, 1),
(6, N'North Africa Bridge', 1, 8, 2100.00, 240, 1),
(7, N'Suez Canal Transit', 2, 6, 1250.00, 150, 1),
(8, N'Aegean Courier', 7, 5, 1100.00, 130, 1),
(9, N'Hamburg Return', 9, 7, 2200.00, 250, 1),
(10, N'Singapore Straits', 10, 5, 4600.00, 500, 1);
SET IDENTITY_INSERT [dbo].[Route] OFF;
SET IDENTITY_INSERT [dbo].[RouteStop] ON;
INSERT INTO [dbo].[RouteStop] ([RouteStopId], [RouteId], [PortId], [StopOrder]) VALUES
(1, 1, 1, 1),
(2, 1, 7, 2),
(3, 1, 8, 3),
(4, 1, 9, 4),
(5, 2, 3, 1),
(6, 2, 12, 2),
(7, 2, 14, 3),
(8, 2, 7, 4),
(9, 3, 4, 1),
(10, 3, 6, 2);
INSERT INTO [dbo].[RouteStop] ([RouteStopId], [RouteId], [PortId], [StopOrder]) VALUES
(11, 3, 11, 3),
(12, 4, 11, 1),
(13, 4, 15, 2),
(14, 4, 10, 3),
(15, 5, 1, 1),
(16, 5, 13, 2),
(17, 5, 12, 3),
(18, 6, 1, 1),
(19, 6, 16, 2),
(20, 6, 8, 3);
INSERT INTO [dbo].[RouteStop] ([RouteStopId], [RouteId], [PortId], [StopOrder]) VALUES
(21, 7, 2, 1),
(22, 7, 4, 2),
(23, 7, 6, 3),
(24, 8, 7, 1),
(25, 8, 14, 2),
(26, 8, 12, 3),
(27, 8, 5, 4),
(28, 9, 9, 1),
(29, 9, 8, 2),
(30, 9, 7, 3);
INSERT INTO [dbo].[RouteStop] ([RouteStopId], [RouteId], [PortId], [StopOrder]) VALUES
(31, 10, 10, 1),
(32, 10, 11, 2),
(33, 10, 5, 3);
SET IDENTITY_INSERT [dbo].[RouteStop] OFF;
SET IDENTITY_INSERT [dbo].[CrewMember] ON;
INSERT INTO [dbo].[CrewMember] ([CrewMemberId], [FullName], [Nationality], [Position], [HireDate], [PhoneNumber], [Status]) VALUES
(1, N'Mohamed Hassan', N'Egyptian', N'Captain', '2025-01-05', N'01010000000', N'Active'),
(2, N'Ahmed Mostafa', N'Filipino', N'Chief Officer', '2025-01-10', N'01110137137', N'Active'),
(3, N'Sara Ibrahim', N'Greek', N'Second Officer', '2025-01-15', N'01210274274', N'Active'),
(4, N'Mona Adel', N'Indian', N'Bosun', '2025-01-20', N'01510411411', N'Active'),
(5, N'Khaled Farouk', N'Ukrainian', N'Able Seaman', '2025-01-25', N'01010548548', N'Active'),
(6, N'Youssef Samir', N'Indonesian', N'Ordinary Seaman', '2025-01-30', N'01110685685', N'Active'),
(7, N'Hana Mahmoud', N'British', N'Chief Engineer', '2025-02-04', N'01210822822', N'Active'),
(8, N'Omar Khaled', N'Dutch', N'Second Engineer', '2025-02-09', N'01510959959', N'Active'),
(9, N'Fatma Ali', N'German', N'Electrician', '2025-02-14', N'01011097096', N'Active'),
(10, N'Mahmoud Said', N'Turkish', N'Cook', '2025-02-19', N'01111234233', N'Active');
INSERT INTO [dbo].[CrewMember] ([CrewMemberId], [FullName], [Nationality], [Position], [HireDate], [PhoneNumber], [Status]) VALUES
(11, N'Dina Rashad', N'Egyptian', N'Captain', '2025-02-24', N'01211371370', N'Active'),
(12, N'Amr Shaker', N'Filipino', N'Chief Officer', '2025-03-01', N'01511508507', N'Active'),
(13, N'Heba Wagdy', N'Greek', N'Second Officer', '2025-03-06', N'01011645644', N'Active'),
(14, N'Tarek Aziz', N'Indian', N'Bosun', '2025-03-11', N'01111782781', N'Active'),
(15, N'Rania Fathy', N'Ukrainian', N'Able Seaman', '2025-03-16', N'01211919918', N'Active'),
(16, N'Mostafa Gaber', N'Indonesian', N'Ordinary Seaman', '2025-03-21', N'01512057055', N'Active'),
(17, N'Aya Hamdy', N'British', N'Chief Engineer', '2025-03-26', N'01012194192', N'Active'),
(18, N'Karim Nabil', N'Dutch', N'Second Engineer', '2025-03-31', N'01112331329', N'OnLeave'),
(19, N'Nour Sherif', N'German', N'Electrician', '2025-04-05', N'01212468466', N'Active'),
(20, N'Salma Zaki', N'Turkish', N'Cook', '2025-04-10', N'01512605603', N'Active');
INSERT INTO [dbo].[CrewMember] ([CrewMemberId], [FullName], [Nationality], [Position], [HireDate], [PhoneNumber], [Status]) VALUES
(21, N'John Carter', N'Egyptian', N'Captain', '2025-04-15', N'01012742740', N'Active'),
(22, N'Elena Petrova', N'Filipino', N'Chief Officer', '2025-04-20', N'01112879877', N'Active'),
(23, N'Maria Santos', N'Greek', N'Second Officer', '2025-04-25', N'01213017014', N'Active'),
(24, N'Nikos Papadakis', N'Indian', N'Bosun', '2025-04-30', N'01513154151', N'Active'),
(25, N'Sofia Rossi', N'Ukrainian', N'Able Seaman', '2025-05-05', N'01013291288', N'Inactive'),
(26, N'Lars Jensen', N'Indonesian', N'Ordinary Seaman', '2025-05-10', N'01113428425', N'Active'),
(27, N'Chen Wei', N'British', N'Chief Engineer', '2025-05-15', N'01213565562', N'Active'),
(28, N'Rajesh Kumar', N'Dutch', N'Second Engineer', '2025-05-20', N'01513702699', N'Active'),
(29, N'Yuki Tanaka', N'German', N'Electrician', '2025-05-25', N'01013839836', N'Active'),
(30, N'Pavel Novak', N'Turkish', N'Cook', '2025-05-30', N'01113976973', N'Active');
INSERT INTO [dbo].[CrewMember] ([CrewMemberId], [FullName], [Nationality], [Position], [HireDate], [PhoneNumber], [Status]) VALUES
(31, N'Ingrid Larsen', N'Egyptian', N'Captain', '2025-06-04', N'01214114110', N'Active'),
(32, N'Carlos Mendes', N'Filipino', N'Chief Officer', '2025-06-09', N'01514251247', N'Active'),
(33, N'Anna Kowalska', N'Greek', N'Second Officer', '2025-06-14', N'01014388384', N'Active'),
(34, N'Farid Haddad', N'Indian', N'Bosun', '2026-01-05', N'01114525521', N'OnLeave'),
(35, N'Layla Mansour', N'Ukrainian', N'Able Seaman', '2026-01-15', N'01214662658', N'Active'),
(36, N'Peter Novotny', N'Indonesian', N'Ordinary Seaman', '2026-01-25', N'01514799795', N'Active'),
(37, N'Laila Sadek', N'British', N'Chief Engineer', '2026-02-04', N'01014936932', N'Active'),
(38, N'Hassan Attia', N'Dutch', N'Second Engineer', '2026-02-14', N'01115074069', N'Active'),
(39, N'Nadia Saleh', N'German', N'Electrician', '2026-02-24', N'01215211206', N'Active'),
(40, N'Sameh Younis', N'Turkish', N'Cook', '2026-03-06', N'01515348343', N'Active');
INSERT INTO [dbo].[CrewMember] ([CrewMemberId], [FullName], [Nationality], [Position], [HireDate], [PhoneNumber], [Status]) VALUES
(41, N'Ghada Shawky', N'Egyptian', N'Captain', '2026-03-16', N'01015485480', N'Active'),
(42, N'Wael Gomaa', N'Filipino', N'Chief Officer', '2026-03-26', N'01115622617', N'Inactive'),
(43, N'Rasha Mansy', N'Greek', N'Second Officer', '2026-04-05', N'01215759754', N'Active'),
(44, N'Ibrahim Abdelrahman', N'Indian', N'Bosun', '2026-04-15', N'01515896891', N'Active'),
(45, N'Dalia Saber', N'Ukrainian', N'Able Seaman', '2026-04-25', N'01016034028', N'Active'),
(46, N'Sherif Ezzat', N'Indonesian', N'Ordinary Seaman', '2026-05-05', N'01116171165', N'Active'),
(47, N'Mai Fawzy', N'British', N'Chief Engineer', '2026-05-15', N'01216308302', N'OnLeave'),
(48, N'Hesham Dawoud', N'Dutch', N'Second Engineer', '2026-05-25', N'01516445439', N'Active'),
(49, N'Reem Ashraf', N'German', N'Electrician', '2026-06-04', N'01016582576', N'Active'),
(50, N'Ayman Badr', N'Turkish', N'Cook', '2026-06-14', N'01116719713', N'Active');
SET IDENTITY_INSERT [dbo].[CrewMember] OFF;
SET IDENTITY_INSERT [dbo].[Voyage] ON;
INSERT INTO [dbo].[Voyage] ([VoyageId], [VoyageCode], [RouteId], [VesselId], [DepartureDate], [ArrivalDate], [Status]) VALUES
(1, N'VG-2025-0001', 1, 1, '2025-02-13T08:00:00', '2025-02-26T16:00:00', N'Completed'),
(2, N'VG-2026-0001', 2, 1, '2026-02-13T08:00:00', '2026-02-26T16:00:00', N'Completed'),
(3, N'VG-2026-0002', 3, 1, '2026-11-16T08:00:00', '2026-11-25T16:00:00', N'Cancelled'),
(4, N'VG-2026-0003', 4, 1, '2026-12-08T08:00:00', '2026-12-23T16:00:00', N'InTransit'),
(5, N'VG-2025-0002', 2, 2, '2025-02-16T08:00:00', '2025-03-02T16:00:00', N'Completed'),
(6, N'VG-2026-0004', 3, 2, '2026-02-16T08:00:00', '2026-03-02T16:00:00', N'Completed'),
(7, N'VG-2026-0005', 4, 2, '2026-11-17T08:00:00', '2026-11-27T16:00:00', N'Cancelled'),
(8, N'VG-2026-0006', 5, 2, '2026-12-10T08:00:00', '2026-12-25T16:00:00', N'InTransit'),
(9, N'VG-2025-0003', 3, 3, '2025-02-19T08:00:00', '2025-03-06T16:00:00', N'Completed'),
(10, N'VG-2026-0007', 4, 3, '2026-02-19T08:00:00', '2026-03-06T16:00:00', N'Completed');
INSERT INTO [dbo].[Voyage] ([VoyageId], [VoyageCode], [RouteId], [VesselId], [DepartureDate], [ArrivalDate], [Status]) VALUES
(11, N'VG-2026-0008', 5, 3, '2026-11-18T08:00:00', '2026-11-29T16:00:00', N'Cancelled'),
(12, N'VG-2026-0009', 6, 3, '2026-12-12T08:00:00', '2026-12-26T16:00:00', N'InTransit'),
(13, N'VG-2025-0004', 4, 4, '2025-02-22T08:00:00', '2025-03-10T16:00:00', N'Completed'),
(14, N'VG-2026-0010', 5, 4, '2026-02-22T08:00:00', '2026-03-10T16:00:00', N'Completed'),
(15, N'VG-2026-0011', 6, 4, '2026-11-19T08:00:00', '2026-12-01T16:00:00', N'Cancelled'),
(16, N'VG-2026-0012', 7, 4, '2026-12-08T08:00:00', '2026-12-24T16:00:00', N'InTransit'),
(17, N'VG-2025-0005', 5, 5, '2025-02-25T08:00:00', '2025-03-09T16:00:00', N'Completed'),
(18, N'VG-2026-0013', 6, 5, '2026-02-25T08:00:00', '2026-03-09T16:00:00', N'Completed'),
(19, N'VG-2026-0014', 7, 5, '2026-11-20T08:00:00', '2026-11-28T16:00:00', N'Cancelled'),
(20, N'VG-2026-0015', 8, 5, '2026-12-19T08:00:00', '2026-12-27T16:00:00', N'Loading');
INSERT INTO [dbo].[Voyage] ([VoyageId], [VoyageCode], [RouteId], [VesselId], [DepartureDate], [ArrivalDate], [Status]) VALUES
(21, N'VG-2025-0006', 6, 6, '2025-02-28T08:00:00', '2025-03-13T16:00:00', N'Completed'),
(22, N'VG-2026-0016', 7, 6, '2026-02-28T08:00:00', '2026-03-13T16:00:00', N'Completed'),
(23, N'VG-2026-0017', 8, 6, '2026-11-15T08:00:00', '2026-11-24T16:00:00', N'Cancelled'),
(24, N'VG-2026-0018', 9, 6, '2026-12-20T08:00:00', '2026-12-29T16:00:00', N'Loading'),
(25, N'VG-2025-0007', 7, 7, '2025-03-03T08:00:00', '2025-03-17T16:00:00', N'Completed'),
(26, N'VG-2026-0019', 8, 7, '2026-03-03T08:00:00', '2026-03-17T16:00:00', N'Completed'),
(27, N'VG-2026-0020', 9, 7, '2026-12-01T08:00:00', '2026-12-18T16:00:00', N'Delayed'),
(28, N'VG-2026-0021', 10, 7, '2026-12-22T08:00:00', '2026-12-28T16:00:00', N'Scheduled'),
(29, N'VG-2025-0008', 8, 8, '2025-03-06T08:00:00', '2025-03-21T16:00:00', N'Completed'),
(30, N'VG-2026-0022', 9, 8, '2026-03-06T08:00:00', '2026-03-21T16:00:00', N'Completed');
INSERT INTO [dbo].[Voyage] ([VoyageId], [VoyageCode], [RouteId], [VesselId], [DepartureDate], [ArrivalDate], [Status]) VALUES
(31, N'VG-2026-0023', 10, 8, '2026-12-02T08:00:00', '2026-12-18T16:00:00', N'Delayed'),
(32, N'VG-2026-0024', 1, 8, '2026-12-22T08:00:00', '2026-12-29T16:00:00', N'Scheduled'),
(33, N'VG-2025-0009', 9, 9, '2025-03-09T08:00:00', '2025-03-25T16:00:00', N'Completed'),
(34, N'VG-2026-0025', 10, 9, '2026-03-09T08:00:00', '2026-03-25T16:00:00', N'Completed'),
(35, N'VG-2026-0026', 1, 9, '2026-12-03T08:00:00', '2026-12-20T16:00:00', N'Delayed'),
(36, N'VG-2026-0027', 2, 9, '2026-12-23T08:00:00', '2026-12-29T16:00:00', N'Scheduled'),
(37, N'VG-2025-0010', 10, 10, '2025-03-12T08:00:00', '2025-03-24T16:00:00', N'Completed'),
(38, N'VG-2026-0028', 1, 10, '2026-03-12T08:00:00', '2026-03-24T16:00:00', N'Completed'),
(39, N'VG-2026-0029', 2, 10, '2026-12-01T08:00:00', '2026-12-17T16:00:00', N'Delayed'),
(40, N'VG-2026-0030', 3, 10, '2026-12-22T08:00:00', '2026-12-30T16:00:00', N'Scheduled');
INSERT INTO [dbo].[Voyage] ([VoyageId], [VoyageCode], [RouteId], [VesselId], [DepartureDate], [ArrivalDate], [Status]) VALUES
(41, N'VG-2025-0011', 1, 11, '2025-03-15T08:00:00', '2025-03-28T16:00:00', N'Completed'),
(42, N'VG-2026-0031', 2, 11, '2026-03-15T08:00:00', '2026-03-28T16:00:00', N'Completed'),
(43, N'VG-2026-0032', 3, 11, '2026-12-02T08:00:00', '2026-12-19T16:00:00', N'Delayed'),
(44, N'VG-2026-0033', 4, 11, '2026-12-23T08:00:00', '2026-12-30T16:00:00', N'Scheduled'),
(45, N'VG-2025-0012', 2, 12, '2025-03-18T08:00:00', '2025-04-01T16:00:00', N'Completed'),
(46, N'VG-2026-0034', 3, 12, '2026-03-18T08:00:00', '2026-04-01T16:00:00', N'Completed'),
(47, N'VG-2026-0035', 4, 12, '2026-12-03T08:00:00', '2026-12-19T16:00:00', N'Delayed'),
(48, N'VG-2026-0036', 5, 12, '2026-12-22T08:00:00', '2026-12-27T16:00:00', N'Scheduled'),
(49, N'VG-2025-0013', 3, 13, '2025-03-21T08:00:00', '2025-04-05T16:00:00', N'Completed'),
(50, N'VG-2026-0037', 4, 13, '2026-03-21T08:00:00', '2026-04-05T16:00:00', N'Completed');
INSERT INTO [dbo].[Voyage] ([VoyageId], [VoyageCode], [RouteId], [VesselId], [DepartureDate], [ArrivalDate], [Status]) VALUES
(51, N'VG-2026-0038', 5, 13, '2026-12-08T08:00:00', '2026-12-21T16:00:00', N'InTransit'),
(52, N'VG-2026-0039', 6, 13, '2026-12-23T08:00:00', '2026-12-31T16:00:00', N'Scheduled'),
(53, N'VG-2025-0014', 4, 14, '2025-03-24T08:00:00', '2025-04-09T16:00:00', N'Completed'),
(54, N'VG-2026-0040', 5, 14, '2026-03-24T08:00:00', '2026-04-09T16:00:00', N'Completed'),
(55, N'VG-2026-0041', 6, 14, '2026-12-09T08:00:00', '2026-12-22T16:00:00', N'InTransit'),
(56, N'VG-2026-0042', 7, 14, '2026-12-23T08:00:00', '2026-12-29T16:00:00', N'Loading'),
(57, N'VG-2025-0015', 5, 15, '2025-03-27T08:00:00', '2025-04-08T16:00:00', N'Completed'),
(58, N'VG-2026-0043', 6, 15, '2026-12-20T08:00:00', '2026-12-29T16:00:00', N'Loading'),
(59, N'VG-2025-0016', 6, 16, '2025-03-30T08:00:00', '2025-04-12T16:00:00', N'Completed'),
(60, N'VG-2026-0044', 7, 16, '2026-12-19T08:00:00', '2026-12-29T16:00:00', N'Loading');
SET IDENTITY_INSERT [dbo].[Voyage] OFF;
SET IDENTITY_INSERT [dbo].[Admin] ON;
INSERT INTO [dbo].[Admin] ([UserId], [Title]) VALUES
(51, N'System Administrator'),
(52, N'Operations Director'),
(53, N'Compliance Manager');
SET IDENTITY_INSERT [dbo].[Admin] OFF;
SET IDENTITY_INSERT [dbo].[Customer] ON;
INSERT INTO [dbo].[Customer] ([UserId], [CompanyName], [Address]) VALUES
(1, N'Nile Delta Trading', N'13 Al Horreya Street, Alexandria'),
(2, N'Suez Logistics Group', N'16 Al Bahr Street, Giza'),
(3, N'Delta Agro Export', N'19 Al Gala Street, Port Said'),
(4, N'Red Sea Freight Co.', N'22 Corniche Street, Cairo'),
(5, N'Cairo Marine Supplies', N'25 Al Horreya Street, Alexandria'),
(6, N'Alexandria Textiles', N'28 Al Bahr Street, Giza'),
(7, N'Giza Pharma Exports', N'31 Al Gala Street, Port Said'),
(8, N'Port Said Electronics', N'34 Corniche Street, Cairo'),
(9, N'Heliopolis Foods', N'37 Al Horreya Street, Alexandria'),
(10, N'Memphis Metals', N'40 Al Bahr Street, Giza');
INSERT INTO [dbo].[Customer] ([UserId], [CompanyName], [Address]) VALUES
(11, N'Luxor Handicrafts', N'43 Al Gala Street, Port Said'),
(12, N'Aswan Cotton Co.', N'46 Corniche Street, Cairo'),
(13, N'Tanta Agri Foods', N'49 Al Horreya Street, Alexandria'),
(14, N'Mansoura Dairy', N'52 Al Bahr Street, Giza'),
(15, N'Zagazig Poultry', N'55 Al Gala Street, Port Said'),
(16, N'Ismailia Chemicals', N'58 Corniche Street, Cairo'),
(17, N'Damietta Furniture', N'61 Al Horreya Street, Alexandria'),
(18, N'Arish Timber', N'64 Al Bahr Street, Giza'),
(19, N'Faiyum Ceramics', N'67 Al Gala Street, Port Said'),
(20, N'Banha Plastics', N'70 Corniche Street, Cairo');
INSERT INTO [dbo].[Customer] ([UserId], [CompanyName], [Address]) VALUES
(21, N'Shubra Trading', N'73 Al Horreya Street, Alexandria'),
(22, N'Maadi Imports', N'76 Al Bahr Street, Giza'),
(23, N'Nasr City Motors', N'79 Al Gala Street, Port Said'),
(24, N'October Steel', N'82 Corniche Street, Cairo'),
(25, N'Badr Logistics', N'85 Al Horreya Street, Alexandria'),
(26, N'Zayed Medical', N'88 Al Bahr Street, Giza'),
(27, N'Sphinx Packaging', N'91 Al Gala Street, Port Said'),
(28, N'Horus Glass', N'94 Corniche Street, Cairo'),
(29, N'Anubis Minerals', N'97 Al Horreya Street, Alexandria'),
(30, N'Lotus Shipping Supplies', N'100 Al Bahr Street, Giza');
INSERT INTO [dbo].[Customer] ([UserId], [CompanyName], [Address]) VALUES
(31, N'Papyrus Papers', N'103 Al Gala Street, Port Said'),
(32, N'Cleopatra Cosmetics', N'106 Corniche Street, Cairo'),
(33, N'Nefertiti Textiles', N'109 Al Horreya Street, Alexandria'),
(34, N'Ramses Engineering', N'112 Al Bahr Street, Giza'),
(35, N'Thoth Software', N'115 Al Gala Street, Port Said'),
(36, N'Bastet Leather', N'118 Corniche Street, Cairo'),
(37, N'Sobek Fisheries', N'121 Al Horreya Street, Alexandria'),
(38, N'Ptah Ceramics', N'124 Al Bahr Street, Giza'),
(39, N'Osiris Renewables', N'127 Al Gala Street, Port Said'),
(40, N'Maat Consulting', N'130 Corniche Street, Cairo');
SET IDENTITY_INSERT [dbo].[Customer] OFF;
SET IDENTITY_INSERT [dbo].[PortAgent] ON;
INSERT INTO [dbo].[PortAgent] ([UserId], [CompanyName], [PortId]) VALUES
(41, N'Delta Port Agency', 1),
(42, N'Suez Canal Marine Services', 2),
(43, N'Alexandria Port Services', 3),
(44, N'Red Sea Ship Agency', 4),
(45, N'Sinai Maritime Agency', 5),
(46, N'Canal Transit Partners', 6);
SET IDENTITY_INSERT [dbo].[PortAgent] OFF;
SET IDENTITY_INSERT [dbo].[CrewManager] ON;
INSERT INTO [dbo].[CrewManager] ([UserId], [Department]) VALUES
(47, N'Crew Planning'),
(48, N'Training and Certification'),
(49, N'Crew Welfare'),
(50, N'Manning'),
(51, N'Crew Operations');
SET IDENTITY_INSERT [dbo].[CrewManager] OFF;
SET IDENTITY_INSERT [dbo].[CrewCertification] ON;
INSERT INTO [dbo].[CrewCertification] ([CrewCertificationId], [CrewMemberId], [CertificationName], [CertificationCode], [IssuingAuthority], [IssueDate], [ExpiryDate]) VALUES
(1, 1, N'STCW Basic Safety Training', N'CRT-2025-0001', N'Maritime Transport Authority', '2025-02-25', '2026-12-31'),
(2, 2, N'GMDSS Operator', N'CRT-2025-0002', N'Maritime Transport Authority', '2025-04-11', '2026-12-31'),
(3, 3, N'Medical First Aid', N'CRT-2025-0003', N'Maritime Transport Authority', '2025-01-19', '2026-12-31'),
(4, 4, N'Advanced Fire Fighting', N'CRT-2025-0004', N'Maritime Transport Authority', '2025-04-05', '2026-12-31'),
(5, 5, N'Ship Security Officer', N'CRT-2025-0005', N'Maritime Transport Authority', '2025-02-09', '2026-12-31'),
(6, 6, N'Proficiency in Survival Craft', N'CRT-2025-0006', N'Maritime Transport Authority', '2025-05-20', '2026-12-31'),
(7, 7, N'STCW Basic Safety Training', N'CRT-2025-0007', N'Maritime Transport Authority', '2025-02-04', '2026-12-31'),
(8, 8, N'GMDSS Operator', N'CRT-2025-0008', N'Maritime Transport Authority', '2025-05-30', '2026-12-31'),
(9, 9, N'Medical First Aid', N'CRT-2025-0009', N'Maritime Transport Authority', '2025-01-10', '2026-12-31'),
(10, 10, N'Advanced Fire Fighting', N'CRT-2025-0010', N'Maritime Transport Authority', '2025-06-30', '2026-12-31');
INSERT INTO [dbo].[CrewCertification] ([CrewCertificationId], [CrewMemberId], [CertificationName], [CertificationCode], [IssuingAuthority], [IssueDate], [ExpiryDate]) VALUES
(11, 11, N'Ship Security Officer', N'CRT-2025-0011', N'Maritime Transport Authority', '2025-02-10', '2026-12-31'),
(12, 12, N'Proficiency in Survival Craft', N'CRT-2025-0012', N'Maritime Transport Authority', '2025-04-28', '2026-12-31'),
(13, 13, N'STCW Basic Safety Training', N'CRT-2025-0013', N'Maritime Transport Authority', '2025-06-02', '2026-12-31'),
(14, 14, N'GMDSS Operator', N'CRT-2025-0014', N'Maritime Transport Authority', '2025-01-09', '2026-12-31'),
(15, 15, N'Medical First Aid', N'CRT-2025-0015', N'Maritime Transport Authority', '2025-03-17', '2026-12-31'),
(16, 16, N'Advanced Fire Fighting', N'CRT-2025-0016', N'Maritime Transport Authority', '2025-05-15', '2026-12-31'),
(17, 17, N'Ship Security Officer', N'CRT-2025-0017', N'Maritime Transport Authority', '2025-06-06', '2026-12-31'),
(18, 18, N'Proficiency in Survival Craft', N'CRT-2025-0018', N'Maritime Transport Authority', '2025-06-11', '2026-12-31'),
(19, 19, N'STCW Basic Safety Training', N'CRT-2025-0019', N'Maritime Transport Authority', '2025-01-31', '2026-12-31'),
(20, 20, N'GMDSS Operator', N'CRT-2025-0020', N'Maritime Transport Authority', '2025-02-17', '2026-12-31');
INSERT INTO [dbo].[CrewCertification] ([CrewCertificationId], [CrewMemberId], [CertificationName], [CertificationCode], [IssuingAuthority], [IssueDate], [ExpiryDate]) VALUES
(21, 21, N'Medical First Aid', N'CRT-2025-0021', N'Maritime Transport Authority', '2025-06-15', '2026-12-31'),
(22, 22, N'Advanced Fire Fighting', N'CRT-2025-0022', N'Maritime Transport Authority', '2025-06-05', '2026-12-31'),
(23, 23, N'Ship Security Officer', N'CRT-2025-0023', N'Maritime Transport Authority', '2025-03-12', '2026-12-31'),
(24, 24, N'Proficiency in Survival Craft', N'CRT-2025-0024', N'Maritime Transport Authority', '2025-06-19', '2026-12-31'),
(25, 25, N'STCW Basic Safety Training', N'CRT-2025-0025', N'Maritime Transport Authority', '2025-05-07', '2026-12-31'),
(26, 26, N'GMDSS Operator', N'CRT-2025-0026', N'Maritime Transport Authority', '2025-01-23', '2026-12-31'),
(27, 27, N'Medical First Aid', N'CRT-2025-0027', N'Maritime Transport Authority', '2025-03-10', '2026-12-31'),
(28, 28, N'Advanced Fire Fighting', N'CRT-2025-0028', N'Maritime Transport Authority', '2025-01-07', '2026-12-31'),
(29, 29, N'Ship Security Officer', N'CRT-2025-0029', N'Maritime Transport Authority', '2025-02-09', '2026-12-31'),
(30, 30, N'Proficiency in Survival Craft', N'CRT-2025-0030', N'Maritime Transport Authority', '2025-04-10', '2026-12-31');
INSERT INTO [dbo].[CrewCertification] ([CrewCertificationId], [CrewMemberId], [CertificationName], [CertificationCode], [IssuingAuthority], [IssueDate], [ExpiryDate]) VALUES
(31, 31, N'STCW Basic Safety Training', N'CRT-2025-0031', N'Maritime Transport Authority', '2025-06-28', '2026-12-31'),
(32, 32, N'GMDSS Operator', N'CRT-2025-0032', N'Maritime Transport Authority', '2025-06-10', '2026-12-31'),
(33, 33, N'Medical First Aid', N'CRT-2025-0033', N'Maritime Transport Authority', '2025-05-31', '2026-12-31'),
(34, 34, N'Advanced Fire Fighting', N'CRT-2025-0034', N'Maritime Transport Authority', '2025-01-20', '2026-12-31'),
(35, 35, N'Ship Security Officer', N'CRT-2025-0035', N'Maritime Transport Authority', '2025-05-04', '2026-12-31'),
(36, 36, N'Proficiency in Survival Craft', N'CRT-2025-0036', N'Maritime Transport Authority', '2025-03-30', '2026-12-31'),
(37, 37, N'STCW Basic Safety Training', N'CRT-2025-0037', N'Maritime Transport Authority', '2025-06-19', '2026-12-31'),
(38, 38, N'GMDSS Operator', N'CRT-2025-0038', N'Maritime Transport Authority', '2025-03-11', '2026-12-31'),
(39, 39, N'Medical First Aid', N'CRT-2025-0039', N'Maritime Transport Authority', '2025-04-29', '2026-12-31'),
(40, 40, N'Advanced Fire Fighting', N'CRT-2025-0040', N'Maritime Transport Authority', '2025-04-02', '2026-12-31');
INSERT INTO [dbo].[CrewCertification] ([CrewCertificationId], [CrewMemberId], [CertificationName], [CertificationCode], [IssuingAuthority], [IssueDate], [ExpiryDate]) VALUES
(41, 41, N'Ship Security Officer', N'CRT-2025-0041', N'Maritime Transport Authority', '2025-03-09', '2026-12-31'),
(42, 42, N'Proficiency in Survival Craft', N'CRT-2025-0042', N'Maritime Transport Authority', '2025-06-14', '2026-12-31'),
(43, 43, N'STCW Basic Safety Training', N'CRT-2025-0043', N'Maritime Transport Authority', '2025-05-03', '2026-12-31'),
(44, 44, N'GMDSS Operator', N'CRT-2025-0044', N'Maritime Transport Authority', '2025-01-05', '2026-12-31'),
(45, 45, N'Medical First Aid', N'CRT-2025-0045', N'Maritime Transport Authority', '2025-06-08', '2026-12-31'),
(46, 46, N'Advanced Fire Fighting', N'CRT-2025-0046', N'Maritime Transport Authority', '2025-05-17', '2026-12-31'),
(47, 47, N'Ship Security Officer', N'CRT-2025-0047', N'Maritime Transport Authority', '2025-04-03', '2026-12-31'),
(48, 48, N'Proficiency in Survival Craft', N'CRT-2025-0048', N'Maritime Transport Authority', '2025-04-27', '2026-12-31'),
(49, 49, N'STCW Basic Safety Training', N'CRT-2025-0049', N'Maritime Transport Authority', '2025-01-15', '2026-12-31'),
(50, 50, N'GMDSS Operator', N'CRT-2025-0050', N'Maritime Transport Authority', '2025-06-02', '2026-12-31');
INSERT INTO [dbo].[CrewCertification] ([CrewCertificationId], [CrewMemberId], [CertificationName], [CertificationCode], [IssuingAuthority], [IssueDate], [ExpiryDate]) VALUES
(51, 1, N'Radar Observer', N'CRT-2025-0051', N'Regional Maritime Academy', '2025-05-15', '2026-07-04'),
(52, 5, N'ARPA Simulator', N'CRT-2025-0052', N'Regional Maritime Academy', '2025-05-17', '2026-04-27'),
(53, 9, N'Medical Care', N'CRT-2025-0053', N'Regional Maritime Academy', '2025-01-19', '2026-09-22'),
(54, 13, N'Tanker Familiarization', N'CRT-2025-0054', N'Regional Maritime Academy', '2025-01-28', '2026-04-06'),
(55, 17, N'Radar Observer', N'CRT-2025-0055', N'Regional Maritime Academy', '2025-01-06', '2026-03-24'),
(56, 21, N'ARPA Simulator', N'CRT-2025-0056', N'Regional Maritime Academy', '2025-03-23', '2026-04-22'),
(57, 25, N'Medical Care', N'CRT-2025-0057', N'Regional Maritime Academy', '2025-01-24', '2026-10-29'),
(58, 29, N'Tanker Familiarization', N'CRT-2025-0058', N'Regional Maritime Academy', '2025-02-20', '2026-09-27'),
(59, 33, N'Radar Observer', N'CRT-2025-0059', N'Regional Maritime Academy', '2025-03-29', '2026-06-14'),
(60, 37, N'ARPA Simulator', N'CRT-2025-0060', N'Regional Maritime Academy', '2025-04-03', '2026-09-23');
INSERT INTO [dbo].[CrewCertification] ([CrewCertificationId], [CrewMemberId], [CertificationName], [CertificationCode], [IssuingAuthority], [IssueDate], [ExpiryDate]) VALUES
(61, 41, N'Medical Care', N'CRT-2025-0061', N'Regional Maritime Academy', '2025-06-09', '2026-03-09'),
(62, 45, N'Tanker Familiarization', N'CRT-2025-0062', N'Regional Maritime Academy', '2025-01-26', '2026-06-15'),
(63, 1, N'Bridge Resource Management', N'CRT-2025-0063', N'Maritime Transport Authority', '2025-05-17', '2026-12-25'),
(64, 7, N'Engine Room Resource Management', N'CRT-2025-0064', N'Maritime Transport Authority', '2025-02-19', '2026-12-19'),
(65, 13, N'Polar Code Basic', N'CRT-2025-0065', N'Maritime Transport Authority', '2025-03-08', '2026-12-20'),
(66, 19, N'Security Awareness', N'CRT-2025-0066', N'Maritime Transport Authority', '2025-05-12', '2026-12-24'),
(67, 25, N'Bridge Resource Management', N'CRT-2025-0067', N'Maritime Transport Authority', '2025-06-01', '2026-12-23'),
(68, 31, N'Engine Room Resource Management', N'CRT-2025-0068', N'Maritime Transport Authority', '2025-02-21', '2026-12-25'),
(69, 37, N'Polar Code Basic', N'CRT-2025-0069', N'Maritime Transport Authority', '2025-05-16', '2026-12-22'),
(70, 43, N'Security Awareness', N'CRT-2025-0070', N'Maritime Transport Authority', '2025-04-19', '2026-12-20');
SET IDENTITY_INSERT [dbo].[CrewCertification] OFF;
SET IDENTITY_INSERT [dbo].[VoyageAssignment] ON;
INSERT INTO [dbo].[VoyageAssignment] ([VoyageAssignmentId], [VoyageId], [CrewMemberId], [AssignedRole], [AssignmentStart], [AssignmentEnd]) VALUES
(1, 2, 1, N'Second Officer', '2026-02-13', '2026-02-26'),
(2, 2, 2, N'Able Seaman', '2026-02-13', '2026-02-26'),
(3, 2, 3, N'Chief Engineer', '2026-02-13', '2026-02-26'),
(4, 6, 4, N'Electrician', '2026-02-16', '2026-03-02'),
(5, 6, 5, N'Captain', '2026-02-16', '2026-03-02'),
(6, 6, 6, N'Second Officer', '2026-02-16', '2026-03-02'),
(7, 10, 7, N'Able Seaman', '2026-02-19', '2026-03-06'),
(8, 10, 8, N'Chief Engineer', '2026-02-19', '2026-03-06'),
(9, 10, 9, N'Electrician', '2026-02-19', '2026-03-06'),
(10, 14, 10, N'Captain', '2026-02-22', '2026-03-10');
INSERT INTO [dbo].[VoyageAssignment] ([VoyageAssignmentId], [VoyageId], [CrewMemberId], [AssignedRole], [AssignmentStart], [AssignmentEnd]) VALUES
(11, 14, 11, N'Second Officer', '2026-02-22', '2026-03-10'),
(12, 14, 12, N'Able Seaman', '2026-02-22', '2026-03-10'),
(13, 18, 13, N'Chief Engineer', '2026-02-25', '2026-03-09'),
(14, 18, 14, N'Electrician', '2026-02-25', '2026-03-09'),
(15, 22, 15, N'Captain', '2026-02-28', '2026-03-13'),
(16, 22, 16, N'Second Officer', '2026-02-28', '2026-03-13'),
(17, 26, 17, N'Able Seaman', '2026-03-03', '2026-03-17'),
(18, 26, 18, N'Chief Engineer', '2026-03-03', '2026-03-17'),
(19, 30, 19, N'Electrician', '2026-03-06', '2026-03-21'),
(20, 30, 20, N'Captain', '2026-03-06', '2026-03-21');
INSERT INTO [dbo].[VoyageAssignment] ([VoyageAssignmentId], [VoyageId], [CrewMemberId], [AssignedRole], [AssignmentStart], [AssignmentEnd]) VALUES
(21, 34, 21, N'Second Officer', '2026-03-09', '2026-03-25'),
(22, 34, 22, N'Able Seaman', '2026-03-09', '2026-03-25'),
(23, 38, 23, N'Chief Engineer', '2026-03-12', '2026-03-24'),
(24, 38, 24, N'Electrician', '2026-03-12', '2026-03-24'),
(25, 42, 26, N'Chief Officer', '2026-03-15', '2026-03-28'),
(26, 42, 27, N'Bosun', '2026-03-15', '2026-03-28'),
(27, 46, 28, N'Ordinary Seaman', '2026-03-18', '2026-04-01'),
(28, 46, 29, N'Second Engineer', '2026-03-18', '2026-04-01'),
(29, 50, 30, N'Cook', '2026-03-21', '2026-04-05'),
(30, 50, 31, N'Chief Officer', '2026-03-21', '2026-04-05');
INSERT INTO [dbo].[VoyageAssignment] ([VoyageAssignmentId], [VoyageId], [CrewMemberId], [AssignedRole], [AssignmentStart], [AssignmentEnd]) VALUES
(31, 54, 32, N'Bosun', '2026-03-24', '2026-04-09'),
(32, 54, 33, N'Ordinary Seaman', '2026-03-24', '2026-04-09'),
(33, 27, 34, N'Second Engineer', '2026-12-01', '2026-12-18'),
(34, 27, 35, N'Cook', '2026-12-01', '2026-12-18'),
(35, 39, 36, N'Chief Officer', '2026-12-01', '2026-12-17'),
(36, 39, 37, N'Bosun', '2026-12-01', '2026-12-17'),
(37, 31, 38, N'Ordinary Seaman', '2026-12-02', '2026-12-18'),
(38, 31, 39, N'Second Engineer', '2026-12-02', '2026-12-18'),
(39, 43, 40, N'Cook', '2026-12-02', '2026-12-19'),
(40, 43, 41, N'Chief Officer', '2026-12-02', '2026-12-19');
INSERT INTO [dbo].[VoyageAssignment] ([VoyageAssignmentId], [VoyageId], [CrewMemberId], [AssignedRole], [AssignmentStart], [AssignmentEnd]) VALUES
(41, 35, 43, N'Able Seaman', '2026-12-03', '2026-12-20'),
(42, 35, 44, N'Chief Engineer', '2026-12-03', '2026-12-20'),
(43, 47, 45, N'Electrician', '2026-12-03', '2026-12-19'),
(44, 47, 46, N'Captain', '2026-12-03', '2026-12-19'),
(45, 4, 47, N'Second Officer', '2026-12-08', '2026-12-23'),
(46, 4, 48, N'Able Seaman', '2026-12-08', '2026-12-23'),
(47, 16, 49, N'Chief Engineer', '2026-12-08', '2026-12-24'),
(48, 16, 50, N'Electrician', '2026-12-08', '2026-12-24'),
(49, 51, 1, N'Captain', '2026-12-08', '2026-12-21'),
(50, 51, 2, N'Second Officer', '2026-12-08', '2026-12-21');
INSERT INTO [dbo].[VoyageAssignment] ([VoyageAssignmentId], [VoyageId], [CrewMemberId], [AssignedRole], [AssignmentStart], [AssignmentEnd]) VALUES
(51, 55, 3, N'Able Seaman', '2026-12-09', '2026-12-22'),
(52, 55, 4, N'Chief Engineer', '2026-12-09', '2026-12-22'),
(53, 8, 5, N'Electrician', '2026-12-10', '2026-12-25'),
(54, 8, 6, N'Captain', '2026-12-10', '2026-12-25'),
(55, 12, 7, N'Second Officer', '2026-12-12', '2026-12-26'),
(56, 12, 8, N'Able Seaman', '2026-12-12', '2026-12-26'),
(57, 20, 9, N'Chief Engineer', '2026-12-19', '2026-12-27'),
(58, 20, 10, N'Electrician', '2026-12-19', '2026-12-27'),
(59, 60, 11, N'Captain', '2026-12-19', '2026-12-29'),
(60, 60, 12, N'Second Officer', '2026-12-19', '2026-12-29');
INSERT INTO [dbo].[VoyageAssignment] ([VoyageAssignmentId], [VoyageId], [CrewMemberId], [AssignedRole], [AssignmentStart], [AssignmentEnd]) VALUES
(61, 24, 13, N'Able Seaman', '2026-12-20', '2026-12-29'),
(62, 24, 14, N'Chief Engineer', '2026-12-20', '2026-12-29'),
(63, 58, 15, N'Electrician', '2026-12-20', '2026-12-29'),
(64, 58, 16, N'Captain', '2026-12-20', '2026-12-29'),
(65, 28, 17, N'Second Officer', '2026-12-22', '2026-12-28'),
(66, 28, 18, N'Able Seaman', '2026-12-22', '2026-12-28'),
(67, 32, 19, N'Chief Engineer', '2026-12-22', '2026-12-29'),
(68, 32, 20, N'Electrician', '2026-12-22', '2026-12-29'),
(69, 40, 21, N'Captain', '2026-12-22', '2026-12-30'),
(70, 40, 22, N'Second Officer', '2026-12-22', '2026-12-30');
INSERT INTO [dbo].[VoyageAssignment] ([VoyageAssignmentId], [VoyageId], [CrewMemberId], [AssignedRole], [AssignmentStart], [AssignmentEnd]) VALUES
(71, 48, 23, N'Able Seaman', '2026-12-22', '2026-12-27'),
(72, 48, 24, N'Chief Engineer', '2026-12-22', '2026-12-27'),
(73, 36, 26, N'Cook', '2026-12-23', '2026-12-29'),
(74, 36, 27, N'Chief Officer', '2026-12-23', '2026-12-29'),
(75, 44, 28, N'Bosun', '2026-12-23', '2026-12-30'),
(76, 44, 29, N'Ordinary Seaman', '2026-12-23', '2026-12-30'),
(77, 52, 30, N'Second Engineer', '2026-12-23', '2026-12-31'),
(78, 52, 31, N'Cook', '2026-12-23', '2026-12-31'),
(79, 56, 32, N'Chief Officer', '2026-12-23', '2026-12-29'),
(80, 56, 33, N'Bosun', '2026-12-23', '2026-12-29');
SET IDENTITY_INSERT [dbo].[VoyageAssignment] OFF;
SET IDENTITY_INSERT [dbo].[Booking] ON;
INSERT INTO [dbo].[Booking] ([BookingId], [BookingCode], [CustomerId], [VoyageId], [BookingDate], [TotalWeightTons], [TotalVolumeM3], [Status], [Notes]) VALUES
(1, N'BK-2025-0001', 1, 60, '2025-09-28T10:00:00', 920.00, 2300.00, N'Loading', N'Handled for the demo dataset'),
(2, N'BK-2025-0002', 8, 60, '2025-06-10T11:13:00', 780.00, 1950.10, N'Loading', NULL),
(3, N'BK-2025-0003', 15, 60, '2025-07-04T12:26:00', 650.00, 1625.20, N'Loading', NULL),
(4, N'BK-2026-0004', 22, 1, '2026-06-22T13:39:00', 428.37, 1071.22, N'Delivered', N'Handled for the demo dataset'),
(5, N'BK-2026-0005', 29, 2, '2026-06-16T14:52:00', 954.84, 2387.50, N'Delivered', NULL),
(6, N'BK-2025-0006', 36, 5, '2025-06-30T15:05:00', 526.21, 1316.02, N'Delivered', NULL),
(7, N'BK-2025-0007', 3, 6, '2025-04-25T16:18:00', 395.19, 988.58, N'Delivered', N'Handled for the demo dataset'),
(8, N'BK-2026-0008', 10, 9, '2026-06-17T17:31:00', 96.12, 241.00, N'Delivered', NULL),
(9, N'BK-2026-0009', 17, 10, '2026-06-08T10:44:00', 148.84, 372.90, N'Delivered', NULL),
(10, N'BK-2026-0010', 24, 13, '2026-06-08T11:57:00', 1077.79, 2695.38, N'Delivered', N'Handled for the demo dataset');
INSERT INTO [dbo].[Booking] ([BookingId], [BookingCode], [CustomerId], [VoyageId], [BookingDate], [TotalWeightTons], [TotalVolumeM3], [Status], [Notes]) VALUES
(11, N'BK-2026-0011', 31, 14, '2026-07-31T12:10:00', 963.27, 2409.18, N'Delivered', NULL),
(12, N'BK-2025-0012', 38, 17, '2025-12-16T13:23:00', 543.95, 1360.98, N'Delivered', NULL),
(13, N'BK-2026-0013', 5, 18, '2026-09-10T14:36:00', 671.15, 1679.08, N'Delivered', N'Handled for the demo dataset'),
(14, N'BK-2025-0014', 12, 21, '2025-10-19T15:49:00', 1032.27, 2581.98, N'Delivered', NULL),
(15, N'BK-2026-0015', 19, 22, '2026-07-27T16:02:00', 530.63, 1327.98, N'Delivered', NULL),
(16, N'BK-2026-0016', 26, 25, '2026-10-28T17:15:00', 933.98, 2336.45, N'Shipped', N'Handled for the demo dataset'),
(17, N'BK-2026-0017', 33, 26, '2026-04-22T10:28:00', 927.50, 2320.35, N'Shipped', NULL),
(18, N'BK-2026-0018', 40, 29, '2026-04-13T11:41:00', 755.08, 1889.40, N'Shipped', NULL),
(19, N'BK-2026-0019', 7, 30, '2026-11-14T12:54:00', 486.72, 1218.60, N'Shipped', N'Handled for the demo dataset'),
(20, N'BK-2026-0020', 14, 33, '2026-11-04T13:07:00', 218.76, 548.80, N'Shipped', NULL);
INSERT INTO [dbo].[Booking] ([BookingId], [BookingCode], [CustomerId], [VoyageId], [BookingDate], [TotalWeightTons], [TotalVolumeM3], [Status], [Notes]) VALUES
(21, N'BK-2026-0021', 21, 34, '2026-11-18T14:20:00', 839.04, 2097.60, N'Shipped', NULL),
(22, N'BK-2025-0022', 28, 37, '2025-12-13T15:33:00', 698.20, 1745.60, N'Shipped', N'Handled for the demo dataset'),
(23, N'BK-2025-0023', 35, 38, '2025-06-20T16:46:00', 702.45, 1756.32, N'Shipped', NULL),
(24, N'BK-2026-0024', 2, 4, '2026-03-23T17:59:00', 648.83, 1622.38, N'Loading', NULL),
(25, N'BK-2025-0025', 9, 8, '2025-04-11T10:12:00', 665.35, 1663.78, N'Loading', N'Handled for the demo dataset'),
(26, N'BK-2025-0026', 16, 12, '2025-12-24T11:25:00', 1042.56, 2606.90, N'Loading', NULL),
(27, N'BK-2025-0027', 23, 4, '2025-05-11T12:38:00', 647.75, 1619.98, N'Confirmed', NULL),
(28, N'BK-2025-0028', 30, 8, '2025-03-28T13:51:00', 774.51, 1936.98, N'Confirmed', N'Handled for the demo dataset'),
(29, N'BK-2026-0029', 37, 12, '2026-07-06T14:04:00', 623.40, 1559.30, N'Confirmed', NULL),
(30, N'BK-2025-0030', 4, 16, '2025-09-05T15:17:00', 208.48, 522.10, N'Confirmed', NULL);
INSERT INTO [dbo].[Booking] ([BookingId], [BookingCode], [CustomerId], [VoyageId], [BookingDate], [TotalWeightTons], [TotalVolumeM3], [Status], [Notes]) VALUES
(31, N'BK-2026-0031', 11, 20, '2026-09-20T16:30:00', 532.86, 1333.15, N'Confirmed', N'Handled for the demo dataset'),
(32, N'BK-2025-0032', 18, 24, '2025-11-17T17:43:00', 226.47, 567.28, N'Confirmed', NULL),
(33, N'BK-2025-0033', 25, 27, '2025-03-12T10:56:00', 356.62, 892.75, N'Confirmed', NULL),
(34, N'BK-2026-0034', 32, 31, '2026-02-04T11:09:00', 427.60, 1070.30, N'Confirmed', N'Handled for the demo dataset'),
(35, N'BK-2025-0035', 39, 35, '2025-08-24T12:22:00', 930.50, 2327.65, N'Confirmed', NULL),
(36, N'BK-2026-0036', 6, 39, '2026-07-20T13:35:00', 282.40, 707.50, N'Confirmed', NULL),
(37, N'BK-2026-0037', 13, 43, '2026-07-11T14:48:00', 603.99, 1511.58, N'Confirmed', N'Handled for the demo dataset'),
(38, N'BK-2025-0038', 20, 47, '2025-05-10T15:01:00', 960.03, 2401.78, N'Confirmed', NULL),
(39, N'BK-2025-0039', 27, 28, '2025-12-30T16:14:00', 772.37, 1932.72, N'Pending', NULL),
(40, N'BK-2025-0040', 34, 32, '2025-03-29T17:27:00', 488.99, 1224.38, N'Pending', N'Handled for the demo dataset');
INSERT INTO [dbo].[Booking] ([BookingId], [BookingCode], [CustomerId], [VoyageId], [BookingDate], [TotalWeightTons], [TotalVolumeM3], [Status], [Notes]) VALUES
(41, N'BK-2025-0041', 1, 36, '2025-04-10T10:40:00', 1012.50, 2531.25, N'Pending', NULL),
(42, N'BK-2025-0042', 8, 40, '2025-12-28T11:53:00', 228.94, 572.45, N'Pending', NULL),
(43, N'BK-2025-0043', 15, 44, '2025-03-02T12:06:00', 896.80, 2242.20, N'Pending', N'Handled for the demo dataset'),
(44, N'BK-2026-0044', 22, 48, '2026-08-27T13:19:00', 674.88, 1687.50, N'Pending', NULL),
(45, N'BK-2025-0045', 29, 52, '2025-05-18T14:32:00', 1018.88, 2547.60, N'Pending', NULL),
(46, N'BK-2026-0046', 36, 28, '2026-01-18T15:45:00', 1052.32, 2631.30, N'Pending', N'Handled for the demo dataset'),
(47, N'BK-2025-0047', 3, 41, '2025-08-18T16:58:00', 474.46, 1186.75, N'Cancelled', NULL),
(48, N'BK-2026-0048', 10, 42, '2026-03-20T17:11:00', 331.40, 829.20, N'Cancelled', NULL),
(49, N'BK-2026-0049', 17, 45, '2026-05-05T10:24:00', 405.16, 1013.70, N'Cancelled', N'Handled for the demo dataset'),
(50, N'BK-2025-0050', 24, 46, '2025-09-08T11:37:00', 619.21, 1548.92, N'Cancelled', NULL);
SET IDENTITY_INSERT [dbo].[Booking] OFF;
SET IDENTITY_INSERT [dbo].[Shipment] ON;
INSERT INTO [dbo].[Shipment] ([ShipmentId], [ShipmentCode], [BookingId], [VoyageId], [Description], [WeightTons], [VolumeM3], [Status]) VALUES
(1, N'SHP-2026-00001', 1, 60, N'Machinery parts', 920.00, 2576.00, N'Delivered'),
(2, N'SHP-2026-00002', 2, 60, N'Textile bales', 780.00, 2184.00, N'Delivered'),
(3, N'SHP-2026-00003', 3, 60, N'Chemical drums', 650.00, 1820.00, N'Delivered'),
(4, N'SHP-2025-00004', 4, 1, N'Electronic equipment', 214.18, 599.70, N'Delivered'),
(5, N'SHP-2025-00005', 4, 1, N'Furniture crates', 214.19, 599.73, N'Delivered'),
(6, N'SHP-2026-00006', 5, 2, N'Agricultural produce', 477.42, 1336.78, N'Delivered'),
(7, N'SHP-2026-00007', 5, 2, N'Steel coils', 477.42, 1336.78, N'Delivered'),
(8, N'SHP-2025-00008', 6, 5, N'Medical supplies', 263.10, 736.68, N'Delivered'),
(9, N'SHP-2025-00009', 6, 5, N'Ceramic tiles', 263.11, 736.71, N'Delivered'),
(10, N'SHP-2026-00010', 7, 6, N'Palletized food goods', 395.19, 1106.53, N'Delivered');
INSERT INTO [dbo].[Shipment] ([ShipmentId], [ShipmentCode], [BookingId], [VoyageId], [Description], [WeightTons], [VolumeM3], [Status]) VALUES
(11, N'SHP-2025-00011', 8, 9, N'Machinery parts', 96.12, 269.14, N'Delivered'),
(12, N'SHP-2026-00012', 9, 10, N'Textile bales', 148.84, 416.75, N'Delivered'),
(13, N'SHP-2025-00013', 10, 13, N'Chemical drums', 1077.79, 3017.81, N'Delivered'),
(14, N'SHP-2026-00014', 11, 14, N'Electronic equipment', 481.64, 1348.59, N'Delivered'),
(15, N'SHP-2026-00015', 11, 14, N'Furniture crates', 481.63, 1348.56, N'Delivered'),
(16, N'SHP-2025-00016', 12, 17, N'Agricultural produce', 543.95, 1523.06, N'Delivered'),
(17, N'SHP-2026-00017', 13, 18, N'Steel coils', 671.15, 1879.22, N'Delivered'),
(18, N'SHP-2025-00018', 14, 21, N'Medical supplies', 1032.27, 2890.36, N'Delivered'),
(19, N'SHP-2026-00019', 15, 22, N'Ceramic tiles', 530.63, 1485.76, N'Delivered'),
(20, N'SHP-2025-00020', 16, 25, N'Palletized food goods', 466.99, 1307.57, N'Delivered');
INSERT INTO [dbo].[Shipment] ([ShipmentId], [ShipmentCode], [BookingId], [VoyageId], [Description], [WeightTons], [VolumeM3], [Status]) VALUES
(21, N'SHP-2025-00021', 16, 25, N'Machinery parts', 466.99, 1307.57, N'Delivered'),
(22, N'SHP-2026-00022', 17, 26, N'Textile bales', 927.50, 2597.00, N'Delivered'),
(23, N'SHP-2025-00023', 18, 29, N'Chemical drums', 755.08, 2114.22, N'InTransit'),
(24, N'SHP-2026-00024', 19, 30, N'Electronic equipment', 486.72, 1362.82, N'InTransit'),
(25, N'SHP-2025-00025', 20, 33, N'Furniture crates', 218.76, 612.53, N'InTransit'),
(26, N'SHP-2026-00026', 21, 34, N'Agricultural produce', 419.52, 1174.66, N'InTransit'),
(27, N'SHP-2026-00027', 21, 34, N'Steel coils', 419.52, 1174.66, N'InTransit'),
(28, N'SHP-2025-00028', 22, 37, N'Medical supplies', 698.20, 1954.96, N'InTransit'),
(29, N'SHP-2026-00029', 23, 38, N'Ceramic tiles', 702.45, 1966.86, N'InTransit'),
(30, N'SHP-2026-00030', 24, 4, N'Palletized food goods', 648.83, 1816.72, N'InTransit');
INSERT INTO [dbo].[Shipment] ([ShipmentId], [ShipmentCode], [BookingId], [VoyageId], [Description], [WeightTons], [VolumeM3], [Status]) VALUES
(31, N'SHP-2026-00031', 25, 8, N'Machinery parts', 665.35, 1862.98, N'InTransit'),
(32, N'SHP-2026-00032', 26, 12, N'Textile bales', 521.28, 1459.58, N'InTransit'),
(33, N'SHP-2026-00033', 26, 12, N'Chemical drums', 521.28, 1459.58, N'InTransit'),
(34, N'SHP-2026-00034', 27, 4, N'Electronic equipment', 647.75, 1813.70, N'InTransit'),
(35, N'SHP-2026-00035', 28, 8, N'Furniture crates', 774.51, 2168.63, N'Pending'),
(36, N'SHP-2026-00036', 29, 12, N'Agricultural produce', 623.40, 1745.52, N'Pending'),
(37, N'SHP-2026-00037', 30, 16, N'Steel coils', 208.48, 583.74, N'Pending'),
(38, N'SHP-2026-00038', 31, 20, N'Medical supplies', 266.43, 746.00, N'Pending'),
(39, N'SHP-2026-00039', 31, 20, N'Ceramic tiles', 266.43, 746.00, N'Pending'),
(40, N'SHP-2026-00040', 32, 24, N'Palletized food goods', 226.47, 634.12, N'Pending');
INSERT INTO [dbo].[Shipment] ([ShipmentId], [ShipmentCode], [BookingId], [VoyageId], [Description], [WeightTons], [VolumeM3], [Status]) VALUES
(41, N'SHP-2026-00041', 33, 27, N'Machinery parts', 356.62, 998.54, N'Pending'),
(42, N'SHP-2026-00042', 34, 31, N'Textile bales', 427.60, 1197.28, N'Pending'),
(43, N'SHP-2026-00043', 35, 35, N'Chemical drums', 930.50, 2605.40, N'Pending'),
(44, N'SHP-2026-00044', 36, 39, N'Electronic equipment', 141.20, 395.36, N'Pending'),
(45, N'SHP-2026-00045', 36, 39, N'Furniture crates', 141.20, 395.36, N'Delayed'),
(46, N'SHP-2026-00046', 37, 43, N'Agricultural produce', 603.99, 1691.17, N'Delayed'),
(47, N'SHP-2026-00047', 38, 47, N'Steel coils', 960.03, 2688.08, N'Delayed'),
(48, N'SHP-2026-00048', 39, 28, N'Medical supplies', 772.37, 2162.64, N'Delayed'),
(49, N'SHP-2026-00049', 40, 32, N'Ceramic tiles', 488.99, 1369.17, N'Delayed'),
(50, N'SHP-2026-00050', 41, 36, N'Palletized food goods', 506.25, 1417.50, N'Delayed');
INSERT INTO [dbo].[Shipment] ([ShipmentId], [ShipmentCode], [BookingId], [VoyageId], [Description], [WeightTons], [VolumeM3], [Status]) VALUES
(51, N'SHP-2026-00051', 41, 36, N'Machinery parts', 506.25, 1417.50, N'Delayed'),
(52, N'SHP-2026-00052', 42, 40, N'Textile bales', 228.94, 641.03, N'Lost'),
(53, N'SHP-2026-00053', 43, 44, N'Chemical drums', 896.80, 2511.04, N'Lost'),
(54, N'SHP-2026-00054', 44, 48, N'Electronic equipment', 674.88, 1889.66, N'Lost'),
(55, N'SHP-2026-00055', 45, 52, N'Furniture crates', 1018.88, 2852.86, N'Lost'),
(56, N'SHP-2026-00056', 46, 28, N'Agricultural produce', 1052.32, 2946.50, N'Cancelled'),
(57, N'SHP-2025-00057', 47, 41, N'Steel coils', 474.46, 1328.49, N'Cancelled'),
(58, N'SHP-2026-00058', 48, 42, N'Medical supplies', 331.40, 927.92, N'Cancelled'),
(59, N'SHP-2025-00059', 49, 45, N'Ceramic tiles', 405.16, 1134.45, N'Cancelled'),
(60, N'SHP-2026-00060', 50, 46, N'Palletized food goods', 619.21, 1733.79, N'Cancelled');
SET IDENTITY_INSERT [dbo].[Shipment] OFF;
SET IDENTITY_INSERT [dbo].[Container] ON;
INSERT INTO [dbo].[Container] ([ContainerId], [ContainerCode], [ContainerType], [MaxWeightTons], [Status], [CurrentShipmentId]) VALUES
(1, N'MSCU4100000', N'20ft Standard', 28.20, N'AtPort', 1),
(2, N'CSNU5101371', N'20ft Standard', 28.20, N'AtPort', 2),
(3, N'TGHU6102742', N'20ft Standard', 28.20, N'AtPort', 3),
(4, N'CMAU7104113', N'20ft Standard', 28.20, N'AtPort', 4),
(5, N'HLXU8105484', N'20ft Standard', 28.20, N'AtPort', 5),
(6, N'EMCU4106855', N'20ft Standard', 28.20, N'AtPort', 6),
(7, N'OOLU5108226', N'20ft Standard', 28.20, N'AtPort', 7),
(8, N'ONEU6109597', N'20ft Standard', 28.20, N'AtPort', 8),
(9, N'MSCU7110968', N'20ft Standard', 28.20, N'AtPort', 9),
(10, N'CSNU8112339', N'20ft Standard', 28.20, N'AtPort', 10);
INSERT INTO [dbo].[Container] ([ContainerId], [ContainerCode], [ContainerType], [MaxWeightTons], [Status], [CurrentShipmentId]) VALUES
(11, N'TGHU4113700', N'20ft Standard', 28.20, N'AtPort', 11),
(12, N'CMAU5115071', N'20ft Standard', 28.20, N'AtPort', 12),
(13, N'HLXU6116442', N'20ft Standard', 28.20, N'AtPort', 13),
(14, N'EMCU7117813', N'20ft Standard', 28.20, N'AtPort', 14),
(15, N'OOLU8119184', N'20ft Standard', 28.20, N'AtPort', 15),
(16, N'ONEU4120555', N'20ft Standard', 28.20, N'AtPort', 16),
(17, N'MSCU5121926', N'20ft Standard', 28.20, N'AtPort', 17),
(18, N'CSNU6123297', N'20ft Standard', 28.20, N'AtPort', 18),
(19, N'TGHU7124668', N'20ft Standard', 28.20, N'AtPort', 19),
(20, N'CMAU8126039', N'20ft Standard', 28.20, N'AtPort', 20);
INSERT INTO [dbo].[Container] ([ContainerId], [ContainerCode], [ContainerType], [MaxWeightTons], [Status], [CurrentShipmentId]) VALUES
(21, N'HLXU4127400', N'20ft Standard', 28.20, N'AtPort', 21),
(22, N'EMCU5128771', N'20ft Standard', 28.20, N'AtPort', 22),
(23, N'OOLU6130142', N'20ft Standard', 28.20, N'InTransit', 23),
(24, N'ONEU7131513', N'20ft Standard', 28.20, N'InTransit', 24),
(25, N'MSCU8132884', N'20ft Standard', 28.20, N'InTransit', 25),
(26, N'CSNU4134255', N'40ft Standard', 26.50, N'InTransit', 26),
(27, N'TGHU5135626', N'40ft Standard', 26.50, N'InTransit', 27),
(28, N'CMAU6136997', N'40ft Standard', 26.50, N'InTransit', 28),
(29, N'HLXU7138368', N'40ft Standard', 26.50, N'InTransit', 29),
(30, N'EMCU8139739', N'40ft Standard', 26.50, N'InTransit', 30);
INSERT INTO [dbo].[Container] ([ContainerId], [ContainerCode], [ContainerType], [MaxWeightTons], [Status], [CurrentShipmentId]) VALUES
(31, N'OOLU4141100', N'40ft Standard', 26.50, N'InTransit', 31),
(32, N'ONEU5142471', N'40ft Standard', 26.50, N'InTransit', 32),
(33, N'MSCU6143842', N'40ft Standard', 26.50, N'InTransit', 33),
(34, N'CSNU7145213', N'40ft Standard', 26.50, N'InTransit', 34),
(35, N'TGHU8146584', N'40ft Standard', 26.50, N'Loading', 35),
(36, N'CMAU4147955', N'40ft Standard', 26.50, N'Loading', 36),
(37, N'HLXU5149326', N'40ft Standard', 26.50, N'Loading', 37),
(38, N'EMCU6150697', N'40ft Standard', 26.50, N'Loading', 38),
(39, N'OOLU7152068', N'40ft Standard', 26.50, N'Loading', 39),
(40, N'ONEU8153439', N'40ft Standard', 26.50, N'Loading', 40);
INSERT INTO [dbo].[Container] ([ContainerId], [ContainerCode], [ContainerType], [MaxWeightTons], [Status], [CurrentShipmentId]) VALUES
(41, N'MSCU4154800', N'40ft Standard', 26.50, N'Loading', 41),
(42, N'CSNU5156171', N'40ft Standard', 26.50, N'Loading', 42),
(43, N'TGHU6157542', N'40ft Standard', 26.50, N'Loading', 43),
(44, N'CMAU7158913', N'40ft Standard', 26.50, N'Loading', 44),
(45, N'HLXU8160284', N'40ft Standard', 26.50, N'InTransit', 45),
(46, N'EMCU4161655', N'40ft Standard', 26.50, N'InTransit', 46),
(47, N'OOLU5163026', N'40ft Standard', 26.50, N'InTransit', 47),
(48, N'ONEU6164397', N'40ft Standard', 26.50, N'InTransit', 48),
(49, N'MSCU7165768', N'40ft Standard', 26.50, N'InTransit', 49),
(50, N'CSNU8167139', N'40ft Standard', 26.50, N'InTransit', 50);
INSERT INTO [dbo].[Container] ([ContainerId], [ContainerCode], [ContainerType], [MaxWeightTons], [Status], [CurrentShipmentId]) VALUES
(51, N'TGHU4168500', N'40ft Standard', 26.50, N'InTransit', 51),
(52, N'CMAU5169871', N'40ft Standard', 26.50, N'Empty', 52),
(53, N'HLXU6171242', N'40ft Standard', 26.50, N'Empty', 53),
(54, N'EMCU7172613', N'40ft Standard', 26.50, N'Empty', 54),
(55, N'OOLU8173984', N'40ft Standard', 26.50, N'Empty', 55),
(56, N'ONEU4175355', N'40ft High Cube', 26.00, N'Empty', NULL),
(57, N'MSCU5176726', N'40ft High Cube', 26.00, N'AtPort', NULL),
(58, N'CSNU6178097', N'40ft High Cube', 26.00, N'UnderMaintenance', NULL),
(59, N'TGHU7179468', N'40ft High Cube', 26.00, N'Empty', NULL),
(60, N'CMAU8180839', N'40ft High Cube', 26.00, N'AtPort', NULL);
INSERT INTO [dbo].[Container] ([ContainerId], [ContainerCode], [ContainerType], [MaxWeightTons], [Status], [CurrentShipmentId]) VALUES
(61, N'HLXU4182200', N'40ft High Cube', 26.00, N'Empty', NULL),
(62, N'EMCU5183571', N'40ft High Cube', 26.00, N'AtPort', NULL),
(63, N'OOLU6184942', N'40ft High Cube', 26.00, N'UnderMaintenance', NULL),
(64, N'ONEU7186313', N'40ft High Cube', 26.00, N'Empty', NULL),
(65, N'MSCU8187684', N'40ft High Cube', 26.00, N'AtPort', NULL),
(66, N'CSNU4189055', N'40ft High Cube', 26.00, N'Empty', NULL),
(67, N'TGHU5190426', N'40ft High Cube', 26.00, N'AtPort', NULL),
(68, N'CMAU6191797', N'40ft High Cube', 26.00, N'UnderMaintenance', NULL),
(69, N'HLXU7193168', N'40ft High Cube', 26.00, N'Empty', NULL),
(70, N'EMCU8194539', N'40ft High Cube', 26.00, N'AtPort', NULL);
INSERT INTO [dbo].[Container] ([ContainerId], [ContainerCode], [ContainerType], [MaxWeightTons], [Status], [CurrentShipmentId]) VALUES
(71, N'OOLU4195900', N'Reefer', 27.00, N'Empty', NULL),
(72, N'ONEU5197271', N'Reefer', 27.00, N'AtPort', NULL),
(73, N'MSCU6198642', N'Reefer', 27.00, N'UnderMaintenance', NULL),
(74, N'CSNU7200013', N'Reefer', 27.00, N'Empty', NULL),
(75, N'TGHU8201384', N'Reefer', 27.00, N'AtPort', NULL),
(76, N'CMAU4202755', N'Reefer', 27.00, N'Empty', NULL),
(77, N'HLXU5204126', N'Open Top', 22.50, N'AtPort', NULL),
(78, N'EMCU6205497', N'Open Top', 22.50, N'UnderMaintenance', NULL),
(79, N'OOLU7206868', N'Open Top', 22.50, N'Empty', NULL),
(80, N'ONEU8208239', N'Open Top', 22.50, N'AtPort', NULL);
SET IDENTITY_INSERT [dbo].[Container] OFF;
SET IDENTITY_INSERT [dbo].[Invoice] ON;
INSERT INTO [dbo].[Invoice] ([InvoiceId], [InvoiceCode], [BookingId], [IssueDate], [DueDate], [TotalAmount], [PaidAmount], [Currency], [Status]) VALUES
(1, N'INV-2025-0001', 1, '2025-09-30', '2025-10-15', 50600.00, 50600.00, N'USD', N'FullyPaid'),
(2, N'INV-2025-0002', 2, '2025-06-13', '2025-07-05', 43680.00, 43680.00, N'USD', N'FullyPaid'),
(3, N'INV-2025-0003', 3, '2025-07-08', '2025-08-06', 37050.00, 37050.00, N'USD', N'FullyPaid'),
(4, N'INV-2026-0004', 4, '2026-06-27', '2026-07-17', 24845.46, 24845.46, N'USD', N'FullyPaid'),
(5, N'INV-2026-0005', 5, '2026-06-22', '2026-07-19', 56335.56, 24787.65, N'USD', N'PartiallyPaid'),
(6, N'INV-2025-0006', 6, '2025-07-07', '2025-07-25', 31572.60, 0.00, N'USD', N'Unpaid'),
(7, N'INV-2025-0007', 7, '2025-04-27', '2025-05-22', 24106.59, 11089.03, N'USD', N'PartiallyPaid'),
(8, N'INV-2026-0008', 8, '2026-06-20', '2026-07-06', 5959.44, 5959.44, N'USD', N'FullyPaid'),
(9, N'INV-2026-0009', 9, '2026-06-12', '2026-07-05', 9376.92, 4500.92, N'USD', N'PartiallyPaid'),
(10, N'INV-2026-0010', 10, '2026-06-13', '2026-07-13', 68978.56, 0.00, N'USD', N'Unpaid');
INSERT INTO [dbo].[Invoice] ([InvoiceId], [InvoiceCode], [BookingId], [IssueDate], [DueDate], [TotalAmount], [PaidAmount], [Currency], [Status]) VALUES
(11, N'INV-2026-0011', 11, '2026-08-06', '2026-08-27', 62612.55, 0.00, N'USD', N'Unpaid'),
(12, N'INV-2025-0012', 12, '2025-12-23', '2026-01-20', 35900.70, 18309.36, N'USD', N'PartiallyPaid'),
(13, N'INV-2026-0013', 13, '2026-09-12', '2026-10-01', 44967.05, 44967.05, N'USD', N'FullyPaid'),
(14, N'INV-2025-0014', 14, '2025-10-22', '2025-11-17', 70194.36, 70194.36, N'USD', N'FullyPaid'),
(15, N'INV-2026-0015', 15, '2026-07-31', '2026-08-17', 36613.47, 0.00, N'USD', N'Unpaid'),
(16, N'INV-2026-0016', 16, '2026-11-02', '2026-11-26', 65378.60, 65378.60, N'USD', N'FullyPaid'),
(17, N'INV-2026-0017', 17, '2026-04-28', '2026-05-13', 65852.50, 0.00, N'USD', N'Unpaid'),
(18, N'INV-2026-0018', 18, '2026-04-20', '2026-05-12', 54365.76, 30988.48, N'USD', N'PartiallyPaid'),
(19, N'INV-2026-0019', 19, '2026-08-10', '2026-09-08', 35530.56, 0.00, N'USD', N'Overdue'),
(20, N'INV-2026-0020', 20, '2026-11-07', '2026-11-27', 16188.24, 0.00, N'USD', N'Unpaid');
INSERT INTO [dbo].[Invoice] ([InvoiceId], [InvoiceCode], [BookingId], [IssueDate], [DueDate], [TotalAmount], [PaidAmount], [Currency], [Status]) VALUES
(21, N'INV-2026-0021', 21, '2026-11-22', '2026-12-19', 62928.00, 0.00, N'USD', N'Unpaid'),
(22, N'INV-2025-0022', 22, '2025-12-18', '2026-01-05', 53063.20, 32368.55, N'USD', N'PartiallyPaid'),
(23, N'INV-2025-0023', 23, '2025-06-26', '2025-07-21', 54088.65, 54088.65, N'USD', N'FullyPaid'),
(24, N'INV-2026-0024', 24, '2026-03-30', '2026-04-15', 50608.74, 31883.51, N'USD', N'PartiallyPaid'),
(25, N'INV-2025-0025', 25, '2025-04-13', '2025-05-06', 52562.65, 52562.65, N'USD', N'FullyPaid'),
(26, N'INV-2025-0026', 26, '2025-12-27', '2026-01-26', 83404.80, 54213.12, N'USD', N'PartiallyPaid'),
(27, N'INV-2025-0027', 27, '2025-05-15', '2025-06-05', 52467.75, 0.00, N'USD', N'Unpaid'),
(28, N'INV-2025-0028', 28, '2025-04-02', '2025-04-30', 63509.82, 63509.82, N'USD', N'FullyPaid'),
(29, N'INV-2026-0029', 29, '2026-07-12', '2026-07-31', 51742.20, 35184.70, N'USD', N'PartiallyPaid'),
(30, N'INV-2025-0030', 30, '2025-09-12', '2025-10-08', 17512.32, 0.00, N'USD', N'Unpaid');
INSERT INTO [dbo].[Invoice] ([InvoiceId], [InvoiceCode], [BookingId], [IssueDate], [DueDate], [TotalAmount], [PaidAmount], [Currency], [Status]) VALUES
(31, N'INV-2026-0031', 31, '2026-09-22', '2026-10-09', 42628.80, 29840.16, N'EUR', N'PartiallyPaid'),
(32, N'INV-2025-0032', 32, '2025-11-20', '2025-12-14', 18344.07, 0.00, N'EUR', N'Unpaid'),
(33, N'INV-2025-0033', 33, '2025-03-16', '2025-03-31', 29242.84, 29242.84, N'EUR', N'FullyPaid'),
(34, N'INV-2026-0034', 34, '2026-02-09', '2026-03-03', 35490.80, 35490.80, N'EUR', N'FullyPaid'),
(35, N'INV-2025-0035', 35, '2025-08-30', '2025-09-28', 78162.00, 0.00, N'EUR', N'Unpaid'),
(36, N'INV-2026-0036', 36, '2026-07-27', '2026-08-16', 24004.00, 0.00, N'EUR', N'Unpaid'),
(37, N'INV-2026-0037', 37, '2026-07-13', '2026-08-09', 51943.14, 23374.41, N'EUR', N'PartiallyPaid'),
(38, N'INV-2025-0038', 38, '2025-05-13', '2025-05-31', 83522.61, 38420.40, N'EUR', N'PartiallyPaid'),
(39, N'INV-2026-0039', 39, '2026-06-28', '2026-07-23', 38618.50, 0.00, N'EUR', N'Overdue'),
(40, N'INV-2026-0040', 40, '2026-05-02', '2026-05-18', 24938.49, 0.00, N'EUR', N'Overdue');
INSERT INTO [dbo].[Invoice] ([InvoiceId], [InvoiceCode], [BookingId], [IssueDate], [DueDate], [TotalAmount], [PaidAmount], [Currency], [Status]) VALUES
(41, N'INV-2025-0041', 41, '2025-04-16', '2025-05-09', 52650.00, 0.00, N'EUR', N'Unpaid'),
(42, N'INV-2026-0042', 42, '2026-01-04', '2026-02-03', 12133.82, 6066.91, N'EUR', N'PartiallyPaid'),
(43, N'INV-2025-0043', 43, '2025-03-04', '2025-03-25', 665425.60, 339367.06, N'EGP', N'PartiallyPaid'),
(44, N'INV-2026-0044', 44, '2026-08-30', '2026-09-27', 501435.84, 260746.64, N'EGP', N'PartiallyPaid'),
(45, N'INV-2025-0045', 45, '2025-05-22', '2025-06-10', 758046.72, 758046.72, N'EGP', N'FullyPaid'),
(46, N'INV-2026-0046', 46, '2026-01-23', '2026-02-18', 783978.40, 783978.40, N'EGP', N'FullyPaid'),
(47, N'INV-2025-0047', 47, '2025-08-24', '2025-09-10', 353947.16, 0.00, N'EGP', N'Unpaid'),
(48, N'INV-2026-0048', 48, '2026-03-27', '2026-04-20', 247555.80, 0.00, N'EGP', N'Cancelled'),
(49, N'INV-2026-0049', 49, '2026-05-07', '2026-05-22', 303059.68, 0.00, N'EGP', N'Unpaid'),
(50, N'INV-2025-0050', 50, '2025-09-11', '2025-10-03', 463788.29, 0.00, N'EGP', N'Cancelled');
SET IDENTITY_INSERT [dbo].[Invoice] OFF;
SET IDENTITY_INSERT [dbo].[Payment] ON;
INSERT INTO [dbo].[Payment] ([PaymentId], [PaymentCode], [InvoiceId], [PaymentDate], [Amount], [Method], [Reference]) VALUES
(1, N'PAY-2025-0001', 1, '2025-10-03T11:00:00', 25300.00, N'Cash', N'REF 20250001'),
(2, N'PAY-2025-0002', 1, '2025-10-20T12:00:00', 25300.00, N'BankTransfer', N'REF 20250002'),
(3, N'PAY-2025-0003', 2, '2025-06-17T11:17:00', 21840.00, N'CreditCard', N'REF 20250003'),
(4, N'PAY-2025-0004', 2, '2025-07-04T12:17:00', 21840.00, N'Cheque', NULL),
(5, N'PAY-2025-0005', 3, '2025-07-13T11:34:00', 18525.00, N'Cash', N'REF 20250005'),
(6, N'PAY-2025-0006', 3, '2025-07-30T12:34:00', 18525.00, N'BankTransfer', N'REF 20250006'),
(7, N'PAY-2026-0007', 4, '2026-07-03T11:51:00', 12422.73, N'CreditCard', N'REF 20260007'),
(8, N'PAY-2026-0008', 4, '2026-07-20T12:51:00', 12422.73, N'Cheque', NULL),
(9, N'PAY-2026-0009', 5, '2026-06-29T11:08:00', 8262.55, N'Cash', N'REF 20260009'),
(10, N'PAY-2026-0010', 5, '2026-07-16T12:08:00', 8262.55, N'BankTransfer', N'REF 20260010');
INSERT INTO [dbo].[Payment] ([PaymentId], [PaymentCode], [InvoiceId], [PaymentDate], [Amount], [Method], [Reference]) VALUES
(11, N'PAY-2026-0011', 5, '2026-08-02T13:08:00', 8262.55, N'CreditCard', N'REF 20260011'),
(12, N'PAY-2025-0012', 7, '2025-05-06T11:42:00', 3696.34, N'Cheque', NULL),
(13, N'PAY-2025-0013', 7, '2025-05-23T12:42:00', 3696.34, N'Cash', N'REF 20250013'),
(14, N'PAY-2025-0014', 7, '2025-06-09T13:42:00', 3696.35, N'BankTransfer', N'REF 20250014'),
(15, N'PAY-2026-0015', 8, '2026-06-30T11:59:00', 2979.72, N'CreditCard', N'REF 20260015'),
(16, N'PAY-2026-0016', 8, '2026-07-17T12:59:00', 2979.72, N'Cheque', NULL),
(17, N'PAY-2026-0017', 9, '2026-06-23T11:16:00', 1500.31, N'Cash', N'REF 20260017'),
(18, N'PAY-2026-0018', 9, '2026-07-10T12:16:00', 1500.31, N'BankTransfer', N'REF 20260018'),
(19, N'PAY-2026-0019', 9, '2026-07-27T13:16:00', 1500.30, N'CreditCard', N'REF 20260019'),
(20, N'PAY-2025-0020', 12, '2025-12-26T11:07:00', 6103.12, N'Cheque', NULL);
INSERT INTO [dbo].[Payment] ([PaymentId], [PaymentCode], [InvoiceId], [PaymentDate], [Amount], [Method], [Reference]) VALUES
(21, N'PAY-2026-0021', 12, '2026-01-12T12:07:00', 6103.12, N'Cash', N'REF 20260021'),
(22, N'PAY-2026-0022', 12, '2026-01-29T13:07:00', 6103.12, N'BankTransfer', N'REF 20260022'),
(23, N'PAY-2026-0023', 13, '2026-09-16T11:24:00', 44967.05, N'CreditCard', N'REF 20260023'),
(24, N'PAY-2025-0024', 14, '2025-10-27T11:41:00', 70194.36, N'Cheque', NULL),
(25, N'PAY-2026-0025', 16, '2026-11-09T11:15:00', 65378.60, N'Cash', N'REF 20260025'),
(26, N'PAY-2026-0026', 18, '2026-04-29T11:49:00', 10329.49, N'BankTransfer', N'REF 20260026'),
(27, N'PAY-2026-0027', 18, '2026-05-16T12:49:00', 10329.49, N'CreditCard', N'REF 20260027'),
(28, N'PAY-2026-0028', 18, '2026-06-02T13:49:00', 10329.50, N'Cheque', NULL),
(29, N'PAY-2025-0029', 22, '2025-12-31T11:57:00', 10789.52, N'Cash', N'REF 20250029'),
(30, N'PAY-2026-0030', 22, '2026-01-17T12:57:00', 10789.52, N'BankTransfer', N'REF 20260030');
INSERT INTO [dbo].[Payment] ([PaymentId], [PaymentCode], [InvoiceId], [PaymentDate], [Amount], [Method], [Reference]) VALUES
(31, N'PAY-2026-0031', 22, '2026-02-03T13:57:00', 10789.51, N'CreditCard', N'REF 20260031'),
(32, N'PAY-2025-0032', 23, '2025-06-29T11:14:00', 54088.65, N'Cheque', NULL),
(33, N'PAY-2026-0033', 24, '2026-04-03T11:31:00', 10627.84, N'Cash', N'REF 20260033'),
(34, N'PAY-2026-0034', 24, '2026-04-20T12:31:00', 10627.84, N'BankTransfer', N'REF 20260034'),
(35, N'PAY-2026-0035', 24, '2026-05-07T13:31:00', 10627.83, N'CreditCard', N'REF 20260035'),
(36, N'PAY-2025-0036', 25, '2025-04-18T11:48:00', 52562.65, N'Cheque', NULL),
(37, N'PAY-2026-0037', 26, '2026-01-02T11:05:00', 18071.04, N'Cash', N'REF 20260037'),
(38, N'PAY-2026-0038', 26, '2026-01-19T12:05:00', 18071.04, N'BankTransfer', N'REF 20260038'),
(39, N'PAY-2026-0039', 26, '2026-02-05T13:05:00', 18071.04, N'CreditCard', N'REF 20260039'),
(40, N'PAY-2025-0040', 28, '2025-04-10T11:39:00', 63509.82, N'Cheque', NULL);
INSERT INTO [dbo].[Payment] ([PaymentId], [PaymentCode], [InvoiceId], [PaymentDate], [Amount], [Method], [Reference]) VALUES
(41, N'PAY-2026-0041', 29, '2026-07-21T11:56:00', 11728.23, N'Cash', N'REF 20260041'),
(42, N'PAY-2026-0042', 29, '2026-08-07T12:56:00', 11728.23, N'BankTransfer', N'REF 20260042'),
(43, N'PAY-2026-0043', 29, '2026-08-24T13:56:00', 11728.24, N'CreditCard', N'REF 20260043'),
(44, N'PAY-2026-0044', 31, '2026-10-03T11:30:00', 9946.72, N'Cheque', NULL),
(45, N'PAY-2026-0045', 31, '2026-10-20T12:30:00', 9946.72, N'Cash', N'REF 20260045'),
(46, N'PAY-2026-0046', 31, '2026-11-06T13:30:00', 9946.72, N'BankTransfer', N'REF 20260046'),
(47, N'PAY-2025-0047', 33, '2025-03-29T11:04:00', 29242.84, N'CreditCard', N'REF 20250047'),
(48, N'PAY-2026-0048', 34, '2026-02-12T11:21:00', 35490.80, N'Cheque', NULL),
(49, N'PAY-2026-0049', 37, '2026-07-19T11:12:00', 11687.20, N'Cash', N'REF 20260049'),
(50, N'PAY-2026-0050', 37, '2026-08-05T12:12:00', 11687.21, N'BankTransfer', N'REF 20260050');
INSERT INTO [dbo].[Payment] ([PaymentId], [PaymentCode], [InvoiceId], [PaymentDate], [Amount], [Method], [Reference]) VALUES
(51, N'PAY-2025-0051', 38, '2025-05-20T11:29:00', 19210.20, N'CreditCard', N'REF 20250051'),
(52, N'PAY-2025-0052', 38, '2025-06-06T12:29:00', 19210.20, N'Cheque', NULL),
(53, N'PAY-2026-0053', 42, '2026-01-15T11:37:00', 3033.46, N'Cash', N'REF 20260053'),
(54, N'PAY-2026-0054', 42, '2026-02-01T12:37:00', 3033.45, N'BankTransfer', N'REF 20260054'),
(55, N'PAY-2025-0055', 43, '2025-03-16T11:54:00', 169683.53, N'CreditCard', N'REF 20250055'),
(56, N'PAY-2025-0056', 43, '2025-04-02T12:54:00', 169683.53, N'Cheque', NULL),
(57, N'PAY-2026-0057', 44, '2026-09-12T11:11:00', 130373.32, N'Cash', N'REF 20260057'),
(58, N'PAY-2026-0058', 44, '2026-09-29T12:11:00', 130373.32, N'BankTransfer', N'REF 20260058'),
(59, N'PAY-2025-0059', 45, '2025-05-25T11:28:00', 758046.72, N'CreditCard', N'REF 20250059'),
(60, N'PAY-2026-0060', 46, '2026-01-27T11:45:00', 783978.40, N'Cheque', NULL);
SET IDENTITY_INSERT [dbo].[Payment] OFF;
SET IDENTITY_INSERT [dbo].[Maintenance] ON;
INSERT INTO [dbo].[Maintenance] ([MaintenanceId], [VesselId], [MaintenanceType], [Description], [StartDate], [EndDate], [Cost], [Status]) VALUES
(1, 1, N'Engine', N'Main engine overhaul', '2026-09-03', '2026-09-05', 2500.00, N'Completed'),
(2, 6, N'Engine', N'Hull cleaning and painting', '2025-09-17', '2025-09-20', 6731.00, N'Completed'),
(3, 11, N'Engine', N'Generator servicing', '2025-05-10', '2025-05-14', 10962.00, N'Completed'),
(4, 16, N'Engine', N'Fire safety system check', '2026-03-29', '2026-04-03', 15193.00, N'Completed'),
(5, 5, N'Engine', N'Dry docking works', '2026-07-02', '2026-07-08', 19424.00, N'Completed'),
(6, 10, N'Engine', N'Ballast pump repair', '2025-06-01', '2025-06-08', 23655.00, N'Completed'),
(7, 15, N'Engine', N'Radar calibration', '2026-06-02', '2026-06-10', 27886.00, N'Completed'),
(8, 4, N'Engine', N'Life raft inspection', '2025-05-29', '2025-06-07', 32117.00, N'Completed'),
(9, 9, N'Engine', N'Propeller polishing', '2025-08-08', '2025-08-18', 36348.00, N'Completed'),
(10, 14, N'Engine', N'Cargo hold refurbishment', '2025-10-28', '2025-11-08', 40579.00, N'Completed');
INSERT INTO [dbo].[Maintenance] ([MaintenanceId], [VesselId], [MaintenanceType], [Description], [StartDate], [EndDate], [Cost], [Status]) VALUES
(11, 3, N'Hull', N'Main engine overhaul', '2026-10-18', '2026-10-30', 44810.00, N'Completed'),
(12, 8, N'Hull', N'Hull cleaning and painting', '2026-05-25', '2026-06-07', 49041.00, N'Completed'),
(13, 13, N'Hull', N'Generator servicing', '2026-07-01', '2026-07-15', 53272.00, N'Completed'),
(14, 2, N'Hull', N'Fire safety system check', '2026-06-08', '2026-06-23', 57503.00, N'Completed'),
(15, 7, N'Hull', N'Dry docking works', '2026-03-28', '2026-04-13', 61734.00, N'Completed'),
(16, 12, N'Hull', N'Ballast pump repair', '2025-06-04', '2025-06-21', 65965.00, N'Completed'),
(17, 1, N'Hull', N'Radar calibration', '2026-07-24', '2026-08-11', 70196.00, N'Completed'),
(18, 6, N'Hull', N'Life raft inspection', '2025-12-04', '2025-12-23', 74427.00, N'Completed'),
(19, 11, N'Electrical', N'Propeller polishing', '2025-10-25', '2025-11-14', 78658.00, N'Completed'),
(20, 16, N'Electrical', N'Cargo hold refurbishment', '2025-02-18', '2025-02-20', 82889.00, N'Completed');
INSERT INTO [dbo].[Maintenance] ([MaintenanceId], [VesselId], [MaintenanceType], [Description], [StartDate], [EndDate], [Cost], [Status]) VALUES
(21, 5, N'Electrical', N'Main engine overhaul', '2025-10-17', '2025-10-20', 87120.00, N'Completed'),
(22, 10, N'Electrical', N'Hull cleaning and painting', '2026-05-31', '2026-06-04', 91351.00, N'Completed'),
(23, 15, N'Electrical', N'Generator servicing', '2025-01-23', NULL, 95582.00, N'Scheduled'),
(24, 4, N'Electrical', N'Fire safety system check', '2026-10-07', NULL, 99813.00, N'Scheduled'),
(25, 9, N'Safety', N'Dry docking works', '2026-07-30', NULL, 104044.00, N'Scheduled'),
(26, 14, N'Safety', N'Ballast pump repair', '2025-03-03', NULL, 108275.00, N'Scheduled'),
(27, 3, N'Safety', N'Radar calibration', '2025-06-16', NULL, 112506.00, N'Scheduled'),
(28, 8, N'Safety', N'Life raft inspection', '2025-11-07', NULL, 116737.00, N'Scheduled'),
(29, 13, N'Safety', N'Propeller polishing', '2025-07-03', NULL, 120968.00, N'Scheduled'),
(30, 2, N'Safety', N'Cargo hold refurbishment', '2026-07-17', NULL, 125199.00, N'Scheduled');
INSERT INTO [dbo].[Maintenance] ([MaintenanceId], [VesselId], [MaintenanceType], [Description], [StartDate], [EndDate], [Cost], [Status]) VALUES
(31, 7, N'Docking', N'Main engine overhaul', '2026-10-02', NULL, 129430.00, N'InProgress'),
(32, 12, N'Docking', N'Hull cleaning and painting', '2026-05-10', NULL, 133661.00, N'InProgress'),
(33, 1, N'Docking', N'Generator servicing', '2025-02-20', NULL, 137892.00, N'InProgress'),
(34, 6, N'Docking', N'Fire safety system check', '2025-03-31', NULL, 142123.00, N'InProgress'),
(35, 11, N'Docking', N'Dry docking works', '2026-11-29', NULL, 146354.00, N'InProgress'),
(36, 16, N'Docking', N'Ballast pump repair', '2025-09-05', NULL, 150585.00, N'InProgress'),
(37, 5, N'Other', N'Radar calibration', '2026-03-10', NULL, 154816.00, N'Cancelled'),
(38, 10, N'Other', N'Life raft inspection', '2026-10-21', NULL, 159047.00, N'Cancelled'),
(39, 15, N'Other', N'Propeller polishing', '2025-07-03', NULL, 163278.00, N'Cancelled'),
(40, 4, N'Other', N'Cargo hold refurbishment', '2026-07-03', NULL, 167509.00, N'Cancelled');
SET IDENTITY_INSERT [dbo].[Maintenance] OFF;
SET IDENTITY_INSERT [dbo].[VesselCertificate] ON;
INSERT INTO [dbo].[VesselCertificate] ([VesselCertificateId], [VesselId], [CertificateName], [CertificateCode], [IssuingAuthority], [IssueDate], [ExpiryDate]) VALUES
(1, 1, N'Safety Construction Certificate', N'VC-2025-0001', N'Classification Society', '2025-01-26', '2026-12-31'),
(2, 1, N'Safety Equipment Certificate', N'VC-2026-0002', N'Port State Control', '2025-05-25', '2026-12-31'),
(3, 1, N'Load Line Certificate', N'VC-2025-0003', N'Flag Administration', '2025-08-09', '2026-12-31'),
(4, 1, N'ISM Document Certificate', N'VC-2026-0004', N'Classification Society', '2025-01-05', '2026-12-31'),
(5, 2, N'Safety Construction Certificate', N'VC-2025-0005', N'Port State Control', '2025-06-02', '2026-12-31'),
(6, 2, N'Safety Equipment Certificate', N'VC-2026-0006', N'Flag Administration', '2025-01-05', '2026-12-31'),
(7, 2, N'Load Line Certificate', N'VC-2025-0007', N'Classification Society', '2025-07-05', '2026-12-31'),
(8, 2, N'ISM Document Certificate', N'VC-2026-0008', N'Port State Control', '2025-04-21', '2026-12-31'),
(9, 3, N'Safety Construction Certificate', N'VC-2025-0009', N'Flag Administration', '2025-04-14', '2026-12-31'),
(10, 3, N'Safety Equipment Certificate', N'VC-2026-0010', N'Classification Society', '2025-02-24', '2026-12-31');
INSERT INTO [dbo].[VesselCertificate] ([VesselCertificateId], [VesselId], [CertificateName], [CertificateCode], [IssuingAuthority], [IssueDate], [ExpiryDate]) VALUES
(11, 3, N'Load Line Certificate', N'VC-2025-0011', N'Port State Control', '2025-02-21', '2026-12-31'),
(12, 3, N'ISM Document Certificate', N'VC-2026-0012', N'Flag Administration', '2025-02-04', '2026-12-31'),
(13, 4, N'Safety Construction Certificate', N'VC-2025-0013', N'Classification Society', '2025-04-28', '2026-12-31'),
(14, 4, N'Safety Equipment Certificate', N'VC-2026-0014', N'Port State Control', '2025-04-15', '2026-12-31'),
(15, 4, N'Load Line Certificate', N'VC-2025-0015', N'Flag Administration', '2025-08-09', '2026-12-31'),
(16, 4, N'ISM Document Certificate', N'VC-2026-0016', N'Classification Society', '2025-03-16', '2026-12-31'),
(17, 5, N'Safety Construction Certificate', N'VC-2025-0017', N'Port State Control', '2025-07-16', '2026-12-31'),
(18, 5, N'Safety Equipment Certificate', N'VC-2026-0018', N'Flag Administration', '2025-06-21', '2026-12-31'),
(19, 5, N'Load Line Certificate', N'VC-2025-0019', N'Classification Society', '2025-04-01', '2026-12-31'),
(20, 5, N'ISM Document Certificate', N'VC-2026-0020', N'Port State Control', '2025-08-08', '2026-12-31');
INSERT INTO [dbo].[VesselCertificate] ([VesselCertificateId], [VesselId], [CertificateName], [CertificateCode], [IssuingAuthority], [IssueDate], [ExpiryDate]) VALUES
(21, 6, N'Safety Construction Certificate', N'VC-2025-0021', N'Flag Administration', '2025-06-21', '2026-12-31'),
(22, 6, N'Safety Equipment Certificate', N'VC-2026-0022', N'Classification Society', '2025-04-29', '2026-12-31'),
(23, 6, N'Load Line Certificate', N'VC-2025-0023', N'Port State Control', '2025-05-11', '2026-12-31'),
(24, 6, N'ISM Document Certificate', N'VC-2026-0024', N'Flag Administration', '2025-04-24', '2026-12-31'),
(25, 7, N'Safety Construction Certificate', N'VC-2025-0025', N'Classification Society', '2025-03-24', '2026-12-31'),
(26, 7, N'Safety Equipment Certificate', N'VC-2026-0026', N'Port State Control', '2025-08-01', '2026-12-31'),
(27, 7, N'Load Line Certificate', N'VC-2025-0027', N'Flag Administration', '2025-04-25', '2026-12-31'),
(28, 7, N'ISM Document Certificate', N'VC-2026-0028', N'Classification Society', '2025-06-01', '2026-12-31'),
(29, 8, N'Safety Construction Certificate', N'VC-2025-0029', N'Port State Control', '2025-06-07', '2026-12-31'),
(30, 8, N'Safety Equipment Certificate', N'VC-2026-0030', N'Flag Administration', '2025-02-23', '2026-12-31');
INSERT INTO [dbo].[VesselCertificate] ([VesselCertificateId], [VesselId], [CertificateName], [CertificateCode], [IssuingAuthority], [IssueDate], [ExpiryDate]) VALUES
(31, 8, N'Load Line Certificate', N'VC-2025-0031', N'Classification Society', '2025-08-05', '2026-12-31'),
(32, 8, N'ISM Document Certificate', N'VC-2026-0032', N'Port State Control', '2025-07-01', '2026-12-31'),
(33, 9, N'Safety Construction Certificate', N'VC-2025-0033', N'Flag Administration', '2025-03-07', '2026-12-31'),
(34, 9, N'Safety Equipment Certificate', N'VC-2026-0034', N'Classification Society', '2025-05-23', '2026-12-31'),
(35, 9, N'Load Line Certificate', N'VC-2025-0035', N'Port State Control', '2025-01-18', '2026-12-31'),
(36, 9, N'ISM Document Certificate', N'VC-2026-0036', N'Flag Administration', '2025-04-11', '2026-12-31'),
(37, 10, N'Safety Construction Certificate', N'VC-2025-0037', N'Classification Society', '2025-05-14', '2026-12-31'),
(38, 10, N'Safety Equipment Certificate', N'VC-2026-0038', N'Port State Control', '2025-01-22', '2026-12-31'),
(39, 10, N'Load Line Certificate', N'VC-2025-0039', N'Flag Administration', '2025-01-17', '2026-12-31'),
(40, 10, N'ISM Document Certificate', N'VC-2026-0040', N'Classification Society', '2025-07-11', '2026-12-31');
INSERT INTO [dbo].[VesselCertificate] ([VesselCertificateId], [VesselId], [CertificateName], [CertificateCode], [IssuingAuthority], [IssueDate], [ExpiryDate]) VALUES
(41, 11, N'Safety Construction Certificate', N'VC-2025-0041', N'Port State Control', '2025-05-18', '2026-12-31'),
(42, 11, N'Safety Equipment Certificate', N'VC-2026-0042', N'Flag Administration', '2025-04-07', '2026-12-31'),
(43, 11, N'Load Line Certificate', N'VC-2025-0043', N'Classification Society', '2025-03-10', '2026-12-31'),
(44, 11, N'ISM Document Certificate', N'VC-2026-0044', N'Port State Control', '2025-06-21', '2026-12-31'),
(45, 12, N'Safety Construction Certificate', N'VC-2025-0045', N'Flag Administration', '2025-01-31', '2026-12-25'),
(46, 12, N'Safety Equipment Certificate', N'VC-2026-0046', N'Classification Society', '2025-06-13', '2026-12-23'),
(47, 12, N'Load Line Certificate', N'VC-2025-0047', N'Port State Control', '2025-04-07', '2026-12-25'),
(48, 12, N'ISM Document Certificate', N'VC-2026-0048', N'Flag Administration', '2025-06-11', '2026-12-22'),
(49, 13, N'Safety Construction Certificate', N'VC-2025-0049', N'Classification Society', '2025-02-28', '2026-12-22'),
(50, 13, N'Safety Equipment Certificate', N'VC-2026-0050', N'Port State Control', '2025-06-20', '2026-12-27');
INSERT INTO [dbo].[VesselCertificate] ([VesselCertificateId], [VesselId], [CertificateName], [CertificateCode], [IssuingAuthority], [IssueDate], [ExpiryDate]) VALUES
(51, 13, N'Load Line Certificate', N'VC-2025-0051', N'Flag Administration', '2025-04-22', '2026-12-26'),
(52, 14, N'Safety Construction Certificate', N'VC-2026-0052', N'Classification Society', '2025-07-26', '2026-12-22'),
(53, 14, N'Safety Equipment Certificate', N'VC-2025-0053', N'Port State Control', '2025-07-29', '2026-05-30'),
(54, 14, N'Load Line Certificate', N'VC-2026-0054', N'Flag Administration', '2025-03-14', '2026-08-26'),
(55, 15, N'Safety Construction Certificate', N'VC-2025-0055', N'Classification Society', '2025-02-03', '2026-11-13'),
(56, 15, N'Safety Equipment Certificate', N'VC-2026-0056', N'Port State Control', '2025-04-27', '2026-07-16'),
(57, 15, N'Load Line Certificate', N'VC-2025-0057', N'Flag Administration', '2025-04-27', '2026-08-06'),
(58, 16, N'Safety Construction Certificate', N'VC-2026-0058', N'Classification Society', '2025-01-18', '2026-07-20'),
(59, 16, N'Safety Equipment Certificate', N'VC-2025-0059', N'Port State Control', '2025-01-10', '2026-10-25'),
(60, 16, N'Load Line Certificate', N'VC-2026-0060', N'Flag Administration', '2025-05-02', '2026-09-27');
SET IDENTITY_INSERT [dbo].[VesselCertificate] OFF;
SET IDENTITY_INSERT [dbo].[CargoClaim] ON;
INSERT INTO [dbo].[CargoClaim] ([CargoClaimId], [ClaimCode], [ShipmentId], [ClaimDate], [ClaimAmount], [Description], [Status], [ResolutionDate]) VALUES
(1, N'CLM-2026-0001', 1, '2026-08-17', 500.00, N'Water damage to packaging', N'Submitted', NULL),
(2, N'CLM-2026-0002', 2, '2026-08-24', 1483.00, N'Shortage on delivery', N'Submitted', NULL),
(3, N'CLM-2025-0003', 3, '2025-12-08', 2466.00, N'Crushed cartons on arrival', N'Submitted', NULL),
(4, N'CLM-2026-0004', 4, '2026-03-27', 3449.00, N'Temperature excursion in transit', N'Submitted', NULL),
(5, N'CLM-2025-0005', 5, '2025-09-03', 4432.00, N'Delayed delivery penalty', N'Submitted', NULL),
(6, N'CLM-2025-0006', 6, '2025-06-23', 5415.00, N'Scratched machinery surface', N'Submitted', NULL),
(7, N'CLM-2025-0007', 7, '2025-12-24', 6398.00, N'Missing seals on containers', N'UnderReview', NULL),
(8, N'CLM-2026-0008', 8, '2026-05-20', 7381.00, N'Late documentation dispute', N'UnderReview', NULL),
(9, N'CLM-2026-0009', 9, '2026-06-28', 8364.00, N'Water damage to packaging', N'UnderReview', NULL),
(10, N'CLM-2025-0010', 10, '2025-11-18', 9347.00, N'Shortage on delivery', N'UnderReview', NULL);
INSERT INTO [dbo].[CargoClaim] ([CargoClaimId], [ClaimCode], [ShipmentId], [ClaimDate], [ClaimAmount], [Description], [Status], [ResolutionDate]) VALUES
(11, N'CLM-2026-0011', 11, '2026-10-30', 10330.00, N'Crushed cartons on arrival', N'UnderReview', NULL),
(12, N'CLM-2025-0012', 12, '2025-08-16', 11313.00, N'Temperature excursion in transit', N'Approved', '2025-09-28'),
(13, N'CLM-2026-0013', 13, '2026-03-20', 12296.00, N'Delayed delivery penalty', N'Approved', '2026-05-05'),
(14, N'CLM-2026-0014', 14, '2026-04-18', 13279.00, N'Scratched machinery surface', N'Approved', '2026-06-06'),
(15, N'CLM-2025-0015', 15, '2025-12-04', 14262.00, N'Missing seals on containers', N'Approved', '2026-01-25'),
(16, N'CLM-2025-0016', 16, '2025-10-04', 15245.00, N'Late documentation dispute', N'Approved', '2025-11-28'),
(17, N'CLM-2026-0017', 17, '2026-08-11', 16228.00, N'Water damage to packaging', N'Rejected', '2026-10-08'),
(18, N'CLM-2026-0018', 18, '2026-04-07', 17211.00, N'Shortage on delivery', N'Rejected', '2026-04-17'),
(19, N'CLM-2026-0019', 19, '2026-02-01', 18194.00, N'Crushed cartons on arrival', N'Rejected', '2026-02-14'),
(20, N'CLM-2026-0020', 20, '2026-08-06', 19177.00, N'Temperature excursion in transit', N'Rejected', '2026-08-22');
INSERT INTO [dbo].[CargoClaim] ([CargoClaimId], [ClaimCode], [ShipmentId], [ClaimDate], [ClaimAmount], [Description], [Status], [ResolutionDate]) VALUES
(21, N'CLM-2026-0021', 21, '2026-08-04', 20160.00, N'Delayed delivery penalty', N'Rejected', '2026-08-23'),
(22, N'CLM-2026-0022', 22, '2026-05-24', 21143.00, N'Scratched machinery surface', N'Settled', '2026-06-15'),
(23, N'CLM-2026-0023', 45, '2026-08-10', 22126.00, N'Missing seals on containers', N'Settled', '2026-09-04'),
(24, N'CLM-2025-0024', 46, '2025-09-15', 23109.00, N'Late documentation dispute', N'Settled', '2025-10-13'),
(25, N'CLM-2025-0025', 47, '2025-09-24', 24092.00, N'Water damage to packaging', N'Settled', '2025-10-25');
SET IDENTITY_INSERT [dbo].[CargoClaim] OFF;
SET IDENTITY_INSERT [dbo].[Incident] ON;
INSERT INTO [dbo].[Incident] ([IncidentId], [IncidentCode], [VesselId], [VoyageId], [IncidentDate], [IncidentType], [Severity], [Description], [IsResolved]) VALUES
(1, N'INC-2025-0001', 1, NULL, '2025-04-28T06:00:00', N'Mechanical', N'Low', N'Main engine slowdown during passage', 1),
(2, N'INC-2025-0002', 4, 14, '2025-05-09T07:23:00', N'Mechanical', N'Low', N'Rough weather cargo shift', 1),
(3, N'INC-2025-0003', 7, 27, '2025-02-25T08:46:00', N'Mechanical', N'Low', N'Minor hull contact at berth', 1),
(4, N'INC-2025-0004', 10, NULL, '2025-08-15T09:09:00', N'Mechanical', N'Low', N'Galley fire extinguished', 1),
(5, N'INC-2025-0005', 13, 49, '2025-12-07T10:32:00', N'Mechanical', N'Low', N'Unauthorized access attempt at port', 1),
(6, N'INC-2026-0006', 16, 60, '2026-09-22T11:55:00', N'Weather', N'Medium', N'Steering gear alarm', 1),
(7, N'INC-2026-0007', 3, NULL, '2026-10-28T12:18:00', N'Weather', N'Medium', N'Generator failure at anchor', 1),
(8, N'INC-2025-0008', 6, 24, '2025-08-08T13:41:00', N'Weather', N'Medium', N'Container lashing damage', 1),
(9, N'INC-2025-0009', 9, 33, '2025-02-28T14:04:00', N'Weather', N'Medium', N'Main engine slowdown during passage', 1),
(10, N'INC-2026-0010', 12, NULL, '2026-01-15T15:27:00', N'Collision', N'Medium', N'Rough weather cargo shift', 1);
INSERT INTO [dbo].[Incident] ([IncidentId], [IncidentCode], [VesselId], [VoyageId], [IncidentDate], [IncidentType], [Severity], [Description], [IsResolved]) VALUES
(11, N'INC-2025-0011', 15, 57, '2025-06-25T16:50:00', N'Collision', N'Medium', N'Minor hull contact at berth', 1),
(12, N'INC-2025-0012', 2, 8, '2025-06-10T17:13:00', N'Collision', N'Medium', N'Galley fire extinguished', 1),
(13, N'INC-2026-0013', 5, NULL, '2026-10-09T18:36:00', N'Fire', N'High', N'Unauthorized access attempt at port', 1),
(14, N'INC-2025-0014', 8, 30, '2025-05-27T19:59:00', N'Fire', N'High', N'Steering gear alarm', 1),
(15, N'INC-2026-0015', 11, 43, '2026-03-27T06:22:00', N'Security', N'High', N'Generator failure at anchor', 0),
(16, N'INC-2025-0016', 14, NULL, '2025-05-23T07:45:00', N'Security', N'High', N'Container lashing damage', 0),
(17, N'INC-2026-0017', 1, 1, '2026-05-17T08:08:00', N'Security', N'High', N'Main engine slowdown during passage', 0),
(18, N'INC-2026-0018', 4, 14, '2026-12-08T09:31:00', N'Other', N'Critical', N'Rough weather cargo shift', 0),
(19, N'INC-2025-0019', 7, NULL, '2025-02-26T10:54:00', N'Other', N'Critical', N'Minor hull contact at berth', 0),
(20, N'INC-2026-0020', 10, 40, '2026-07-19T11:17:00', N'Other', N'Critical', N'Galley fire extinguished', 0);
SET IDENTITY_INSERT [dbo].[Incident] OFF;
SET IDENTITY_INSERT [dbo].[WorkHour] ON;
INSERT INTO [dbo].[WorkHour] ([WorkHourId], [CrewMemberId], [WorkDate], [HoursWorked], [TaskDescription]) VALUES
(1, 1, '2026-09-01', 2.00, N'Cargo operations'),
(2, 9, '2026-09-12', 3.50, N'Engine room maintenance'),
(3, 17, '2026-09-23', 5.00, N'Deck maintenance'),
(4, 25, '2026-10-04', 6.50, N'Navigation watch'),
(5, 33, '2026-10-15', 8.00, N'Safety drill'),
(6, 41, '2026-10-26', 9.50, N'Port paperwork'),
(7, 49, '2026-11-06', 2.50, N'Mooring operations'),
(8, 7, '2026-11-17', 4.00, N'Ballast handling'),
(9, 15, '2026-11-28', 5.50, N'Cargo operations'),
(10, 23, '2026-12-09', 7.00, N'Engine room maintenance');
INSERT INTO [dbo].[WorkHour] ([WorkHourId], [CrewMemberId], [WorkDate], [HoursWorked], [TaskDescription]) VALUES
(11, 31, '2026-09-05', 8.50, N'Deck maintenance'),
(12, 39, '2026-09-16', 10.00, N'Navigation watch'),
(13, 47, '2026-09-27', 3.00, N'Safety drill'),
(14, 5, '2026-10-08', 4.50, N'Port paperwork'),
(15, 13, '2026-10-19', 6.00, N'Mooring operations'),
(16, 21, '2026-10-30', 7.50, N'Ballast handling'),
(17, 29, '2026-11-10', 9.00, N'Cargo operations'),
(18, 37, '2026-11-21', 2.00, N'Engine room maintenance'),
(19, 45, '2026-12-02', 3.50, N'Deck maintenance'),
(20, 3, '2026-12-13', 5.00, N'Navigation watch');
INSERT INTO [dbo].[WorkHour] ([WorkHourId], [CrewMemberId], [WorkDate], [HoursWorked], [TaskDescription]) VALUES
(21, 11, '2026-09-09', 6.50, N'Safety drill'),
(22, 19, '2026-09-20', 8.00, N'Port paperwork'),
(23, 27, '2026-10-01', 9.50, N'Mooring operations'),
(24, 35, '2026-10-12', 2.50, N'Ballast handling'),
(25, 43, '2026-10-23', 4.00, N'Cargo operations'),
(26, 1, '2026-11-03', 5.50, N'Engine room maintenance'),
(27, 9, '2026-11-14', 7.00, N'Deck maintenance'),
(28, 17, '2026-11-25', 8.50, N'Navigation watch'),
(29, 25, '2026-12-06', 10.00, N'Safety drill'),
(30, 33, '2026-09-02', 3.00, N'Port paperwork');
INSERT INTO [dbo].[WorkHour] ([WorkHourId], [CrewMemberId], [WorkDate], [HoursWorked], [TaskDescription]) VALUES
(31, 41, '2026-09-13', 4.50, N'Mooring operations'),
(32, 49, '2026-09-24', 6.00, N'Ballast handling'),
(33, 7, '2026-10-05', 7.50, N'Cargo operations'),
(34, 15, '2026-10-16', 9.00, N'Engine room maintenance'),
(35, 23, '2026-10-27', 2.00, N'Deck maintenance'),
(36, 31, '2026-11-07', 3.50, N'Navigation watch'),
(37, 39, '2026-11-18', 5.00, N'Safety drill'),
(38, 47, '2026-11-29', 6.50, N'Port paperwork'),
(39, 5, '2026-12-10', 8.00, N'Mooring operations'),
(40, 13, '2026-09-06', 9.50, N'Ballast handling');
INSERT INTO [dbo].[WorkHour] ([WorkHourId], [CrewMemberId], [WorkDate], [HoursWorked], [TaskDescription]) VALUES
(41, 21, '2026-09-17', 2.50, N'Cargo operations'),
(42, 29, '2026-09-28', 4.00, N'Engine room maintenance'),
(43, 37, '2026-10-09', 5.50, N'Deck maintenance'),
(44, 45, '2026-10-20', 7.00, N'Navigation watch'),
(45, 3, '2026-10-31', 8.50, N'Safety drill'),
(46, 11, '2026-11-11', 10.00, N'Port paperwork'),
(47, 19, '2026-11-22', 3.00, N'Mooring operations'),
(48, 27, '2026-12-03', 4.50, N'Ballast handling'),
(49, 35, '2026-12-14', 6.00, N'Cargo operations'),
(50, 43, '2026-09-10', 7.50, N'Engine room maintenance');
INSERT INTO [dbo].[WorkHour] ([WorkHourId], [CrewMemberId], [WorkDate], [HoursWorked], [TaskDescription]) VALUES
(51, 1, '2026-09-21', 9.00, N'Deck maintenance'),
(52, 9, '2026-10-02', 2.00, N'Navigation watch'),
(53, 17, '2026-10-13', 3.50, N'Safety drill'),
(54, 25, '2026-10-24', 5.00, N'Port paperwork'),
(55, 33, '2026-11-04', 6.50, N'Mooring operations'),
(56, 41, '2026-11-15', 8.00, N'Ballast handling'),
(57, 49, '2026-11-26', 9.50, N'Cargo operations'),
(58, 7, '2026-12-07', 2.50, N'Engine room maintenance'),
(59, 15, '2026-09-03', 4.00, N'Deck maintenance'),
(60, 23, '2026-09-14', 5.50, N'Navigation watch');
INSERT INTO [dbo].[WorkHour] ([WorkHourId], [CrewMemberId], [WorkDate], [HoursWorked], [TaskDescription]) VALUES
(61, 31, '2026-09-25', 7.00, N'Safety drill'),
(62, 39, '2026-10-06', 8.50, N'Port paperwork'),
(63, 47, '2026-10-17', 10.00, N'Mooring operations'),
(64, 5, '2026-10-28', 3.00, N'Ballast handling'),
(65, 13, '2026-11-08', 4.50, N'Cargo operations'),
(66, 21, '2026-11-19', 6.00, N'Engine room maintenance'),
(67, 29, '2026-11-30', 7.50, N'Deck maintenance'),
(68, 37, '2026-12-11', 9.00, N'Navigation watch'),
(69, 45, '2026-09-07', 2.00, N'Safety drill'),
(70, 3, '2026-09-18', 3.50, N'Port paperwork');
INSERT INTO [dbo].[WorkHour] ([WorkHourId], [CrewMemberId], [WorkDate], [HoursWorked], [TaskDescription]) VALUES
(71, 11, '2026-09-29', 5.00, N'Mooring operations'),
(72, 19, '2026-10-10', 6.50, N'Ballast handling'),
(73, 27, '2026-10-21', 8.00, N'Cargo operations'),
(74, 35, '2026-11-01', 9.50, N'Engine room maintenance'),
(75, 43, '2026-11-12', 2.50, N'Deck maintenance'),
(76, 1, '2026-11-23', 4.00, N'Navigation watch'),
(77, 9, '2026-12-04', 5.50, N'Safety drill'),
(78, 17, '2026-12-15', 7.00, N'Port paperwork'),
(79, 25, '2026-09-11', 8.50, N'Mooring operations'),
(80, 33, '2026-09-22', 10.00, N'Ballast handling');
INSERT INTO [dbo].[WorkHour] ([WorkHourId], [CrewMemberId], [WorkDate], [HoursWorked], [TaskDescription]) VALUES
(81, 41, '2026-10-03', 3.00, N'Cargo operations'),
(82, 49, '2026-10-14', 4.50, N'Engine room maintenance'),
(83, 7, '2026-10-25', 6.00, N'Deck maintenance'),
(84, 15, '2026-11-05', 7.50, N'Navigation watch'),
(85, 23, '2026-11-16', 9.00, N'Safety drill'),
(86, 31, '2026-11-27', 2.00, N'Port paperwork'),
(87, 39, '2026-12-08', 3.50, N'Mooring operations'),
(88, 47, '2026-09-04', 5.00, N'Ballast handling'),
(89, 5, '2026-09-15', 6.50, N'Cargo operations'),
(90, 13, '2026-09-26', 8.00, N'Engine room maintenance');
INSERT INTO [dbo].[WorkHour] ([WorkHourId], [CrewMemberId], [WorkDate], [HoursWorked], [TaskDescription]) VALUES
(91, 21, '2026-10-07', 9.50, N'Deck maintenance'),
(92, 29, '2026-10-18', 2.50, N'Navigation watch'),
(93, 37, '2026-10-29', 4.00, N'Safety drill'),
(94, 45, '2026-11-09', 5.50, N'Port paperwork'),
(95, 3, '2026-11-20', 7.00, N'Mooring operations'),
(96, 11, '2026-12-01', 8.50, N'Ballast handling'),
(97, 19, '2026-12-12', 10.00, N'Cargo operations'),
(98, 27, '2026-09-08', 3.00, N'Engine room maintenance'),
(99, 35, '2026-09-19', 4.50, N'Deck maintenance'),
(100, 43, '2026-09-30', 6.00, N'Navigation watch');
INSERT INTO [dbo].[WorkHour] ([WorkHourId], [CrewMemberId], [WorkDate], [HoursWorked], [TaskDescription]) VALUES
(101, 1, '2026-10-11', 7.50, N'Safety drill'),
(102, 9, '2026-10-22', 9.00, N'Port paperwork'),
(103, 17, '2026-11-02', 2.00, N'Mooring operations'),
(104, 25, '2026-11-13', 3.50, N'Ballast handling'),
(105, 33, '2026-11-24', 5.00, N'Cargo operations'),
(106, 41, '2026-12-05', 6.50, N'Engine room maintenance'),
(107, 49, '2026-09-01', 8.00, N'Deck maintenance'),
(108, 7, '2026-09-12', 9.50, N'Navigation watch'),
(109, 15, '2026-09-23', 2.50, N'Safety drill'),
(110, 23, '2026-10-04', 4.00, N'Port paperwork');
INSERT INTO [dbo].[WorkHour] ([WorkHourId], [CrewMemberId], [WorkDate], [HoursWorked], [TaskDescription]) VALUES
(111, 31, '2026-10-15', 5.50, N'Mooring operations'),
(112, 39, '2026-10-26', 7.00, N'Ballast handling'),
(113, 47, '2026-11-06', 8.50, N'Cargo operations'),
(114, 5, '2026-11-17', 10.00, N'Engine room maintenance'),
(115, 13, '2026-11-28', 3.00, N'Deck maintenance'),
(116, 21, '2026-12-09', 4.50, N'Navigation watch'),
(117, 29, '2026-09-05', 6.00, N'Safety drill'),
(118, 37, '2026-09-16', 7.50, N'Port paperwork'),
(119, 45, '2026-09-27', 9.00, N'Mooring operations'),
(120, 3, '2026-10-08', 2.00, N'Ballast handling');
SET IDENTITY_INSERT [dbo].[WorkHour] OFF;
COMMIT TRANSACTION;
END TRY
BEGIN CATCH
IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
THROW;
END CATCH;
