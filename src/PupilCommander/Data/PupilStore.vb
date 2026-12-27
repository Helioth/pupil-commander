''' <summary>The pupils kept in the database.</summary>
Public Class PupilStore

    Private Const InsertRequest As String =
        "INSERT INTO pupils (name, id, master, server, password, level, timestamp) VALUES (@1, @2, @3, @4, @5, @6, @7)"

    Private ReadOnly database As Database

    Public Sub New(database As Database)
        Me.database = database
    End Sub

    Public Function Exists(name As String, server As GameServer) As Boolean
        Return database.QueryNumber("SELECT COUNT(*) FROM pupils WHERE name = @1 AND server = @2",
                                    BruteName.Normalize(name), server.Code) > 0
    End Function

    ''' <returns>The password of a pupil, or Nothing when the pupil is not in the database.</returns>
    Public Function FindPassword(name As String, server As GameServer) As String
        Return database.Query("SELECT password FROM pupils WHERE name = @1 AND server = @2",
                              Function(row) row.Text("password"), name, server.Code).FirstOrDefault()
    End Function

    Public Sub SetPassword(name As String, server As GameServer, password As String)
        database.Execute("UPDATE pupils SET password = @1 WHERE name = @2 AND server = @3", password, name, server.Code)
    End Sub

    ''' <summary>Stores a pupil. The moment of its last training stays empty when it is unknown (0).</summary>
    Public Sub Add(pupil As Pupil)
        Dim lastTraining As Object = If(pupil.LastTraining = 0, DBNull.Value, CObj(pupil.LastTraining))
        database.Execute(InsertRequest, BruteName.Normalize(pupil.Name), pupil.Id, pupil.Master.ToLower(), pupil.Server.Code,
                         pupil.Password, pupil.Level, lastTraining)
    End Sub

    ''' <summary>Erases a pupil.</summary>
    ''' <returns>False when it was not in the database.</returns>
    Public Function Remove(name As String, server As GameServer) As Boolean
        If Not Exists(name, server) Then Return False
        database.Execute("DELETE FROM pupils WHERE name = @1 AND server = @2", BruteName.Normalize(name), server.Code)
        Return True
    End Function

    Public Sub Remove(pupils As IReadOnlyList(Of Pupil))
        database.ExecuteForEach("DELETE FROM pupils WHERE idsql = @1", pupils, Function(pupil) {pupil.RowId})
        database.Compact()
    End Sub

    Public Sub Remove(filter As PupilFilter)
        Dim values As New List(Of Object)
        Dim condition As String = filter.BuildCondition(values)
        database.Execute("DELETE FROM pupils" & condition, values.ToArray())
        database.Compact()
    End Sub

    Public Function Read(filter As PupilFilter) As List(Of Pupil)
        If filter.IsEmpty Then Return New List(Of Pupil)
        Dim values As New List(Of Object)
        Dim condition As String = filter.BuildCondition(values)
        Return database.Query("SELECT * FROM pupils" & condition & filter.BuildOrder(), AddressOf ReadRow, values.ToArray())
    End Function

    ''' <summary>Reads the pupils in the order of the training and corrects their names when needed.</summary>
    Public Function ReadForTraining(settings As FightSettings) As List(Of Pupil)
        Dim order As String = "level " & If(settings.HighestLevelFirst, "DESC", "ASC")
        Dim codes As Object() = {}
        If settings.UseServerOrder Then
            codes = settings.OrderedServerCodes()
            Dim cases As IEnumerable(Of String) = codes.Select(Function(code, index) "WHEN @" & (index + 1) & " THEN " & (index + 1))
            order = "CASE server " & String.Join(" ", cases) & " END, " & order
        End If
        Dim pupils As List(Of Pupil) = database.Query("SELECT * FROM pupils ORDER BY " & order, AddressOf ReadRow, codes)
        CorrectNames(pupils)
        Return pupils
    End Function

    Private Sub CorrectNames(pupils As List(Of Pupil))
        Dim misnamed As List(Of Pupil) = pupils.Where(Function(pupil) BruteName.HasInvalidCharacters(pupil.Name)).ToList()
        For Each pupil As Pupil In misnamed
            pupil.Name = BruteName.Normalize(pupil.Name)
        Next
        database.ExecuteForEach("UPDATE pupils SET name = @1 WHERE idsql = @2", misnamed, Function(pupil) {pupil.Name, pupil.RowId})
    End Sub

    ''' <summary>Writes what the cell of a pupil taught about it.</summary>
    Public Sub UpdateFacts(pupil As Pupil)
        database.Execute("UPDATE pupils SET id = @1, level = @2, master = @3 WHERE idsql = @4",
                         pupil.Id, pupil.Level, pupil.Master, pupil.RowId)
    End Sub

    ''' <summary>Writes the moment of the last training of some pupils.</summary>
    Public Sub UpdateLastTraining(pupils As IReadOnlyList(Of Pupil))
        database.ExecuteForEach("UPDATE pupils SET timestamp = @1 WHERE idsql = @2", pupils,
                                Function(pupil) {pupil.LastTraining, pupil.RowId})
    End Sub

    ''' <summary>The masters of the pupils, or of the pupils of some servers.</summary>
    Public Function ReadMasters(filter As PupilFilter) As List(Of String)
        Dim values As New List(Of Object)
        Dim condition As String = filter.BuildCondition(values)
        Return database.Query("SELECT DISTINCT master FROM pupils" & condition & " ORDER BY master", Function(row) row.Text("master"), values.ToArray())
    End Function

    ''' <summary>The levels of the pupils of some servers and masters.</summary>
    Public Function ReadLevels(filter As PupilFilter) As List(Of Integer)
        Dim values As New List(Of Object)
        Dim condition As String = filter.BuildCondition(values)
        Return database.Query("SELECT DISTINCT level FROM pupils" & condition & " ORDER BY level", Function(row) row.SmallNumber("level"), values.ToArray())
    End Function

    ''' <summary>Adds pupils read in a file and erases the ones that are then there twice.</summary>
    Public Sub Import(pupils As IReadOnlyList(Of Pupil), progress As Action(Of Integer))
        database.ExecuteForEach(InsertRequest, pupils,
            Function(pupil) {pupil.Name, pupil.Id, pupil.Master, pupil.Server.Code, pupil.Password, Pupil.UnknownLevel, 0}, progress)
    End Sub

    ''' <summary>Keeps only the oldest row of the pupils that are several times in the database.</summary>
    Public Sub RemoveDuplicates()
        database.Execute("DELETE FROM pupils WHERE idsql NOT IN (SELECT MIN(idsql) FROM pupils GROUP BY name, server)")
        database.Compact()
    End Sub

    Private Shared Function ReadRow(row As IDataRecord) As Pupil
        Return New Pupil With {
            .RowId = row.Number("idsql"),
            .Id = row.Number("id"),
            .Name = row.Text("name"),
            .Master = row.Text("master"),
            .Server = If(GameServer.FromCode(row.Text("server")), GameServer.All(0)),
            .Password = row.Text("password"),
            .Level = row.SmallNumber("level"),
            .LastTraining = row.Number("timestamp")
        }
    End Function

End Class
