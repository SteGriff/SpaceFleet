Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SpaceFleet

Namespace SpaceFleet.Tests
    <TestClass()> Public Class PlanetCaptureTests
        Private Function CreateHuman(AllUnits As List(Of ShipOrgUnit)) As Human
            Dim Home As New MyPlanet("Home", 0, 1, 10, 1, 1, 1, "O", ConsoleColor.Blue)
            Return New Human(New Race("Humans", "._.", ConsoleColor.Blue),
                             New Star(0, True), New List(Of Planet) From {Home}, AllUnits)
        End Function

        Private Function Resolve(Capture As PlanetCapture, Planets As List(Of Planet), Stars As List(Of Star),
                                 AllUnits As List(Of ShipOrgUnit), Optional Battles As HashSet(Of Integer) = Nothing) As List(Of String)
            If Battles Is Nothing Then Battles = New HashSet(Of Integer)()
            Return Capture.ResolveWeek(Planets, Stars, AllUnits, Battles)
        End Function

        <TestMethod()>
        Public Sub EmptyPlanetIsCapturedOnArrivalAndReferencesAreUpdated()
            Dim Units As New List(Of ShipOrgUnit)
            Dim Human = CreateHuman(Units)
            Dim Ship = Human.ShipOrgs.Single()
            Dim Target As New Planet("Empty", 5, 0, 10, 2, ConsoleColor.Red, "o")
            Dim Galaxy As New List(Of Planet) From {Target}
            Dim Star As New Star(0, True)
            Star.Planets.Add(Target)
            Dim Stars As New List(Of Star) From {Star}
            Dim Capture As New PlanetCapture()

            Ship.Location = 4
            Ship.Destination = 5
            Capture.BeginWeek(Units)
            Ship.Move(Units)
            Dim Messages = Resolve(Capture, Galaxy, Stars, Units)

            Dim Captured = Galaxy.Single()
            Assert.IsInstanceOfType(Captured, GetType(MyPlanet))
            Assert.AreSame(Human, Captured.Owner)
            Assert.AreSame(Captured, Star.Planets.Single())
            Assert.IsTrue(Human.Planets.Contains(Captured))
            Assert.IsTrue(Captured.Population > 0)
            Assert.IsTrue(Messages.Any(Function(message) message.Contains("captured Empty")))

            Capture.BeginWeek(Units)
            Resolve(Capture, Galaxy, Stars, Units)
            Assert.AreEqual(1, Human.Planets.Where(Function(p) p Is Captured).Count())
        End Sub

        <TestMethod()>
        Public Sub InhabitedPlanetRequiresAFullWeekAndTransfersOwnership()
            Dim Units As New List(Of ShipOrgUnit)
            Dim Human = CreateHuman(Units)
            Dim Enemy = GetTestEnemyPlayer(Units)
            Dim Target = Enemy.Planets.Single()
            Dim EnemyShip = Enemy.ShipOrgs.Single()
            EnemyShip.Location = 200
            EnemyShip.Destination = 200
            Dim Attacker = Human.ShipOrgs.Single()
            Attacker.Location = Target.Location
            Attacker.Destination = Target.Location
            Dim Galaxy As New List(Of Planet) From {Target}
            Dim Star As New Star(0, True)
            Star.Planets.Add(Target)
            Dim Stars As New List(Of Star) From {Star}
            Dim Capture As New PlanetCapture()

            Capture.BeginWeek(Units)
            Dim Started = Resolve(Capture, Galaxy, Stars, Units)
            Assert.AreSame(Enemy, Target.Owner)
            Assert.IsTrue(Started.Any(Function(message) message.Contains("began capturing")))

            Capture.BeginWeek(Units)
            Resolve(Capture, Galaxy, Stars, Units)
            Dim Captured = Galaxy.Single()
            Assert.AreSame(Human, Captured.Owner)
            Assert.AreSame(Captured, Star.Planets.Single())
            Assert.IsTrue(Human.Planets.Contains(Captured))
            Assert.AreEqual(0, Enemy.Planets.Count)
            Assert.IsNull(Enemy.ConstructionPlanet)
            Assert.IsFalse(Enemy.HasInTerritory(Attacker))
            Assert.IsTrue(Human.HasInTerritory(Attacker))
            Enemy.ProductionPoints = 1000
            Assert.IsFalse(Enemy.TryBuildShip(Units))

            Dim NewHome As New Planet("New home", 200, 0, 10, 2, ConsoleColor.Red, "o")
            Galaxy.Add(NewHome)
            Capture.BeginWeek(Units)
            Resolve(Capture, Galaxy, Stars, Units)
            Assert.AreSame(Enemy, NewHome.Owner)
            Assert.AreSame(NewHome, Enemy.ConstructionPlanet)
            Assert.IsTrue(Enemy.TryBuildShip(Units))
        End Sub

        <TestMethod()>
        Public Sub OccupationStopsWhenTheClaimantLeaves()
            Dim Units As New List(Of ShipOrgUnit)
            Dim Human = CreateHuman(Units)
            Dim Ship = Human.ShipOrgs.Single()
            Dim Target As New Planet("Inhabited", 5, 2, 10, 2, ConsoleColor.Red, "o")
            Dim Galaxy As New List(Of Planet) From {Target}
            Dim Capture As New PlanetCapture()
            Ship.Location = 5
            Ship.Destination = 5

            Capture.BeginWeek(Units)
            Resolve(Capture, Galaxy, New List(Of Star), Units)
            Ship.Destination = 9
            Capture.BeginWeek(Units)
            Ship.Move(Units)
            Dim Messages = Resolve(Capture, Galaxy, New List(Of Star), Units)

            Assert.IsNull(Target.Owner)
            Assert.IsTrue(Messages.Any(Function(message) message.Contains("interrupted")))
            Ship.Location = 5
            Ship.Destination = 5
            Capture.BeginWeek(Units)
            Resolve(Capture, Galaxy, New List(Of Star), Units)
            Assert.IsNull(Target.Owner)
        End Sub

        <TestMethod()>
        Public Sub AnotherShipOfTheSameOwnerCanMaintainOccupation()
            Dim Units As New List(Of ShipOrgUnit)
            Dim Human = CreateHuman(Units)
            Dim Original = Human.ShipOrgs.Single()
            Dim Replacement As New ShipOrgUnit(Human, GetTestShip(), Units)
            Dim Target As New Planet("Inhabited", 5, 2, 10, 2, ConsoleColor.Red, "o")
            Dim Galaxy As New List(Of Planet) From {Target}
            Dim Capture As New PlanetCapture()
            Original.Location = 5
            Original.Destination = 5
            Replacement.Location = 4
            Replacement.Destination = 5

            Capture.BeginWeek(Units)
            Resolve(Capture, Galaxy, New List(Of Star), Units)
            Original.Destination = 6
            Capture.BeginWeek(Units)
            Original.Move(Units)
            Replacement.Move(Units)
            Resolve(Capture, Galaxy, New List(Of Star), Units)

            Assert.AreSame(Human, Galaxy.Single().Owner)
        End Sub

        <TestMethod()>
        Public Sub BattleInterruptsOccupationAndHostileSurvivorsBlockCapture()
            Dim Units As New List(Of ShipOrgUnit)
            Dim Human = CreateHuman(Units)
            Dim Enemy = GetTestEnemyPlayer(Units)
            Dim Target = Enemy.Planets.Single()
            Dim Attacker = Human.ShipOrgs.Single()
            Dim Defender = Enemy.ShipOrgs.Single()
            Attacker.Location = Target.Location
            Attacker.Destination = Target.Location
            Defender.Location = 200
            Defender.Destination = 200
            Dim Galaxy As New List(Of Planet) From {Target}
            Dim Capture As New PlanetCapture()

            Capture.BeginWeek(Units)
            Resolve(Capture, Galaxy, New List(Of Star), Units)
            Capture.BeginWeek(Units)
            Dim Restarted = Resolve(Capture, Galaxy, New List(Of Star), Units, New HashSet(Of Integer) From {Target.Location})
            Assert.AreSame(Enemy, Target.Owner)
            Assert.IsTrue(Restarted.Any(Function(message) message.Contains("interrupted")))

            Defender.Location = Target.Location
            Defender.Destination = Target.Location
            Capture.BeginWeek(Units)
            Dim Blocked = Resolve(Capture, Galaxy, New List(Of Star), Units)
            Assert.AreSame(Enemy, Target.Owner)
            Assert.IsTrue(Blocked.Any(Function(message) message.Contains("hostile ships remain")))

            Defender.Location = 200
            Defender.Destination = 200
            Capture.BeginWeek(Units)
            Resolve(Capture, Galaxy, New List(Of Star), Units)
            Assert.AreSame(Enemy, Target.Owner)
            Capture.BeginWeek(Units)
            Resolve(Capture, Galaxy, New List(Of Star), Units)
            Assert.AreSame(Human, Galaxy.Single().Owner)
        End Sub

        <TestMethod()>
        Public Sub CaptureBeginsAfterDefendersLoseSpaceBattle()
            Dim Units As New List(Of ShipOrgUnit)
            Dim Human = CreateHuman(Units)
            Dim Enemy = GetTestEnemyPlayer(Units)
            Human.ShipOrgs.Single().Ships.Single().Die(Units)
            Dim Design As New Ship("Attacker", 10, 1, New Integer() {10, 10, 10}, New Integer() {0, 0, 0})
            Dim Attacker As New ShipOrgUnit(Human, Design, Units)
            Dim Defender = Enemy.ShipOrgs.Single()
            Dim Target = Enemy.Planets.Single()
            Dim Galaxy As New List(Of Planet) From {Target}
            Dim Capture As New PlanetCapture()
            Attacker.Location = Target.Location
            Attacker.Destination = Target.Location
            Attacker.Engaged = True
            Defender.Location = Target.Location
            Defender.Destination = Target.Location
            Defender.Engaged = True

            Capture.BeginWeek(Units)
            Dim Battle As New SpaceBattle(Target.Location, Function() "")
            Battle.Fight(Units)
            Dim Messages = Resolve(Capture, Galaxy, New List(Of Star), Units, New HashSet(Of Integer) From {Target.Location})

            Assert.AreEqual(0, Enemy.ShipOrgs.Count)
            Assert.AreSame(Enemy, Target.Owner)
            Assert.IsTrue(Messages.Any(Function(message) message.Contains("began capturing")))
            Capture.BeginWeek(Units)
            Resolve(Capture, Galaxy, New List(Of Star), Units)
            Assert.AreSame(Human, Galaxy.Single().Owner)
        End Sub

        <TestMethod()>
        Public Sub MovingPastAPlanetDoesNotCaptureIt()
            Dim Units As New List(Of ShipOrgUnit)
            Dim Human = CreateHuman(Units)
            Dim Ship = Human.ShipOrgs.Single()
            Dim Target As New Planet("Passed", 3, 0, 10, 2, ConsoleColor.Red, "o")
            Dim Galaxy As New List(Of Planet) From {Target}
            Dim Capture As New PlanetCapture()
            Ship.Location = 1
            Ship.Destination = 5

            Capture.BeginWeek(Units)
            Ship.Move(Units)
            Resolve(Capture, Galaxy, New List(Of Star), Units)
            Assert.AreEqual(3, Ship.Location)
            Assert.IsNull(Target.Owner)
        End Sub

        <TestMethod()>
        Public Sub OnlyFirstEligiblePlanetAtCoordinateIsCapturedEachWeek()
            Dim Units As New List(Of ShipOrgUnit)
            Dim Human = CreateHuman(Units)
            Dim Ship = Human.ShipOrgs.Single()
            Dim First As New Planet("First", 5, 0, 10, 2, ConsoleColor.Red, "o")
            Dim Second As New Planet("Second", 5, 0, 10, 2, ConsoleColor.Red, "o")
            Dim Galaxy As New List(Of Planet) From {First, Second}
            Dim Capture As New PlanetCapture()
            Ship.Location = 5
            Ship.Destination = 5

            Capture.BeginWeek(Units)
            Resolve(Capture, Galaxy, New List(Of Star), Units)
            Assert.AreSame(Human, Galaxy(0).Owner)
            Assert.IsNull(Second.Owner)
            Capture.BeginWeek(Units)
            Resolve(Capture, Galaxy, New List(Of Star), Units)
            Assert.AreSame(Human, Galaxy(1).Owner)
        End Sub

        <TestMethod()>
        Public Sub EnemyCanCaptureHumanPlanetAndConstructionMovesToRemainingPlanet()
            Dim Units As New List(Of ShipOrgUnit)
            Dim Human = CreateHuman(Units)
            Dim Enemy = GetTestEnemyPlayer(Units)
            Dim FirstHome = Human.Planets.Single()
            Dim SecondHome As New MyPlanet("Second", 10, 1, 10, 1, 1, 1, "o", ConsoleColor.Blue)
            SecondHome.Claim(Human)
            Human.FeederPlanet = FirstHome
            Dim Defender = Human.ShipOrgs.Single()
            Defender.Location = 10
            Defender.Destination = 10
            Dim Attacker = Enemy.ShipOrgs.Single()
            Attacker.Location = 0
            Attacker.Destination = 0
            Dim Galaxy As New List(Of Planet) From {FirstHome, SecondHome}
            Dim Capture As New PlanetCapture()

            Capture.BeginWeek(Units)
            Resolve(Capture, Galaxy, New List(Of Star), Units)
            Capture.BeginWeek(Units)
            Resolve(Capture, Galaxy, New List(Of Star), Units)

            Assert.AreSame(Enemy, FirstHome.Owner)
            Assert.IsFalse(Human.Planets.Contains(FirstHome))
            Assert.IsTrue(Enemy.Planets.Contains(FirstHome))
            Assert.AreSame(SecondHome, Human.ConstructionPlanet)
            Assert.AreSame(SecondHome, Human.FeederPlanet)
            Assert.AreEqual(10, Human.TerritoryBegin)
            Assert.AreEqual(10, Human.TerritoryEnd)
        End Sub

        <TestMethod()>
        Public Sub LosingLastPlanetRemovesConstructionAndTerritory()
            Dim Units As New List(Of ShipOrgUnit)
            Dim Human = CreateHuman(Units)
            Dim Enemy = GetTestEnemyPlayer(Units)
            Dim Target = Human.Planets.Single()
            Dim Defender = Human.ShipOrgs.Single()
            Defender.Location = 10
            Defender.Destination = 10
            Dim Attacker = Enemy.ShipOrgs.Single()
            Attacker.Location = Target.Location
            Attacker.Destination = Target.Location
            Dim Galaxy As New List(Of Planet) From {Target}
            Dim Capture As New PlanetCapture()

            Capture.BeginWeek(Units)
            Resolve(Capture, Galaxy, New List(Of Star), Units)
            Capture.BeginWeek(Units)
            Resolve(Capture, Galaxy, New List(Of Star), Units)

            Assert.AreSame(Enemy, Target.Owner)
            Assert.AreEqual(0, Human.Planets.Count)
            Assert.IsNull(Human.ConstructionPlanet)
            Assert.IsFalse(Human.HasInTerritory(Attacker))
            Human.ProductionPoints = 1000
            Assert.IsFalse(Human.TryBuildShip(Units))
        End Sub

        <TestMethod()>
        Public Sub AlliedPlanetsAreNotClaimableEvenForPlayersWithDifferentNames()
            Dim Units As New List(Of ShipOrgUnit)
            Dim Human = CreateHuman(Units)
            Dim Ally = GetTestPlayer(Units)
            Dim Target = Ally.Planets.Single()
            Dim Ship = Human.ShipOrgs.Single()
            Ship.Location = Target.Location
            Ship.Destination = Target.Location
            Dim Galaxy As New List(Of Planet) From {Target}
            Dim Capture As New PlanetCapture()

            Capture.BeginWeek(Units)
            Resolve(Capture, Galaxy, New List(Of Star), Units)
            Assert.AreSame(Ally, Target.Owner)
            Assert.IsFalse(Target.ClaimableBy(Human))
        End Sub
    End Class
End Namespace
