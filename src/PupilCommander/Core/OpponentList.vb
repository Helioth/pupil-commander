''' <summary>The list of opponents as the user sees and edits it: a text with one "SERVER;name" per line.</summary>
Public NotInheritable Class OpponentList

    Private Const Separator As String = "########################"
    Private Const ServerTitle As String = "# SERVER: "
    Private Const LevelTitle As String = "# Level "

    Private Sub New()
    End Sub

    ''' <summary>Writes the opponents, already sorted by server and level, with a title before each level.</summary>
    Public Shared Function ToText(opponents As IReadOnlyList(Of Opponent)) As String
        Dim text As New StringBuilder
        Dim previous As Opponent = Nothing
        For Each opponent As Opponent In opponents
            If previous Is Nothing OrElse previous.ServerCode <> opponent.ServerCode Then
                text.AppendLine().AppendLine(Separator).AppendLine(ServerTitle & opponent.ServerCode).AppendLine(Separator)
                text.AppendLine(If(opponent.Level = Pupil.UnknownLevel, "# Unknown brutes (BE/TM/Erased/IPban)", LevelTitle & opponent.Level))
            Else
                For level As Integer = previous.Level + 1 To opponent.Level
                    text.AppendLine().AppendLine(LevelTitle & level)
                Next
            End If
            text.AppendLine(opponent.ServerCode & ";" & opponent.Name)
            previous = opponent
        Next
        Return text.ToString()
    End Function

    ''' <summary>Reads the opponents. The titles give their levels; a line without semicolon is left out.</summary>
    Public Shared Function Parse(text As String) As List(Of Opponent)
        Dim opponents As New List(Of Opponent)
        Dim level As Integer = Pupil.UnknownLevel
        For Each line As String In text.Split({vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)
            If line.StartsWith(ServerTitle, StringComparison.Ordinal) Then
                level = Pupil.UnknownLevel
            ElseIf line.StartsWith(LevelTitle, StringComparison.Ordinal) Then
                Integer.TryParse(line.Substring(LevelTitle.Length), level)
            ElseIf Not line.TrimStart().StartsWith("#", StringComparison.Ordinal) AndAlso line.Contains(";") Then
                Dim parts As String() = line.Split(";"c)
                opponents.Add(New Opponent With {.ServerCode = parts(0).Trim(), .Name = parts(1).Trim(), .Level = level})
            End If
        Next
        Return opponents
    End Function

    ''' <summary>Sorts the opponents by server, level and name, without the repeated and the empty ones.</summary>
    Public Shared Function Sort(opponents As IEnumerable(Of Opponent)) As List(Of Opponent)
        Return opponents.
            Where(Function(opponent) opponent.Name.Trim() <> "").
            GroupBy(Function(opponent) (opponent.ServerCode, opponent.Name)).
            Select(Function(group) group.First()).
            OrderBy(Function(opponent) opponent.ServerCode, StringComparer.Ordinal).
            ThenBy(Function(opponent) opponent.Level).
            ThenBy(Function(opponent) opponent.Name, StringComparer.Ordinal).
            ToList()
    End Function

End Class
