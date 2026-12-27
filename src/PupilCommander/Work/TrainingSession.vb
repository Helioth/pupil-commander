''' <summary>One training of all the pupils of the database.</summary>
Friend Class TrainingSession

    ''' <summary>A brute that exists on the four servers, used to know which ones work.</summary>
    Private Const TestBrute As String = "sioc"
    ''' <summary>Number of trainings written together in the database.</summary>
    Private Const TrainingsPerTransaction As Integer = 100
    ''' <summary>Seconds without any finished pupil before the training gives up.</summary>
    Private Const MaximumIdleSeconds As Integer = 15
    ''' <summary>Time left to the current requests after the STOP button.</summary>
    Private Const StopDelay As Integer = 3000

    Private ReadOnly database As Database
    Private ReadOnly pupils As PupilStore
    Private ReadOnly settings As FightSettings
    Private ReadOnly view As IWorkView
    Private ReadOnly control As WorkControl

    ' By server, in the order of GameServer.All.
    Private ReadOnly works(3) As Boolean
    Private ReadOnly isBanned(3) As Boolean
    Private ReadOnly opponents(3) As List(Of List(Of String))

    ' Shared by the threads: serverLock protects the state of the servers, listLock the two lists.
    Private ReadOnly serverLock As New Object
    Private ReadOnly listLock As New Object
    Private ReadOnly checkedServers As New HashSet(Of GameServer)
    Private ReadOnly missingPupils As New List(Of Pupil)
    Private trainedPupils As New List(Of Pupil)
    Private fightCount As Integer
    Private fighterCount As Integer

    Private pupilCount As Integer
    Private work As ParallelWork(Of Pupil)

    Public Sub New(database As Database, settings As FightSettings, view As IWorkView, control As WorkControl)
        Me.database = database
        Me.settings = settings
        Me.view = view
        Me.control = control
        pupils = New PupilStore(database)
    End Sub

    Public ReadOnly Property Progress As String
        Get
            Dim finished As Integer = If(work Is Nothing, 0, work.FinishedCount)
            Return finished.ToString("##,##0") & "/" & pupilCount.ToString("##,##0") & " (" & (finished / Math.Max(pupilCount, 1)).ToString("0.0%") & ")"
        End Get
    End Property

    Public Sub Run()
        view.Log("Started training at " & Date.Now)
        view.LogProgress("Please wait while reading pupils from the database.")
        Dim list As List(Of Pupil) = pupils.ReadForTraining(settings)
        pupilCount = list.Count
        If list.Count = 0 Then
            view.Log("No pupils to train in your database. Training aborted.")
            Return
        End If
        ServerProxies.Prepare()
        If control.MustStop OrElse Not CheckServers() OrElse control.MustStop Then Return
        If settings.SkipRecentlyTrained Then
            view.Log("Option enabled: pupils with fights done less than " & settings.HoursBetweenTrainings & " hours ago will be skipped.")
        End If
        view.LogProgress("Please wait while picking up random opponents at each level.")
        ChooseOpponents()
        If control.MustStop Then Return

        checkedServers.Add(list(0).Server)
        work = New ParallelWork(Of Pupil)(list, AddressOf TrainPupil, control,
            Sub(pupil, ex) view.Log("Unexpected error with pupil " & pupil.Name & " (" & pupil.Server.Code & "): " & ex.Message))
        work.Start(settings.ThreadCount)
        WatchProgress()
        SaveTrainings()
        If control.MustStop Then Return
        If settings.EraseMissingPupils Then RemoveMissingPupils()
        view.Log("Finished training at " & Date.Now)
    End Sub

    ''' <summary>Checks which servers work and says it in the log.</summary>
    ''' <returns>False when no server works.</returns>
    Private Function CheckServers() As Boolean
        Dim descriptions As New List(Of String)
        For Each server As GameServer In GameServer.All
            Dim status As BruteStatus = BruteCheck.Run(server, TestBrute).Status
            works(server.Index) = status = BruteStatus.Found OrElse status = BruteStatus.Missing
            isBanned(server.Index) = status = BruteStatus.IpBanned
            descriptions.Add(server.Code & ": " & DescribeStatus(status))
        Next
        view.Log("Motion Twin server status: " & String.Join(", ", descriptions) & ".")
        Dim skipped As List(Of GameServer) = GameServer.All.Where(Function(server) Not works(server.Index)).ToList()
        If skipped.Count > 0 Then view.Log("Due to BE/TM/IP ban, fights on following servers are skipped: " & String.Join(", ", skipped))
        Return skipped.Count < GameServer.All.Count
    End Function

    Private Shared Function DescribeStatus(status As BruteStatus) As String
        Select Case status
            Case BruteStatus.Found : Return "OK"
            Case BruteStatus.Missing : Return "NOMASTER"
            Case BruteStatus.IpBanned : Return "IPban"
            Case Else : Return "BE/TM"
        End Select
    End Function

    Private Sub ChooseOpponents()
        Dim store As New OpponentStore(database)
        For Each server As GameServer In GameServer.All
            opponents(server.Index) = If(works(server.Index),
                store.ChooseForFights(server, Function() control.MustStop), New List(Of List(Of String)))
        Next
    End Sub

    ''' <summary>Shows the progress every second until the end of the training.</summary>
    Private Sub WatchProgress()
        Dim clock As Stopwatch = Stopwatch.StartNew()
        Dim previousCount As Integer = 0
        Dim idleSeconds As Integer = 0
        While Not work.Wait(1000)
            If HasEnoughTrainings() Then SaveTrainings()
            If control.MustStop Then
                work.Wait(StopDelay)
                Exit While
            End If
            If control.IsPaused Then Continue While
            view.LogProgress(DescribeProgress(clock))
            If work.FinishedCount <> previousCount Then
                previousCount = work.FinishedCount
                idleSeconds = 0
            ElseIf settings.StopWhenStuck Then
                idleSeconds += 1
                view.LogProgress("No pupil trained for " & idleSeconds & " second(s). Attempt " & idleSeconds & "/" & MaximumIdleSeconds & " before force exit of training.")
                If idleSeconds >= MaximumIdleSeconds Then
                    work.Cancel()
                    Exit While
                End If
            End If
        End While
        If Not control.MustStop Then view.Log(DescribeProgress(clock))
    End Sub

    Private Function DescribeProgress(clock As Stopwatch) As String
        Dim speed As Double = Math.Round(fighterCount / Math.Max(clock.Elapsed.TotalSeconds, 1))
        Return "Pupil " & Progress & ". " & fighterCount & " pupils with a total of " & fightCount.ToString("##,##0") & " fights (" & speed & " pups/sec)."
    End Function

    ''' <summary>Logs a pupil in, reads its cell and runs its fights. Runs on several threads at once.</summary>
    Private Sub TrainPupil(pupil As Pupil)
        If settings.SkipRecentlyTrained AndAlso TrainingClock.Now() - pupil.LastTraining < settings.HoursBetweenTrainings * 3600L Then Return
        If settings.UseServerOrder Then CheckNewServer(pupil.Server)
        If Not CanFightOn(pupil.Server) Then Return

        Dim cookie As String = ""
        If pupil.Password <> "" Then cookie = GameHttp.LogIn(pupil.Server, pupil.Name, pupil.Password).Cookie
        Dim response As GameResponse = GameHttp.GetPage(pupil.Server, pupil.Name, "cellule", cookie, followRedirects:=False)
        Dim cell As New CellPage(response.Body, pupil.Server)
        If cell.AsksForPassword Then
            view.Log("Wrong login password for pupil " & Describe(pupil) & ". Fights skipped.")
            AddTraining(pupil)
        ElseIf cell.IsServerDown Then
            view.Log("BE/TM while trying to login pupil " & pupil.Name & " on " & pupil.Server.Code & ". Fights skipped.")
        ElseIf cell.IsCreationForm OrElse (cell.IsEmpty AndAlso response.StatusCode = HttpStatusCode.Redirect) Then
            view.Log("The pupil " & pupil.Name & " doesn't exist on " & pupil.Server.Code & ". Fights skipped.")
            AddMissing(pupil)
        ElseIf cell.IsEmpty OrElse response.IsError Then
            CheckIpBan(pupil)
        ElseIf response.StatusCode <> HttpStatusCode.OK Then
            view.Log("HTTP error " & response.StatusCode & " for pupil " & Describe(pupil) & ". Fights skipped.")
        Else
            UpdateFacts(pupil, cell)
            If RunFights(pupil, cell.RemainingFights, cookie) Then AddTraining(pupil)
        End If
    End Sub

    Private Function CanFightOn(server As GameServer) As Boolean
        SyncLock serverLock
            Return works(server.Index) AndAlso settings.TrainedServers(server.Index) AndAlso
                   Not (isBanned(server.Index) AndAlso settings.SkipBannedServers)
        End SyncLock
    End Function

    ''' <summary>When the servers are trained one after the other, checks all of them again before each new one.</summary>
    Private Sub CheckNewServer(server As GameServer)
        SyncLock serverLock
            If Not checkedServers.Add(server) Then Return
            For Each other As GameServer In GameServer.All
                Dim page As String = GameHttp.GetPage(other, TestBrute, "", followRedirects:=False).Body
                works(other.Index) = page.Contains("<div class=""bversusContainer"">")
            Next
        End SyncLock
    End Sub

    ''' <summary>After a request without answer, checks whether the server bans the internet address.</summary>
    Private Sub CheckIpBan(pupil As Pupil)
        SyncLock serverLock
            If isBanned(pupil.Server.Index) Then
                If settings.SkipBannedServers Then Return
            Else
                Dim home As GameResponse = GameHttp.GetHomePage(pupil.Server)
                If Not home.IsEmpty AndAlso Not home.IsError Then Return
                isBanned(pupil.Server.Index) = True
            End If
        End SyncLock
        view.Log("Your IP was banned on " & pupil.Server.Code & ". " &
                 If(settings.SkipBannedServers, "Skipping remaining fights on " & pupil.Server.Code, "Fights skipped for pupil " & pupil.Name) & ".")
    End Sub

    ''' <summary>Writes in the database what changed since the last visit. The level never goes down.</summary>
    Private Sub UpdateFacts(pupil As Pupil, cell As CellPage)
        Dim level As Integer = Math.Max(cell.Level, pupil.Level)
        If cell.HasBrute AndAlso (cell.Id <> pupil.Id OrElse level <> pupil.Level OrElse cell.Master <> pupil.Master.ToLower()) Then
            pupil.Id = cell.Id
            pupil.Level = level
            pupil.Master = cell.Master
            pupils.UpdateFacts(pupil)
        End If
    End Sub

    ''' <summary>Runs the fights of a pupil.</summary>
    ''' <returns>False when some fights could not take place.</returns>
    Private Function RunFights(pupil As Pupil, count As Integer, cookie As String) As Boolean
        If count = 0 Then Return True
        Dim byLevel As List(Of List(Of String)) = opponents(pupil.Server.Index)
        Dim names As List(Of String) = If(pupil.Level >= 0 AndAlso pupil.Level < byLevel.Count, byLevel(pupil.Level), New List(Of String))
        Dim possible As Integer = Math.Min(count, names.Count)
        For Each opponent As String In names.Take(possible)
            Fight(pupil, opponent, cookie)
        Next
        If possible < count Then
            view.Log("Missing opponent at level " & pupil.Level & " on server " & pupil.Server.Code & " for pupil " & pupil.Name & ". Fights skipped.")
        End If
        Interlocked.Add(fightCount, possible)
        Interlocked.Increment(fighterCount)
        Return possible = count
    End Function

    Private Shared Sub Fight(pupil As Pupil, opponent As String, cookie As String)
        ' The page that announces the fight gives the experience of the pupil, which is a part of the key.
        Dim announcement As GameResponse = GameHttp.GetPage(pupil.Server, pupil.Name, "vs/" & opponent, cookie, followRedirects:=False)
        Dim key As String = SecurityKeys.FightKey(pupil.Name, opponent, announcement.Body.Replace("o=k=", ""))
        GameHttp.GetPage(pupil.Server, pupil.Name, "fight/?d=" & opponent & ";k=" & key, cookie, followRedirects:=False)
    End Sub

    Private Shared Function Describe(pupil As Pupil) As String
        Return pupil.Name & " (" & pupil.Server.Code & ")"
    End Function

    ''' <summary>Notes the moment of the training, only useful when the recent ones are skipped.</summary>
    Private Sub AddTraining(pupil As Pupil)
        If Not settings.SkipRecentlyTrained Then Return
        pupil.LastTraining = TrainingClock.Now()
        SyncLock listLock
            trainedPupils.Add(pupil)
        End SyncLock
    End Sub

    ''' <summary>Notes that a pupil no longer exists.</summary>
    Private Sub AddMissing(pupil As Pupil)
        If Not settings.EraseMissingPupils Then
            AddTraining(pupil)
            Return
        End If
        SyncLock listLock
            missingPupils.Add(pupil)
        End SyncLock
    End Sub

    Private Function HasEnoughTrainings() As Boolean
        SyncLock listLock
            Return trainedPupils.Count >= TrainingsPerTransaction
        End SyncLock
    End Function

    Private Sub SaveTrainings()
        Dim batch As List(Of Pupil)
        SyncLock listLock
            batch = trainedPupils
            trainedPupils = New List(Of Pupil)
        End SyncLock
        pupils.UpdateLastTraining(batch)
    End Sub

    Private Sub RemoveMissingPupils()
        If missingPupils.Count = 0 OrElse Not view.ConfirmRemoval(missingPupils) Then Return
        pupils.Remove(missingPupils)
        view.Log(missingPupils.Count.ToString("##,##0") & " non existing pupils erased from the database.")
        view.ShowStatistics()
    End Sub

End Class
