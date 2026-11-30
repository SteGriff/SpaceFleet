Option Strict On

Imports System.IO
Imports System.Text

''' <summary>A line-oriented interface to the game for hosts without blocking console input.</summary>
Public Class WebGameSession
    Private Enum PromptState
        Main
        Planets
        PlanetSelection
        PlanetFocus
        Ships
        ConstructionPlanet
        Research
        ResearchSelection
        OrdersShip
        OrdersDestination
        OrdersAgain
        GameOver
    End Enum

    Private ReadOnly You As Human
    Private ReadOnly AllShips As New List(Of ShipOrgUnit)
    Private ReadOnly Planets As List(Of Planet)
    Private ReadOnly Stars As New List(Of Star)
    Private ReadOnly Enemies As List(Of Enemy)
    Private ReadOnly Capture As New PlanetCapture()
    Private State As PromptState = PromptState.Main
    Private Week As Integer
    Private Totals As SystemTotals
    Private LastReport As String = ""
    Private SelectedPlanet As MyPlanet
    Private SelectedShip As ShipOrgUnit
    Private PlanetChoices As List(Of Planet)
    Private OrderChoices As List(Of IConsoleEntity)

    Public ReadOnly Property OpeningText As String

    Public Sub New(RaceName As String, Optional Randomiser As Random = Nothing)
        If String.IsNullOrWhiteSpace(RaceName) Then
            Throw New ArgumentException("Enter a race name.", NameOf(RaceName))
        End If
        If Randomiser Is Nothing Then Randomiser = New Random()

        Dim Earth As New MyPlanet("Earth", 0, 6, 16, 1, 1, 5, "O", ConsoleColor.Blue)
        Dim Mars As New MyPlanet("Mars", 1, 1, 8, 1, 2, 1, "o", ConsoleColor.DarkRed)
        Planets = New List(Of Planet) From {Earth, Mars}
        You = New Human(New Race(RaceName.Trim(), "(>_<)", ConsoleColor.White),
                        New Star(0, False), New List(Of Planet) From {Earth, Mars}, AllShips)

        Dim Generator As New PlanetGeneration(Randomiser)
        Planets.AddRange(Generator.GeneratePlanets(Stars))
        Dim EnemyGenerator As New EnemyGeneration(Randomiser)
        Enemies = EnemyGenerator.GenerateEnemies(Stars, AllShips)
        InitialiseTechnologies(You.Technologies)
        NewReportMessages.Clear()

        Dim Output As New StringBuilder()
        Output.AppendLine("Space Fleet")
        AdvanceWeek(Output)
        If State <> PromptState.GameOver Then ShowMain(Output)
        OpeningText = Output.ToString()
    End Sub

    Public Function Submit(Input As String) As String
        Dim Command = If(Input, "").Trim()
        Dim Output As New StringBuilder()

        Select Case State
            Case PromptState.Main
                HandleMain(Command, Output)
            Case PromptState.Planets
                If Command.Equals("M", StringComparison.OrdinalIgnoreCase) Then
                    ShowPlanetChoices(Output, PromptState.PlanetSelection)
                Else
                    ShowMain(Output)
                End If
            Case PromptState.PlanetSelection
                Dim Choice = ReadIndex(Command, PlanetChoices.Count)
                If Command = "" Then
                    ShowMain(Output)
                ElseIf Choice < 0 Then
                    Output.AppendLine("Choose a listed planet, or press Enter to cancel.")
                Else
                    SelectedPlanet = DirectCast(PlanetChoices(Choice), MyPlanet)
                    State = PromptState.PlanetFocus
                    Output.AppendLine(SelectedPlanet.FocusDescription)
                    Output.AppendLine("[B]alanced  [R]esearch  [P]roduction  [Enter] Cancel")
                End If
            Case PromptState.PlanetFocus
                Select Case Command.ToUpperInvariant()
                    Case "B" : SelectedPlanet.Focus = ProductionFocus.Balanced
                    Case "R" : SelectedPlanet.Focus = ProductionFocus.Research
                    Case "P" : SelectedPlanet.Focus = ProductionFocus.Production
                    Case "" : ShowMain(Output) : Return Output.ToString()
                    Case Else
                        Output.AppendLine("Choose B, R, P, or press Enter to cancel.")
                        Return Output.ToString()
                End Select
                Output.AppendLine(SelectedPlanet.FocusDescription)
                ShowMain(Output)
            Case PromptState.Ships
                Select Case Command.ToUpperInvariant()
                    Case "L" : ShowPlanetChoices(Output, PromptState.ConstructionPlanet)
                    Case "D"
                        Output.AppendLine("Ship design is not implemented yet.")
                        ShowMain(Output)
                    Case Else : ShowMain(Output)
                End Select
            Case PromptState.ConstructionPlanet
                Dim Choice = ReadIndex(Command, PlanetChoices.Count)
                If Command = "" Then
                    ShowMain(Output)
                ElseIf Choice < 0 Then
                    Output.AppendLine("Choose a listed planet, or press Enter to cancel.")
                Else
                    You.ConstructionPlanet = PlanetChoices(Choice)
                    Output.AppendLine("Ships will be built on " & You.ConstructionPlanet.Name & ".")
                    ShowMain(Output)
                End If
            Case PromptState.Research
                If Command.Equals("C", StringComparison.OrdinalIgnoreCase) Then
                    State = PromptState.ResearchSelection
                    For Each Field As TechnologyType In [Enum].GetValues(Of TechnologyType)()
                        Output.AppendLine(String.Format("[{0}] {1} Lv {2}", CInt(Field), Field, You.Technologies(Field).Level))
                    Next
                    Output.AppendLine("Enter a technology number, or press Enter to cancel:")
                Else
                    ShowMain(Output)
                End If
            Case PromptState.ResearchSelection
                Dim Choice = ReadIndex(Command, [Enum].GetValues(Of TechnologyType)().Length)
                If Command = "" Then
                    ShowMain(Output)
                ElseIf Choice < 0 Then
                    Output.AppendLine("Choose a listed technology, or press Enter to cancel.")
                Else
                    You.Researching = CType(Choice, TechnologyType)
                    Output.AppendLine("Researching " & You.Researching.ToString() & ".")
                    ShowMain(Output)
                End If
            Case PromptState.OrdersShip
                Dim Choice = ReadIndex(Command, OrderChoices.Count)
                If Command = "" Then
                    ShowMain(Output)
                ElseIf Choice < 0 OrElse Not TypeOf OrderChoices(Choice) Is ShipOrgUnit Then
                    Output.AppendLine("Choose one of your listed ship units, or press Enter to cancel.")
                Else
                    Dim Unit = DirectCast(OrderChoices(Choice), ShipOrgUnit)
                    If Unit.Owner IsNot You Then
                        Output.AppendLine("That unit is not yours. Choose one of your ships.")
                    Else
                        SelectedShip = Unit
                        State = PromptState.OrdersDestination
                        If Unit.IsFleet Then Output.AppendLine("[D] Disband fleet")
                        Output.AppendLine("Enter destination number, or press Enter to cancel:")
                    End If
                End If
            Case PromptState.OrdersDestination
                If Command = "" Then
                    ShowMain(Output)
                ElseIf Command.Equals("D", StringComparison.OrdinalIgnoreCase) AndAlso SelectedShip.IsFleet Then
                    Output.AppendLine(SelectedShip.Name & " disbanded into individual ships.")
                    SelectedShip.DisbandFleet(AllShips)
                    ShowOrdersAgain(Output)
                Else
                    Dim Choice = ReadIndex(Command, OrderChoices.Count)
                    If Choice < 0 Then
                        Output.AppendLine("Choose a listed destination, D to disband a fleet, or press Enter to cancel.")
                    Else
                        SelectedShip.Destination = OrderChoices(Choice).Location
                        Output.AppendLine(String.Format("Sending {0} to {1}sm.", SelectedShip.Name, SelectedShip.Destination))
                        ShowOrdersAgain(Output)
                    End If
                End If
            Case PromptState.OrdersAgain
                If Command.Equals("A", StringComparison.OrdinalIgnoreCase) Then
                    ShowOrders(Output)
                Else
                    ShowMain(Output)
                End If
            Case PromptState.GameOver
                Output.AppendLine("Game over. Reload the page to start again.")
        End Select

        Return Output.ToString()
    End Function

    Private Sub HandleMain(Command As String, Output As StringBuilder)
        Select Case Command.ToUpperInvariant()
            Case "N"
                Output.AppendLine(If(LastReport = "", "No news yet.", LastReport))
                ShowMain(Output)
            Case "P" : ShowPlanets(Output)
            Case "S" : ShowShips(Output)
            Case "R" : ShowResearch(Output)
            Case "O" : ShowOrders(Output)
            Case "X"
                AdvanceWeek(Output)
                If State <> PromptState.GameOver Then ShowMain(Output)
            Case Else
                Output.AppendLine("Choose N, P, S, R, O, or X.")
                ShowMain(Output)
        End Select
    End Sub

    Private Sub AdvanceWeek(Output As StringBuilder)
        Dim PopulationGrowth As Decimal = 0
        For Each Planet In You.Planets.OfType(Of MyPlanet)()
            PopulationGrowth += Planet.GrowPopulation()
            Planet.GrowIncome()
            Planet.GrowResearch()
        Next
        Totals = Totalise(You.Planets)
        You.ProductionPoints += Totals.ProductionIncome
        Dim ShipJustBuilt = You.TryBuildShip(AllShips)
        You.Technologies(You.Researching).ImproveAndCheckAdvancement(CSng(Totals.TechIncome), You.Technologies)
        You.Money = CInt(You.Money + Totals.CashIncome)

        Dim Comms As New List(Of CommsMessage)
        Capture.BeginWeek(AllShips)
        ProcessMovement(AllShips, You, Enemies, Comms)

        Dim PreviousOut = Console.Out
        Dim BattleOutput As New StringWriter()
        Dim Battles As HashSet(Of Integer)
        Try
            Console.SetOut(BattleOutput)
            Battles = ProcessCombat(AllShips, Function() "", False)
        Finally
            Console.SetOut(PreviousOut)
        End Try
        Dim CaptureMessages = Capture.ResolveWeek(Planets, Stars, AllShips, Battles)

        Dim Report As New StringBuilder()
        If Week > 0 Then
            Report.AppendLine(String.Format("Governor's report for week {0}", Week))
            Report.AppendLine(String.Format("Population growth: {0}; cash revenue: {1}; research: {2}; production: {3}.",
                                            PopulationGrowth, Totals.CashIncome, Totals.TechIncome, Totals.ProductionIncome))
            If ShipJustBuilt Then Report.AppendLine("Completed construction of " & You.CurrentlyBuilding.DesignName & ".")
        End If
        For Each Message In Comms
            Report.AppendLine(String.Format("Comms: {0} {1}", Message.Sender.Name, Message.Kind))
        Next
        If BattleOutput.GetStringBuilder().Length > 0 Then Report.Append(BattleOutput.ToString())
        For Each Message In NewReportMessages
            Report.AppendLine(Message)
        Next
        NewReportMessages.Clear()
        For Each Message In CaptureMessages
            Report.AppendLine(Message)
        Next
        LastReport = Report.ToString()
        If LastReport <> "" Then Output.AppendLine(LastReport)

        If You.Planets.Count = 0 Then
            State = PromptState.GameOver
            Output.AppendLine("All of your planets have been lost. Game over.")
            Return
        End If
        Week += 1
    End Sub

    Private Sub ShowMain(Output As StringBuilder)
        State = PromptState.Main
        Output.AppendLine(String.Format("Week {0} | Cash {1} | Population {2}/{3}", Week, You.Money, Totals.Population, Totals.Capacity))
        Output.AppendLine(String.Format("Research: {0} Lv {1} | Building: {2} ({3})",
                                        You.Researching, You.Technologies(You.Researching).Level,
                                        You.CurrentlyBuilding.DesignName, You.CurrentlyBuilding.PercentBuilt(You.ProductionPoints)))
        Output.AppendLine("[N]ews  [P]lanets  [S]hips  [R]esearch  [O]rders  [X] End week")
        Output.AppendLine("Enter a command:")
    End Sub

    Private Sub ShowPlanets(Output As StringBuilder)
        State = PromptState.Planets
        Output.AppendLine("PLANETS")
        For Each Planet In You.Planets.OfType(Of MyPlanet)()
            Output.AppendLine(String.Format("{0} | {1}/{2} population | research {3} | income {4} | {5}",
                                            Planet.Name, Planet.Population, Planet.Capacity, Planet.Research, Planet.Income, Planet.Focus))
        Next
        Output.AppendLine("[M]anage  [Enter] Done")
    End Sub

    Private Sub ShowPlanetChoices(Output As StringBuilder, NextState As PromptState)
        PlanetChoices = You.Planets.Where(Function(p) TypeOf p Is MyPlanet).ToList()
        If PlanetChoices.Count = 0 Then
            Output.AppendLine("You have no planets to select.")
            ShowMain(Output)
            Return
        End If
        State = NextState
        For Index = 0 To PlanetChoices.Count - 1
            Output.AppendLine(String.Format("[{0}] {1}", Index, PlanetChoices(Index).Name))
        Next
        Output.AppendLine("Enter a planet number, or press Enter to cancel:")
    End Sub

    Private Sub ShowShips(Output As StringBuilder)
        State = PromptState.Ships
        Output.AppendLine("SHIPS")
        Output.AppendLine("Building " & You.CurrentlyBuilding.DesignName & " on " & You.ConstructionPlanet.Name & ".")
        For Each Unit In You.ShipOrgs
            For Each Ship In Unit.Ships
                Output.AppendLine(String.Format("{0} | warp {1} | HP {2}/{3} | {4}sm",
                                                Ship.Name, Ship.Warp, Ship.HP, Ship.MaxHP, Unit.Location))
            Next
        Next
        Output.AppendLine("[L]ocation for newly built ships  [D]esign ships  [Enter] Done")
    End Sub

    Private Sub ShowResearch(Output As StringBuilder)
        State = PromptState.Research
        Dim Technology = You.Technologies(You.Researching)
        Output.AppendLine(String.Format("Researching {0}, level {1}; next week: {2}.",
                                        You.Researching, Technology.Level, Technology.Improvement(Totals.TechIncome, You.Technologies)))
        Output.AppendLine("[C]hange research item  [Enter] Done")
    End Sub

    Private Sub ShowOrders(Output As StringBuilder)
        If You.ShipOrgs.Count = 0 Then
            Output.AppendLine("You have no ships.")
            ShowMain(Output)
            Return
        End If
        State = PromptState.OrdersShip
        Dim Reach = You.ShipOrgs.Max(Function(unit) unit.Location) + 60
        OrderChoices = Planets.Where(Function(p) p.Location <= Reach).Cast(Of IConsoleEntity)() _
            .Concat(AllShips.Where(Function(unit) unit.Location <= Reach).Cast(Of IConsoleEntity)()) _
            .OrderBy(Function(entity) entity.Location).ToList()
        Output.AppendLine(String.Format("ORDERS | Sensor range: 60sm | Furthest explored reach: {0}sm", Reach))
        For Index = 0 To OrderChoices.Count - 1
            Dim Entity = OrderChoices(Index)
            Dim Description = If(TypeOf Entity Is ShipOrgUnit, "ship", "planet")
            Output.AppendLine(String.Format("[{0}] {1}: {2} at {3}sm", Index, Description, Entity.Name, Entity.Location))
        Next
        Output.AppendLine("Enter one of your ship numbers, or press Enter to cancel:")
    End Sub

    Private Sub ShowOrdersAgain(Output As StringBuilder)
        State = PromptState.OrdersAgain
        Output.AppendLine("[A] Manage another  [Enter] Done")
    End Sub

    Private Shared Function ReadIndex(Input As String, Count As Integer) As Integer
        Dim Index As Integer
        If Integer.TryParse(Input, Index) AndAlso Index >= 0 AndAlso Index < Count Then Return Index
        Return -1
    End Function
End Class
