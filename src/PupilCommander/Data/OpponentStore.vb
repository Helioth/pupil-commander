''' <summary>The opponents kept in the database.</summary>
Public Class OpponentStore

    ' The pupils have six fights on their first day and three on the other days.
    Private Const FightsOfBeginners As Integer = 6
    Private Const FightsOfOthers As Integer = 3
    Private Const HighestBeginnerLevel As Integer = 2

    Private ReadOnly database As Database

    Public Sub New(database As Database)
        Me.database = database
    End Sub

    ''' <summary>Reads all the opponents by server, level and name.</summary>
    Public Function ReadAll() As List(Of Opponent)
        Return database.Query("SELECT server, level, name FROM opponents ORDER BY server, level, name",
            Function(row) New Opponent With {
                .ServerCode = row.Text("server"), .Level = row.SmallNumber("level"), .Name = row.Text("name")})
    End Function

    Public Sub Add(opponents As IReadOnlyList(Of Opponent))
        database.ExecuteForEach("INSERT INTO opponents (name, level, server) VALUES (@1, @2, @3)", opponents,
                                Function(opponent) {opponent.Name, opponent.Level, opponent.ServerCode})
    End Sub

    Public Sub ReplaceAll(opponents As IReadOnlyList(Of Opponent))
        database.Execute("DELETE FROM opponents")
        Add(opponents)
        database.Compact()
    End Sub

    ''' <summary>Chooses at random the opponents of the pupils of each level of a server.</summary>
    ''' <param name="mustStop">Asked between two levels.</param>
    ''' <returns>The names of the opponents by level of the pupils, from level 0 to the highest known one.</returns>
    Public Function ChooseForFights(server As GameServer, mustStop As Func(Of Boolean)) As List(Of List(Of String))
        Dim highestLevel As Integer = CInt(database.QueryNumber("SELECT MAX(level) FROM opponents WHERE server = @1", server.Code))
        Dim byLevel As New List(Of List(Of String))
        For level As Integer = 0 To highestLevel
            If mustStop() Then Exit For
            byLevel.Add(ChooseForLevel(server, level))
        Next
        Return byLevel
    End Function

    ''' <summary>Chooses opponents two levels below the pupil: they are easier to beat and still give two points.
    ''' When there are not enough of them, the list goes on with the next level, then with the level of the pupil.</summary>
    Private Function ChooseForLevel(server As GameServer, level As Integer) As List(Of String)
        Dim needed As Integer = If(level <= HighestBeginnerLevel, FightsOfBeginners, FightsOfOthers)
        Dim names As New List(Of String)
        For offset As Integer = -2 To 0
            If names.Count >= needed Then Exit For
            names.AddRange(database.Query(
                "SELECT name FROM opponents WHERE server = @1 AND level = @2 ORDER BY RANDOM() LIMIT @3",
                Function(row) row.Text("name"), server.Code, Math.Max(level + offset, 0), needed - names.Count))
        Next
        Return names
    End Function

End Class
