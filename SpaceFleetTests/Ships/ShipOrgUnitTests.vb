Imports Microsoft.VisualStudio.TestTools.UnitTesting

Imports SpaceFleet


Namespace SpaceFleet.Tests

    <TestClass()> Public Class ShipOrgUnitTests

        ''' <summary>
        ''' Test that when a New Player is created, it comes with a ShipOrgUnit
        ''' and that that ShipOrgUnit is added to the global register
        ''' </summary>
        ''' <remarks></remarks>
        <TestMethod()>
        Public Sub ShipOrgInitTest()

            Dim AllUnits As New List(Of ShipOrgUnit)()
            Dim ThePlayer = GetTestPlayer(AllUnits)

            'Test that a new 
            Assert.IsTrue(AllUnits.Count = 1)
            Assert.IsTrue(AllUnits.Contains(ThePlayer.ShipOrgs.Single()))

        End Sub

        <TestMethod()>
        Public Sub MergeFleetTest()

            Dim AllUnits As New List(Of ShipOrgUnit)()

            Dim ThePlayer = GetTestPlayer(AllUnits)
            Dim BasicShip = GetTestShip()

            Dim FirstUnit = ThePlayer.ShipOrgs(0)
            Dim SecondUnit As New ShipOrgUnit(ThePlayer, BasicShip, AllUnits)

            'Set up so that SecondUnit moves to location of FirstUnit
            ' and is absorbed into the fleet of FirstUnit
            FirstUnit.Location = 1
            FirstUnit.Destination = 1

            SecondUnit.Location = 0
            SecondUnit.Destination = 1

            SecondUnit.Move(AllUnits)

            'Test that:
            'Units are in correct places
            Assert.IsTrue(FirstUnit.Location = 1)
            Assert.IsTrue(SecondUnit.Location = 1)

            'First unit has absorbed second unit
            Assert.IsTrue(FirstUnit.IsFleet)

            'Only one ShipOrg in global register
            Assert.IsTrue(AllUnits.Count = 1)

        End Sub

        <TestMethod()>
        Public Sub DisbandFleetTest()

            Dim AllUnits As New List(Of ShipOrgUnit)()

            Dim ThePlayer = GetTestPlayer(AllUnits)
            Dim BasicShip = GetTestShip()

            'Create unit with 2 ships to form a fleet
            Dim FleetUnit = ThePlayer.ShipOrgs(0)
            FleetUnit.Ships.Add(BasicShip)

            FleetUnit.Location = 2
            FleetUnit.Destination = 2

            'Check that the player has 1 unit of 2 ships before we start tests
            Assert.IsTrue(ThePlayer.ShipOrgs.Count = 1)
            Assert.IsTrue(ThePlayer.ShipOrgs.Single().Size = 2)

            'The method to test:
            ' Disband the unit
            FleetUnit.DisbandFleet(AllUnits)

            'Test that:
            'Player has 2 units
            Assert.IsTrue(ThePlayer.ShipOrgs.Count = 2)

            'With 1 ship each
            Assert.IsTrue(ThePlayer.ShipOrgs.All(Function(org) (org.Size = 1)))

            'Units have not gone awry
            Assert.IsTrue(ThePlayer.ShipOrgs.All(Function(org) (org.Location = 2)))

            'Units are not going awry
            Assert.IsTrue(ThePlayer.ShipOrgs.All(Function(org) (org.Destination = 2)))

            '2 ShipOrgs in global register
            Assert.IsTrue(AllUnits.Count = 2)

        End Sub

        <TestMethod()>
        Public Sub MergeUpdatesRostersAndShipLinks()
            Dim AllUnits As New List(Of ShipOrgUnit)()
            Dim ThePlayer = GetTestPlayer(AllUnits)
            Dim Receiver = ThePlayer.ShipOrgs.Single()
            Dim Arriving As New ShipOrgUnit(ThePlayer, GetTestShip(), AllUnits)
            Dim ArrivingShip = Arriving.Ships.Single()

            Receiver.Location = 1
            Receiver.Destination = 1
            Arriving.Location = 0
            Arriving.Destination = 1
            Arriving.Move(AllUnits)

            Assert.AreEqual(1, AllUnits.Count)
            Assert.AreEqual(1, ThePlayer.ShipOrgs.Count)
            Assert.AreSame(Receiver, ThePlayer.ShipOrgs.Single())
            Assert.AreSame(Receiver, ArrivingShip.OrgUnit)
            Assert.IsTrue(Receiver.Ships.Contains(ArrivingShip))

            ArrivingShip.Die(AllUnits)
            Assert.AreEqual(1, Receiver.Size)
            Assert.AreEqual(1, AllUnits.Count)
            Assert.AreEqual(1, ThePlayer.ShipOrgs.Count)
        End Sub

        <TestMethod()>
        Public Sub DisbandedShipsRemainSeparateWhenOneMovesAway()
            Dim AllUnits As New List(Of ShipOrgUnit)()
            Dim ThePlayer = GetTestPlayer(AllUnits)
            Dim Fleet = ThePlayer.ShipOrgs.Single()
            Dim Arriving As New ShipOrgUnit(ThePlayer, GetTestShip(), AllUnits)

            Fleet.Location = 1
            Fleet.Destination = 1
            Arriving.Location = 0
            Arriving.Destination = 1
            Arriving.Move(AllUnits)
            Dim OriginalShips = Fleet.Ships.ToList()
            Fleet.DisbandFleet(AllUnits)

            Dim Departing = AllUnits.Single(Function(unit) unit IsNot Fleet)

            Fleet.Move(AllUnits)
            Departing.Move(AllUnits)
            Assert.AreEqual(2, AllUnits.Count)
            Assert.AreEqual(2, ThePlayer.ShipOrgs.Count)

            Departing.Destination = 5

            'The stationary unit is processed before the departing unit.
            Fleet.Move(AllUnits)
            Departing.Move(AllUnits)

            Assert.AreEqual(2, AllUnits.Count)
            Assert.AreEqual(2, ThePlayer.ShipOrgs.Count)
            Assert.IsTrue(AllUnits.All(Function(unit) unit.Size = 1 AndAlso Not unit.IsFleet))
            Assert.IsTrue(OriginalShips.All(Function(ship) AllUnits.Contains(ship.OrgUnit) AndAlso ship.OrgUnit.Ships.Contains(ship)))
            Assert.AreEqual(1, Fleet.Location)
            Assert.AreEqual(3, Departing.Location)

            Departing.Move(AllUnits)
            Assert.AreEqual(5, Departing.Location)
            Assert.AreEqual(2, AllUnits.Count)

            Departing.Destination = 1
            Departing.Move(AllUnits)
            Departing.Move(AllUnits)
            Assert.AreEqual(1, AllUnits.Count)
            Assert.AreEqual(1, ThePlayer.ShipOrgs.Count)
            Assert.AreEqual(2, Fleet.Size)
            Assert.IsTrue(OriginalShips.All(Function(ship) ship.OrgUnit Is Fleet))
        End Sub

        <TestMethod()>
        Public Sub UnrelatedStationaryShipsCanStillMerge()
            Dim AllUnits As New List(Of ShipOrgUnit)()
            Dim ThePlayer = GetTestPlayer(AllUnits)
            Dim First = ThePlayer.ShipOrgs.Single()
            Dim Second As New ShipOrgUnit(ThePlayer, GetTestShip(), AllUnits)

            First.Destination = First.Location
            Second.Destination = Second.Location
            First.Move(AllUnits)

            Assert.AreEqual(1, AllUnits.Count)
            Assert.AreEqual(1, ThePlayer.ShipOrgs.Count)
            Assert.AreEqual(2, AllUnits.Single().Size)
        End Sub

        <TestMethod()>
        Public Sub ThreeShipFleetStaysDisbandedWhileStationary()
            Dim AllUnits As New List(Of ShipOrgUnit)()
            Dim ThePlayer = GetTestPlayer(AllUnits)
            Dim Fleet = ThePlayer.ShipOrgs.Single()
            Fleet.Location = 1
            Fleet.Destination = 1

            For Index = 1 To 2
                Dim Arriving As New ShipOrgUnit(ThePlayer, GetTestShip(), AllUnits)
                Arriving.Location = 0
                Arriving.Destination = 1
                Arriving.Move(AllUnits)
            Next

            Dim OriginalShips = Fleet.Ships.ToList()
            Fleet.DisbandFleet(AllUnits)
            For Each Unit In AllUnits.ToList()
                Unit.Move(AllUnits)
            Next

            Assert.AreEqual(3, AllUnits.Count)
            Assert.AreEqual(3, ThePlayer.ShipOrgs.Count)
            Assert.IsTrue(AllUnits.All(Function(unit) unit.Size = 1 AndAlso ThePlayer.ShipOrgs.Contains(unit)))
            Assert.IsTrue(OriginalShips.All(Function(ship) AllUnits.Contains(ship.OrgUnit) AndAlso ship.OrgUnit.Ships.Contains(ship)))
        End Sub

        <TestMethod()>
        Public Sub AlliedShipsWithDifferentOwnersRemainSeparate()
            Dim AllUnits As New List(Of ShipOrgUnit)()
            Dim FirstPlayer = GetTestPlayer(AllUnits)
            Dim SecondPlayer = GetTestPlayer(AllUnits)
            Dim First = FirstPlayer.ShipOrgs.Single()
            Dim Second = SecondPlayer.ShipOrgs.Single()
            Dim SecondShip = Second.Ships.Single()

            First.Location = 1
            First.Destination = 1
            Second.Location = 0
            Second.Destination = 1
            Second.Move(AllUnits)

            Assert.AreEqual(2, AllUnits.Count)
            Assert.AreSame(First, FirstPlayer.ShipOrgs.Single())
            Assert.AreSame(Second, SecondPlayer.ShipOrgs.Single())
            Assert.AreSame(SecondPlayer, SecondShip.Owner)
            Assert.AreSame(Second, SecondShip.OrgUnit)
        End Sub

        <TestMethod()>
        Public Sub AbsorbedUnitDoesNotMergeAgainDuringSameMove()
            Dim AllUnits As New List(Of ShipOrgUnit)()
            Dim ThePlayer = GetTestPlayer(AllUnits)
            Dim Receiver = ThePlayer.ShipOrgs.Single()
            Dim Arriving As New ShipOrgUnit(ThePlayer, GetTestShip(), AllUnits)
            Dim Other As New ShipOrgUnit(ThePlayer, GetTestShip(), AllUnits)
            Dim ArrivingShip = Arriving.Ships.Single()

            Receiver.Location = 1
            Receiver.Destination = 1
            Other.Location = 1
            Other.Destination = 1
            Arriving.Location = 0
            Arriving.Destination = 1
            Arriving.Move(AllUnits)

            Assert.AreEqual(2, AllUnits.Count)
            Assert.AreEqual(2, ThePlayer.ShipOrgs.Count)
            Assert.AreSame(Receiver, ArrivingShip.OrgUnit)
            Assert.AreEqual(1, AllUnits.SelectMany(Function(unit) unit.Ships).Count(Function(ship) ship Is ArrivingShip))
            Assert.AreEqual(3, AllUnits.Sum(Function(unit) unit.Size))
        End Sub


    End Class


End Namespace


