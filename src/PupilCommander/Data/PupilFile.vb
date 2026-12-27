''' <summary>Text files with one pupil per line: name;id;master;server;password;level.</summary>
Public NotInheritable Class PupilFile

    Private Const Header As String = "name;id;master;server;password;level"

    Private Sub New()
    End Sub

    ''' <summary>Writes pupils in the format that the other tools of the game also read.</summary>
    Public Shared Function Format(pupils As IEnumerable(Of Pupil)) As String
        Dim text As New StringBuilder
        text.Append(Header).Append(vbCrLf)
        For Each pupil As Pupil In pupils
            text.Append(String.Join(";", pupil.Name, pupil.Id, pupil.Master, pupil.Server.Code, pupil.Password, pupil.Level)).
                 Append(";").Append(vbCrLf)
        Next
        Return text.ToString()
    End Function

    ''' <summary>Reads pupils. The level is not kept: the next training reads the real one.</summary>
    ''' <exception cref="FormatException">A line misses a field or names an unknown server.</exception>
    Public Shared Function Parse(text As String) As List(Of Pupil)
        Dim pupils As New List(Of Pupil)
        Dim lineNumber As Integer = 0
        For Each line As String In text.Split({vbCrLf, vbLf}, StringSplitOptions.None)
            lineNumber += 1
            If line.Trim() = "" OrElse line.Contains(Header) Then Continue For
            Dim fields As String() = line.Split(";"c)
            If fields.Length < 5 Then Throw New FormatException("Line " & lineNumber & ": a field is missing.")
            Dim server As GameServer = GameServer.FromCode(fields(3).Trim().ToUpperInvariant())
            If server Is Nothing Then Throw New FormatException("Line " & lineNumber & ": unknown server '" & fields(3) & "'.")
            Dim id As Long
            pupils.Add(New Pupil With {
                .Name = BruteName.NormalizeIfInvalid(fields(0)).ToLower(),
                .Id = If(Long.TryParse(fields(1), id), id, -1),
                .Master = BruteName.NormalizeIfInvalid(fields(2)).ToLower(),
                .Server = server,
                .Password = fields(4)
            })
        Next
        Return pupils
    End Function

End Class
