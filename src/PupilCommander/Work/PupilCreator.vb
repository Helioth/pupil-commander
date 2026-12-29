''' <summary>A pupil that the user describes entirely, instead of leaving its name and its look to chance.</summary>
Public Class PupilRequest
    Public Property Name As String = ""
    Public Property Server As GameServer
    Public Property Master As String = ""
    Public Property Password As String = ""
    Public Property GraphicCode As String = ""
End Class

''' <summary>Creates pupils for the masters of the user, with a new internet address each time.</summary>
Public Class PupilCreator

    Private Class CreationResult
        Public Property Pupil As Pupil
        Public Property AlreadyExists As Boolean
        Public Property GaveExperience As Boolean
    End Class

    Private ReadOnly data As ProgramData
    Private ReadOnly pupils As PupilStore
    Private ReadOnly ips As IpStore
    Private ReadOnly view As IWorkView
    Private ReadOnly control As WorkControl
    Private ReadOnly trainer As PupilTrainer
    Private lastIp As String = ""
    Private running As Integer
    Private waitingForSchedule As Integer

    Public Sub New(data As ProgramData, view As IWorkView, control As WorkControl, trainer As PupilTrainer)
        Me.data = data
        pupils = New PupilStore(data.Database)
        ips = New IpStore(data.Database)
        Me.view = view
        Me.control = control
        Me.trainer = trainer
    End Sub

    Public ReadOnly Property IsRunning As Boolean
        Get
            Return Volatile.Read(running) <> 0
        End Get
    End Property

    ''' <summary>True during a pause of the scheduler. <see cref="LeavePause"/> ends it.</summary>
    Public ReadOnly Property IsWaitingForSchedule As Boolean
        Get
            Return Volatile.Read(waitingForSchedule) <> 0
        End Get
    End Property

    ''' <summary>Number of pupils that gave experience since the last start.</summary>
    Public ReadOnly Property CreatedCount As Integer

    ''' <summary>Ends the pause of the scheduler before its time.</summary>
    Public Sub LeavePause()
        Volatile.Write(waitingForSchedule, 0)
    End Sub

    ''' <summary>Creates pupils until the user stops, on the current thread. The settings may change meanwhile.</summary>
    ''' <param name="baseFolder">Folder of the IP resetter.</param>
    Public Sub Run(baseFolder As String)
        RunSafely(
            Sub()
                view.Log("Started pupilling at " & Date.Now)
                If data.Main.TrainWhileCreating Then view.Log("Option to train pupils while creating enabled.")
                ServerProxies.Prepare()
                Dim masters As List(Of MasterAccount) =
                    data.Main.Masters.Where(Function(master) master.IsEnabled AndAlso master.Name.Trim() <> "").ToList()
                Dim round As Integer = 0
                Do
                    WaitForSchedule()
                    If control.MustStop Then Return
                    round += 1
                    view.Log("*** Loop " & round & " at " & Date.Now)
                    If ChangeIp(baseFolder) Then CreateForMasters(masters)
                    If control.MustStop Then Return
                    If data.Main.TrainWhileCreating Then TrainPupils()
                Loop Until control.MustStop
            End Sub)
    End Sub

    ''' <summary>Creates a single pupil, on the current thread and without changing the internet address.</summary>
    Public Sub RunOnce(request As PupilRequest)
        RunSafely(
            Sub()
                view.Log("Started creation of a unique pupil at " & Date.Now)
                ServerProxies.Prepare()
                If CreateRequested(request) Then
                    view.Log("Finished creation of the unique pupil " & request.Name & " on " & request.Server.Code &
                             " (password: " & request.Password & ") at " & Date.Now)
                    view.ShowStatistics()
                End If
            End Sub)
    End Sub

    Private Sub RunSafely(work As Action)
        Volatile.Write(running, 1)
        _CreatedCount = 0
        view.ShowCreationState(WorkState.Running)
        Try
            work()
        Catch ex As Exception
            view.Log("Unexpected error: " & ex.ToString())
        Finally
            Volatile.Write(running, 0)
            view.ShowCreationState(WorkState.Idle)
        End Try
    End Sub

    ''' <summary>Waits as long as the scheduler forbids the creation of pupils.</summary>
    Private Sub WaitForSchedule()
        If Not data.Fights.IsPauseTime(Date.Now) Then Return
        view.Log("Scheduler: pausing pupil creation at " & Date.Now)
        Volatile.Write(waitingForSchedule, 1)
        view.ShowTrainingState(WorkState.Paused)
        While IsWaitingForSchedule AndAlso data.Fights.IsPauseTime(Date.Now) AndAlso Not control.MustStop
            Thread.Sleep(200)
        End While
        Volatile.Write(waitingForSchedule, 0)
        If Not control.MustStop Then view.Log("Scheduler: resuming pupil creation at " & Date.Now)
        view.ShowTrainingState(WorkState.Idle)
        view.ShowCreationState(WorkState.Running)
    End Sub

    ''' <summary>Starts the program that changes the internet address and reads the new one.</summary>
    ''' <returns>False when the address did not change or could not be read.</returns>
    Private Function ChangeIp(baseFolder As String) As Boolean
        Dim settings As MainSettings = data.Main
        view.Log("Pausing for " & settings.Delay & " seconds while launching the IP resetter.")
        Process.Start(Path.Combine(baseFolder, settings.IpResetter))
        control.WaitSeconds(settings.Delay)
        WaitForConnection(settings.Delay)
        Dim page As String = WebPage.Download(settings.IpGetter, timeout:=10000, attempts:=10, mustStop:=Function() control.MustStop,
            onFailure:=Sub(attempt) view.Log("Could not download the IPGetter URL. Attempt " & attempt & "/10, next attempt ends in 10 seconds."))
        If control.MustStop Then Return False
        If page = "" Then
            view.Log("Could not download the IP getter URL page. Pupil creation skipped.")
            Return False
        End If
        Dim ip As String = IpAddress.FindIn(page)
        If ip = "" Then
            view.Log("Could not read the IP from the IP getter URL. Pupil creation skipped.")
            Return False
        End If
        If ip = lastIp Then
            view.Log("IP not changed: " & ip & ". Pupil creation skipped.")
            Return False
        End If
        lastIp = ip
        view.Log("New IP: " & ip)
        Return True
    End Function

    ''' <summary>Waits until the connection is back after the change of address.</summary>
    Private Sub WaitForConnection(delay As Integer)
        WebPage.Download("http://www.google.com", timeout:=3000, attempts:=40, pauseAfterFailure:=0, mustStop:=Function() control.MustStop,
            onFailure:=Sub(attempt) view.Log("Your delay is too short (" & delay & " secs). Attempt " & attempt & "/40, next attempt ends in 3 seconds."))
    End Sub

    Private Sub CreateForMasters(masters As List(Of MasterAccount))
        For Each master As MasterAccount In masters
            If control.MustStop Then Return
            If ips.CanGiveExperience(lastIp, master.Server, master.Name) Then
                Try
                    CreateForMaster(master)
                Catch ex As Exception
                    view.Log("Unexpected error: " & ex.ToString())
                End Try
            Else
                view.Log("IP " & lastIp & " already used on " & master.Server.Code & ". Skipping to next master.")
            End If
        Next
    End Sub

    Private Sub CreateForMaster(master As MasterAccount)
        Dim masterKey As String = FindMasterKey(master.Server, master.Name)
        If masterKey = "" OrElse control.MustStop Then Return
        Dim result As CreationResult
        Do
            Dim pupil As New Pupil With {
                .Name = NameGenerator.Generate(data.Names.Names), .Master = master.Name, .Server = master.Server, .Password = master.Password}
            result = Create(pupil, GraphicCode.Choose(data.Names.Graphics), masterKey, isRequested:=False)
        Loop While result.AlreadyExists AndAlso Not control.MustStop
        If Not result.AlreadyExists Then StoreResult(result)
    End Sub

    ''' <returns>False when the pupil was not created.</returns>
    Private Function CreateRequested(request As PupilRequest) As Boolean
        Dim masterKey As String = FindMasterKey(request.Server, request.Master)
        If control.MustStop Then Return False
        If masterKey = "" Then
            view.Log("The unique pupil " & request.Name & " was not created on " & request.Server.Code & ". Aborted at " & Date.Now)
            Return False
        End If
        Dim pupil As New Pupil With {
            .Name = request.Name, .Master = request.Master, .Server = request.Server, .Password = request.Password}
        Dim result As CreationResult = Create(pupil, request.GraphicCode, masterKey, isRequested:=True)
        If result.AlreadyExists Then
            view.Log("The unique pupil " & request.Name & " already exists on " & request.Server.Code & ". Aborted at " & Date.Now)
            Return False
        End If
        StoreResult(result)
        Return True
    End Function

    ''' <summary>Visits the page of a master and reads the key that a creation needs.</summary>
    ''' <returns>The key, or an empty text when no pupil can be created for this master now.</returns>
    Private Function FindMasterKey(server As GameServer, master As String) As String
        Dim check As BruteCheck = BruteCheck.Run(server, master)
        Select Case check.Status
            Case BruteStatus.ServerDown
                view.Log("There was a BE/TM on " & server.Code & ". Skipping to next master.")
            Case BruteStatus.UnknownPage
                view.Log("There was a network error with " & server.Code & " (check your delay!). Skipping to next master. | " & check.Details)
            Case BruteStatus.Missing
                view.Log("Could not find the master " & master & " on " & server.Code & ". Skipping to next master.")
            Case BruteStatus.IpBanned
                view.Log("Your IP was banned on " & server.Code & ". Skipping to next master.")
        End Select
        Return check.MasterKey
    End Function

    ''' <summary>Creates a pupil on its server, then gives it its password.</summary>
    ''' <param name="isRequested">The user asked for this very pupil: it gets its password in any case. The others only
    ''' get one when they gave experience.</param>
    Private Function Create(pupil As Pupil, graphicCode As String, masterKey As String, isRequested As Boolean) As CreationResult
        Dim result As New CreationResult With {.Pupil = pupil}
        Dim randomKey As String = SecurityKeys.NewRandomKey()
        Dim form As String = "name=" & pupil.Name & "&gfx=" & HttpUtility.UrlEncode(graphicCode) &
                             "&k=" & SecurityKeys.CreationKey(pupil.Name, graphicCode) & "&cpl=&m=" & HttpUtility.UrlEncode(randomKey)
        Dim magic As String = SecurityKeys.CreationMagic(pupil.Name, graphicCode, randomKey, masterKey, pupil.Master)
        Dim answer As GameResponse = GameHttp.Post(pupil.Server, pupil.Master, "create", form, magic)
        If answer.Body.StartsWith("ERR", StringComparison.Ordinal) Then
            view.Log(pupil.Name & " already exists on " & pupil.Server.Code & " (master: " & pupil.Master & ")")
            result.AlreadyExists = True
            Return result
        End If
        result.GaveExperience = ReadCell(pupil.Server, pupil.Master).GaveExperience(pupil.Name)
        If result.GaveExperience OrElse isRequested Then
            pupil.Id = ReadCell(pupil.Server, pupil.Name).Id
            SetPassword(pupil, answer.Cookie)
        End If
        Return result
    End Function

    Private Shared Function ReadCell(server As GameServer, brute As String) As CellPage
        Return New CellPage(GameHttp.GetPage(server, brute, "cellule", timeout:=15000).Body, server)
    End Function

    Private Shared Sub SetPassword(pupil As Pupil, cookie As String)
        GameHttp.GetPage(pupil.Server, pupil.Name, "setPass?pass=" & pupil.Password & "&pass2=" & pupil.Password, cookie, timeout:=15000)
        Dim login As GameResponse = GameHttp.LogIn(pupil.Server, pupil.Name, pupil.Password, cookie)
        GameHttp.GetPage(pupil.Server, pupil.Name, "init", login.Cookie, timeout:=15000)
    End Sub

    ''' <summary>Stores a pupil that gave experience, and the use of the internet address.</summary>
    Private Sub StoreResult(result As CreationResult)
        Dim pupil As Pupil = result.Pupil
        Dim description As String = pupil.Name & " created for master " & pupil.Master & " (" & pupil.Server.Code & "): "
        If result.GaveExperience Then
            pupil.Level = 1
            pupils.Add(pupil)
            _CreatedCount += 1
            view.Log(description & "XP pupil stored in the database.")
        Else
            view.Log(description & "not a XP pupil.")
        End If
        ips.Add(lastIp, pupil.Server, pupil.Master, result.GaveExperience)
    End Sub

    ''' <summary>Trains all the pupils, or waits for the end of the training that is already running.</summary>
    Private Sub TrainPupils()
        If Not trainer.IsRunning AndAlso view.ConfirmFights() Then trainer.Run(data.Fights)
        While trainer.IsRunning
            Thread.Sleep(200)
        End While
        view.ShowCreationState(WorkState.Running)
    End Sub

End Class
