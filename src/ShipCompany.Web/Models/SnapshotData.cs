namespace ShipCompany.Web.Models;

public static class SnapshotData
{
    public static readonly (string Name, string Imo, string VesselClass, int CapacityTons, int Year, string Status)[] Vessels =
    {
        ("MV Northern Star", "IMO 9078237", "Container Ship", 42500, 2008, "Active"),
        ("MV Cedar Point", "IMO 9078374", "General Cargo", 18200, 2001, "Active"),
        ("MV Harbor Light", "IMO 9078511", "Container Ship", 38750, 2002, "Active"),
        ("MV Delta Queen", "IMO 9078648", "Bulk Carrier", 51300, 2003, "Active"),
        ("MV Red Sea Pioneer", "IMO 9078785", "Tanker", 47800, 2004, "Active"),
        ("MV Nile Breeze", "IMO 9078922", "General Cargo", 16400, 2001, "Active"),
        ("MV Suez Mariner", "IMO 9079059", "Container Ship", 44200, 2002, "Active"),
        ("MV Aegean Spirit", "IMO 9079196", "Ro-Ro", 21600, 2007, "Active"),
        ("MV Baltic Crown", "IMO 9079333", "Bulk Carrier", 55900, 2009, "Active"),
        ("MV Pacific Dawn", "IMO 9079470", "Container Ship", 49300, 2010, "UnderMaintenance"),
        ("MV Coral Bridge", "IMO 9079607", "Reefer Vessel", 12750, 2006, "Active"),
        ("MV Atlas Carrier", "IMO 9079744", "Tanker", 53400, 2011, "Active"),
        ("MV Orion Falcon", "IMO 9079881", "Container Ship", 40100, 2008, "Active"),
        ("MV Stella Voyager", "IMO 9080018", "Ro-Ro", 23800, 2012, "UnderMaintenance"),
        ("MV Kestrel Bay", "IMO 9080155", "General Cargo", 14900, 2013, "Retired"),
        ("MV Delta Feeder", "IMO 9080292", "Container Ship", 2500, 2001, "Active")
    };

    public static readonly (string Route, string Vessel, string Departure, string Arrival, string Status)[] Voyages =
    {
        ("Gulf Singapore Line", "MV Northern Star", "08 Dec 2026", "23 Dec 2026", "InTransit"),
        ("Levant Feeder", "MV Cedar Point", "10 Dec 2026", "25 Dec 2026", "InTransit"),
        ("North Africa Bridge", "MV Harbor Light", "12 Dec 2026", "26 Dec 2026", "InTransit"),
        ("Suez Canal Transit", "MV Delta Queen", "08 Dec 2026", "24 Dec 2026", "InTransit"),
        ("Singapore Straits", "MV Suez Mariner", "22 Dec 2026", "28 Dec 2026", "Scheduled"),
        ("Northern Europe Express", "MV Aegean Spirit", "22 Dec 2026", "29 Dec 2026", "Scheduled"),
        ("Eastern Mediterranean Loop", "MV Baltic Crown", "23 Dec 2026", "29 Dec 2026", "Scheduled"),
        ("Northern Europe Express", "MV Northern Star", "13 Feb 2025", "26 Feb 2025", "Completed")
    };

    public static readonly (string Code, string Customer, int Amount, string DueDate, string Status)[] Invoices =
    {
        ("INV-2025-0001", "Nile Delta Trading", 50600, "15 Oct 2025", "FullyPaid"),
        ("INV-2025-0002", "Port Said Electronics", 43680, "05 Jul 2025", "FullyPaid"),
        ("INV-2025-0003", "Zagazig Poultry", 37050, "06 Aug 2025", "FullyPaid"),
        ("INV-2026-0004", "Maadi Imports", 24845, "17 Jul 2026", "FullyPaid"),
        ("INV-2026-0005", "Anubis Minerals", 56335, "19 Jul 2026", "PartiallyPaid"),
        ("INV-2025-0006", "Bastet Leather", 31572, "25 Jul 2025", "Unpaid"),
        ("INV-2025-0007", "Delta Agro Export", 24106, "22 May 2025", "PartiallyPaid"),
        ("INV-2026-0008", "Memphis Metals", 5959, "06 Jul 2026", "FullyPaid")
    };

    public static readonly (string Code, string ClaimType, string Filed, string Status, int Amount)[] Claims =
    {
        ("CLM-2026-0001", "Water damage to packaging", "17 Aug 2026", "Submitted", 500),
        ("CLM-2026-0002", "Shortage on delivery", "24 Aug 2026", "Submitted", 1483),
        ("CLM-2025-0003", "Crushed cartons on arrival", "08 Dec 2025", "Submitted", 2466),
        ("CLM-2025-0007", "Missing seals on containers", "24 Dec 2025", "UnderReview", 6398),
        ("CLM-2025-0012", "Temperature excursion in transit", "16 Aug 2025", "Approved", 11313),
        ("CLM-2026-0017", "Water damage to packaging", "11 Aug 2026", "Rejected", 16228)
    };

    public static readonly (string Vessel, string Work, int Cost, string Status)[] Maintenance =
    {
        ("MV Northern Star", "Main engine overhaul", 2500, "Completed"),
        ("MV Nile Breeze", "Hull cleaning and painting", 6731, "Completed"),
        ("MV Coral Bridge", "Generator servicing", 10962, "Completed"),
        ("MV Delta Feeder", "Fire safety system check", 15193, "Completed"),
        ("MV Red Sea Pioneer", "Dry docking works", 19424, "Completed")
    };

    public static readonly (string Code, string Port, string Date, string Type, string Severity)[] Incidents =
    {
        ("INC-2025-0001", "Alexandria", "28 Apr 2025", "Mechanical", "Low"),
        ("INC-2025-0002", "Suez", "09 May 2025", "Mechanical", "Low"),
        ("INC-2025-0003", "Singapore", "25 Feb 2025", "Mechanical", "Low"),
        ("INC-2025-0004", "Rotterdam", "15 Aug 2025", "Mechanical", "Low")
    };

    public static readonly (string Name, string Rank, string Status)[] Crew =
    {
        ("Mohamed Hassan", "Captain", "Active"),
        ("Ahmed Mostafa", "Chief Officer", "Active"),
        ("Sara Ibrahim", "Second Officer", "Active"),
        ("Mona Adel", "Bosun", "Active"),
        ("Khaled Farouk", "Able Seaman", "Active")
    };

    public const int VesselCount = 16;
    public const int VesselsActive = 13;
    public const int VesselsUnderMaintenance = 2;
    public const int VesselsRetired = 1;
    public const int VoyagesTotal = 60;
    public const int VoyagesInTransit = 6;
    public const int VoyagesScheduled = 7;
    public const int BookingsTotal = 50;
    public const int InvoicesTotal = 50;
    public const int InvoicesAwaitingSettlement = 30;
    public const int OpenReceivables = 2890177;
    public const int GrossRevenue = 5950913;
    public const int QuarterRevenue = 144494;
    public const int ClaimsUnderReview = 5;
    public const int MaintenanceSpend = 1032361;
    public const int MaintenanceOrders = 40;
    public const int PortIncidents = 20;
    public const int IncidentsHigh = 5;
    public const int IncidentsCritical = 3;
    public const int CertificatesTotal = 54;
    public const int CertificatesLapsed = 7;
    public const int CertificatesDueSoon = 47;
}
