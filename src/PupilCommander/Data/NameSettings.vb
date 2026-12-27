''' <summary>The settings of the window for the names and the graphics.</summary>
Public Class NameSettings

    Public Property Names As New NameOptions
    Public Property Graphics As New GraphicOptions

    Public Shared Function Load(database As Database) As NameSettings
        Dim settings As NameSettings = database.Query("SELECT * FROM gfxnameconfig", AddressOf ReadRow).First()
        settings.Graphics.Codes = database.Query("SELECT code, enabled FROM gfx",
            Function(row) New GraphicCodeEntry With {.Code = row.Text("code"), .Enabled = row.Flag("enabled")})
        Return settings
    End Function

    Private Shared Function ReadRow(row As IDataRecord) As NameSettings
        Return New NameSettings With {
            .Names = New NameOptions With {
                .HasPrefix = row.Flag("prefix"),
                .Prefix = row.Text("prefixtext"),
                .HasNumber = row.Flag("number"),
                .NumberMinimum = row.SmallNumber("numbermin"),
                .NumberMaximum = row.SmallNumber("numbermax"),
                .HasRandomSequence = row.Flag("randomonly"),
                .RandomSequenceLength = row.SmallNumber("randomonlylen"),
                .LettersAndDigits = row.Flag("numchar"),
                .DigitsOnly = row.Flag("numonly"),
                .LettersOnly = row.Flag("charonly"),
                .IsPronounceable = row.Flag("pron"),
                .SyllablesMinimum = row.SmallNumber("pronmin"),
                .SyllablesMaximum = row.SmallNumber("pronmax")
            },
            .Graphics = New GraphicOptions With {
                .UseRandom = row.Flag("randomgfx"),
                .UseSame = row.Flag("samegfx"),
                .SameCode = row.Text("samegfxcode"),
                .UseList = row.Flag("listgfx")
            }
        }
    End Function

    ''' <summary>True when both hold the same values: the user has nothing to save.</summary>
    Public Function IsSameAs(other As NameSettings) As Boolean
        Return ToColumns().Values.SequenceEqual(other.ToColumns().Values) AndAlso
               Graphics.Codes.Select(Function(entry) (entry.Code, entry.Enabled)).SequenceEqual(
                   other.Graphics.Codes.Select(Function(entry) (entry.Code, entry.Enabled)))
    End Function

    Public Sub Save(database As Database)
        database.UpdateSingleRow("gfxnameconfig", ToColumns())
        database.Execute("DELETE FROM gfx")
        database.ExecuteForEach("INSERT INTO gfx (code, enabled) VALUES (@1, @2)", Graphics.Codes,
                                Function(entry) {entry.Code, entry.Enabled})
    End Sub

    Private Function ToColumns() As Dictionary(Of String, Object)
        Return New Dictionary(Of String, Object) From {
            {"prefix", Names.HasPrefix},
            {"prefixtext", Names.Prefix},
            {"number", Names.HasNumber},
            {"numbermin", Names.NumberMinimum},
            {"numbermax", Names.NumberMaximum},
            {"randomonly", Names.HasRandomSequence},
            {"randomonlylen", Names.RandomSequenceLength},
            {"numchar", Names.LettersAndDigits},
            {"numonly", Names.DigitsOnly},
            {"charonly", Names.LettersOnly},
            {"pron", Names.IsPronounceable},
            {"pronmin", Names.SyllablesMinimum},
            {"pronmax", Names.SyllablesMaximum},
            {"randomgfx", Graphics.UseRandom},
            {"samegfx", Graphics.UseSame},
            {"samegfxcode", Graphics.SameCode},
            {"listgfx", Graphics.UseList}
        }
    End Function

End Class
