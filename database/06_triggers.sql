USE [ShipCompany]
GO
CREATE OR ALTER TRIGGER dbo.TR_VOYAGE_NoOverlappingVesselTrips
ON dbo.VOYAGE
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS
    (
        SELECT 1
        FROM inserted currentVoyage
        INNER JOIN dbo.VOYAGE otherVoyage ON otherVoyage.VesselID = currentVoyage.VesselID
            AND otherVoyage.VoyageID <> currentVoyage.VoyageID
        WHERE currentVoyage.Status <> 'Cancelled'
          AND otherVoyage.Status <> 'Cancelled'
          AND currentVoyage.DepartureDate < otherVoyage.ArrivalDate
          AND currentVoyage.ArrivalDate > otherVoyage.DepartureDate
    )
    BEGIN
        THROW 51200, 'A vessel cannot be scheduled on overlapping voyages.', 1;
    END
    IF EXISTS
    (
        SELECT 1
        FROM inserted voyage
        INNER JOIN dbo.BOOKING booking ON booking.VoyageID = voyage.VoyageID AND booking.Status <> 'Cancelled'
        INNER JOIN dbo.SHIPMENT shipment ON shipment.BookingID = booking.BookingID
        INNER JOIN dbo.VESSEL vessel ON vessel.VesselID = voyage.VesselID
        GROUP BY voyage.VoyageID, vessel.CapacityWeight, vessel.CapacityVolume
        HAVING SUM(shipment.Weight) > vessel.CapacityWeight OR SUM(shipment.Volume) > vessel.CapacityVolume
    )
    BEGIN
        THROW 51201, 'Existing cargo exceeds the assigned vessel capacity.', 1;
    END
    IF EXISTS
    (
        SELECT 1
        FROM inserted voyage
        INNER JOIN dbo.PORT_AGENT agent ON agent.UserID = voyage.VerifiedByAgentID
        INNER JOIN dbo.ROUTE route ON route.RouteID = voyage.RouteID
        WHERE voyage.VerifiedByAgentID IS NOT NULL
          AND NOT (agent.PortID = route.OriginPortID OR agent.PortID = route.DestinationPortID
              OR EXISTS (SELECT 1 FROM dbo.ROUTE_STOP stop WHERE stop.RouteID = route.RouteID AND stop.PortID = agent.PortID))
    )
    BEGIN
        THROW 51202, 'A voyage can only be verified by an agent assigned to a port on its route.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER dbo.TR_VESSEL_PreventCapacityReduction
ON dbo.VESSEL
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(CapacityWeight) OR UPDATE(CapacityVolume)
    BEGIN
        IF EXISTS
        (
            SELECT voyage.VoyageID
            FROM inserted vessel
            INNER JOIN dbo.VOYAGE voyage ON voyage.VesselID = vessel.VesselID AND voyage.Status <> 'Cancelled'
            INNER JOIN dbo.BOOKING booking ON booking.VoyageID = voyage.VoyageID AND booking.Status <> 'Cancelled'
            INNER JOIN dbo.SHIPMENT shipment ON shipment.BookingID = booking.BookingID
            GROUP BY voyage.VoyageID, vessel.CapacityWeight, vessel.CapacityVolume
            HAVING SUM(shipment.Weight) > vessel.CapacityWeight OR SUM(shipment.Volume) > vessel.CapacityVolume
        )
        BEGIN
            THROW 51203, 'Vessel capacity cannot be reduced below booked cargo.', 1;
        END
    END
END
GO
CREATE OR ALTER TRIGGER dbo.TR_SHIPMENT_EnforceVoyageCapacity
ON dbo.SHIPMENT
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS
    (
        SELECT booking.VoyageID
        FROM (SELECT DISTINCT affectedBooking.VoyageID FROM inserted affected INNER JOIN dbo.BOOKING affectedBooking ON affectedBooking.BookingID = affected.BookingID) touched
        INNER JOIN dbo.BOOKING booking ON booking.VoyageID = touched.VoyageID AND booking.Status <> 'Cancelled'
        INNER JOIN dbo.SHIPMENT shipment ON shipment.BookingID = booking.BookingID
        INNER JOIN dbo.VOYAGE voyage ON voyage.VoyageID = booking.VoyageID
        INNER JOIN dbo.VESSEL vessel ON vessel.VesselID = voyage.VesselID
        GROUP BY booking.VoyageID, vessel.CapacityWeight, vessel.CapacityVolume
        HAVING SUM(shipment.Weight) > vessel.CapacityWeight OR SUM(shipment.Volume) > vessel.CapacityVolume
    )
    BEGIN
        THROW 51204, 'Cargo weight or volume exceeds the capacity of the voyage vessel.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER dbo.TR_BOOKING_EnforceVoyageCapacity
