''' <summary>Reads the cells of the opponents.</summary>
Public NotInheritable Class CellDownload

    Private Const TournamentThreads As Integer = 10

    Private Sub New()
    End Sub

    ''' <summary>Reads the levels of a list of opponents. A brute that cannot be read gets the level -1.</summary>
    ''' <param name="progress">Called every second with the number of opponents read.</param>
    Public Shared Sub ReadLevels(opponents As IReadOnlyList(Of Opponent), threadCount As Integer, progress As Action(Of Integer))
        Run(opponents, threadCount, progress,
            Sub(opponent)
                Dim server As GameServer = GameServer.FromCode(opponent.ServerCode)
                opponent.Level = Pupil.UnknownLevel
                If server Is Nothing OrElse opponent.Name = "" Then Return
                opponent.Level = ReadCell(server, opponent.Name).Level
            End Sub)
    End Sub

    ''' <summary>Reads the opponents of a tournament.</summary>
    Public Shared Sub ReadOpponents(tournament As Tournament, server As GameServer)
        Run(tournament.Fights.Values.Where(Function(fight) fight.OpponentName <> "").ToList(), TournamentThreads, Nothing,
            Sub(fight)
                fight.OpponentLevel = Pupil.UnknownLevel
                Dim cell As CellPage = ReadCell(server, fight.OpponentName)
                fight.OpponentLevel = cell.Level
                fight.OpponentId = cell.Id
                fight.OpponentGraphicCode = cell.GraphicCode
            End Sub)
    End Sub

    Private Shared Sub Run(Of T)(items As IReadOnlyList(Of T), threadCount As Integer, progress As Action(Of Integer), handle As Action(Of T))
        ServerProxies.Prepare()
        ' An opponent that fails keeps its unknown level.
        Dim work As New ParallelWork(Of T)(items, handle, New WorkControl, Sub(item, ex) Trace.WriteLine(ex))
        work.Start(threadCount)
        While Not work.Wait(1000)
            If progress IsNot Nothing Then progress(work.FinishedCount)
        End While
    End Sub

    Private Shared Function ReadCell(server As GameServer, brute As String) As CellPage
        Return New CellPage(GameHttp.GetPage(server, brute, "cellule").Body, server)
    End Function

End Class
