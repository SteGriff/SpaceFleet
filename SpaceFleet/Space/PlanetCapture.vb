Public Class PlanetCapture
    Private Class Presence
        Public Owner As Player
        Public Location As Integer
    End Class

    Private ReadOnly Occupations As New Dictionary(Of Planet, Player)
    Private StartPresence As List(Of Presence)

    Public Sub BeginWeek(AllShips As IEnumerable(Of ShipOrgUnit))
        StartPresence = AllShips.Select(Function(unit) New Presence With {
            .Owner = unit.Owner,
            .Location = unit.Location
        }).ToList()
    End Sub

    Public Function ResolveWeek(Planets As List(Of Planet),
                                Stars As IEnumerable(Of Star),
                                AllShips As List(Of ShipOrgUnit),
                                BattleLocations As ISet(Of Integer)) As List(Of String)
        If StartPresence Is Nothing Then
            Throw New InvalidOperationException("BeginWeek must be called before resolving capture.")
        End If

        Dim Messages As New List(Of String)
        Dim Candidates As New Dictionary(Of Planet, Player)

        For Each Unit In AllShips
            If Unit.Moving OrElse Unit.Engaged Then
                Continue For
            End If

            Dim Target = Planets.FirstOrDefault(Function(p) p.Location = Unit.Location AndAlso p.ClaimableBy(Unit.Owner))
            If Target IsNot Nothing AndAlso Not Candidates.ContainsKey(Target) Then
                Candidates.Add(Target, Unit.Owner)
            End If
        Next

        For Each Attempt In Occupations.ToList()
            Dim Planet = Attempt.Key
            Dim Claimant = Attempt.Value
            Dim StillPresent = Candidates.ContainsKey(Planet) AndAlso Candidates(Planet) Is Claimant
            Dim WasPresent = StartPresence.Any(Function(p) p.Owner Is Claimant AndAlso p.Location = Planet.Location)
            Dim WasContested = StartPresence.Any(Function(p) p.Owner.Team <> Claimant.Team AndAlso p.Location = Planet.Location)
            Dim IsContested = AllShips.Any(Function(unit) unit.Owner.Team <> Claimant.Team AndAlso unit.Location = Planet.Location)

            If Not StillPresent OrElse Not WasPresent OrElse WasContested OrElse IsContested OrElse BattleLocations.Contains(Planet.Location) Then
                Occupations.Remove(Planet)
                Messages.Add(String.Format("{0}'s capture of {1} was interrupted.", Claimant.Name, Planet.Name))
            End If
        Next

        For Each Candidate In Candidates
            Dim Planet = Candidate.Key
            Dim Claimant = Candidate.Value

            If AllShips.Any(Function(unit) unit.Owner.Team <> Claimant.Team AndAlso unit.Location = Planet.Location) Then
                Messages.Add(String.Format("{0} cannot capture {1} while hostile ships remain.", Claimant.Name, Planet.Name))
                Continue For
            End If

            If Planet.Population = 0 OrElse Occupations.ContainsKey(Planet) Then
                Occupations.Remove(Planet)
                CompleteCapture(Planet, Claimant, Planets, Stars)
                Messages.Add(String.Format("{0} captured {1}.", Claimant.Name, Planet.Name))
            Else
                Occupations.Add(Planet, Claimant)
                Messages.Add(String.Format("{0} began capturing {1}.", Claimant.Name, Planet.Name))
            End If
        Next

        StartPresence = Nothing
        Return Messages
    End Function

    Private Sub CompleteCapture(Planet As Planet, Claimant As Player, Planets As List(Of Planet), Stars As IEnumerable(Of Star))
        Planet.Claim(Claimant)

        If TypeOf Claimant Is Human AndAlso Not TypeOf Planet Is MyPlanet Then
            Dim HumanPlanet As New MyPlanet(Planet)
            HumanPlanet.Owner = Claimant

            Planets(Planets.IndexOf(Planet)) = HumanPlanet
            Claimant.Planets(Claimant.Planets.IndexOf(Planet)) = HumanPlanet
            For Each Star In Stars
                Dim Index = Star.Planets.IndexOf(Planet)
                If Index >= 0 Then
                    Star.Planets(Index) = HumanPlanet
                End If
            Next

            If Claimant.ConstructionPlanet Is Planet Then
                Claimant.ConstructionPlanet = HumanPlanet
            End If
            If Claimant.FeederPlanet Is Planet Then
                Claimant.FeederPlanet = HumanPlanet
            End If
        End If
    End Sub
End Class