ON dbo.BOOKING
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS
    (
        SELECT booking.VoyageID
        FROM (SELECT DISTINCT VoyageID FROM inserted) touched
        INNER JOIN dbo.BOOKING booking ON booking.VoyageID = touched.VoyageID AND booking.Status <> 'Cancelled'
        INNER JOIN dbo.SHIPMENT shipment ON shipment.BookingID = booking.BookingID
        INNER JOIN dbo.VOYAGE voyage ON voyage.VoyageID = booking.VoyageID
        INNER JOIN dbo.VESSEL vessel ON vessel.VesselID = voyage.VesselID
        GROUP BY booking.VoyageID, vessel.CapacityWeight, vessel.CapacityVolume
        HAVING SUM(shipment.Weight) > vessel.CapacityWeight OR SUM(shipment.Volume) > vessel.CapacityVolume
    )
    BEGIN
        THROW 51215, 'Active bookings exceed the capacity of the assigned voyage vessel.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER dbo.TR_CERTIFICATION_EnforceAssignments
ON dbo.CERTIFICATION
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS
    (
        SELECT 1
        FROM
        (
            SELECT CrewID FROM inserted
            UNION
            SELECT CrewID FROM deleted
        ) affected
        INNER JOIN dbo.VOYAGE_ASSIGNMENT assignment ON assignment.CrewID = affected.CrewID
        INNER JOIN dbo.VOYAGE voyage ON voyage.VoyageID = assignment.VoyageID
        WHERE NOT EXISTS
        (
            SELECT 1 FROM dbo.CERTIFICATION certification
            WHERE certification.CrewID = assignment.CrewID
              AND certification.IssueDate <= voyage.DepartureDate
              AND certification.ExpiryDate >= voyage.DepartureDate
        )
    )
    BEGIN
        THROW 51216, 'A certification change would invalidate an existing crew assignment.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER dbo.TR_CREW_MEMBER_EnforceActiveAssignments
ON dbo.CREW_MEMBER
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS
    (
        SELECT 1
        FROM inserted crew
        INNER JOIN dbo.VOYAGE_ASSIGNMENT assignment ON assignment.CrewID = crew.CrewID
        INNER JOIN dbo.VOYAGE voyage ON voyage.VoyageID = assignment.VoyageID
        WHERE crew.Status <> 'Active' AND voyage.Status <> 'Cancelled' AND voyage.DepartureDate > SYSUTCDATETIME()
    )
    BEGIN
        THROW 51217, 'Only active crew members can hold an upcoming voyage assignment.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER dbo.TR_SHIPMENT_EnforcePortAgentScope
ON dbo.SHIPMENT
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS
    (
        SELECT 1
        FROM inserted shipment
        INNER JOIN dbo.PORT_AGENT agent ON agent.UserID = shipment.HandledByAgentID
        INNER JOIN dbo.BOOKING booking ON booking.BookingID = shipment.BookingID
        INNER JOIN dbo.VOYAGE voyage ON voyage.VoyageID = booking.VoyageID
        INNER JOIN dbo.ROUTE route ON route.RouteID = voyage.RouteID
        WHERE shipment.HandledByAgentID IS NOT NULL
          AND NOT (agent.PortID = route.OriginPortID OR agent.PortID = route.DestinationPortID
              OR EXISTS (SELECT 1 FROM dbo.ROUTE_STOP stop WHERE stop.RouteID = route.RouteID AND stop.PortID = agent.PortID))
    )
    BEGIN
        THROW 51205, 'A port agent can handle only shipments on a route that includes the assigned port.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER dbo.TR_PORT_INCIDENT_EnforcePortScope
ON dbo.PORT_INCIDENT
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS
    (
        SELECT 1
        FROM inserted incident
        INNER JOIN dbo.PORT_AGENT agent ON agent.UserID = incident.ReportedByAgentID
        WHERE incident.PortID <> agent.PortID
    )
    BEGIN
        THROW 51206, 'A port agent can report incidents only at the assigned port.', 1;
    END
    IF EXISTS
    (
        SELECT 1
        FROM inserted incident
        INNER JOIN dbo.SHIPMENT shipment ON shipment.ShipmentID = incident.ShipmentID
        INNER JOIN dbo.BOOKING booking ON booking.BookingID = shipment.BookingID
        INNER JOIN dbo.VOYAGE voyage ON voyage.VoyageID = booking.VoyageID
        INNER JOIN dbo.ROUTE route ON route.RouteID = voyage.RouteID
        WHERE incident.ShipmentID IS NOT NULL
          AND NOT (incident.PortID = route.OriginPortID OR incident.PortID = route.DestinationPortID
              OR EXISTS (SELECT 1 FROM dbo.ROUTE_STOP stop WHERE stop.RouteID = route.RouteID AND stop.PortID = incident.PortID))
    )
    BEGIN
        THROW 51207, 'A port incident can be linked only to a shipment using that port.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER dbo.TR_CARGO_CLAIM_EnforceShipmentOwnership
ON dbo.CARGO_CLAIM
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS
    (
        SELECT 1
        FROM inserted claim
        INNER JOIN dbo.SHIPMENT shipment ON shipment.ShipmentID = claim.ShipmentID
        INNER JOIN dbo.BOOKING booking ON booking.BookingID = shipment.BookingID
        WHERE claim.CustomerID <> booking.CustomerID
    )
    BEGIN
        THROW 51208, 'A customer can file a claim only for their own shipment.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER dbo.TR_VOYAGE_ASSIGNMENT_EnforceCertificationAndOverlap
