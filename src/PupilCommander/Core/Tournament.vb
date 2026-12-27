Public Enum TournamentStatus
    NotRegistered
    Ongoing
    Registered
End Enum

Public Enum FightOutcome
    Lost
    Upcoming
    Won
End Enum

''' <summary>A fight of a tournament.</summary>
Public Class TournamentFight
    Public Property OpponentName As String = ""
    Public Property Outcome As FightOutcome
    ''' <summary>Address that shows the fight, or that simulates it when it is still to come.</summary>
    Public Property Url As String = ""
    ' The rest is read in the cell of the opponent.
    Public Property OpponentId As Long
    Public Property OpponentLevel As Integer
    Public Property OpponentGraphicCode As String = ""
End Class

''' <summary>The tournament of the day of a brute, with one fight every hour from 5h to 21h.</summary>
Public Class Tournament

    Public Const FirstHour As Integer = 5
    Public Const LastHour As Integer = 21

    Private Const HourCell As String = "<td class=""h"">"

    ' In the order of GameServer.All.
    Private Shared ReadOnly NotRegisteredMessages As String() = {
        "Your Brute is not registered in the tournament.", "Ta brute n'est pas inscrite.",
        "Tu Bruto no está inscrito.", "Dein Brutalo ist noch nicht angemeldet."
    }
    Private Shared ReadOnly RegisteredMessages As String() = {
        "Brute successfully registered", "Inscription enregistr", "n registrada con", "Du wurdest angemeldet"
    }
    Private Shared ReadOnly NextOpponentLabels As String() = {
        "Next opponent: ", "Prochain adversaire", "Próximo adversario: ", "Der nächste Gegner&nbsp;: "
    }
    Private Shared ReadOnly Titles As String() = {"Tournament ", "Tournoi ", "Torneo ", "Turnier "}

    Public Property Status As TournamentStatus
    ''' <summary>Name of the next opponent, or the reason why there is none.</summary>
    Public Property NextOpponent As String = ""
    ''' <summary>Hour of the next fight, or of the last one when the tournament is over for the brute.</summary>
    Public Property Hour As Integer?
    ''' <summary>The known fights by hour.</summary>
    Public ReadOnly Property Fights As New SortedDictionary(Of Integer, TournamentFight)

    ''' <summary>True when a page confirms that a brute is registered for the next tournament.</summary>
    Public Shared Function ConfirmsRegistration(html As String, server As GameServer) As Boolean
        Return html.Contains(RegisteredMessages(server.Index))
    End Function

    ''' <summary>True when a page talks about a tournament.</summary>
    Public Shared Function IsMentionedIn(html As String, server As GameServer) As Boolean
        Return html.Contains(Titles(server.Index))
    End Function

    Friend Shared Function Read(html As String, server As GameServer, bruteName As String) As Tournament
        Dim result As New Tournament
        If html.Contains("<table class=""tc"">") AndAlso Not html.Contains(NotRegisteredMessages(server.Index)) Then
            result.Status = TournamentStatus.Ongoing
        End If
        If ConfirmsRegistration(html, server) Then result.Status = TournamentStatus.Registered
        If result.Status = TournamentStatus.Ongoing Then
            result.NextOpponent = ReadNextOpponent(html, server)
            result.ReadFights(html, "http://" & bruteName & server.Domain)
        End If
        Return result
    End Function

    Private Shared Function ReadNextOpponent(html As String, server As GameServer) As String
        Dim page As New PageReader(html)
        If Not page.SkipTo(NextOpponentLabels(server.Index)) Then Return "None, you have lost"
        If Not page.SkipTo(">") Then Return ""
        Return BruteName.Normalize(page.ReadUntil("</a>"))
    End Function

    Private Sub ReadFights(html As String, root As String)
        Dim page As New PageReader(html)
        Dim lastFight As Integer? = Nothing
        While page.SkipTo("class=""twin"" onclick=""document.location='")
            lastFight = ReadFight(page, FightOutcome.Won, root)
        End While
        page = New PageReader(html)
        If page.SkipTo("<tr class=""tlose"" onclick=""document.location='") Then
            Hour = ReadFight(page, FightOutcome.Lost, root)
        ElseIf If(lastFight, LastHour) < LastHour Then
            Hour = lastFight.Value + 1
            Fights(Hour.Value) = New TournamentFight With {.OpponentName = NextOpponent, .Outcome = FightOutcome.Upcoming}
        ElseIf html.Contains(HourCell) Then
            NextOpponent = "None, you have won!"
            Hour = LastHour
        Else
            NextOpponent = "Not started yet!"
            Hour = Date.UtcNow.Hour + 2
        End If
    End Sub

    ''' <summary>Reads a row of the table: address of the fight, hour and name of the opponent.</summary>
    ''' <returns>The hour of the fight.</returns>
    Private Function ReadFight(page As PageReader, outcome As FightOutcome, root As String) As Integer
        Dim fight As New TournamentFight With {.Outcome = outcome, .Url = root & page.ReadUntil("'")}
        page.SkipTo(HourCell)
        Dim fightHour As Integer = Integer.Parse(page.ReadUntil("h"), CultureInfo.InvariantCulture)
        page.SkipTo("<em>")
        fight.OpponentName = BruteName.Normalize(page.ReadUntil("</em>"))
        Fights(fightHour) = fight
        Return fightHour
    End Function

End Class
