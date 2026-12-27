''' <summary>What the windows and the background work share: the database, the settings and the opponents.</summary>
Public Class ProgramData

    Public Shared ReadOnly Property Current As ProgramData

    Public ReadOnly Property Database As Database
    Public ReadOnly Property Main As MainSettings
    Public Property Names As NameSettings
    Public Property Fights As FightSettings
    Public Property Opponents As List(Of Opponent)

    Private Sub New(database As Database)
        Me.Database = database
        Main = MainSettings.Load(database)
        Names = NameSettings.Load(database)
        Fights = FightSettings.Load(database)
        Opponents = New OpponentStore(database).ReadAll()
    End Sub

    ''' <summary>Opens the database, after creating it when needed, and reads the settings.</summary>
    Public Shared Sub Load(databaseFile As String)
        _Current = New ProgramData(DatabaseSchema.Open(databaseFile))
    End Sub

    ''' <summary>Reads the settings of the main window again.</summary>
    Public Sub ReloadMain()
        _Main = MainSettings.Load(Database)
    End Sub

End Class
