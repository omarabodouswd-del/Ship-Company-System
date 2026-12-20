USE [ShipCompany]
GO
SET NOCOUNT ON
SET XACT_ABORT ON
DECLARE @AdminID INT = (SELECT TOP (1) admin.UserID FROM dbo.ADMIN admin INNER JOIN dbo.[USER] account ON account.UserID = admin.UserID WHERE admin.IsFirstAdmin = 1 AND account.Username = N'omar.abdou' AND account.FullName = N'Omar Mohammed Abdou' AND account.Email = N's-omar.abdou@zewailcity.edu.eg')
IF @AdminID IS NULL
BEGIN
    ;THROW 51001, 'Provision the Omar Mohammed Abdou first administrator from environment configuration before loading sample operations.', 1;
END
IF EXISTS (SELECT 1 FROM dbo.VESSEL WHERE IMONumber = N'9399612')
BEGIN
    ;THROW 51002, 'The Egyptian maritime sample data is already present in this database.', 1;
END
BEGIN TRANSACTION
BEGIN TRY
SET IDENTITY_INSERT dbo.VESSEL_TYPE ON
INSERT dbo.VESSEL_TYPE (TypeID, TypeName, Description) VALUES
(1,N'Oil Tanker',N'Oil products vessel with segregated liquid cargo tanks.'),
(2,N'Crude Oil Tanker',N'Large tanker designed for crude petroleum cargo.'),
(3,N'Bulk Carrier',N'Dry bulk vessel for grain, minerals, and raw materials.'),
(4,N'General Cargo',N'Multipurpose vessel for breakbulk and project cargo.'),
(5,N'Container Vessel',N'Cellular vessel for containerized cargo.'),
(6,N'Passenger Vessel',N'Passenger vessel operating regional maritime services.'),
(7,N'Ro-Ro Ferry',N'Roll-on roll-off vessel for vehicles and wheeled cargo.'),
(8,N'Tug',N'Harbor and coastal towing vessel.'),
(9,N'AHTS Offshore Supply',N'Anchor-handling tug supply and offshore support vessel.'),
(10,N'Dredger',N'Dredging vessel supporting canal and harbor works.')
SET IDENTITY_INSERT dbo.VESSEL_TYPE OFF
SET IDENTITY_INSERT dbo.PORT ON
INSERT dbo.PORT (PortID, Name, Country, City, Latitude, Longitude) VALUES
(1,N'Alexandria',N'Egypt',N'Alexandria',31.2001,29.9187),
(2,N'Damietta',N'Egypt',N'Damietta',31.4167,31.8144),
(3,N'East Port Said',N'Egypt',N'Port Said',31.146,32.316),
(4,N'Dekheila',N'Egypt',N'Alexandria',31.154,29.834),
(5,N'Abu Qir',N'Egypt',N'Alexandria',31.316,30.064),
(6,N'Port Said',N'Egypt',N'Port Said',31.2653,32.3019),
(7,N'Safaga',N'Egypt',N'Safaga',26.749,33.938),
(8,N'Sokhna',N'Egypt',N'Ain Sokhna',29.654,32.339),
(9,N'Arish',N'Egypt',N'Arish',31.128,33.798),
(10,N'Adabiya',N'Egypt',N'Suez',29.896,32.495),
(11,N'Suez',N'Egypt',N'Suez',29.9668,32.5498),
(12,N'Hurghada',N'Egypt',N'Hurghada',27.2579,33.8116),
(13,N'Sharm El Sheikh',N'Egypt',N'Sharm El Sheikh',27.9158,34.3299),
(14,N'Petroleum Basin',N'Egypt',N'Suez',29.95,32.58),
(15,N'Piraeus',N'Greece',N'Piraeus',37.942,23.6465),
(16,N'Rotterdam',N'Netherlands',N'Rotterdam',51.9244,4.4777),
(17,N'Jeddah',N'Saudi Arabia',N'Jeddah',21.4858,39.1925)
SET IDENTITY_INSERT dbo.PORT OFF
INSERT dbo.PORT_FACILITIES (PortID, Facility) VALUES
(1,N'Container Terminal'),
(1,N'Dry Bulk'),
(1,N'Customs'),
(1,N'Bunkering'),
(1,N'Warehouses'),
(2,N'Container Terminal'),
(2,N'Dry Bulk'),
(2,N'Ro-Ro'),
(2,N'Customs'),
(2,N'Warehouses'),
(3,N'Container Terminal'),
(3,N'Customs'),
(3,N'Bunkering'),
(3,N'Warehouses'),
(4,N'Container Terminal'),
(4,N'Dry Bulk'),
(4,N'Customs'),
(5,N'Oil Terminal'),
(5,N'Dry Bulk'),
(5,N'Customs'),
(6,N'Container Terminal'),
(6,N'Ro-Ro'),
(6,N'Passenger Terminal'),
(6,N'Customs'),
(6,N'Bunkering'),
(7,N'Dry Bulk'),
(7,N'Ro-Ro'),
(7,N'Passenger Terminal'),
(7,N'Customs'),
(8,N'Container Terminal'),
(8,N'Oil Terminal'),
(8,N'Dry Bulk'),
(8,N'Customs'),
(8,N'Bunkering'),
(8,N'Warehouses'),
(9,N'Dry Bulk'),
(9,N'Customs'),
(9,N'Warehouses'),
(10,N'Oil Terminal'),
(10,N'Dry Bulk'),
(10,N'Customs'),
(10,N'Bunkering'),
(11,N'Oil Terminal'),
(11,N'Container Terminal'),
(11,N'Customs'),
(11,N'Bunkering'),
(11,N'Warehouses'),
(12,N'Passenger Terminal'),
(12,N'Customs'),
(12,N'Warehouses'),
(13,N'Passenger Terminal'),
(13,N'Customs'),
(14,N'Oil Terminal'),
(14,N'Bunkering'),
(14,N'Customs'),
(14,N'Warehouses'),
(15,N'Container Terminal'),
(15,N'Passenger Terminal'),
(15,N'Customs'),
(16,N'Container Terminal'),
(16,N'Dry Bulk'),
(16,N'Customs'),
(16,N'Warehouses'),
(17,N'Container Terminal'),
(17,N'Ro-Ro'),
(17,N'Passenger Terminal'),
(17,N'Customs'),
(17,N'Bunkering')
SET IDENTITY_INSERT dbo.[USER] ON
INSERT dbo.[USER] (UserID, Username, [Password], FullName, Email, Phone) VALUES
(1001,N'cyrillus.magdy',N'$2b$12$1XZputbT9yRfjQzskwDK2.3RlgHaNDeoVRENrWDOiJRUFmooqRR7G',N'Cyrillus Magdy',N'cyrillus.magdy@zewailcity.edu.eg',N'+20100001001'),
(1002,N'mohamed.khaled',N'$2b$12$55JcSpQ5zoT/MBn7G2bbueOZ7a3UxdsfP6SMywTNYciPhb25XqJZK',N'Mohamed Khaled',N'mohamed.khaled@zewailcity.edu.eg',N'+20100001002'),
(1003,N'yousef.haitham',N'$2b$12$nD9AWSyfhhpuaxvhuTJ1eO/dZ4Sf4yZ7tF4sRfJl9NOD7W/Oi6ak.',N'Yousef Haitham',N'yousef.haitham@zewailcity.edu.eg',N'+20100001003'),
(1004,N'kholoud.osman',N'$2b$12$o0bKWAi0AAPX2As6HrSYgO.qVB1RQu2dgQvHuQ1eJYFVVmTcU.I42',N'Kholoud Osman',N'kholoud.osman@zewailcity.edu.eg',N'+20100001004'),
(1005,N'cust.etc',N'$2b$12$TAxqTkTUTWtk0CZ.UBLEWu0duSxtrblHqCx/KWiyzAuC4z/3xoYIK',N'أحمد عبد الرحمن',N'ahmed.abdelrahman@zewailcity.edu.eg',N'+20100002005'),
(1006,N'cust.enc',N'$2b$12$K5hQcnKSZeKkyMP2mCTfn.dbGWnghhkripSGV2cUzzpueBhriElnm',N'منى علي',N'mona.ali@zewailcity.edu.eg',N'+20100002006'),
(1007,N'cust.pyramid',N'$2b$12$eY/BFgw.n1eZBaoMcTDrqO0/2bAFmBBA/.4X0OvAWuXmoQzbNTefC',N'كريم مصطفى',N'karim.mostafa@zewailcity.edu.eg',N'+20100002007'),
(1008,N'cust.seamanassa',N'$2b$12$6ak1KA1RFyOssctOXlGLn.tKFBuD7O7J9GDFXf1u36NK7JkH8di4u',N'هدى إبراهيم',N'huda.ibrahim@zewailcity.edu.eg',N'+20100002008'),
(1009,N'cust.misrgulf',N'$2b$12$rmQow0bTlgkdK.PYQy7Swu9gODox5wlf/uQY5JcorwQzt2IaTq2yy',N'شريف فؤاد',N'sherif.fouad@zewailcity.edu.eg',N'+20100002009'),
(1010,N'cust.elsalam',N'$2b$12$xlNuxUC.8VUd30.F3nqjCeQNX3Bh6aGHFTxeZiozynupV9bJ21PrC',N'سلمى حسن',N'salma.hassan@zewailcity.edu.eg',N'+20100002010'),
(1011,N'cust.sabeel',N'$2b$12$olnfnyHLjRiMcObG6lfnFeMiJUIq355qtEA935ieidfDPuWpLI.Gm',N'ياسر محمود',N'yasser.mahmoud@zewailcity.edu.eg',N'+20100002011'),
(1012,N'cust.elreedy',N'$2b$12$oIpRPf5hMdYckUh6Y5uJrO9miOlV86zpBcpKd8snHDLKQgNaotUZu',N'دينا السيد',N'dina.elsayed@zewailcity.edu.eg',N'+20100002012'),
(1013,N'cust.onyx',N'$2b$12$cu8m6x1elXVnvfKGk4N8f.Kxlnwpm981wUXjWj7/uhDBGJiHkRtAy',N'محمود عادل',N'mahmoud.adel@zewailcity.edu.eg',N'+20100002013'),
(1014,N'cust.reknav',N'$2b$12$0SdGFuM3ontuNHYkI/Rwtedk1J1km7p7IdhP7NAzn.4.L2YBmNf0O',N'رانيا كمال',N'rania.kamal@zewailcity.edu.eg',N'+20100002014'),
(1015,N'cust.sumed',N'$2b$12$bjmXNAMUqEB5/HkYeDugR.USpyHdMHd6D5Mp8LPCPAwGLsPY7bATa',N'عمرو جلال',N'amr.galal@zewailcity.edu.eg',N'+20100002015'),
(1016,N'cust.sca',N'$2b$12$7Y9Bnqvoei.q7/kU9i8ZZOU7vJ9dp2EjfQ7SEDZ3BLiSKyCWIcE8i',N'نهى سامي',N'noha.samy@zewailcity.edu.eg',N'+20100002016'),
(1017,N'cust.ahmed.n',N'$2b$12$3xUd9CyTcNOMT7nltyaNL.7Hg35vcMJod5RpXNb76sjT5WTeWMXgW',N'أحمد نبيل',N'ahmed.nabil@zewailcity.edu.eg',N'+20100002017'),
(1018,N'cust.fatima.a',N'$2b$12$zyxnzEJ/8Zy4/uW8oivM4.HH9ZhRJ5EYi4LidDN.m3dFKAIRCaOSe',N'فاطمة أحمد',N'fatma.ahmed@zewailcity.edu.eg',N'+20100002018'),
(1019,N'cust.ziad.m',N'$2b$12$ZDgGonvZIGeaUD3S6rP8XOZJYvsE.u5MgbEuBm8ch01SWIKZrlWmK',N'زياد محمود',N'ziad.mahmoud@zewailcity.edu.eg',N'+20100002019'),
(1020,N'cust.mariam.h',N'$2b$12$B5yLbods2klIMw1hgBVoUeidvAeM.y5JHRql/NY9740IMdjIf.yE2',N'مريم حسين',N'mariam.hussein@zewailcity.edu.eg',N'+20100002020'),
(1021,N'cust.youssef.r',N'$2b$12$Ndw.UifPnPTjoKQuYoGfAe2fQfKHgYBe8PFOqgneqG.BG.djmiq5S',N'يوسف رضا',N'youssef.reda@zewailcity.edu.eg',N'+20100002021'),
(1022,N'cust.nour.s',N'$2b$12$8Lylx8kUWKdqbwO0RaJwHe5EaZMx66u0ETeYk7.F1ZAfA8mfY76DC',N'نور سعيد',N'nour.saeed@zewailcity.edu.eg',N'+20100002022'),
(1023,N'cust.hassan.f',N'$2b$12$h11ya4iXUZFc0xnbgm53mOLM2fHnMIpdHfUy03mlD8GIOnamsA3mK',N'حسن فتحي',N'hassan.fathy@zewailcity.edu.eg',N'+20100002023'),
(1024,N'cust.salma.k',N'$2b$12$XJrrVrO8kDEjKvjUtVnVg.hbQvpKHlqYJWnHtYe7iHt556gGPBJym',N'سلمى كمال',N'salma.kamal@zewailcity.edu.eg',N'+20100002024'),
(1025,N'cust.mostafa.e',N'$2b$12$j1.wxBEF9TDr8DQnnjXzruPidAyp3aR.x49BQGPFOWfeRhrsAANaW',N'مصطفى عيد',N'mostafa.eid@zewailcity.edu.eg',N'+20100002025'),
(1026,N'cust.reem.m',N'$2b$12$ytKc9KpJMLf3fvSvD7x26uau8wrvaBISYVpcK3Y7s8uD69EWReaFe',N'ريم مصطفى',N'reem.mostafa@zewailcity.edu.eg',N'+20100002026'),
(1027,N'cust.khaled.a',N'$2b$12$kvhWrbXJWMEz7nYGwFelfOUIIBLWVjqQ1k8UtS8/GuZTEsZO2I02y',N'خالد أمين',N'khaled.amin@zewailcity.edu.eg',N'+20100002027'),
(1028,N'cust.dina.s',N'$2b$12$Xeo.DiH6Xdtxptdfiag9uOum.51tAn7Xqh04sC36IYFbgUg1GsiRi',N'دينا شريف',N'dina.sherif@zewailcity.edu.eg',N'+20100002028'),
(1029,N'cust.omar.h',N'$2b$12$ChrwUgtzdEhU9wa1F/ZbAutkmzUVIdVh26O1HdyXB0V0kccTLGhhO',N'عمر هشام',N'omar.hesham@zewailcity.edu.eg',N'+20100002029'),
(1030,N'cust.laila.f',N'$2b$12$YhzKDvZaG1AH7YiOI.W7du73r8qTlDIA8EMFZpjHqOFTRu.4oWXXi',N'ليلى فؤاد',N'laila.fouad@zewailcity.edu.eg',N'+20100002030'),
(1041,N'cust.mohsen.r',N'$2b$12$dWhyrB4q73f1FbdRNJhtdu7KNd5dVq6sl05XT6Qy.UiU2ddE9NbEK',N'محسن رفعت',N'mohsen.refaat@zewailcity.edu.eg',N'+20100002041'),
(1042,N'cust.aya.m',N'$2b$12$nxU1rbNQ68rswHQAY8UWfew7U8MjUHG/rqaVeM3kSH.I..iBvEcIy',N'آية محمد',N'aya.mohamed@zewailcity.edu.eg',N'+20100002042'),
(1043,N'cust.tamer.f',N'$2b$12$KqlHAuybfX.qrY.8Koc8NOFPkw04m0Leiz8B.woIFCp5isCzxw9cq',N'تامر فريد',N'tamer.farid@zewailcity.edu.eg',N'+20100002043'),
(1044,N'cust.nadine.s',N'$2b$12$kXC9GpoE0lamaul4mx1SvuMPgY7B/o0YJ30EyytkPeEWxAA/dTxV2',N'نادين سامح',N'nadine.sameh@zewailcity.edu.eg',N'+20100002044'),
(1031,N'agent.mahmoud.saad',N'$2b$12$WrQgrDOfbWtpT19sx8cS3uwrncLVqADhMjJPxs4fUdf10nf334v8S',N'محمود سعد',N'mahmoud.saad@zewailcity.edu.eg',N'+20100003031'),
(1032,N'agent.heba.roshdy',N'$2b$12$Z/FnplpjbKvBOOcB7hOCL.aeAR.Y6rOTIXQC881tGIFDb8qaFTAwm',N'هبة رشدي',N'heba.roshdy@zewailcity.edu.eg',N'+20100003032'),
(1033,N'agent.sherif.zakaria',N'$2b$12$sf8tpTEopcR.DaDonnnFzuA9PZE3MNeqALCXCHMZJoLQobiZ790F.',N'شريف زكريا',N'sherif.zakaria@zewailcity.edu.eg',N'+20100003033'),
(1034,N'agent.amal.sabry',N'$2b$12$uELs11DSlMaZtvCbB9C7C.scR/k3a8/urxG1sD5KkgJiEl8mj2x02',N'أمل صبري',N'amal.sabry@zewailcity.edu.eg',N'+20100003034'),
(1035,N'agent.nour.elsayed',N'$2b$12$XvGDAUfJdZznFugqJFK96uZioFaZbeSaO5QZ5ppJkGZLYc5ZS3nPe',N'نور السيد',N'nour.elsayed.agent@zewailcity.edu.eg',N'+20100003035'),
(1036,N'manager.mona.abdelaziz',N'$2b$12$qxE2NV9V3J9hTLPBEXPV1.QJUnVx6bVk7b8yFYzMdVhLqzpVa0KNK',N'منى عبد العزيز',N'mona.abdelaziz@zewailcity.edu.eg',N'+20100004036'),
(1037,N'manager.ibrahim.tawfik',N'$2b$12$TWvWBnQVmDrFikzK3aRvleEfc1lmofCO50P1wu1jOb9eP2zsOVV.u',N'إبراهيم توفيق',N'ibrahim.tawfik@zewailcity.edu.eg',N'+20100004037'),
(1038,N'manager.rasha.kamal',N'$2b$12$nYNJY.LlJAvf/w7LLXEQmOfE4HBnP8YV6aIJZY9IuttFNnOcSAcje',N'رشا كمال',N'rasha.kamal@zewailcity.edu.eg',N'+20100004038'),
(1039,N'manager.george.hanna',N'$2b$12$3Ry.t53rTzcGwM7G0Q7rxOjjcHglgjscLwq0nA9hLDWtGZ.7oo6JS',N'جورج حنا',N'george.hanna@zewailcity.edu.eg',N'+20100004039'),
(1040,N'manager.sara.nasser',N'$2b$12$YJP8tteenn40eweljOj5rueKHbdzDi/dn7oJEBzM2qMfVlbLkNZNy',N'سارة ناصر',N'sara.nasser@zewailcity.edu.eg',N'+20100004040')
SET IDENTITY_INSERT dbo.[USER] OFF
INSERT dbo.ADMIN (UserID, IsFirstAdmin, CreatedOn, CreatedByAdminID) VALUES
(1001,0,N'2024-09-01T09:00:00',@AdminID),
(1002,0,N'2024-09-01T09:00:00',@AdminID),
(1003,0,N'2024-09-01T09:00:00',@AdminID),
(1004,0,N'2024-09-01T09:00:00',@AdminID)
-- company("Egyptian Tanker Co")
INSERT dbo.CUSTOMER (UserID, CustomerType, CompanyName, TaxNumber, Street, City, Country) VALUES
(1005,N'Company',N'Egyptian Tanker Co',N'EG-TAX-1005',N'Corniche Road',N'Alexandria',N'Egypt')
-- company("Egyptian Navigation Company")
INSERT dbo.CUSTOMER (UserID, CustomerType, CompanyName, TaxNumber, Street, City, Country) VALUES
(1006,N'Company',N'Egyptian Navigation Company',N'EG-TAX-1006',N'El Geish Road',N'Alexandria',N'Egypt')
-- company("Pyramid Navigation")
INSERT dbo.CUSTOMER (UserID, CustomerType, CompanyName, TaxNumber, Street, City, Country) VALUES
(1007,N'Company',N'Pyramid Navigation',N'EG-TAX-1007',N'Smart Village',N'Giza',N'Egypt')
-- company("Sea Manassa Shipping SA")
INSERT dbo.CUSTOMER (UserID, CustomerType, CompanyName, TaxNumber, Street, City, Country) VALUES
(1008,N'Company',N'Sea Manassa Shipping SA',N'EG-TAX-1008',N'Port Said Street',N'Damietta',N'Egypt')
-- company("Misr Gulf Shipping & Offshore")
INSERT dbo.CUSTOMER (UserID, CustomerType, CompanyName, TaxNumber, Street, City, Country) VALUES
(1009,N'Company',N'Misr Gulf Shipping & Offshore',N'EG-TAX-1009',N'Suez Canal Road',N'Suez',N'Egypt')
-- company("El Salam Maritime Transport")
INSERT dbo.CUSTOMER (UserID, CustomerType, CompanyName, TaxNumber, Street, City, Country) VALUES
(1010,N'Company',N'El Salam Maritime Transport',N'EG-TAX-1010',N'El Nasr Road',N'Cairo',N'Egypt')
-- company("Sabeel Shipping Co")
INSERT dbo.CUSTOMER (UserID, CustomerType, CompanyName, TaxNumber, Street, City, Country) VALUES
(1011,N'Company',N'Sabeel Shipping Co',N'EG-TAX-1011',N'Harbor Road',N'Alexandria',N'Egypt')
-- company("El Reedy Shipping Co")
INSERT dbo.CUSTOMER (UserID, CustomerType, CompanyName, TaxNumber, Street, City, Country) VALUES
(1012,N'Company',N'El Reedy Shipping Co',N'EG-TAX-1012',N'Industrial Zone',N'Damietta',N'Egypt')
-- company("Onyx Star Shipping Ltd")
INSERT dbo.CUSTOMER (UserID, CustomerType, CompanyName, TaxNumber, Street, City, Country) VALUES
(1013,N'Company',N'Onyx Star Shipping Ltd',N'EG-TAX-1013',N'Fifth Settlement',N'Cairo',N'Egypt')
-- company("Reknav Maritime-2 Ltd")
INSERT dbo.CUSTOMER (UserID, CustomerType, CompanyName, TaxNumber, Street, City, Country) VALUES
(1014,N'Company',N'Reknav Maritime-2 Ltd',N'EG-TAX-1014',N'Port Said Industrial Area',N'Port Said',N'Egypt')
-- company("Arab Petroleum Pipelines (SUMED)")
INSERT dbo.CUSTOMER (UserID, CustomerType, CompanyName, TaxNumber, Street, City, Country) VALUES
(1015,N'Company',N'Arab Petroleum Pipelines (SUMED)',N'EG-TAX-1015',N'Petroleum Basin',N'Suez',N'Egypt')
-- company("Suez Canal Authority")
INSERT dbo.CUSTOMER (UserID, CustomerType, CompanyName, TaxNumber, Street, City, Country) VALUES
(1016,N'Company',N'Suez Canal Authority',N'EG-TAX-1016',N'Port Tawfiq',N'Suez',N'Egypt')
INSERT dbo.CUSTOMER (UserID, CustomerType, CompanyName, TaxNumber, Street, City, Country) VALUES
(1017,N'Individual',NULL,NULL,N'Smouha',N'Alexandria',N'Egypt'),
(1018,N'Individual',NULL,NULL,N'El Horreya Avenue',N'Alexandria',N'Egypt'),
(1019,N'Individual',NULL,NULL,N'New Damietta, Third District',N'Damietta',N'Egypt'),
(1020,N'Individual',NULL,NULL,N'Mansoura Road',N'Damietta',N'Egypt'),
(1021,N'Individual',NULL,NULL,N'El Kawther',N'Hurghada',N'Egypt'),
(1022,N'Individual',NULL,NULL,N'El Salam District',N'Suez',N'Egypt'),
(1023,N'Individual',NULL,NULL,N'El Arish Center',N'Arish',N'Egypt'),
(1024,N'Individual',NULL,NULL,N'El Hadaba',N'Sharm El Sheikh',N'Egypt'),
(1025,N'Individual',NULL,NULL,N'El Nasr Street',N'Port Said',N'Egypt'),
(1026,N'Individual',NULL,NULL,N'El Gomhoreya Street',N'Alexandria',N'Egypt'),
(1027,N'Individual',NULL,NULL,N'El Corniche',N'Safaga',N'Egypt'),
(1028,N'Individual',NULL,NULL,N'El Mina Road',N'Sokhna',N'Egypt'),
(1029,N'Individual',NULL,NULL,N'Abu Qir',N'Alexandria',N'Egypt'),
(1030,N'Individual',NULL,NULL,N'New Damietta, Fifth District',N'Damietta',N'Egypt'),
(1041,N'Individual',NULL,NULL,N'El Mahatta Street',N'Alexandria',N'Egypt'),
(1042,N'Individual',NULL,NULL,N'Port District',N'Damietta',N'Egypt'),
(1043,N'Individual',NULL,NULL,N'Canal View',N'Suez',N'Egypt'),
(1044,N'Individual',NULL,NULL,N'El Kawther Extension',N'Hurghada',N'Egypt')
INSERT dbo.PORT_AGENT (UserID, JobTitle, ShiftType, StartDate, PortID) VALUES
(1031,N'Alexandria Port Agent',N'Day',N'2022-04-11',1),
(1032,N'Damietta Port Agent',N'Rotating',N'2021-09-20',2),
(1033,N'Port Said Port Agent',N'Night',N'2020-02-17',6),
(1034,N'Safaga Port Agent',N'Day',N'2023-01-09',7),
(1035,N'Ain Sokhna Port Agent',N'Rotating',N'2022-07-18',8)
INSERT dbo.CREW_MANAGER (UserID, Department, OfficeLocation) VALUES
(1036,N'Marine Crew Operations',N'Alexandria'),
(1037,N'Deck and Navigation',N'Damietta'),
(1038,N'Engineering Personnel',N'Cairo'),
(1039,N'Certification and Compliance',N'Port Said'),
(1040,N'Crew Planning',N'Suez')
SET IDENTITY_INSERT dbo.VESSEL ON
-- company("Egyptian Tanker Co")
INSERT dbo.VESSEL (VesselID, IMONumber, Name, OperatorCompany, CapacityWeight, CapacityVolume, YearBuilt, Status, TypeID, RegisteredByAdminID, RegisteredOn) VALUES
(1,N'9399612',N'ETC NEFERTARI',N'Egyptian Tanker Co',49764,62000,2011,N'Active',1,@AdminID,N'2024-01-01T09:00:00'),
(2,N'GEN9000002',N'ETC RAMSIS',N'Egyptian Tanker Co',110673,132000,2003,N'Active',2,@AdminID,N'2024-01-02T09:00:00'),
(37,N'GEN9000037',N'SUEZ PRIDE',N'Egyptian Tanker Co',85000,108000,2014,N'Active',2,@AdminID,N'2024-01-09T09:00:00')
-- company("Egyptian Navigation Company")
INSERT dbo.VESSEL (VesselID, IMONumber, Name, OperatorCompany, CapacityWeight, CapacityVolume, YearBuilt, Status, TypeID, RegisteredByAdminID, RegisteredOn) VALUES
(17,N'GEN9000017',N'WADI EL NILE',N'Egyptian Navigation Company',38000,48000,2006,N'Active',3,@AdminID,N'2024-01-17T09:00:00'),
(18,N'GEN9000018',N'WADI EL QAMAR',N'Egyptian Navigation Company',42000,53000,2004,N'Active',3,@AdminID,N'2024-01-18T09:00:00'),
(19,N'GEN9000019',N'WADI ALARAB',N'Egyptian Navigation Company',18000,25000,2010,N'Active',4,@AdminID,N'2024-01-19T09:00:00'),
(27,N'GEN9000027',N'NILE TRADER',N'Egyptian Navigation Company',22000,31500,2016,N'Active',4,@AdminID,N'2024-01-27T09:00:00'),
(28,N'GEN9000028',N'DELTA BULK',N'Egyptian Navigation Company',50000,65000,2015,N'Active',3,@AdminID,N'2024-01-28T09:00:00'),
(39,N'GEN9000039',N'NILE CONCORD',N'Egyptian Navigation Company',61000,79000,2018,N'Active',3,@AdminID,N'2024-01-11T09:00:00')
-- company("Pyramid Navigation")
INSERT dbo.VESSEL (VesselID, IMONumber, Name, OperatorCompany, CapacityWeight, CapacityVolume, YearBuilt, Status, TypeID, RegisteredByAdminID, RegisteredOn) VALUES
(20,N'GEN9000020',N'X-PRESS SUEZ',N'Pyramid Navigation',32500,85000,2010,N'Active',5,@AdminID,N'2024-01-20T09:00:00'),
(29,N'GEN9000029',N'PYRAMID STAR',N'Pyramid Navigation',28000,72000,2012,N'Active',5,@AdminID,N'2024-01-01T09:00:00'),
(30,N'GEN9000030',N'PYRAMID NAVIGATOR',N'Pyramid Navigation',45000,112000,2016,N'Active',5,@AdminID,N'2024-01-02T09:00:00')
-- company("Sea Manassa Shipping SA")
INSERT dbo.VESSEL (VesselID, IMONumber, Name, OperatorCompany, CapacityWeight, CapacityVolume, YearBuilt, Status, TypeID, RegisteredByAdminID, RegisteredOn) VALUES
(9,N'8115552',N'MISK M',N'Sea Manassa Shipping SA',6021,7800,1983,N'Active',4,@AdminID,N'2024-01-09T09:00:00'),
(10,N'7526699',N'LEADER M',N'Sea Manassa Shipping SA',4240,5600,1977,N'Active',4,@AdminID,N'2024-01-10T09:00:00'),
(35,N'GEN9000035',N'SEA MANASSA STAR',N'Sea Manassa Shipping SA',12000,18000,2005,N'Active',4,@AdminID,N'2024-01-07T09:00:00')
-- company("Misr Gulf Shipping & Offshore")
INSERT dbo.VESSEL (VesselID, IMONumber, Name, OperatorCompany, CapacityWeight, CapacityVolume, YearBuilt, Status, TypeID, RegisteredByAdminID, RegisteredOn) VALUES
(3,N'9549994',N'MISR GULF 110',N'Misr Gulf Shipping & Offshore',850,3600,2009,N'Active',9,@AdminID,N'2024-01-03T09:00:00'),
(4,N'8107701',N'MISR GULF VI',N'Misr Gulf Shipping & Offshore',420,1900,1983,N'Active',9,@AdminID,N'2024-01-04T09:00:00'),
(5,N'8301084',N'MISR GULF VIII',N'Misr Gulf Shipping & Offshore',430,1950,1983,N'Active',9,@AdminID,N'2024-01-05T09:00:00'),
(6,N'8112835',N'MISR GULF XIII',N'Misr Gulf Shipping & Offshore',440,2000,1982,N'Active',9,@AdminID,N'2024-01-06T09:00:00'),
(7,N'8304945',N'MISR GULF XIV',N'Misr Gulf Shipping & Offshore',450,2050,1983,N'Active',9,@AdminID,N'2024-01-07T09:00:00'),
(8,N'8304232',N'MISR GULF XV',N'Misr Gulf Shipping & Offshore',460,2100,1983,N'Active',9,@AdminID,N'2024-01-08T09:00:00'),
(34,N'GEN9000034',N'MISR GULF ATLANTIC',N'Misr Gulf Shipping & Offshore',780,3400,2012,N'Active',9,@AdminID,N'2024-01-06T09:00:00')
-- company("El Salam Maritime Transport")
INSERT dbo.VESSEL (VesselID, IMONumber, Name, OperatorCompany, CapacityWeight, CapacityVolume, YearBuilt, Status, TypeID, RegisteredByAdminID, RegisteredOn) VALUES
(15,N'GEN9000015',N'SALAM 5',N'El Salam Maritime Transport',7200,24000,1994,N'Active',7,@AdminID,N'2024-01-15T09:00:00'),
(36,N'GEN9000036',N'RED SEA VOYAGER',N'El Salam Maritime Transport',9000,30000,2009,N'Active',7,@AdminID,N'2024-01-08T09:00:00')
-- company("Sabeel Shipping Co")
INSERT dbo.VESSEL (VesselID, IMONumber, Name, OperatorCompany, CapacityWeight, CapacityVolume, YearBuilt, Status, TypeID, RegisteredByAdminID, RegisteredOn) VALUES
(16,N'9257058',N'SABEEL STAR',N'Sabeel Shipping Co',16000,23000,2003,N'Active',4,@AdminID,N'2024-01-16T09:00:00')
-- company("El Reedy Shipping Co")
INSERT dbo.VESSEL (VesselID, IMONumber, Name, OperatorCompany, CapacityWeight, CapacityVolume, YearBuilt, Status, TypeID, RegisteredByAdminID, RegisteredOn) VALUES
(31,N'GEN9000031',N'EL REEDY EXPRESS',N'El Reedy Shipping Co',16000,22000,2011,N'Active',4,@AdminID,N'2024-01-03T09:00:00')
-- company("Onyx Star Shipping Ltd")
INSERT dbo.VESSEL (VesselID, IMONumber, Name, OperatorCompany, CapacityWeight, CapacityVolume, YearBuilt, Status, TypeID, RegisteredByAdminID, RegisteredOn) VALUES
(32,N'GEN9000032',N'ONYX HORIZON',N'Onyx Star Shipping Ltd',37000,96000,2018,N'Active',5,@AdminID,N'2024-01-04T09:00:00')
-- company("Reknav Maritime-2 Ltd")
INSERT dbo.VESSEL (VesselID, IMONumber, Name, OperatorCompany, CapacityWeight, CapacityVolume, YearBuilt, Status, TypeID, RegisteredByAdminID, RegisteredOn) VALUES
(33,N'GEN9000033',N'REKNAV MARINER',N'Reknav Maritime-2 Ltd',42000,54000,2013,N'Active',3,@AdminID,N'2024-01-05T09:00:00')
-- company("Arab Petroleum Pipelines (SUMED)")
INSERT dbo.VESSEL (VesselID, IMONumber, Name, OperatorCompany, CapacityWeight, CapacityVolume, YearBuilt, Status, TypeID, RegisteredByAdminID, RegisteredOn) VALUES
(13,N'9813656',N'SUMED RT1',N'Arab Petroleum Pipelines (SUMED)',320,1250,2018,N'Active',8,@AdminID,N'2024-01-13T09:00:00'),
(14,N'8220022',N'KERIR 3',N'Arab Petroleum Pipelines (SUMED)',440,1900,1983,N'Active',9,@AdminID,N'2024-01-14T09:00:00'),
(25,N'GEN9000025',N'SUMED RT2',N'Arab Petroleum Pipelines (SUMED)',350,1320,2020,N'Active',8,@AdminID,N'2024-01-25T09:00:00'),
(26,N'GEN9000026',N'SUMED RT3',N'Arab Petroleum Pipelines (SUMED)',360,1360,2021,N'Active',8,@AdminID,N'2024-01-26T09:00:00'),
(38,N'GEN9000038',N'SUMED OFFSHORE',N'Arab Petroleum Pipelines (SUMED)',1200,4800,2019,N'Active',9,@AdminID,N'2024-01-10T09:00:00')
-- company("Suez Canal Authority")
INSERT dbo.VESSEL (VesselID, IMONumber, Name, OperatorCompany, CapacityWeight, CapacityVolume, YearBuilt, Status, TypeID, RegisteredByAdminID, RegisteredOn) VALUES
(11,N'9387413',N'MARWA',N'Suez Canal Authority',240,900,2006,N'Active',8,@AdminID,N'2024-01-11T09:00:00'),
(12,N'9387401',N'SAFA 1',N'Suez Canal Authority',240,900,2006,N'Active',8,@AdminID,N'2024-01-12T09:00:00'),
(21,N'GEN9000021',N'ALMAHROUSA',N'Suez Canal Authority',1500,6200,1865,N'Active',6,@AdminID,N'2024-01-21T09:00:00'),
(22,N'GEN9000022',N'SUEZ CANAL DREDGER',N'Suez Canal Authority',8000,11500,2017,N'Active',10,@AdminID,N'2024-01-22T09:00:00'),
(23,N'GEN9000023',N'CANAL TUG 1',N'Suez Canal Authority',400,1450,2015,N'Active',8,@AdminID,N'2024-01-23T09:00:00'),
(24,N'GEN9000024',N'CANAL TUG 2',N'Suez Canal Authority',380,1380,2014,N'Active',8,@AdminID,N'2024-01-24T09:00:00'),
(40,N'GEN9000040',N'SUEZ CANAL DREDGER 2',N'Suez Canal Authority',9500,13200,2022,N'Active',10,@AdminID,N'2024-01-12T09:00:00')
SET IDENTITY_INSERT dbo.VESSEL OFF
SET IDENTITY_INSERT dbo.VESSEL_CERTIFICATE ON
INSERT dbo.VESSEL_CERTIFICATE (CertificateID, VesselID, CertificateType, Insurer, IssueDate, ExpiryDate) VALUES
(1,1,N'Load Line Certificate',N'Egyptian Register of Shipping',N'2021-01-05T00:00:00',N'2026-12-31T00:00:00'),
(2,2,N'Cargo Ship Safety Construction Certificate',N'Lloyd''s Register',N'2022-02-06T00:00:00',N'2026-12-31T00:00:00'),
(3,3,N'International Oil Pollution Prevention Certificate',N'Bureau Veritas',N'2023-03-07T00:00:00',N'2026-12-31T00:00:00'),
(4,4,N'Safety Management Certificate',N'DNV Maritime',N'2021-04-08T00:00:00',N'2026-12-31T00:00:00'),
(5,5,N'International Ship Security Certificate',N'ABS Marine Services',N'2022-05-09T00:00:00',N'2026-12-31T00:00:00'),
(6,6,N'Safety Equipment Certificate',N'Egyptian Register of Shipping',N'2023-06-10T00:00:00',N'2026-12-31T00:00:00'),
(7,7,N'Safety Radio Certificate',N'Lloyd''s Register',N'2021-07-11T00:00:00',N'2025-06-30T00:00:00'),
(8,8,N'International Sewage Pollution Prevention Certificate',N'Bureau Veritas',N'2022-08-12T00:00:00',N'2025-06-30T00:00:00'),
(9,9,N'Load Line Certificate',N'DNV Maritime',N'2023-09-13T00:00:00',N'2025-06-30T00:00:00'),
(10,10,N'Cargo Ship Safety Construction Certificate',N'ABS Marine Services',N'2021-10-14T00:00:00',N'2025-06-30T00:00:00'),
(11,11,N'International Oil Pollution Prevention Certificate',N'Egyptian Register of Shipping',N'2022-11-15T00:00:00',N'2025-06-30T00:00:00'),
(12,12,N'Safety Management Certificate',N'Lloyd''s Register',N'2023-12-16T00:00:00',N'2025-06-30T00:00:00'),
(13,13,N'International Ship Security Certificate',N'Bureau Veritas',N'2021-01-17T00:00:00',N'2027-06-15T00:00:00'),
(14,14,N'Safety Equipment Certificate',N'DNV Maritime',N'2022-02-18T00:00:00',N'2028-07-15T00:00:00'),
(15,15,N'Safety Radio Certificate',N'ABS Marine Services',N'2023-03-19T00:00:00',N'2027-08-15T00:00:00'),
(16,16,N'International Sewage Pollution Prevention Certificate',N'Egyptian Register of Shipping',N'2021-04-20T00:00:00',N'2028-09-15T00:00:00'),
(17,17,N'Load Line Certificate',N'Lloyd''s Register',N'2022-05-21T00:00:00',N'2027-10-15T00:00:00'),
(18,18,N'Cargo Ship Safety Construction Certificate',N'Bureau Veritas',N'2023-06-22T00:00:00',N'2028-11-15T00:00:00'),
(19,19,N'International Oil Pollution Prevention Certificate',N'DNV Maritime',N'2021-07-23T00:00:00',N'2027-06-15T00:00:00'),
(20,20,N'Safety Management Certificate',N'ABS Marine Services',N'2022-08-24T00:00:00',N'2028-07-15T00:00:00'),
(21,21,N'International Ship Security Certificate',N'Egyptian Register of Shipping',N'2023-09-05T00:00:00',N'2027-08-15T00:00:00'),
(22,22,N'Safety Equipment Certificate',N'Lloyd''s Register',N'2021-10-06T00:00:00',N'2028-09-15T00:00:00'),
(23,23,N'Safety Radio Certificate',N'Bureau Veritas',N'2022-11-07T00:00:00',N'2027-10-15T00:00:00'),
(24,24,N'International Sewage Pollution Prevention Certificate',N'DNV Maritime',N'2023-12-08T00:00:00',N'2028-11-15T00:00:00'),
(25,25,N'Load Line Certificate',N'ABS Marine Services',N'2021-01-09T00:00:00',N'2027-06-15T00:00:00'),
(26,26,N'Cargo Ship Safety Construction Certificate',N'Egyptian Register of Shipping',N'2022-02-10T00:00:00',N'2028-07-15T00:00:00'),
(27,27,N'International Oil Pollution Prevention Certificate',N'Lloyd''s Register',N'2023-03-11T00:00:00',N'2027-08-15T00:00:00'),
(28,28,N'Safety Management Certificate',N'Bureau Veritas',N'2021-04-12T00:00:00',N'2028-09-15T00:00:00'),
(29,29,N'International Ship Security Certificate',N'DNV Maritime',N'2022-05-13T00:00:00',N'2027-10-15T00:00:00'),
(30,30,N'Safety Equipment Certificate',N'ABS Marine Services',N'2023-06-14T00:00:00',N'2028-11-15T00:00:00'),
(31,31,N'Safety Radio Certificate',N'Egyptian Register of Shipping',N'2021-07-15T00:00:00',N'2027-06-15T00:00:00'),
(32,32,N'International Sewage Pollution Prevention Certificate',N'Lloyd''s Register',N'2022-08-16T00:00:00',N'2028-07-15T00:00:00'),
(33,33,N'Load Line Certificate',N'Bureau Veritas',N'2023-09-17T00:00:00',N'2027-08-15T00:00:00'),
(34,34,N'Cargo Ship Safety Construction Certificate',N'DNV Maritime',N'2021-10-18T00:00:00',N'2028-09-15T00:00:00'),
(35,35,N'International Oil Pollution Prevention Certificate',N'ABS Marine Services',N'2022-11-19T00:00:00',N'2027-10-15T00:00:00'),
(36,36,N'Safety Management Certificate',N'Egyptian Register of Shipping',N'2023-12-20T00:00:00',N'2028-11-15T00:00:00'),
(37,37,N'International Ship Security Certificate',N'Lloyd''s Register',N'2021-01-21T00:00:00',N'2027-06-15T00:00:00'),
(38,38,N'Safety Equipment Certificate',N'Bureau Veritas',N'2022-02-22T00:00:00',N'2028-07-15T00:00:00'),
(39,39,N'Safety Radio Certificate',N'DNV Maritime',N'2023-03-23T00:00:00',N'2027-08-15T00:00:00'),
(40,40,N'International Sewage Pollution Prevention Certificate',N'ABS Marine Services',N'2021-04-24T00:00:00',N'2028-09-15T00:00:00')
SET IDENTITY_INSERT dbo.VESSEL_CERTIFICATE OFF
SET IDENTITY_INSERT dbo.MAINTENANCE_RECORD ON
INSERT dbo.MAINTENANCE_RECORD (MaintenanceID, VesselID, ReviewedByAdminID, Description, RequestDate, ScheduledDate, CompletionDate, Cost, Status, ReviewedOn) VALUES
(1,1,@AdminID,N'ETC NEFERTARI: Inspect main-engine fuel injectors, verify injection timing, and record cylinder exhaust temperatures under load.',N'2025-01-08T00:00:00',N'2025-01-12T08:00:00',N'2025-01-14T17:00:00',21245.75,N'Completed',N'2025-01-09T10:00:00'),
(2,2,@AdminID,N'ETC RAMSIS: Pressure-test cargo-pump seals and inspect the crude-oil pump casing and drain lines for leakage.',N'2025-01-19T00:00:00',N'2027-01-16T08:00:00',NULL,23991.5,N'Scheduled',N'2025-01-20T10:00:00'),
(3,3,NULL,N'SUEZ PRIDE: Inspect hull coating and sacrificial anodes around the forward ballast tanks; record any coating breakdown.',N'2025-01-30T00:00:00',NULL,NULL,26737.25,N'Requested',NULL),
(4,4,@AdminID,N'WADI EL NILE: Calibrate bridge radar and ECDIS position inputs, then verify chart overlay against the pilot''s approach marks.',N'2025-02-10T00:00:00',NULL,NULL,29483.0,N'Approved',N'2025-02-11T10:00:00'),
(5,5,@AdminID,N'WADI EL QAMAR: Inspect cargo-hold hatch-cover seals and water-test the forward hold before the next grain loading.',N'2025-02-21T00:00:00',NULL,NULL,32228.75,N'Rejected',N'2025-02-22T10:00:00'),
(6,6,@AdminID,N'WADI ALARAB: Service auxiliary generator No. 2 and review lube-oil analysis for wear metals and fuel dilution.',N'2025-03-04T00:00:00',N'2025-03-09T08:00:00',NULL,34974.5,N'InProgress',N'2025-03-05T10:00:00'),
(7,7,@AdminID,N'NILE TRADER: Overhaul the emergency fire pump and verify main-deck hydrant pressure during a full-flow test.',N'2025-03-15T00:00:00',N'2027-01-31T08:00:00',NULL,37720.25,N'Rescheduled',N'2025-03-16T10:00:00'),
(8,8,@AdminID,N'DELTA BULK: Inspect steering-gear hydraulic lines and test emergency steering response from the aft control station.',N'2025-03-26T00:00:00',N'2025-03-30T08:00:00',N'2025-04-01T17:00:00',40466.0,N'Completed',N'2025-03-27T10:00:00'),
(9,9,@AdminID,N'NILE CONCORD: Service ballast-water treatment filters and verify the neutralization unit''s readings before discharge.',N'2025-04-06T00:00:00',N'2027-02-06T08:00:00',NULL,43211.75,N'Scheduled',N'2025-04-07T10:00:00'),
(10,10,NULL,N'X-PRESS SUEZ: Inspect lifeboat davits, falls, and brake operation; document the statutory load-test requirements.',N'2025-04-17T00:00:00',NULL,NULL,45957.5,N'Requested',NULL),
(11,11,@AdminID,N'PYRAMID STAR: Review main-engine running hours, inspect fuel injectors, and record exhaust temperatures during a load test.',N'2025-04-28T00:00:00',NULL,NULL,48703.25,N'Approved',N'2025-04-29T10:00:00'),
(12,12,@AdminID,N'PYRAMID NAVIGATOR: Inspect hatch-cover hydraulic actuators, renew worn seals, and pressure-test each circuit.',N'2025-05-09T00:00:00',NULL,NULL,51449.0,N'Rejected',N'2025-05-10T10:00:00'),
(13,13,@AdminID,N'MISK M: Survey the aft ballast-tank coating and measure sacrificial-anode wear during the dry-dock inspection.',N'2025-05-20T00:00:00',N'2025-05-25T08:00:00',NULL,54194.75,N'InProgress',N'2025-05-21T10:00:00'),
(14,14,@AdminID,N'LEADER M: Calibrate X-band radar and ECDIS inputs, then confirm heading and position overlays on the bridge displays.',N'2025-05-31T00:00:00',N'2027-02-21T08:00:00',NULL,56940.5,N'Rescheduled',N'2025-06-01T10:00:00'),
(15,15,@AdminID,N'SEA MANASSA STAR: Inspect the cargo-crane hoist wire and perform a proof-load test on the starboard crane.',N'2025-06-11T00:00:00',N'2025-06-15T08:00:00',N'2025-06-17T17:00:00',59686.25,N'Completed',N'2025-06-12T10:00:00'),
(16,16,@AdminID,N'MISR GULF 110: Service the port auxiliary generator and check the lube-oil sample for wear before offshore station keeping.',N'2025-06-22T00:00:00',N'2027-02-27T08:00:00',NULL,62432.0,N'Scheduled',N'2025-06-23T10:00:00'),
(17,17,NULL,N'MISR GULF VI: Overhaul the emergency fire pump and verify fire-main pressure at the forward deck monitors.',N'2025-07-03T00:00:00',NULL,NULL,65177.75,N'Requested',NULL),
(18,18,@AdminID,N'MISR GULF VIII: Inspect steering hydraulics and test follow-up control during a low-speed maneuvering trial.',N'2025-07-14T00:00:00',NULL,NULL,67923.5,N'Approved',N'2025-07-15T10:00:00'),
(19,19,@AdminID,N'MISR GULF XIII: Inspect ballast-water treatment filters and confirm the discharge sensor calibration before coastal transit.',N'2025-07-25T00:00:00',NULL,NULL,70669.25,N'Rejected',N'2025-07-26T10:00:00'),
(20,20,@AdminID,N'MISR GULF XIV: Inspect lifeboat davits, release gear, and fall wires; prepare the records for the statutory test.',N'2025-08-05T00:00:00',N'2025-08-10T08:00:00',NULL,73415.0,N'InProgress',N'2025-08-06T10:00:00'),
(21,21,@AdminID,N'MISR GULF XV: Check fuel-injector spray patterns and engine timing; compare exhaust-temperature readings across cylinders.',N'2025-08-16T00:00:00',N'2027-03-14T08:00:00',NULL,76160.75,N'Rescheduled',N'2025-08-17T10:00:00'),
(22,22,@AdminID,N'MISR GULF ATLANTIC: Inspect towing-winch brake bands and hydraulic hoses, then record the static-pull test.',N'2025-08-27T00:00:00',N'2025-08-31T08:00:00',N'2025-09-02T17:00:00',78906.5,N'Completed',N'2025-08-28T10:00:00'),
(23,23,@AdminID,N'SALAM 5: Inspect the vehicle-deck coating and drainage channels around the stern ramp before the next Ro-Ro sailing.',N'2025-09-07T00:00:00',N'2027-03-20T08:00:00',NULL,81652.25,N'Scheduled',N'2025-09-08T10:00:00'),
(24,24,NULL,N'RED SEA VOYAGER: Verify radar target tracking and ECDIS route inputs during the pre-departure navigation equipment check.',N'2025-09-18T00:00:00',NULL,NULL,84398.0,N'Requested',NULL),
(25,25,@AdminID,N'SABEEL STAR: Examine cargo-crane wire termination and sheaves, then conduct the required working-load test.',N'2025-09-29T00:00:00',NULL,NULL,87143.75,N'Approved',N'2025-09-30T10:00:00'),
(26,26,@AdminID,N'EL REEDY EXPRESS: Service the starboard auxiliary generator and review lube-oil analysis at the next alongside call.',N'2025-10-10T00:00:00',NULL,NULL,89889.5,N'Rejected',N'2025-10-11T10:00:00'),
(27,27,@AdminID,N'ONYX HORIZON: Test the emergency fire pump, fire-main isolation valves, and remote-start circuit during the safety inspection.',N'2025-10-21T00:00:00',N'2025-10-26T08:00:00',NULL,92635.25,N'InProgress',N'2025-10-22T10:00:00'),
(28,28,@AdminID,N'REKNAV MARINER: Inspect steering-gear ram seals and hydraulic accumulators; test emergency steering from the aft station.',N'2025-11-01T00:00:00',N'2027-04-04T08:00:00',NULL,95381.0,N'Rescheduled',N'2025-11-02T10:00:00'),
(29,29,@AdminID,N'SUMED RT1: Inspect towing-winch gearbox, brake lining, and emergency release; verify the wire condition before harbor duty.',N'2025-11-12T00:00:00',N'2025-11-16T08:00:00',N'2025-11-18T17:00:00',98126.75,N'Completed',N'2025-11-13T10:00:00'),
(30,30,@AdminID,N'KERIR 3: Inspect lifeboat davits, fall wires, and release gear; list statutory-test items for the offshore maintenance window.',N'2025-11-23T00:00:00',N'2027-04-10T08:00:00',NULL,100872.5,N'Scheduled',N'2025-11-24T10:00:00'),
(31,31,NULL,N'SUMED RT2: Check main-engine injectors and fuel-pump timing; record exhaust temperatures during a harbor-assist run.',N'2025-12-04T00:00:00',NULL,NULL,103618.25,N'Requested',NULL),
(32,32,@AdminID,N'SUMED RT3: Inspect towing-winch hydraulic seals and hose connections, then carry out a controlled static-pull check.',N'2025-12-15T00:00:00',NULL,NULL,106364.0,N'Approved',N'2025-12-16T10:00:00'),
(33,33,@AdminID,N'SUMED OFFSHORE: Inspect hull coating and replace depleted sacrificial anodes around the offshore vessel ballast tanks.',N'2025-12-26T00:00:00',NULL,NULL,109109.75,N'Rejected',N'2025-12-27T10:00:00'),
(34,34,@AdminID,N'MARWA: Check radar and navigation-display alignment; confirm the pilot approach overlay during the next Suez harbor transit.',N'2026-01-06T00:00:00',N'2026-01-11T08:00:00',NULL,111855.5,N'InProgress',N'2026-01-07T10:00:00'),
(35,35,@AdminID,N'SAFA 1: Inspect towing wire, fairlead rollers, and winch braking surfaces; record condition before the next canal-assist call.',N'2026-01-17T00:00:00',N'2027-04-25T08:00:00',NULL,114601.25,N'Rescheduled',N'2026-01-18T10:00:00'),
(36,36,@AdminID,N'ALMAHROUSA: Service the passenger-service auxiliary generator and verify load sharing across the emergency switchboard.',N'2026-01-28T00:00:00',N'2026-02-01T08:00:00',N'2026-02-03T17:00:00',117347.0,N'Completed',N'2026-01-29T10:00:00'),
(37,37,@AdminID,N'SUEZ CANAL DREDGER: Overhaul the emergency fire pump and test the fire-main outlets across the dredger deck.',N'2026-02-08T00:00:00',N'2027-05-01T08:00:00',NULL,120092.75,N'Scheduled',N'2026-02-09T10:00:00'),
(38,38,NULL,N'CANAL TUG 1: Inspect steering-gear hydraulics and test emergency steering response during the harbor maneuvering check.',N'2026-02-19T00:00:00',NULL,NULL,122838.5,N'Requested',NULL),
(39,39,@AdminID,N'CANAL TUG 2: Inspect towing-winch brake and hydraulic release; confirm the emergency let-go circuit responds correctly.',N'2026-03-02T00:00:00',NULL,NULL,125584.25,N'Approved',N'2026-03-03T10:00:00'),
(40,40,@AdminID,N'SUEZ CANAL DREDGER 2: Inspect davit wire, lifeboat release gear, and brake operation before the annual statutory test.',N'2026-03-13T00:00:00',NULL,NULL,128330.0,N'Rejected',N'2026-03-14T10:00:00')
SET IDENTITY_INSERT dbo.MAINTENANCE_RECORD OFF
SET IDENTITY_INSERT dbo.ROUTE ON
INSERT dbo.ROUTE (RouteID, RouteName, DistanceNM, OriginPortID, DestinationPortID, DefinedByAdminID) VALUES
(1,N'Alexandria to Piraeus',600,1,15,@AdminID),
(2,N'Damietta to Rotterdam',3000,2,16,@AdminID),
(3,N'Port Said to Jeddah',630,6,17,@AdminID),
(4,N'Alexandria to Damietta',105,1,2,@AdminID),
(5,N'Port Said to Suez',90,6,11,@AdminID),
(6,N'Sokhna to Safaga',240,8,7,@AdminID),
(7,N'Damietta to Sokhna',260,2,8,@AdminID),
(8,N'Alexandria to Port Said',150,1,6,@AdminID)
SET IDENTITY_INSERT dbo.ROUTE OFF
INSERT dbo.ROUTE_STOP (RouteID, PortID, StopOrder) VALUES
(1,6,1),
(2,3,1),
(3,11,1),
(6,12,1),
(8,4,1)
SET IDENTITY_INSERT dbo.VOYAGE ON
INSERT dbo.VOYAGE (VoyageID, RouteID, VesselID, ScheduledByAdminID, VerifiedByAgentID, DepartureDate, ArrivalDate, Status, DepartureApproved, ScheduledOn, VerifiedOn) VALUES
(1,1,1,@AdminID,1031,N'2025-01-05T08:00:00',N'2025-01-08T08:00:00',N'Completed',1,N'2024-10-07T08:00:00',N'2025-01-04T08:00:00'),
(2,2,2,@AdminID,1032,N'2025-01-20T08:00:00',N'2025-02-04T08:00:00',N'Completed',1,N'2024-10-22T08:00:00',N'2025-01-19T08:00:00'),
(3,3,3,@AdminID,1033,N'2025-02-05T08:00:00',N'2025-02-11T08:00:00',N'Completed',1,N'2024-11-07T08:00:00',N'2025-02-04T08:00:00'),
(4,4,4,@AdminID,1031,N'2025-02-20T08:00:00',N'2025-02-21T08:00:00',N'Completed',1,N'2024-11-22T08:00:00',N'2025-02-19T08:00:00'),
(5,5,5,@AdminID,1033,N'2025-03-05T08:00:00',N'2025-03-06T08:00:00',N'Completed',1,N'2024-12-05T08:00:00',N'2025-03-04T08:00:00'),
(6,6,6,@AdminID,1035,N'2025-03-20T08:00:00',N'2025-03-21T08:00:00',N'Completed',1,N'2024-12-20T08:00:00',N'2025-03-19T08:00:00'),
(7,7,7,@AdminID,1032,N'2025-04-05T08:00:00',N'2025-04-07T08:00:00',N'Completed',1,N'2025-01-05T08:00:00',N'2025-04-04T08:00:00'),
(8,8,8,@AdminID,1031,N'2025-04-20T08:00:00',N'2025-04-21T08:00:00',N'Completed',1,N'2025-01-20T08:00:00',N'2025-04-19T08:00:00'),
(9,1,9,@AdminID,1031,N'2025-05-05T08:00:00',N'2025-05-08T08:00:00',N'Completed',1,N'2025-02-04T08:00:00',N'2025-05-04T08:00:00'),
(10,2,10,@AdminID,1032,N'2025-05-20T08:00:00',N'2025-06-04T08:00:00',N'Completed',1,N'2025-02-19T08:00:00',N'2025-05-19T08:00:00'),
(11,3,11,@AdminID,1033,N'2025-06-05T08:00:00',N'2025-06-11T08:00:00',N'Completed',1,N'2025-03-07T08:00:00',N'2025-06-04T08:00:00'),
(12,4,12,@AdminID,1031,N'2025-06-20T08:00:00',N'2025-06-21T08:00:00',N'Completed',1,N'2025-03-22T08:00:00',N'2025-06-19T08:00:00'),
(13,5,13,@AdminID,1033,N'2025-07-05T08:00:00',N'2025-07-06T08:00:00',N'Completed',1,N'2025-04-06T08:00:00',N'2025-07-04T08:00:00'),
(14,6,14,@AdminID,1035,N'2025-07-20T08:00:00',N'2025-07-21T08:00:00',N'Completed',1,N'2025-04-21T08:00:00',N'2025-07-19T08:00:00'),
(15,7,15,@AdminID,1032,N'2025-08-05T08:00:00',N'2025-08-07T08:00:00',N'Completed',1,N'2025-05-07T08:00:00',N'2025-08-04T08:00:00'),
(16,8,16,@AdminID,1031,N'2025-08-20T08:00:00',N'2025-08-21T08:00:00',N'Completed',1,N'2025-05-22T08:00:00',N'2025-08-19T08:00:00'),
(17,1,17,@AdminID,1031,N'2025-09-05T08:00:00',N'2025-09-08T08:00:00',N'Completed',1,N'2025-06-07T08:00:00',N'2025-09-04T08:00:00'),
(18,2,18,@AdminID,1032,N'2025-09-20T08:00:00',N'2025-10-05T08:00:00',N'Completed',1,N'2025-06-22T08:00:00',N'2025-09-19T08:00:00'),
(19,3,19,@AdminID,1033,N'2025-10-05T08:00:00',N'2025-10-11T08:00:00',N'Completed',1,N'2025-07-07T08:00:00',N'2025-10-04T08:00:00'),
(20,4,20,@AdminID,1031,N'2025-10-20T08:00:00',N'2025-10-21T08:00:00',N'Completed',1,N'2025-07-22T08:00:00',N'2025-10-19T08:00:00'),
(21,5,21,@AdminID,1033,N'2026-01-05T08:00:00',N'2026-01-06T08:00:00',N'Completed',1,N'2025-10-07T08:00:00',N'2026-01-04T08:00:00'),
(22,6,22,@AdminID,1035,N'2026-01-20T08:00:00',N'2026-01-21T08:00:00',N'Completed',1,N'2025-10-22T08:00:00',N'2026-01-19T08:00:00'),
(23,7,23,@AdminID,1032,N'2026-02-05T08:00:00',N'2026-02-07T08:00:00',N'Completed',1,N'2025-11-07T08:00:00',N'2026-02-04T08:00:00'),
(24,8,24,@AdminID,1031,N'2026-02-20T08:00:00',N'2026-02-21T08:00:00',N'Completed',1,N'2025-11-22T08:00:00',N'2026-02-19T08:00:00'),
(25,1,25,@AdminID,1031,N'2026-03-05T08:00:00',N'2026-03-08T08:00:00',N'Completed',1,N'2025-12-05T08:00:00',N'2026-03-04T08:00:00'),
(26,2,26,@AdminID,1032,N'2026-03-20T08:00:00',N'2026-04-04T08:00:00',N'Completed',1,N'2025-12-20T08:00:00',N'2026-03-19T08:00:00'),
(27,3,27,@AdminID,1033,N'2026-04-05T08:00:00',N'2026-04-11T08:00:00',N'Completed',1,N'2026-01-05T08:00:00',N'2026-04-04T08:00:00'),
(28,4,28,@AdminID,1031,N'2026-04-20T08:00:00',N'2026-04-21T08:00:00',N'Completed',1,N'2026-01-20T08:00:00',N'2026-04-19T08:00:00'),
(29,5,29,@AdminID,1033,N'2026-05-05T08:00:00',N'2026-05-06T08:00:00',N'Completed',1,N'2026-02-04T08:00:00',N'2026-05-04T08:00:00'),
(30,6,30,@AdminID,1035,N'2026-05-20T08:00:00',N'2026-05-21T08:00:00',N'Completed',1,N'2026-02-19T08:00:00',N'2026-05-19T08:00:00'),
(31,7,31,@AdminID,1032,N'2026-06-05T08:00:00',N'2026-06-07T08:00:00',N'Completed',1,N'2026-03-07T08:00:00',N'2026-06-04T08:00:00'),
(32,8,32,@AdminID,1031,N'2026-06-20T08:00:00',N'2026-06-21T08:00:00',N'Completed',1,N'2026-03-22T08:00:00',N'2026-06-19T08:00:00'),
(33,1,33,@AdminID,1031,N'2026-07-05T08:00:00',N'2026-07-08T08:00:00',N'Completed',1,N'2026-04-06T08:00:00',N'2026-07-04T08:00:00'),
(34,2,34,@AdminID,1032,N'2026-07-20T08:00:00',N'2026-08-04T08:00:00',N'Completed',1,N'2026-04-21T08:00:00',N'2026-07-19T08:00:00'),
(35,3,35,@AdminID,1033,N'2026-08-05T08:00:00',N'2026-08-11T08:00:00',N'Completed',1,N'2026-05-07T08:00:00',N'2026-08-04T08:00:00'),
(36,4,36,@AdminID,1031,N'2026-08-20T08:00:00',N'2026-08-21T08:00:00',N'Completed',1,N'2026-05-22T08:00:00',N'2026-08-19T08:00:00'),
(37,5,37,@AdminID,1033,N'2026-11-05T08:00:00',N'2026-11-06T08:00:00',N'Completed',1,N'2026-08-07T08:00:00',N'2026-11-04T08:00:00'),
(38,6,38,@AdminID,1035,N'2026-11-20T08:00:00',N'2026-11-21T08:00:00',N'Completed',1,N'2026-08-22T08:00:00',N'2026-11-19T08:00:00'),
(39,7,39,@AdminID,1032,N'2026-12-20T08:00:00',N'2026-12-22T08:00:00',N'Scheduled',1,N'2026-09-21T08:00:00',N'2026-12-19T08:00:00'),
(40,8,40,@AdminID,1031,N'2026-12-27T08:00:00',N'2026-12-28T08:00:00',N'Scheduled',1,N'2026-09-28T08:00:00',N'2026-12-26T08:00:00')
SET IDENTITY_INSERT dbo.VOYAGE OFF
SET IDENTITY_INSERT dbo.BOOKING ON
INSERT dbo.BOOKING (BookingID, CustomerID, VoyageID, BookingDate, CutoffDate, Status, CancellationFee, BookedOn) VALUES
(1,1005,1,N'2024-12-08T08:00:00',N'2025-01-02T08:00:00',N'Completed',0,N'2024-12-09T08:00:00'),
(2,1006,2,N'2024-12-23T08:00:00',N'2025-01-17T08:00:00',N'Completed',0,N'2024-12-24T08:00:00'),
(3,1007,3,N'2025-01-08T08:00:00',N'2025-02-02T08:00:00',N'Completed',0,N'2025-01-09T08:00:00'),
(4,1008,4,N'2025-01-23T08:00:00',N'2025-02-17T08:00:00',N'Completed',0,N'2025-01-24T08:00:00'),
(5,1009,5,N'2025-02-05T08:00:00',N'2025-03-02T08:00:00',N'Completed',0,N'2025-02-06T08:00:00'),
(6,1010,6,N'2025-02-20T08:00:00',N'2025-03-17T08:00:00',N'Completed',0,N'2025-02-21T08:00:00'),
(7,1011,7,N'2025-03-08T08:00:00',N'2025-04-02T08:00:00',N'Completed',0,N'2025-03-09T08:00:00'),
(8,1012,8,N'2025-03-23T08:00:00',N'2025-04-17T08:00:00',N'Completed',0,N'2025-03-24T08:00:00'),
(9,1013,9,N'2025-04-07T08:00:00',N'2025-05-02T08:00:00',N'Completed',0,N'2025-04-08T08:00:00'),
(10,1014,10,N'2025-04-22T08:00:00',N'2025-05-17T08:00:00',N'Completed',0,N'2025-04-23T08:00:00'),
(11,1015,11,N'2025-05-08T08:00:00',N'2025-06-02T08:00:00',N'Completed',0,N'2025-05-09T08:00:00'),
(12,1016,12,N'2025-05-23T08:00:00',N'2025-06-17T08:00:00',N'Completed',0,N'2025-05-24T08:00:00'),
(13,1017,13,N'2025-06-07T08:00:00',N'2025-07-02T08:00:00',N'Completed',0,N'2025-06-08T08:00:00'),
(14,1018,14,N'2025-06-22T08:00:00',N'2025-07-17T08:00:00',N'Completed',0,N'2025-06-23T08:00:00'),
(15,1019,15,N'2025-07-08T08:00:00',N'2025-08-02T08:00:00',N'Completed',0,N'2025-07-09T08:00:00'),
(16,1020,16,N'2025-07-23T08:00:00',N'2025-08-17T08:00:00',N'Completed',0,N'2025-07-24T08:00:00'),
(17,1021,17,N'2025-08-08T08:00:00',N'2025-09-02T08:00:00',N'Completed',0,N'2025-08-09T08:00:00'),
(18,1022,18,N'2025-08-23T08:00:00',N'2025-09-17T08:00:00',N'Completed',0,N'2025-08-24T08:00:00'),
(19,1023,19,N'2025-09-07T08:00:00',N'2025-10-02T08:00:00',N'Completed',0,N'2025-09-08T08:00:00'),
(20,1024,20,N'2025-09-22T08:00:00',N'2025-10-17T08:00:00',N'Completed',0,N'2025-09-23T08:00:00'),
(21,1025,21,N'2025-12-08T08:00:00',N'2026-01-02T08:00:00',N'Completed',0,N'2025-12-09T08:00:00'),
(22,1026,22,N'2025-12-23T08:00:00',N'2026-01-17T08:00:00',N'Completed',0,N'2025-12-24T08:00:00'),
(23,1027,23,N'2026-01-08T08:00:00',N'2026-02-02T08:00:00',N'Completed',0,N'2026-01-09T08:00:00'),
(24,1028,24,N'2026-01-23T08:00:00',N'2026-02-17T08:00:00',N'Completed',0,N'2026-01-24T08:00:00'),
(25,1029,25,N'2026-02-05T08:00:00',N'2026-03-02T08:00:00',N'Completed',0,N'2026-02-06T08:00:00'),
(26,1030,26,N'2026-02-20T08:00:00',N'2026-03-17T08:00:00',N'Completed',0,N'2026-02-21T08:00:00'),
(27,1041,27,N'2026-03-08T08:00:00',N'2026-04-02T08:00:00',N'Completed',0,N'2026-03-09T08:00:00'),
(28,1042,28,N'2026-03-23T08:00:00',N'2026-04-17T08:00:00',N'Completed',0,N'2026-03-24T08:00:00'),
(29,1043,29,N'2026-04-07T08:00:00',N'2026-05-02T08:00:00',N'Completed',0,N'2026-04-08T08:00:00'),
(30,1044,30,N'2026-04-22T08:00:00',N'2026-05-17T08:00:00',N'Completed',0,N'2026-04-23T08:00:00'),
(31,1005,31,N'2026-05-08T08:00:00',N'2026-06-02T08:00:00',N'Completed',0,N'2026-05-09T08:00:00'),
(32,1006,32,N'2026-05-23T08:00:00',N'2026-06-17T08:00:00',N'Completed',0,N'2026-05-24T08:00:00'),
(33,1007,33,N'2026-06-07T08:00:00',N'2026-07-02T08:00:00',N'Completed',0,N'2026-06-08T08:00:00'),
(34,1008,34,N'2026-06-22T08:00:00',N'2026-07-17T08:00:00',N'Completed',0,N'2026-06-23T08:00:00'),
(35,1009,35,N'2026-07-08T08:00:00',N'2026-08-02T08:00:00',N'Completed',0,N'2026-07-09T08:00:00'),
(36,1010,36,N'2026-07-23T08:00:00',N'2026-08-17T08:00:00',N'Completed',0,N'2026-07-24T08:00:00'),
(37,1011,37,N'2026-10-08T08:00:00',N'2026-11-02T08:00:00',N'Completed',0,N'2026-10-09T08:00:00'),
(38,1012,38,N'2026-10-23T08:00:00',N'2026-11-17T08:00:00',N'Completed',0,N'2026-10-24T08:00:00'),
(39,1013,39,N'2026-11-22T08:00:00',N'2026-12-17T08:00:00',N'Confirmed',0,N'2026-11-23T08:00:00'),
(40,1014,40,N'2026-11-29T08:00:00',N'2026-12-24T08:00:00',N'Confirmed',0,N'2026-11-30T08:00:00')
SET IDENTITY_INSERT dbo.BOOKING OFF
SET IDENTITY_INSERT dbo.SHIPMENT ON
INSERT dbo.SHIPMENT (ShipmentID, BookingID, HandledByAgentID, CargoType, Weight, Volume, ContainerCount, Status, CustomsStatus, CustomsDocument, HandledOn) VALUES
(1,1,1031,N'Refined petroleum products',12192.18,16740.0,0,N'Delivered',N'Cleared',N'CUS-EG-2025-0001',N'2025-01-05T11:00:00'),
(2,2,1032,N'Crude petroleum cargo',29881.71,39600.0,0,N'Delivered',N'Cleared',N'CUS-EG-2025-0002',N'2025-01-20T11:00:00'),
(3,3,1033,N'Offshore rig supplies and spare parts',250.75,1188.0,0,N'Delivered',N'Cleared',N'CUS-EG-2025-0003',N'2025-02-05T11:00:00'),
(4,4,1031,N'Offshore rig supplies and spare parts',134.4,684.0,0,N'Delivered',N'Cleared',N'CUS-EG-2025-0004',N'2025-02-20T11:00:00'),
(5,5,1033,N'Offshore rig supplies and spare parts',148.35,468.0,0,N'Delivered',N'Cleared',N'CUS-EG-2025-0005',N'2025-03-05T11:00:00'),
(6,6,1035,N'Offshore rig supplies and spare parts',162.8,540.0,0,N'Delayed',N'Cleared',N'CUS-EG-2025-0006',N'2025-03-20T11:00:00'),
(7,7,1032,N'Offshore rig supplies and spare parts',99.0,615.0,0,N'Delivered',N'Cleared',N'CUS-EG-2025-0007',N'2025-04-05T11:00:00'),
(8,8,1031,N'Offshore rig supplies and spare parts',112.7,693.0,0,N'Delivered',N'Cleared',N'CUS-EG-2025-0008',N'2025-04-20T11:00:00'),
(9,9,1031,N'Containerized consumer goods',1625.67,2808.0,3,N'Damaged',N'Held',N'CUS-EG-2025-0009',N'2025-05-05T11:00:00'),
(10,10,1032,N'Refrigerated food and consumer goods',1250.8,1344.0,3,N'Delivered',N'Cleared',N'CUS-EG-2025-0010',N'2025-05-20T11:00:00'),
(11,11,1033,N'Harbor towing equipment and stores',76.8,243.0,0,N'Delivered',N'Cleared',N'CUS-EG-2025-0011',N'2025-06-05T11:00:00'),
(12,12,1031,N'Harbor towing equipment and stores',82.8,270.0,0,N'Delivered',N'Cleared',N'CUS-EG-2025-0012',N'2025-06-20T11:00:00'),
(13,13,1033,N'Harbor towing equipment and stores',118.4,412.5,0,N'Delivered',N'Cleared',N'CUS-EG-2025-0013',N'2025-07-05T11:00:00'),
(14,14,1035,N'Offshore rig supplies and spare parts',96.8,684.0,0,N'Delayed',N'Cleared',N'CUS-EG-2025-0014',N'2025-07-20T11:00:00'),
(15,15,1032,N'Ro-Ro vehicles and rolling machinery',1764.0,5760.0,0,N'Delivered',N'Cleared',N'CUS-EG-2025-0015',N'2025-08-05T11:00:00'),
(16,16,1031,N'Containerized consumer goods',4320.0,6210.0,3,N'Delivered',N'Cleared',N'CUS-EG-2025-0016',N'2025-08-20T11:00:00'),
(17,17,1031,N'Dry bulk grain and feedstock',11210.0,14400.0,0,N'Damaged',N'Held',N'CUS-EG-2025-0017',N'2025-09-05T11:00:00'),
(18,18,1032,N'Dry bulk grain and feedstock',13440.0,17490.0,0,N'Delivered',N'Cleared',N'CUS-EG-2025-0018',N'2025-09-20T11:00:00'),
(19,19,1033,N'Containerized consumer goods',6210.0,9000.0,3,N'Delivered',N'Cleared',N'CUS-EG-2025-0019',N'2025-10-05T11:00:00'),
(20,20,1031,N'Containerized automotive components',12025.0,20400.0,3,N'Delivered',N'Cleared',N'CUS-EG-2025-0020',N'2025-10-20T11:00:00'),
(21,21,1033,N'Passenger provisions and baggage',330.0,1674.0,0,N'Delivered',N'Cleared',N'CUS-EG-2025-0021',N'2026-01-05T11:00:00'),
(22,22,1035,N'Dredging plant and canal spares',1960.0,3450.0,0,N'Delayed',N'Cleared',N'CUS-EG-2025-0022',N'2026-01-20T11:00:00'),
(23,23,1032,N'Harbor towing equipment and stores',108.0,478.5,0,N'Delivered',N'Cleared',N'CUS-EG-2025-0023',N'2026-02-05T11:00:00'),
(24,24,1031,N'Harbor towing equipment and stores',112.1,496.8,0,N'Delivered',N'Cleared',N'CUS-EG-2025-0024',N'2026-02-20T11:00:00'),
(25,25,1031,N'Harbor towing equipment and stores',112.0,316.8,0,N'Damaged',N'Held',N'CUS-EG-2026-0025',N'2026-03-05T11:00:00'),
(26,26,1032,N'Harbor towing equipment and stores',124.2,367.2,0,N'Delivered',N'Cleared',N'CUS-EG-2026-0026',N'2026-03-20T11:00:00'),
(27,27,1033,N'Containerized consumer goods',8140.0,9450.0,3,N'Delivered',N'Cleared',N'CUS-EG-2026-0027',N'2026-04-05T11:00:00'),
(28,28,1031,N'Dry bulk grain and feedstock',11000.0,21450.0,0,N'Delivered',N'Cleared',N'CUS-EG-2026-0028',N'2026-04-20T11:00:00'),
(29,29,1033,N'Containerized automotive components',6860.0,25920.0,3,N'Delivered',N'Cleared',N'CUS-EG-2026-0029',N'2026-05-05T11:00:00'),
(30,30,1035,N'Containerized automotive components',12150.0,26880.0,3,N'Delayed',N'Cleared',N'CUS-EG-2026-0030',N'2026-05-20T11:00:00'),
(31,31,1032,N'Containerized consumer goods',4720.0,5940.0,3,N'Delivered',N'Cleared',N'CUS-EG-2026-0031',N'2026-06-05T11:00:00'),
(32,32,1031,N'Containerized automotive components',11840.0,28800.0,3,N'Delivered',N'Cleared',N'CUS-EG-2026-0032',N'2026-06-20T11:00:00'),
(33,33,1031,N'Dry bulk grain and feedstock',14490.0,17820.0,0,N'Damaged',N'Cleared',N'CUS-EG-2026-0033',N'2026-07-05T11:00:00'),
(34,34,1032,N'Offshore rig supplies and spare parts',288.6,1224.0,0,N'Delivered',N'Cleared',N'CUS-EG-2026-0034',N'2026-07-20T11:00:00'),
(35,35,1033,N'Containerized consumer goods',2640.0,4320.0,3,N'Delivered',N'Cleared',N'CUS-EG-2026-0035',N'2026-08-05T11:00:00'),
(36,36,1031,N'Ro-Ro vehicles and rolling machinery',2205.0,8100.0,0,N'Delivered',N'Cleared',N'CUS-EG-2026-0036',N'2026-08-20T11:00:00'),
(37,37,1033,N'Crude petroleum cargo',22950.0,32400.0,0,N'Delivered',N'Cleared',N'CUS-EG-2026-0037',N'2026-11-05T11:00:00'),
(38,38,1035,N'Offshore rig supplies and spare parts',354.0,1584.0,0,N'Delayed',N'Cleared',N'CUS-EG-2026-0038',N'2026-11-20T11:00:00'),
(39,39,NULL,N'Dry bulk grain and feedstock',19520.0,28440.0,0,N'Booked',N'Pending',NULL,NULL),
(40,40,NULL,N'Dredging plant and canal spares',3277.5,3168.0,0,N'Booked',N'Pending',NULL,NULL)
SET IDENTITY_INSERT dbo.SHIPMENT OFF
SET IDENTITY_INSERT dbo.CONTAINER ON
INSERT dbo.CONTAINER (ContainerID, ShipmentID, ContainerNumber, Size, ContainerType, Status, YardLocation, AssignedOn) VALUES
(1,9,N'SMLU0000013',N'40ft',N'OpenTop',N'Returned',N'Alexandria Yard Zone B · Row 02',N'2025-05-04T08:00:00'),
(2,9,N'SMLU0000029',N'40ft',N'Dry',N'Returned',N'Alexandria Yard Zone C · Row 03',N'2025-05-04T08:00:00'),
(3,9,N'SMLU0000034',N'20ft',N'OpenTop',N'Returned',N'Alexandria Yard Zone D · Row 04',N'2025-05-04T08:00:00'),
(4,10,N'SMLU0000040',N'40ft',N'Reefer',N'Damaged',N'Alexandria Yard Zone E · Row 05',N'2025-05-19T08:00:00'),
(5,10,N'SMLU0000055',N'40ft',N'FlatRack',N'Returned',N'Alexandria Yard Zone A · Row 06',N'2025-05-19T08:00:00'),
(6,10,N'SMLU0000060',N'20ft',N'Reefer',N'Returned',N'Alexandria Yard Zone B · Row 07',N'2025-05-19T08:00:00'),
(7,16,N'EGYU0000070',N'40ft',N'Dry',N'Returned',N'Alexandria Yard Zone C · Row 08',N'2025-08-19T08:00:00'),
(8,16,N'EGYU0000086',N'40ft',N'OpenTop',N'Returned',N'Alexandria Yard Zone D · Row 09',N'2025-08-19T08:00:00'),
(9,16,N'EGYU0000091',N'20ft',N'Dry',N'Returned',N'Alexandria Yard Zone E · Row 10',N'2025-08-19T08:00:00'),
(10,19,N'EGLU0000104',N'40ft',N'FlatRack',N'Returned',N'Alexandria Yard Zone A · Row 11',N'2025-10-04T08:00:00'),
(11,19,N'EGLU0000110',N'40ft',N'Reefer',N'Returned',N'Alexandria Yard Zone B · Row 12',N'2025-10-04T08:00:00'),
(12,19,N'EGLU0000125',N'20ft',N'FlatRack',N'Returned',N'Alexandria Yard Zone C · Row 13',N'2025-10-04T08:00:00'),
(13,20,N'PYRU0000130',N'40ft',N'OpenTop',N'Returned',N'Alexandria Yard Zone D · Row 14',N'2025-10-19T08:00:00'),
(14,20,N'PYRU0000145',N'40ft',N'Dry',N'Returned',N'Alexandria Yard Zone E · Row 15',N'2025-10-19T08:00:00'),
(15,20,N'PYRU0000150',N'20ft',N'OpenTop',N'Returned',N'Alexandria Yard Zone A · Row 16',N'2025-10-19T08:00:00'),
(16,27,N'EGLU0000167',N'40ft',N'Reefer',N'Returned',N'Alexandria Yard Zone B · Row 17',N'2026-04-04T08:00:00'),
(17,27,N'EGLU0000172',N'40ft',N'FlatRack',N'Returned',N'Alexandria Yard Zone C · Row 18',N'2026-04-04T08:00:00'),
(18,27,N'EGLU0000188',N'20ft',N'Reefer',N'Returned',N'Alexandria Yard Zone D · Row 19',N'2026-04-04T08:00:00'),
(19,29,N'PYRU0000192',N'40ft',N'Dry',N'Returned',N'Alexandria Yard Zone E · Row 20',N'2026-05-04T08:00:00'),
(20,29,N'PYRU0000206',N'40ft',N'OpenTop',N'Returned',N'Alexandria Yard Zone A · Row 21',N'2026-05-04T08:00:00'),
(21,29,N'PYRU0000211',N'20ft',N'Dry',N'Damaged',N'Alexandria Yard Zone B · Row 22',N'2026-05-04T08:00:00'),
(22,30,N'PYRU0000227',N'40ft',N'FlatRack',N'Returned',N'Alexandria Yard Zone C · Row 23',N'2026-05-19T08:00:00'),
(23,30,N'PYRU0000232',N'40ft',N'Reefer',N'Returned',N'Alexandria Yard Zone D · Row 24',N'2026-05-19T08:00:00'),
(24,30,N'PYRU0000248',N'20ft',N'FlatRack',N'Returned',N'Alexandria Yard Zone E · Row 01',N'2026-05-19T08:00:00'),
(25,31,N'ERDU0000253',N'40ft',N'OpenTop',N'Returned',N'Alexandria Yard Zone A · Row 02',N'2026-06-04T08:00:00'),
(26,31,N'ERDU0000269',N'40ft',N'Dry',N'Returned',N'Alexandria Yard Zone B · Row 03',N'2026-06-04T08:00:00'),
(27,31,N'ERDU0000274',N'20ft',N'OpenTop',N'Returned',N'Alexandria Yard Zone C · Row 04',N'2026-06-04T08:00:00'),
(28,32,N'ONXU0000282',N'40ft',N'Reefer',N'Returned',N'Alexandria Yard Zone D · Row 05',N'2026-06-19T08:00:00'),
(29,32,N'ONXU0000298',N'40ft',N'FlatRack',N'Returned',N'Alexandria Yard Zone E · Row 06',N'2026-06-19T08:00:00'),
(30,32,N'ONXU0000301',N'20ft',N'Reefer',N'Returned',N'Alexandria Yard Zone A · Row 07',N'2026-06-19T08:00:00'),
(31,35,N'SMLU0000311',N'40ft',N'Dry',N'Returned',N'Alexandria Yard Zone B · Row 08',N'2026-08-04T08:00:00'),
(32,35,N'SMLU0000327',N'40ft',N'OpenTop',N'Returned',N'Alexandria Yard Zone C · Row 09',N'2026-08-04T08:00:00'),
(33,35,N'SMLU0000332',N'20ft',N'Dry',N'Returned',N'Alexandria Yard Zone D · Row 10',N'2026-08-04T08:00:00')
SET IDENTITY_INSERT dbo.CONTAINER OFF
SET IDENTITY_INSERT dbo.INVOICE ON
INSERT dbo.INVOICE (InvoiceID, BookingID, Amount, IssueDate, DueDate, PaymentStatus, PaymentMethod, PaymentDate) VALUES
(1,1,318459.24,N'2024-12-15T08:00:00',N'2025-01-14T08:00:00',N'Paid',N'BankTransfer',N'2024-12-30T08:00:00'),
(2,2,864870.78,N'2024-12-30T08:00:00',N'2025-01-29T08:00:00',N'Paid',N'Cash',N'2025-01-14T08:00:00'),
(3,3,106363.5,N'2025-01-15T08:00:00',N'2025-02-14T08:00:00',N'Paid',N'Card',N'2025-01-30T08:00:00'),
(4,4,54394.2,N'2025-01-30T08:00:00',N'2025-03-01T08:00:00',N'Paid',N'BankTransfer',N'2025-02-14T08:00:00'),
(5,5,53220.3,N'2025-02-12T08:00:00',N'2025-03-14T08:00:00',N'Overdue',NULL,NULL),
(6,6,67730.4,N'2025-02-27T08:00:00',N'2025-03-29T08:00:00',N'Paid',N'Card',N'2025-03-14T08:00:00'),
(7,7,68482.0,N'2025-03-15T08:00:00',N'2025-04-14T08:00:00',N'Partial',N'BankTransfer',N'2025-03-27T08:00:00'),
(8,8,58278.6,N'2025-03-30T08:00:00',N'2025-04-29T08:00:00',N'Paid',N'Cash',N'2025-04-14T08:00:00'),
(9,9,128262.06,N'2025-04-14T08:00:00',N'2025-05-14T08:00:00',N'Paid',N'Card',N'2025-04-29T08:00:00'),
(10,10,349514.4,N'2025-04-29T08:00:00',N'2025-05-29T08:00:00',N'Overdue',NULL,NULL),
(11,11,103232.4,N'2025-05-15T08:00:00',N'2025-06-14T08:00:00',N'Paid',N'Cash',N'2025-05-30T08:00:00'),
(12,12,53465.4,N'2025-05-30T08:00:00',N'2025-06-29T08:00:00',N'Paid',N'Card',N'2025-06-14T08:00:00'),
(13,13,52681.2,N'2025-06-14T08:00:00',N'2025-07-14T08:00:00',N'Paid',N'BankTransfer',N'2025-06-29T08:00:00'),
(14,14,66542.4,N'2025-06-29T08:00:00',N'2025-07-29T08:00:00',N'Partial',N'Cash',N'2025-07-11T08:00:00'),
(15,15,98452.0,N'2025-07-15T08:00:00',N'2025-08-14T08:00:00',N'Overdue',NULL,NULL),
(16,16,134010.0,N'2025-07-30T08:00:00',N'2025-08-29T08:00:00',N'Paid',N'BankTransfer',N'2025-08-14T08:00:00'),
(17,17,300780.0,N'2025-08-15T08:00:00',N'2025-09-14T08:00:00',N'Paid',N'Cash',N'2025-08-30T08:00:00'),
(18,18,568920.0,N'2025-08-30T08:00:00',N'2025-09-29T08:00:00',N'Paid',N'Card',N'2025-09-14T08:00:00'),
(19,19,213630.0,N'2025-09-14T08:00:00',N'2025-10-14T08:00:00',N'Paid',N'BankTransfer',N'2025-09-29T08:00:00'),
(20,20,268425.0,N'2025-09-29T08:00:00',N'2025-10-29T08:00:00',N'Overdue',NULL,NULL),
(21,21,56490.0,N'2025-12-15T08:00:00',N'2026-01-14T08:00:00',N'Partial',N'Card',N'2025-12-27T08:00:00'),
(22,22,100080.0,N'2025-12-30T08:00:00',N'2026-01-29T08:00:00',N'Paid',N'BankTransfer',N'2026-01-14T08:00:00'),
(23,23,68644.0,N'2026-01-15T08:00:00',N'2026-02-14T08:00:00',N'Paid',N'Cash',N'2026-01-30T08:00:00'),
(24,24,58267.8,N'2026-01-30T08:00:00',N'2026-03-01T08:00:00',N'Paid',N'Card',N'2026-02-14T08:00:00'),
(25,25,101016.0,N'2026-02-12T08:00:00',N'2026-03-14T08:00:00',N'Overdue',NULL,NULL),
(26,26,329235.6,N'2026-02-27T08:00:00',N'2026-03-29T08:00:00',N'Paid',N'Cash',N'2026-03-14T08:00:00'),
(27,27,248370.0,N'2026-03-15T08:00:00',N'2026-04-14T08:00:00',N'Paid',N'Card',N'2026-03-30T08:00:00'),
(28,28,249975.0,N'2026-03-30T08:00:00',N'2026-04-29T08:00:00',N'Partial',N'BankTransfer',N'2026-04-11T08:00:00'),
(29,29,174030.0,N'2026-04-14T08:00:00',N'2026-05-14T08:00:00',N'Paid',N'Cash',N'2026-04-29T08:00:00'),
(30,30,283500.0,N'2026-04-29T08:00:00',N'2026-05-29T08:00:00',N'Overdue',NULL,NULL),
(31,31,151660.0,N'2026-05-15T08:00:00',N'2026-06-14T08:00:00',N'Paid',N'BankTransfer',N'2026-05-30T08:00:00'),
(32,32,269370.0,N'2026-05-30T08:00:00',N'2026-06-29T08:00:00',N'Paid',N'Cash',N'2026-06-14T08:00:00'),
(33,33,359820.0,N'2026-06-14T08:00:00',N'2026-07-14T08:00:00',N'Paid',N'Card',N'2026-06-29T08:00:00'),
(34,34,332194.8,N'2026-06-29T08:00:00',N'2026-07-29T08:00:00',N'Paid',N'BankTransfer',N'2026-07-14T08:00:00'),
(35,35,149370.0,N'2026-07-15T08:00:00',N'2026-08-14T08:00:00',N'Partial',N'Cash',N'2026-07-27T08:00:00'),
(36,36,91665.0,N'2026-07-30T08:00:00',N'2026-08-29T08:00:00',N'Paid',N'Card',N'2026-08-14T08:00:00'),
(37,37,463650.0,N'2026-10-15T08:00:00',N'2026-11-14T08:00:00',N'Paid',N'BankTransfer',N'2026-10-30T08:00:00'),
(38,38,71172.0,N'2026-10-30T08:00:00',N'2026-11-29T08:00:00',N'Paid',N'Cash',N'2026-11-14T08:00:00'),
(39,39,418060.0,N'2026-11-29T08:00:00',N'2026-12-29T08:00:00',N'Unpaid',NULL,NULL),
(40,40,115245.0,N'2026-12-06T08:00:00',N'2027-01-05T08:00:00',N'Unpaid',NULL,NULL)
SET IDENTITY_INSERT dbo.INVOICE OFF
SET IDENTITY_INSERT dbo.CARGO_CLAIM ON
INSERT dbo.CARGO_CLAIM (ClaimID, CustomerID, ShipmentID, ResolvedByAdminID, ClaimType, Description, ClaimDate, Status, Resolution, ResolvedOn) VALUES
(1,1005,1,NULL,N'Cargo contamination',N'Discharge samples from the refined petroleum tank showed sediment not listed on the loading certificate; the customer requests a joint quality survey.',N'2025-01-06T08:00:00',N'Submitted',NULL,NULL),
(2,1006,2,NULL,N'Delay',N'Crude-cargo discharge began well after the confirmed berth window; the customer attached the terminal call log and notice-of-readiness timestamps.',N'2025-01-21T08:00:00',N'UnderReview',NULL,NULL),
(3,1007,3,@AdminID,N'Shortage',N'The receiving tally records 18 equipment skids against 19 on the signed offshore-supply manifest; the tally sheet and discharge photos are attached.',N'2025-02-06T08:00:00',N'Approved',N'Joint tally confirmed one offshore-equipment skid was missing; the replacement shipment and agreed freight credit were approved.',N'2025-02-09T08:00:00'),
(4,1008,4,@AdminID,N'Damage',N'A hydraulic actuator arrived with a dented housing and a damaged protective cover; the receiver requests a survey before installation.',N'2025-02-21T08:00:00',N'Resolved',N'The survey confirmed impact damage to the hydraulic actuator; repair costs were credited and the customer accepted closure.',N'2025-02-24T08:00:00'),
(5,1009,5,@AdminID,N'Customs discrepancy',N'The customs entry lists a different tariff code for the drilling-spares consignment than the supplier invoice; the broker filing is attached.',N'2025-03-06T08:00:00',N'Rejected',N'Customs and invoice records confirmed the declared tariff code and net weight; the discrepancy was not substantiated and the claim was rejected.',N'2025-03-09T08:00:00'),
(6,1010,6,NULL,N'Cargo contamination',N'Inspection found seawater residue on sealed rig-control fittings inside one crate; the consignee retained the affected parts for a joint survey.',N'2025-03-21T08:00:00',N'Submitted',NULL,NULL),
(7,1011,7,NULL,N'Damage',N'Two offshore-pump frames were bent during discharge and cannot be installed without repair; the stevedore damage report is attached.',N'2025-04-06T08:00:00',N'UnderReview',NULL,NULL),
(8,1012,8,@AdminID,N'Delay',N'The offshore support cargo reached the supply base after its booked transfer window because the vessel berth was reassigned; timestamped records are attached.',N'2025-04-21T08:00:00',N'Resolved',N'The terminal log confirmed a delayed berth assignment; the agreed service credit was issued and the customer accepted closure.',N'2025-04-24T08:00:00'),
(9,1013,9,NULL,N'Shortage',N'The delivery tally shows 41 cartons of consumer goods against 44 on the manifest; the warehouse receipt and unpacking record are attached.',N'2025-05-06T08:00:00',N'Submitted',NULL,NULL),
(10,1014,10,NULL,N'Temperature excursion',N'The temperature logger in a reefer unit records 9 degrees Celsius for 52 minutes against the agreed 2-to-8-degree range; the chart is attached.',N'2025-05-21T08:00:00',N'UnderReview',NULL,NULL),
(11,1015,11,@AdminID,N'Customs discrepancy',N'The customs declaration describes a towing winch assembly under a different tariff code than the supplier invoice; the broker submitted both records.',N'2025-06-06T08:00:00',N'Approved',N'The customs broker confirmed an incorrect parts code on the entry; the duty adjustment and documented handling cost were approved.',N'2025-06-09T08:00:00'),
(12,1016,12,@AdminID,N'Cargo contamination',N'A film of hydraulic oil was found on packaged towing couplings after unpacking; the receiver requests a joint contamination survey.',N'2025-06-21T08:00:00',N'Resolved',N'The survey confirmed contamination on the towing couplings; the affected units were replaced and the customer accepted the settlement.',N'2025-06-24T08:00:00'),
(13,1017,13,@AdminID,N'Damage',N'The delivered towing bitt has chipped coating and a shallow mark; the receiver asks the surveyor to compare it with the pre-loading photographs.',N'2025-07-06T08:00:00',N'Rejected',N'The joint survey found the coating marks in the pre-loading condition report; no transit damage was established and the claim was rejected.',N'2025-07-09T08:00:00'),
(14,1018,14,NULL,N'Delay',N'The rig spares arrived 11 hours after the booked supply-base handover; vessel-call times and gate receipts are attached for review.',N'2025-07-21T08:00:00',N'Submitted',NULL,NULL),
(15,1019,15,NULL,N'Shortage',N'The Ro-Ro discharge tally lists 14 vehicles while the signed vehicle manifest lists 15; the chassis numbers are attached for reconciliation.',N'2025-08-06T08:00:00',N'UnderReview',NULL,NULL),
(16,1020,16,@AdminID,N'Damage',N'Discharge photos show crushed outer cartons and moisture staining on the lower tier of consumer goods; the consignee requests a joint survey.',N'2025-08-21T08:00:00',N'Resolved',N'The survey confirmed crushed and moisture-stained cartons; replacement credit was issued and the customer accepted closure.',N'2025-08-24T08:00:00'),
(17,1021,17,NULL,N'Customs discrepancy',N'The shore-scale ticket for the grain cargo differs from the bill-of-lading weight; certified scale records and the draft survey are attached.',N'2025-09-06T08:00:00',N'Submitted',NULL,NULL),
(18,1022,18,NULL,N'Cargo contamination',N'A grain sample taken at discharge contained plastic fragments not noted in the pre-loading inspection; the sampling record is attached.',N'2025-09-21T08:00:00',N'UnderReview',NULL,NULL),
(19,1023,19,@AdminID,N'Damage',N'Three cartons of household goods were crushed after unloading; the delivery receipt records the damaged packages and supporting photos are attached.',N'2025-10-06T08:00:00',N'Approved',N'The discharge survey confirmed moisture damage to the packaged goods; an agreed replacement credit was approved.',N'2025-10-09T08:00:00'),
(20,1024,20,@AdminID,N'Delay',N'Automotive components arrived after the customer assembly slot, requiring a temporary line reschedule; terminal gate timestamps are attached.',N'2025-10-21T08:00:00',N'Resolved',N'Carrier timestamps confirmed the missed delivery window; the service credit was paid and the customer accepted closure.',N'2025-10-24T08:00:00'),
(21,1025,21,@AdminID,N'Shortage',N'The passenger-provisions tally records 72 food crates against 75 on the manifest; the ship receiving list and storekeeper count are attached.',N'2026-01-06T08:00:00',N'Rejected',N'The ship provisioning tally matched the signed manifest; no shortage was found and the claim was rejected.',N'2026-01-09T08:00:00'),
(22,1026,22,NULL,N'Damage',N'A cutter-head bearing crate arrived with a cracked housing and bent mounting flange; the maintenance team has held it pending survey.',N'2026-01-21T08:00:00',N'Submitted',NULL,NULL),
(23,1027,23,NULL,N'Customs discrepancy',N'The customs entry gives a different serial number for the tug propulsion spare than the supplier invoice; supporting documents are attached.',N'2026-02-06T08:00:00',N'UnderReview',NULL,NULL),
(24,1028,24,@AdminID,N'Cargo contamination',N'Fine grit was found inside two sealed towing-gear cases after discharge; the consignee isolated the components for cleaning and inspection.',N'2026-02-21T08:00:00',N'Resolved',N'Inspection confirmed grit in two towing-gear cases; the affected units were cleaned or replaced and the settlement was accepted.',N'2026-02-24T08:00:00'),
(25,1029,25,NULL,N'Damage',N'The towing-winch control cabinet has a cracked corner and impact marks on its packing frame; the receiving report and photos are attached.',N'2026-03-06T08:00:00',N'Submitted',NULL,NULL),
(26,1030,26,NULL,N'Delay',N'Harbor-towing equipment reached the worksite after the scheduled installation window following a revised berth call; signed timelines are attached.',N'2026-03-21T08:00:00',N'UnderReview',NULL,NULL),
(27,1041,27,@AdminID,N'Shortage',N'The warehouse count shows 96 cartons of consumer goods against 100 on the manifest; the receipt tally and unpacking log are attached.',N'2026-04-06T08:00:00',N'Approved',N'Warehouse tally confirmed four missing cartons; the short-delivery credit and replacement shipment were approved.',N'2026-04-09T08:00:00'),
(28,1042,28,@AdminID,N'Shortage',N'The grain draft survey indicates a short landing of 32 metric tonnes against the signed load plan; vessel and shore figures are attached.',N'2026-04-21T08:00:00',N'Resolved',N'The joint draft survey confirmed a short landing of grain; the agreed quantity adjustment was settled and the claim was closed.',N'2026-04-24T08:00:00'),
(29,1043,29,@AdminID,N'Customs discrepancy',N'The customs filing assigns an incorrect tariff code to the automotive brake assemblies; the import declaration and supplier invoice are attached.',N'2026-05-06T08:00:00',N'Rejected',N'The customs entry and invoice showed matching tariff and origin details; the discrepancy was not substantiated and the claim was rejected.',N'2026-05-09T08:00:00'),
(30,1044,30,NULL,N'Cargo contamination',N'Grease residue was found on precision steering components after unpacking; the consignee retained inspection samples and photographs.',N'2026-05-21T08:00:00',N'Submitted',NULL,NULL),
(31,1005,31,NULL,N'Damage',N'A pallet of packaged household goods arrived with torn wrap and crushed cartons; the consignee attached a signed exception report.',N'2026-06-06T08:00:00',N'UnderReview',NULL,NULL),
(32,1006,32,@AdminID,N'Delay',N'Automotive parts missed the receiving plant delivery slot after a port-call delay; carrier notices and gate records are attached for review.',N'2026-06-21T08:00:00',N'Resolved',N'Carrier records confirmed the missed plant slot; a contractual delivery credit was issued and the claim was closed.',N'2026-06-24T08:00:00')
SET IDENTITY_INSERT dbo.CARGO_CLAIM OFF
SET IDENTITY_INSERT dbo.PORT_INCIDENT ON
INSERT dbo.PORT_INCIDENT (IncidentID, ReportedByAgentID, PortID, ShipmentID, IncidentType, Description, IncidentDate, Severity) VALUES
(1,1031,1,1,N'Berth fender inspection',N'A routine berth inspection found surface wear on the outer fender rubber at Alexandria; the berth team logged planned replacement before the next tanker call.',N'2025-01-05T11:00:00',N'Low'),
(2,1032,2,2,N'Customs documentation hold',N'The crude-oil bill of lading quantity did not match the customs entry at Damietta; clearance was held while the broker supplied a corrected declaration.',N'2025-01-20T12:00:00',N'Medium'),
(3,1033,6,3,N'Cargo package seal discrepancy',N'A tamper-evident seal on an offshore-supply skid at Port Said differed from the shipping record; cargo handling paused for a joint inspection.',N'2025-02-05T13:00:00',N'High'),
(4,1031,1,4,N'Bunkering hose inspection',N'The bunker-hose pressure test showed a leak at the coupling in Alexandria; transfer stopped, the line was isolated, and port safety inspection was requested.',N'2025-02-20T14:00:00',N'Critical'),
(5,1033,6,5,N'Weather-related berth delay',N'Strong crosswinds at Port Said exceeded the berth approach limit; the pilot delayed the vessel''s entry until conditions returned to the safe operating window.',N'2025-03-05T10:00:00',N'Low'),
(6,1035,8,6,N'Cargo securing observation',N'Lashing on a heavy offshore-equipment skid was slack at Sokhna; stevedores re-secured the load and the supervisor signed the revised lift plan.',N'2025-03-20T11:00:00',N'Medium'),
(7,1032,2,7,N'Crane equipment fault',N'The Damietta quay crane showed an abnormal brake response during the hoist; operations stopped and the crane was isolated for engineering inspection.',N'2025-04-05T12:00:00',N'High'),
(8,1031,1,8,N'Quay-side safety observation',N'A worker entered the active-lift exclusion zone on Alexandria quay; the lift stopped and the safety supervisor cleared the area before work resumed.',N'2025-04-20T13:00:00',N'Critical'),
(9,1031,1,9,N'Berth fender inspection',N'Routine fender checks at Alexandria found a loose keeper plate; the maintenance crew secured it and recorded a follow-up inspection for the next call.',N'2025-05-05T14:00:00',N'Low'),
(10,1032,2,10,N'Customs documentation hold',N'Customs held the reefer shipment at Damietta after the invoice omitted the country-of-origin certificate; the agent requested the missing document.',N'2025-05-20T10:00:00',N'Medium'),
(11,1033,6,11,N'Cargo package seal discrepancy',N'A tamper-evident seal on a towing-equipment case at Port Said differed from the shipping record; customs and the consignee were called to witness opening.',N'2025-06-05T11:00:00',N'High'),
(12,1031,1,12,N'Bunkering hose inspection',N'The bunker-hose coupling failed its pre-transfer pressure test at Alexandria; fueling was prohibited until the assembly could be replaced and retested.',N'2025-06-20T12:00:00',N'Critical'),
(13,1033,6,13,N'Weather-related berth delay',N'Reduced visibility delayed the Port Said berth approach; the pilot held the vessel outside the channel until visibility recovered above the safe limit.',N'2025-07-05T13:00:00',N'Low'),
(14,1035,8,14,N'Cargo securing observation',N'An offshore-spares skid shifted against its lashings at Sokhna; cargo work paused while the crew fitted additional chains and rechecked the securing plan.',N'2025-07-20T14:00:00',N'Medium'),
(15,1032,2,15,N'Crane equipment fault',N'The Damietta quay crane''s upper-limit switch failed during a Ro-Ro equipment lift; the crane stopped and maintenance began a control-circuit check.',N'2025-08-05T10:00:00',N'High'),
(16,1031,1,16,N'Quay-side safety observation',N'A forklift crossed beneath a suspended load on Alexandria quay; the supervisor stopped cargo handling and initiated a safety stand-down.',N'2025-08-20T11:00:00',N'Critical'),
(17,1031,1,17,N'Berth fender inspection',N'A post-call inspection at Alexandria found the replacement fender panel seated within limits; the berth condition was logged for routine monitoring.',N'2025-09-05T12:00:00',N'Low'),
(18,1032,2,18,N'Customs documentation hold',N'The grain customs declaration at Damietta listed a gross weight that differed from the scale ticket; the broker submitted corrected paperwork for release.',N'2025-09-20T13:00:00',N'Medium'),
(19,1033,6,19,N'Container seal discrepancy',N'A container seal at Port Said was unreadable after handling; the unit was placed in the inspection area pending a joint customs check.',N'2025-10-05T14:00:00',N'High'),
(20,1031,1,20,N'Bunkering hose inspection',N'The bunker hose at Alexandria showed blistering near the manifold during inspection; transfer halted and the port authority required replacement before use.',N'2025-10-20T10:00:00',N'Critical'),
(21,1033,6,21,N'Weather-related berth delay',N'A short squall delayed the Port Said pilot boarding; the vessel remained at anchorage until wind and visibility returned to operating limits.',N'2026-01-05T11:00:00',N'Low'),
(22,1035,8,22,N'Cargo securing observation',N'A cutter-head spare on the Sokhna load had a loose restraint; lifting was suspended while the crew fitted a second lashing and completed a recheck.',N'2026-01-20T12:00:00',N'Medium'),
(23,1032,2,23,N'Crane equipment fault',N'The Damietta quay crane developed a hoist-motor fault while lifting harbor equipment; the load was landed safely and the crane was tagged out.',N'2026-02-05T13:00:00',N'High'),
(24,1031,1,24,N'Quay-side safety observation',N'A stevedore stepped beneath a suspended tug component at Alexandria; the lift stopped immediately and the terminal began a critical-safety review.',N'2026-02-20T14:00:00',N'Critical'),
(25,1031,1,25,N'Berth fender inspection',N'A routine fender survey in Alexandria confirmed the panel remained secure after the tanker call; readings were recorded and no berth restriction was needed.',N'2026-03-05T10:00:00',N'Low'),
(26,1032,2,26,N'Customs documentation hold',N'Customs paused the towing-equipment release at Damietta because the serial list differed from the packing schedule; the shipper provided a corrected list.',N'2026-03-20T11:00:00',N'Medium'),
(27,1033,6,27,N'Container seal discrepancy',N'A container at Port Said showed a cut seal tag and an unexplained number mismatch; customs secured the unit for joint inspection before discharge.',N'2026-04-05T12:00:00',N'High'),
(28,1031,1,28,N'Bunkering hose inspection',N'The bunker-hose emergency shutoff did not close on the first test at Alexandria; operations remained suspended pending repair and an independent retest.',N'2026-04-20T13:00:00',N'Critical'),
(29,1033,6,29,N'Weather-related berth delay',N'A Port Said berth window moved after a wind warning; the agent updated the arrival estimate and the vessel held position until clearance.',N'2026-05-05T14:00:00',N'Low'),
(30,1035,8,30,N'Cargo securing observation',N'The cargo team found a loose lashing on a dredger spare at Sokhna; the lift was held while the load was re-secured and independently checked.',N'2026-05-20T10:00:00',N'Medium')
SET IDENTITY_INSERT dbo.PORT_INCIDENT OFF
SET IDENTITY_INSERT dbo.CREW_MEMBER ON
INSERT dbo.CREW_MEMBER (CrewID, RegisteredByManagerID, FullName, Rank, Phone, Salary, HireDate, Status, RegisteredOn) VALUES
(1,1036,N'Mohamed Ahmed Abdel Salam',N'Master',N'+20100100001',185000,N'2008-04-08T00:00:00',N'Active',N'2024-01-04T09:00:00'),
(2,1037,N'Mahmoud El-Sayed Hassan',N'Chief Engineer',N'+20100100002',158000,N'2009-07-15T00:00:00',N'Active',N'2024-02-07T09:00:00'),
(3,1038,N'Omar Khaled Mostafa',N'Chief Officer',N'+20100100003',118000,N'2010-10-22T00:00:00',N'Active',N'2024-03-10T09:00:00'),
(4,1039,N'Ahmed Nabil Abdel Rahman',N'Second Engineer',N'+20100100004',112000,N'2011-01-02T00:00:00',N'Active',N'2024-04-13T09:00:00'),
(5,1040,N'Karim Mahmoud Adel',N'Able Seafarer',N'+20100100005',52000,N'2012-04-09T00:00:00',N'Active',N'2024-05-16T09:00:00'),
(6,1036,N'Youssef Ibrahim Mansour',N'Oiler',N'+20100100006',47000,N'2013-07-16T00:00:00',N'Active',N'2024-06-19T09:00:00'),
(7,1037,N'Hassan Fouad Salem',N'Electrician',N'+20100100007',75000,N'2014-10-23T00:00:00',N'Active',N'2024-07-22T09:00:00'),
(8,1038,N'Tarek Samir Abdullah',N'GMDSS Radio Officer',N'+20100100008',78000,N'2015-01-03T00:00:00',N'Active',N'2024-08-25T09:00:00'),
(9,1039,N'Mostafa Gamal El-Din',N'Master',N'+20100100009',185000,N'2016-04-10T00:00:00',N'Active',N'2024-09-01T09:00:00'),
(10,1040,N'Sherif Mamdouh Hanna',N'Chief Engineer',N'+20100100010',158000,N'2017-07-17T00:00:00',N'Active',N'2024-10-04T09:00:00'),
(11,1036,N'Mina Adel George',N'Chief Officer',N'+20100100011',118000,N'2018-10-24T00:00:00',N'Active',N'2024-11-07T09:00:00'),
(12,1037,N'Ibrahim Sabry Tawfik',N'Second Officer',N'+20100100012',82000,N'2019-01-04T00:00:00',N'Active',N'2024-12-10T09:00:00'),
(13,1038,N'Yasser Abdel Hamid',N'Bosun',N'+20100100013',64000,N'2020-04-11T00:00:00',N'Active',N'2024-01-13T09:00:00'),
(14,1039,N'Bassem Nasser Fawzy',N'Oiler',N'+20100100014',47000,N'2021-07-18T00:00:00',N'Active',N'2024-02-16T09:00:00'),
(15,1040,N'Khaled Zaki Ibrahim',N'Electrician',N'+20100100015',75000,N'2022-10-25T00:00:00',N'Active',N'2024-03-19T09:00:00'),
(16,1036,N'Peter Hanna Michael',N'Able Seafarer',N'+20100100016',52000,N'2008-01-05T00:00:00',N'Active',N'2024-04-22T09:00:00'),
(17,1037,N'Sami Abdel Nour',N'Chief Engineer',N'+20100100017',158000,N'2009-04-12T00:00:00',N'Active',N'2024-05-25T09:00:00'),
(18,1038,N'Fady Aziz Girgis',N'Chief Officer',N'+20100100018',118000,N'2010-07-19T00:00:00',N'Active',N'2024-06-01T09:00:00'),
(19,1039,N'Maher Amin Youssef',N'Second Engineer',N'+20100100019',112000,N'2011-10-26T00:00:00',N'Active',N'2024-07-04T09:00:00'),
(20,1040,N'Nabil Tawfik El-Sayed',N'Deck Cadet',N'+20100100020',32000,N'2012-01-06T00:00:00',N'Active',N'2024-08-07T09:00:00'),
(21,1036,N'Hany Kamal Rizk',N'Master',N'+20100100021',185000,N'2013-04-13T00:00:00',N'Active',N'2024-09-10T09:00:00'),
(22,1037,N'Rami Fouad Gaber',N'GMDSS Radio Officer',N'+20100100022',78000,N'2014-07-20T00:00:00',N'Active',N'2024-10-13T09:00:00'),
(23,1038,N'Essam Waheed Mahmoud',N'Chief Cook',N'+20100100023',54000,N'2015-10-27T00:00:00',N'Active',N'2024-11-16T09:00:00'),
(24,1039,N'Nader Salem Anwar',N'Motorman',N'+20100100024',50000,N'2016-01-07T00:00:00',N'Active',N'2024-12-19T09:00:00'),
(25,1040,N'Walid Fathy Mansour',N'Able Seafarer',N'+20100100025',52000,N'2017-04-14T00:00:00',N'Active',N'2024-01-22T09:00:00'),
(26,1036,N'George Halim Farid',N'Second Engineer',N'+20100100026',112000,N'2018-07-21T00:00:00',N'Active',N'2024-02-25T09:00:00'),
(27,1037,N'Hazem Abdel Aziz',N'Electrician',N'+20100100027',75000,N'2019-10-01T00:00:00',N'Active',N'2024-03-01T09:00:00'),
(28,1038,N'Raed Mahmoud Ibrahim',N'Bosun',N'+20100100028',64000,N'2020-01-08T00:00:00',N'Active',N'2024-04-04T09:00:00'),
(29,1039,N'Saeed Abdullah Hassan',N'Chief Officer',N'+20100100029',118000,N'2021-04-15T00:00:00',N'Active',N'2024-05-07T09:00:00'),
(30,1040,N'Ashraf Mohamed Ali',N'Oiler',N'+20100100030',47000,N'2022-07-22T00:00:00',N'Active',N'2024-06-10T09:00:00'),
(31,1036,N'Marwan Hamdy Hassan',N'Master',N'+20100100031',185000,N'2008-10-02T00:00:00',N'Active',N'2024-07-13T09:00:00'),
(32,1037,N'Shady Nabil Kamal',N'Chief Engineer',N'+20100100032',158000,N'2009-01-09T00:00:00',N'Active',N'2024-08-16T09:00:00'),
(33,1038,N'Ali Samir Fouad',N'Second Officer',N'+20100100033',82000,N'2010-04-16T00:00:00',N'Active',N'2024-09-19T09:00:00'),
(34,1039,N'Emad Sobhy Murad',N'Able Seafarer',N'+20100100034',52000,N'2011-07-23T00:00:00',N'Active',N'2024-10-22T09:00:00'),
(35,1040,N'Ahmed Talaat Eissa',N'Chief Cook',N'+20100100035',54000,N'2012-10-03T00:00:00',N'OnLeave',N'2024-11-25T09:00:00'),
(36,1036,N'Mahmoud Kamal Morsi',N'Electrician',N'+20100100036',75000,N'2013-01-10T00:00:00',N'OnLeave',N'2024-12-01T09:00:00'),
(37,1037,N'Hossam Adel Naguib',N'Motorman',N'+20100100037',50000,N'2014-04-17T00:00:00',N'OnLeave',N'2024-01-04T09:00:00'),
(38,1038,N'Hanna Fayez Boutros',N'Bosun',N'+20100100038',64000,N'2015-07-24T00:00:00',N'OnLeave',N'2024-02-07T09:00:00'),
(39,1039,N'Islam Ragab Saeed',N'Deck Cadet',N'+20100100039',32000,N'2016-10-04T00:00:00',N'Retired',N'2024-03-10T09:00:00'),
(40,1040,N'Tarek Helmy Abdel Aziz',N'Chief Officer',N'+20100100040',118000,N'2017-01-11T00:00:00',N'Retired',N'2024-04-13T09:00:00')
SET IDENTITY_INSERT dbo.CREW_MEMBER OFF
SET IDENTITY_INSERT dbo.CERTIFICATION ON
INSERT dbo.CERTIFICATION (CertificationID, CrewID, CertificationName, IssueDate, ExpiryDate) VALUES
(1,1,N'Master Certificate',N'2022-01-03T00:00:00',N'2026-12-31T00:00:00'),
(2,2,N'Chief Engineer Certificate',N'2023-02-05T00:00:00',N'2026-12-31T00:00:00'),
(3,3,N'STCW Basic Safety Training',N'2024-03-07T00:00:00',N'2026-12-31T00:00:00'),
(4,4,N'ECDIS Training Certificate',N'2022-04-09T00:00:00',N'2026-12-31T00:00:00'),
(5,5,N'GMDSS Operator Certificate',N'2023-05-11T00:00:00',N'2026-12-31T00:00:00'),
(6,6,N'Tanker Familiarization Training',N'2024-06-13T00:00:00',N'2026-12-31T00:00:00'),
(7,7,N'Medical Fitness Certificate',N'2022-07-15T00:00:00',N'2026-12-31T00:00:00'),
(8,8,N'STCW Basic Safety Training',N'2023-08-17T00:00:00',N'2026-12-31T00:00:00'),
(9,9,N'Master Certificate',N'2024-09-19T00:00:00',N'2027-12-31T00:00:00'),
(10,10,N'Chief Engineer Certificate',N'2022-10-21T00:00:00',N'2027-12-31T00:00:00'),
(11,11,N'ECDIS Training Certificate',N'2023-11-23T00:00:00',N'2027-12-31T00:00:00'),
(12,12,N'STCW Basic Safety Training',N'2024-12-25T00:00:00',N'2027-12-31T00:00:00'),
(13,13,N'GMDSS Operator Certificate',N'2022-01-27T00:00:00',N'2027-12-31T00:00:00'),
(14,14,N'Tanker Familiarization Training',N'2023-02-02T00:00:00',N'2027-12-31T00:00:00'),
(15,15,N'Medical Fitness Certificate',N'2024-03-04T00:00:00',N'2027-12-31T00:00:00'),
(16,16,N'STCW Basic Safety Training',N'2022-04-06T00:00:00',N'2027-12-31T00:00:00'),
(17,17,N'Chief Engineer Certificate',N'2023-05-08T00:00:00',N'2027-12-31T00:00:00'),
(18,18,N'Master Certificate',N'2024-06-10T00:00:00',N'2027-12-31T00:00:00'),
(19,19,N'STCW Basic Safety Training',N'2022-07-12T00:00:00',N'2027-12-31T00:00:00'),
(20,20,N'ECDIS Training Certificate',N'2023-08-14T00:00:00',N'2027-12-31T00:00:00'),
(21,21,N'Master Certificate',N'2024-09-16T00:00:00',N'2027-12-31T00:00:00'),
(22,22,N'GMDSS Operator Certificate',N'2022-10-18T00:00:00',N'2027-12-31T00:00:00'),
(23,23,N'Medical Fitness Certificate',N'2023-11-20T00:00:00',N'2027-12-31T00:00:00'),
(24,24,N'Chief Engineer Certificate',N'2024-12-22T00:00:00',N'2027-12-31T00:00:00'),
(25,25,N'STCW Basic Safety Training',N'2022-01-24T00:00:00',N'2027-12-31T00:00:00'),
(26,26,N'Tanker Familiarization Training',N'2023-02-26T00:00:00',N'2027-12-31T00:00:00'),
(27,27,N'ECDIS Training Certificate',N'2024-03-01T00:00:00',N'2027-12-31T00:00:00'),
(28,28,N'GMDSS Operator Certificate',N'2022-04-03T00:00:00',N'2027-12-31T00:00:00'),
(29,29,N'Master Certificate',N'2023-05-05T00:00:00',N'2027-12-31T00:00:00'),
(30,30,N'Chief Engineer Certificate',N'2024-06-07T00:00:00',N'2027-12-31T00:00:00'),
(31,31,N'STCW Basic Safety Training',N'2022-07-09T00:00:00',N'2027-12-31T00:00:00'),
(32,32,N'Medical Fitness Certificate',N'2023-08-11T00:00:00',N'2027-12-31T00:00:00'),
(33,33,N'ECDIS Training Certificate',N'2024-09-13T00:00:00',N'2027-12-31T00:00:00'),
(34,34,N'Tanker Familiarization Training',N'2022-10-15T00:00:00',N'2027-12-31T00:00:00'),
(35,35,N'STCW Basic Safety Training',N'2023-11-17T00:00:00',N'2024-12-31T00:00:00'),
(36,36,N'GMDSS Operator Certificate',N'2024-12-19T00:00:00',N'2025-01-20T00:00:00'),
(37,37,N'Medical Fitness Certificate',N'2022-01-21T00:00:00',N'2025-02-09T00:00:00'),
(38,38,N'STCW Basic Safety Training',N'2023-02-23T00:00:00',N'2025-03-01T00:00:00'),
(39,39,N'Chief Engineer Certificate',N'2024-03-25T00:00:00',N'2025-03-21T00:00:00'),
(40,40,N'Master Certificate',N'2022-04-27T00:00:00',N'2025-04-10T00:00:00')
SET IDENTITY_INSERT dbo.CERTIFICATION OFF
INSERT dbo.VOYAGE_ASSIGNMENT (CrewID, VoyageID, Role, AssignedOn, HoursWorked) VALUES
(1,1,N'Master',N'2024-12-06T08:00:00',99),
(2,2,N'Chief Engineer',N'2024-12-21T08:00:00',198),
(3,3,N'Chief Officer',N'2025-01-06T08:00:00',129),
(4,4,N'Second Engineer',N'2025-01-21T08:00:00',92),
(5,5,N'Able Seafarer',N'2025-02-03T08:00:00',95),
(6,6,N'Oiler',N'2025-02-18T08:00:00',98),
(7,7,N'Electrician',N'2025-03-06T08:00:00',109),
(8,8,N'GMDSS Radio Officer',N'2025-03-21T08:00:00',104),
(9,9,N'Master',N'2025-04-05T08:00:00',123),
(10,10,N'Chief Engineer',N'2025-04-20T08:00:00',222),
(11,11,N'Chief Officer',N'2025-05-06T08:00:00',120),
(12,12,N'Second Officer',N'2025-05-21T08:00:00',83),
(13,13,N'Bosun',N'2025-06-05T08:00:00',86),
(14,14,N'Oiler',N'2025-06-20T08:00:00',89),
(15,15,N'Electrician',N'2025-07-06T08:00:00',100),
(16,16,N'Able Seafarer',N'2025-07-21T08:00:00',95),
(17,17,N'Chief Engineer',N'2025-08-06T08:00:00',114),
(18,18,N'Chief Officer',N'2025-08-21T08:00:00',213),
(19,19,N'Second Engineer',N'2025-09-05T08:00:00',144),
(20,20,N'Deck Cadet',N'2025-09-20T08:00:00',107),
(21,21,N'Master',N'2025-12-06T08:00:00',110),
(22,22,N'GMDSS Radio Officer',N'2025-12-21T08:00:00',80),
(23,23,N'Chief Cook',N'2026-01-06T08:00:00',91),
(24,24,N'Motorman',N'2026-01-21T08:00:00',86),
(25,25,N'Able Seafarer',N'2026-02-03T08:00:00',105),
(26,26,N'Second Engineer',N'2026-02-18T08:00:00',204),
(27,27,N'Electrician',N'2026-03-06T08:00:00',135),
(28,28,N'Bosun',N'2026-03-21T08:00:00',98),
(29,29,N'Chief Officer',N'2026-04-05T08:00:00',101),
(30,30,N'Oiler',N'2026-04-20T08:00:00',104),
(33,31,N'Second Officer',N'2026-05-06T08:00:00',88),
(34,32,N'Able Seafarer',N'2026-05-21T08:00:00',83),
(31,39,N'Master',N'2026-11-20T08:00:00',0),
(32,40,N'Chief Engineer',N'2026-11-27T08:00:00',0)
IF (SELECT COUNT(*) FROM dbo.VESSEL) < 30 OR (SELECT COUNT(*) FROM dbo.VOYAGE) < 30 OR (SELECT COUNT(*) FROM dbo.BOOKING) < 30 OR (SELECT COUNT(*) FROM dbo.SHIPMENT) < 30 OR (SELECT COUNT(*) FROM dbo.INVOICE) < 30 OR (SELECT COUNT(*) FROM dbo.CONTAINER) < 30 OR (SELECT COUNT(*) FROM dbo.CREW_MEMBER) < 30 OR (SELECT COUNT(*) FROM dbo.CERTIFICATION) < 30 OR (SELECT COUNT(*) FROM dbo.VOYAGE_ASSIGNMENT) < 30 OR (SELECT COUNT(*) FROM dbo.CARGO_CLAIM) < 30 OR (SELECT COUNT(*) FROM dbo.PORT_INCIDENT) < 30
BEGIN
    ;THROW 51003, 'The sample dataset does not meet the minimum operational row counts.', 1;