ON dbo.VOYAGE_ASSIGNMENT
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS
    (
        SELECT 1
        FROM inserted assignment
        INNER JOIN dbo.VOYAGE voyage ON voyage.VoyageID = assignment.VoyageID
        WHERE NOT EXISTS
        (
            SELECT 1 FROM dbo.CERTIFICATION certification
            WHERE certification.CrewID = assignment.CrewID
              AND certification.IssueDate <= voyage.DepartureDate
              AND certification.ExpiryDate >= voyage.DepartureDate
        )
    )
    BEGIN
        THROW 51209, 'Crew assignment requires a certification valid on the voyage departure date.', 1;
    END
    IF EXISTS
    (
        SELECT 1
        FROM inserted assignment
        INNER JOIN dbo.CREW_MEMBER crew ON crew.CrewID = assignment.CrewID
        INNER JOIN dbo.VOYAGE voyage ON voyage.VoyageID = assignment.VoyageID
        WHERE crew.Status <> 'Active' AND voyage.Status <> 'Cancelled' AND voyage.DepartureDate > SYSUTCDATETIME()
    )
    BEGIN
        THROW 51218, 'Only active crew members can be assigned to upcoming voyages.', 1;
    END
    IF EXISTS
    (
        SELECT 1
        FROM inserted currentAssignment
        INNER JOIN dbo.VOYAGE currentVoyage ON currentVoyage.VoyageID = currentAssignment.VoyageID
        INNER JOIN dbo.VOYAGE_ASSIGNMENT otherAssignment ON otherAssignment.CrewID = currentAssignment.CrewID
            AND otherAssignment.VoyageID <> currentAssignment.VoyageID
        INNER JOIN dbo.VOYAGE otherVoyage ON otherVoyage.VoyageID = otherAssignment.VoyageID
        WHERE currentVoyage.Status <> 'Cancelled'
          AND otherVoyage.Status <> 'Cancelled'
          AND currentVoyage.DepartureDate < otherVoyage.ArrivalDate
          AND currentVoyage.ArrivalDate > otherVoyage.DepartureDate
    )
    BEGIN
        THROW 51210, 'A crew member cannot be assigned to overlapping voyages.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER dbo.TR_ADMIN_EnforceDisjointUserRole
ON dbo.ADMIN
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted roleRow INNER JOIN dbo.CUSTOMER customerRole ON customerRole.UserID = roleRow.UserID)
       OR EXISTS (SELECT 1 FROM inserted roleRow INNER JOIN dbo.PORT_AGENT agentRole ON agentRole.UserID = roleRow.UserID)
       OR EXISTS (SELECT 1 FROM inserted roleRow INNER JOIN dbo.CREW_MANAGER managerRole ON managerRole.UserID = roleRow.UserID)
    BEGIN
        THROW 51211, 'A user can have exactly one account role.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER dbo.TR_CUSTOMER_EnforceDisjointUserRole
ON dbo.CUSTOMER
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted roleRow INNER JOIN dbo.ADMIN adminRole ON adminRole.UserID = roleRow.UserID)
       OR EXISTS (SELECT 1 FROM inserted roleRow INNER JOIN dbo.PORT_AGENT agentRole ON agentRole.UserID = roleRow.UserID)
       OR EXISTS (SELECT 1 FROM inserted roleRow INNER JOIN dbo.CREW_MANAGER managerRole ON managerRole.UserID = roleRow.UserID)
    BEGIN
        THROW 51212, 'A user can have exactly one account role.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER dbo.TR_PORT_AGENT_EnforceDisjointUserRole
ON dbo.PORT_AGENT
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted roleRow INNER JOIN dbo.ADMIN adminRole ON adminRole.UserID = roleRow.UserID)
       OR EXISTS (SELECT 1 FROM inserted roleRow INNER JOIN dbo.CUSTOMER customerRole ON customerRole.UserID = roleRow.UserID)
       OR EXISTS (SELECT 1 FROM inserted roleRow INNER JOIN dbo.CREW_MANAGER managerRole ON managerRole.UserID = roleRow.UserID)
    BEGIN
        THROW 51213, 'A user can have exactly one account role.', 1;
    END
END
GO
CREATE OR ALTER TRIGGER dbo.TR_CREW_MANAGER_EnforceDisjointUserRole
ON dbo.CREW_MANAGER
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted roleRow INNER JOIN dbo.ADMIN adminRole ON adminRole.UserID = roleRow.UserID)
       OR EXISTS (SELECT 1 FROM inserted roleRow INNER JOIN dbo.CUSTOMER customerRole ON customerRole.UserID = roleRow.UserID)
       OR EXISTS (SELECT 1 FROM inserted roleRow INNER JOIN dbo.PORT_AGENT agentRole ON agentRole.UserID = roleRow.UserID)
    BEGIN
        THROW 51214, 'A user can have exactly one account role.', 1;
    END
END
GO
