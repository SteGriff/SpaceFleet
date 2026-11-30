Imports System.Text.RegularExpressions
Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports SpaceFleet

Namespace SpaceFleet.Tests
    <TestClass()> Public Class WebGameSessionTests
        <TestMethod()>
        Public Sub PlayerCanManagePlanetsAndResearch()
            Dim Game As New WebGameSession("Testers", New Random(123))
            StringAssert.Contains(Game.OpeningText, "Week 1")
            StringAssert.Contains(Game.Submit("P"), "PLANETS")
            StringAssert.Contains(Game.Submit("M"), "[0] Earth")
            StringAssert.Contains(Game.Submit("0"), "[B]alanced")
            StringAssert.Contains(Game.Submit("R"), "focused on research")
            StringAssert.Contains(Game.Submit("R"), "[C]hange research item")
            StringAssert.Contains(Game.Submit("C"), "[2] Missiles")
            StringAssert.Contains(Game.Submit("2"), "Researching Missiles")
            StringAssert.Contains(Game.Submit("X"), "Week 2")
        End Sub

        <TestMethod()>
        Public Sub PlayerCanOrderAShipAndAdvanceTheWeek()
            Dim Game As New WebGameSession("Testers", New Random(123))
            Dim Map = Game.Submit("O")
            Dim Ship = Regex.Match(Map, "\[(\d+)\] ship: Testers drone")
            Dim Mars = Regex.Match(Map, "\[(\d+)\] planet: Mars")
            Assert.IsTrue(Ship.Success, Map)
            Assert.IsTrue(Mars.Success, Map)
            StringAssert.Contains(Game.Submit(Ship.Groups(1).Value), "Enter destination number")
            StringAssert.Contains(Game.Submit(Mars.Groups(1).Value), "to 1sm")
            StringAssert.Contains(Game.Submit(""), "Enter a command")
            StringAssert.Contains(Game.Submit("X"), "Governor's report")
        End Sub

        <TestMethod()>
        Public Sub InvalidAndCancelledSelectionsRemainUsable()
            Dim Game As New WebGameSession("Testers", New Random(123))
            Game.Submit("P")
            Game.Submit("M")
            StringAssert.Contains(Game.Submit("999"), "Choose a listed planet")
            StringAssert.Contains(Game.Submit(""), "Enter a command")
            Game.Submit("R")
            Game.Submit("C")
            StringAssert.Contains(Game.Submit("-1"), "Choose a listed technology")
            StringAssert.Contains(Game.Submit(""), "Enter a command")
            StringAssert.Contains(Game.Submit("S"), "SHIPS")
        End Sub
    End Class
End Namespace