END
IF EXISTS (SELECT 1 FROM dbo.VOYAGE a INNER JOIN dbo.VOYAGE b ON b.VesselID = a.VesselID AND b.VoyageID > a.VoyageID WHERE a.Status <> 'Cancelled' AND b.Status <> 'Cancelled' AND a.DepartureDate < b.ArrivalDate AND a.ArrivalDate > b.DepartureDate)
BEGIN
    ;THROW 51004, 'The sample dataset contains overlapping voyages for one vessel.', 1;
END
IF EXISTS (SELECT booking.VoyageID FROM dbo.BOOKING booking INNER JOIN dbo.SHIPMENT shipment ON shipment.BookingID = booking.BookingID INNER JOIN dbo.VOYAGE voyage ON voyage.VoyageID = booking.VoyageID INNER JOIN dbo.VESSEL vessel ON vessel.VesselID = voyage.VesselID WHERE booking.Status <> 'Cancelled' GROUP BY booking.VoyageID, vessel.CapacityWeight, vessel.CapacityVolume HAVING SUM(shipment.Weight) > vessel.CapacityWeight OR SUM(shipment.Volume) > vessel.CapacityVolume)
BEGIN
    ;THROW 51005, 'Sample cargo exceeds its assigned vessel capacity.', 1;
END
IF EXISTS (SELECT 1 FROM dbo.VOYAGE_ASSIGNMENT assignment INNER JOIN dbo.VOYAGE voyage ON voyage.VoyageID = assignment.VoyageID WHERE NOT EXISTS (SELECT 1 FROM dbo.CERTIFICATION certification WHERE certification.CrewID = assignment.CrewID AND certification.IssueDate <= voyage.DepartureDate AND certification.ExpiryDate >= voyage.DepartureDate))
BEGIN
    ;THROW 51006, 'A sample crew member has no certification valid on the assigned voyage departure.', 1;
