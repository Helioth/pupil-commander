''' <summary>A part of the day during which no pupil is created.</summary>
Public Class DailyPause

    Public Property IsEnabled As Boolean
    Public Property FromHour As Integer
    Public Property FromMinute As Integer
    Public Property ToHour As Integer
    Public Property ToMinute As Integer

    ''' <summary>True when a moment is between the two times, both included.</summary>
    Public Function Contains(moment As Date) As Boolean
        If Not IsEnabled Then Return False
        Dim minute As Integer = moment.Hour * 60 + moment.Minute
        Return minute >= FromHour * 60 + FromMinute AndAlso minute <= ToHour * 60 + ToMinute
    End Function

End Class

''' <summary>The settings of the window for the fights.</summary>
Public Class FightSettings

    ''' <summary>The orders between which the user may choose are written this way: DE->ES->COM->FR.</summary>
    Private Const OrderSeparator As String = "->"

    ''' <summary>Number of pupils trained at the same time.</summary>
    Public Property ThreadCount As Integer
    ''' <summary>Leaves out the pupils trained less than <see cref="HoursBetweenTrainings"/> hours ago.</summary>
    Public Property SkipRecentlyTrained As Boolean
    Public Property HoursBetweenTrainings As Integer
    ''' <summary>Stops the fights on a server as soon as it bans the internet address.</summary>
    Public Property SkipBannedServers As Boolean
    ''' <summary>Begins with the pupils of the highest levels.</summary>
    Public Property HighestLevelFirst As Boolean
    ''' <summary>Erases from the database the pupils that no longer exist.</summary>
    Public Property EraseMissingPupils As Boolean
    ''' <summary>Ends the training when no pupil finishes during 15 seconds.</summary>
    Public Property StopWhenStuck As Boolean
    ''' <summary>Servers to train on, in the order of <see cref="GameServer.All"/>.</summary>
    Public Property TrainedServers As Boolean() = {False, False, False, False}
    ''' <summary>Trains server after server, in the order of <see cref="ServerOrder"/>.</summary>
    Public Property UseServerOrder As Boolean
    Public Property ServerOrder As String = ""
    Public Property FirstPause As New DailyPause
    ''' <summary>Only used together with the first one.</summary>
    Public Property SecondPause As New DailyPause

    ''' <summary>True when no pupil must be created at this moment.</summary>
    Public Function IsPauseTime(moment As Date) As Boolean
        Return FirstPause.IsEnabled AndAlso (FirstPause.Contains(moment) OrElse SecondPause.Contains(moment))
    End Function

    ''' <summary>The codes of the servers in the order chosen by the user.</summary>
    Public Function OrderedServerCodes() As String()
        Return ServerOrder.Split({OrderSeparator}, StringSplitOptions.None)
    End Function

    Public Shared Function Load(database As Database) As FightSettings
        Return database.Query("SELECT * FROM fightsconfig", AddressOf ReadRow).First()
    End Function

    Private Shared Function ReadRow(row As IDataRecord) As FightSettings
        Return New FightSettings With {
            .ThreadCount = row.SmallNumber("nthread"),
            .SkipRecentlyTrained = row.Flag("skip"),
            .HoursBetweenTrainings = row.SmallNumber("hours"),
            .SkipBannedServers = row.Flag("skipipban"),
            .HighestLevelFirst = row.Flag("descending"),
            .EraseMissingPupils = row.Flag("erasenotexist"),
            .StopWhenStuck = row.Flag("exitfights"),
            .TrainedServers = GameServer.All.Select(Function(server) row.Flag(server.Code.ToLowerInvariant())).ToArray(),
            .UseServerOrder = row.Flag("serverorderenabled"),
            .ServerOrder = row.Text("serverorder"),
            .FirstPause = New DailyPause With {
                .IsEnabled = row.Flag("scheduler1"),
                .FromHour = row.SmallNumber("h1"), .FromMinute = row.SmallNumber("m1"),
                .ToHour = row.SmallNumber("h2"), .ToMinute = row.SmallNumber("m2")
            },
            .SecondPause = New DailyPause With {
                .IsEnabled = row.Flag("scheduler2"),
                .FromHour = row.SmallNumber("h3"), .FromMinute = row.SmallNumber("m3"),
                .ToHour = row.SmallNumber("h4"), .ToMinute = row.SmallNumber("m4")
            }
        }
    End Function

    ''' <summary>True when both hold the same values: the user has nothing to save.</summary>
    Public Function IsSameAs(other As FightSettings) As Boolean
        Return ToColumns().Values.SequenceEqual(other.ToColumns().Values)
    End Function

    Public Sub Save(database As Database)
        database.UpdateSingleRow("fightsconfig", ToColumns())
    End Sub

    Private Function ToColumns() As Dictionary(Of String, Object)
        Dim columns As New Dictionary(Of String, Object) From {
            {"nthread", ThreadCount},
            {"skip", SkipRecentlyTrained},
            {"hours", HoursBetweenTrainings},
            {"skipipban", SkipBannedServers},
            {"descending", HighestLevelFirst},
            {"erasenotexist", EraseMissingPupils},
            {"exitfights", StopWhenStuck},
            {"serverorderenabled", UseServerOrder},
            {"serverorder", ServerOrder},
            {"scheduler1", FirstPause.IsEnabled},
            {"h1", FirstPause.FromHour}, {"m1", FirstPause.FromMinute},
            {"h2", FirstPause.ToHour}, {"m2", FirstPause.ToMinute},
            {"scheduler2", SecondPause.IsEnabled},
            {"h3", SecondPause.FromHour}, {"m3", SecondPause.FromMinute},
            {"h4", SecondPause.ToHour}, {"m4", SecondPause.ToMinute}
        }
        For Each server As GameServer In GameServer.All
            columns.Add(server.Code.ToLowerInvariant(), TrainedServers(server.Index))
        Next
        Return columns
    End Function

End Class