END
IF EXISTS (SELECT 1 FROM dbo.VOYAGE_ASSIGNMENT currentAssignment INNER JOIN dbo.VOYAGE currentVoyage ON currentVoyage.VoyageID = currentAssignment.VoyageID INNER JOIN dbo.VOYAGE_ASSIGNMENT otherAssignment ON otherAssignment.CrewID = currentAssignment.CrewID AND otherAssignment.VoyageID <> currentAssignment.VoyageID INNER JOIN dbo.VOYAGE otherVoyage ON otherVoyage.VoyageID = otherAssignment.VoyageID WHERE currentVoyage.Status <> 'Cancelled' AND otherVoyage.Status <> 'Cancelled' AND currentVoyage.DepartureDate < otherVoyage.ArrivalDate AND currentVoyage.ArrivalDate > otherVoyage.DepartureDate)
BEGIN
    ;THROW 51007, 'The sample dataset contains overlapping crew assignments.', 1;
END
IF EXISTS (SELECT 1 FROM dbo.BOOKING booking LEFT JOIN dbo.INVOICE invoice ON invoice.BookingID = booking.BookingID WHERE invoice.InvoiceID IS NULL) OR EXISTS (SELECT 1 FROM dbo.INVOICE invoice GROUP BY invoice.BookingID HAVING COUNT(*) <> 1)
BEGIN
    ;THROW 51008, 'Every sample booking must have exactly one invoice.', 1;
END
COMMIT TRANSACTION
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH
GO
