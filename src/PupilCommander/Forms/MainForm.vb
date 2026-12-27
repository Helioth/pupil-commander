''' <summary>The main window: the masters, the buttons that start and stop the work, the statistics and the log.</summary>
Public Class MainForm
    Implements IWorkView

    Private Const MinimumDelay As Integer = 5

    ''' <summary>The fields of a master: they are named after its key, for example com1, pwdcom1, oncom1 and bmcom1.</summary>
    Private Class MasterFields
        Public ReadOnly Property Key As String
        Public ReadOnly Property Server As GameServer
        Public ReadOnly Property NameText As TextBox
        Public ReadOnly Property PasswordText As TextBox
        Public ReadOnly Property IsEnabled As CheckBox
        ''' <summary>Opens the brute manager for this master.</summary>
        Public ReadOnly Property ManagerButton As PictureBox

        Public Sub New(window As MainForm, master As MasterAccount)
            Key = master.Key
            Server = master.Server
            NameText = window.Find(Of TextBox)(Key)
            PasswordText = window.Find(Of TextBox)("pwd" & Key)
            IsEnabled = window.Find(Of CheckBox)("on" & Key)
            ManagerButton = window.Find(Of PictureBox)("bm" & Key)
        End Sub
    End Class

    Private ReadOnly history As New LogHistory
    Private ReadOnly control As New WorkControl
    Private allMasters As List(Of MasterFields)
    Private pupils As PupilStore
    Private trainer As PupilTrainer
    Private creator As PupilCreator
    ''' <summary>The last pupil that the user described entirely.</summary>
    Private singlePupilRequest As New PupilRequest
    Private isLoading As Boolean = True
    Private isStopping As Boolean

    Private ReadOnly Property Data As ProgramData
        Get
            Return ProgramData.Current
        End Get
    End Property

#Region "Opening and closing"

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ServicePointManager.Expect100Continue = False ' The servers of the game answered such requests with an error 417.
        ServicePointManager.DefaultConnectionLimit = 20
        ProgramData.Load(Path.ChangeExtension(Application.ExecutablePath, ".s3db"))
        pupils = New PupilStore(Data.Database)
        trainer = New PupilTrainer(Data.Database, Me, control)
        creator = New PupilCreator(Data, Me, control, trainer)

        Text = ProgramTitle
        TrayIcon.Text = ProgramTitle
        TrayIcon.Icon = My.Resources.cone
        allMasters = Data.Main.Masters.Select(Function(master) New MasterFields(Me, master)).ToList()
        ConnectButtons()
        ConnectMenuLinks()
        ShowSettings()
        ShowStatistics()
        CreateMissingResetter()
        ActiveControl = IpResetter
        IpResetter.Select(IpResetter.Text.Length, 0)
        isLoading = False
    End Sub

    Private Sub MainForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        SplashForm.Close()
        Activate()
        Dim arguments As String() = Environment.GetCommandLineArgs()
        If arguments.Contains("-fights") Then
            StartTraining()
        ElseIf arguments.Contains("-create") Then
            StartCreation()
        End If
    End Sub

    Private Sub ConnectButtons()
        For Each fields As MasterFields In allMasters
            AddHandler fields.NameText.TextChanged, Sub() ShowManagerButtons()
            AddHandler fields.ManagerButton.Click, Sub() BruteManagerForm.ShowBrute(fields.NameText.Text, fields.Server)
            HighlightUnderMouse(fields.ManagerButton, SharedImages.BruteManager, highlighted:=0)
        Next
        HighlightUnderMouse(BrowseResetter, SharedImages.Folder)
        HighlightUnderMouse(TestIpGetter, SharedImages.Download)
        HighlightUnderMouse(RefreshStatistics, SharedImages.Refresh)
        HighlightUnderMouse(OpenNames, SharedImages.Graphics)
        HighlightUnderMouse(OpenFaq, SharedImages.Help)
        HighlightUnderMouse(OpenFights, SharedImages.Fights)
        OpenLinksOutside(StatisticsView)
    End Sub

    ''' <summary>Writes an empty IP resetter for the user to fill in, when there is none yet.</summary>
    Private Sub CreateMissingResetter()
        Dim file As String = Path.Combine(Application.StartupPath, IpResetter.Text)
        If IO.File.Exists(file) Then Return
        IO.File.WriteAllText(file, String.Join(vbCrLf,
            "@echo off",
            "rem **************************************************************",
            "rem IP RESET BATCH FILE TO BE CONFIGURED USING THIS BAT FILE",
            "rem READ THE FAQ ON MYBRUTE.FORUMOTION.COM IF YOU NEED ASSISTANCE.",
            "rem **************************************************************",
            "rem ",
            "rem "))
    End Sub

    Private Sub MainForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If Data Is Nothing Then Return
        If HasUnsavedSettings() AndAlso Ask("There were some unsaved configuration changes." & vbCrLf &
                "Do you want to save them before closing?", "Unsaved configuration changes") Then SaveSettings()
        control.RequestStop()
        TrayIcon.Dispose()
    End Sub

    ''' <summary>Hides the minimised window: only the tray icon remains.</summary>
    Private Sub MainForm_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        If WindowState = FormWindowState.Minimized Then Hide()
    End Sub

    Private Sub TrayIcon_MouseClick(sender As Object, e As MouseEventArgs) Handles TrayIcon.MouseClick
        If WindowState <> FormWindowState.Minimized Then Return
        Show()
        WindowState = FormWindowState.Normal
    End Sub

#End Region

#Region "Settings"

    Private Sub ShowSettings()
        For Each master As MasterAccount In Data.Main.Masters
            Dim fields As MasterFields = FieldsOf(master)
            fields.NameText.Text = master.Name
            fields.PasswordText.Text = master.Password
            fields.IsEnabled.Checked = master.IsEnabled
        Next
        DelayText.Text = CStr(Data.Main.Delay)
        IpGetter.Text = Data.Main.IpGetter
        IpResetter.Text = Data.Main.IpResetter
        TrainWhileCreating.Checked = Data.Main.TrainWhileCreating
        ShowManagerButtons()
    End Sub

    Private Function FieldsOf(master As MasterAccount) As MasterFields
        Return allMasters.Single(Function(fields) fields.Key = master.Key)
    End Function

    Private Sub ShowManagerButtons()
        For Each fields As MasterFields In allMasters
            fields.ManagerButton.Visible = fields.NameText.Text.Trim() <> ""
        Next
    End Sub

    ''' <summary>Copies what the window shows to some settings.</summary>
    Private Sub ReadFields(settings As MainSettings)
        For Each master As MasterAccount In settings.Masters
            Dim fields As MasterFields = FieldsOf(master)
            master.Name = fields.NameText.Text
            master.Password = fields.PasswordText.Text
            master.IsEnabled = fields.IsEnabled.Checked
        Next
        settings.Delay = ReadDelay()
        settings.IpGetter = IpGetter.Text
        settings.IpResetter = IpResetter.Text
    End Sub

    Private Function HasUnsavedSettings() As Boolean
        Dim shown As MainSettings = MainSettings.Load(Data.Database)
        ReadFields(shown)
        Return Not shown.IsSameAs(Data.Main)
    End Function

    Private Sub SaveSettings()
        For Each fields As MasterFields In allMasters
            fields.NameText.Text = BruteName.Normalize(fields.NameText.Text)
        Next
        DelayText.Text = CStr(ReadDelay())
        ReadFields(Data.Main)
        Try
            Data.Main.Save(Data.Database)
        Catch ex As Exception
            Inform("Could not save the configuration due to the following error:" & vbCrLf & vbCrLf & ex.ToString(), "Error")
        End Try
    End Sub

    Private Sub SaveButton_Click(sender As Object, e As EventArgs) Handles SaveButton.Click
        SaveSettings()
        Inform("Configuration saved.", "Saved")
    End Sub

    Private Function ReadDelay() As Integer
        Dim delay As Integer
        Integer.TryParse(DelayText.Text, delay)
        Return Math.Max(delay, MinimumDelay)
    End Function

    Private Sub DelayText_TextChanged(sender As Object, e As EventArgs) Handles DelayText.TextChanged
        Dim digits As String = DigitsOf(DelayText.Text)
        If digits <> DelayText.Text Then DelayText.Text = digits
    End Sub

    Private Sub DelayText_Leave(sender As Object, e As EventArgs) Handles DelayText.Leave
        DelayText.Text = CStr(ReadDelay())
    End Sub

    ''' <summary>Saves this choice at once: it can change while pupils are being created.</summary>
    Private Sub TrainWhileCreating_CheckedChanged(sender As Object, e As EventArgs) Handles TrainWhileCreating.CheckedChanged
        If isLoading Then Return
        If TrainWhileCreating.Checked Then
            ConfirmFights()
            RequireSkipping()
        End If
        Data.Main.TrainWhileCreating = TrainWhileCreating.Checked
        Data.Main.Save(Data.Database)
    End Sub

    ''' <summary>The training between two creations must leave out the banned servers and the pupils already trained.</summary>
    Private Sub RequireSkipping()
        If Data.Fights.SkipBannedServers AndAlso Data.Fights.SkipRecentlyTrained Then Return
        Inform("Option to run fights while creating pupils is enabled." & vbCrLf &
               "This option requires to enable following two options in the fights configuration:" & vbCrLf &
               " - " & FightsForm.SkipBanned.Text & vbCrLf & " - " & FightsForm.SkipTrained.Text & vbCrLf & vbCrLf &
               "The options above are now temporarily turned on." & vbCrLf &
               "If you do not want to see this message again, turn these options definitively on by saving the fights configuration.",
               "Configuration aligned")
        Data.Fights.SkipBannedServers = True
        Data.Fights.SkipRecentlyTrained = True
        FightsForm.SkipBanned.Checked = True
        FightsForm.SkipTrained.Checked = True
    End Sub

    Private Sub BrowseResetter_Click(sender As Object, e As EventArgs) Handles BrowseResetter.Click
        ResetterDialog.Title = "Please select your IP resetter (must be located in the same folder as the tool)"
        ResetterDialog.InitialDirectory = Application.StartupPath
        ResetterDialog.FileName = IpResetter.Text
        If ResetterDialog.ShowDialog() = DialogResult.OK Then IpResetter.Text = Path.GetFileName(ResetterDialog.FileName)
    End Sub

    Private Sub TestIpGetter_Click(sender As Object, e As EventArgs) Handles TestIpGetter.Click
        If Not IpGetter.Text.StartsWith("http://", StringComparison.Ordinal) Then
            Inform("This is not a valid IP Getter URL." & vbCrLf & "The URL should start with 'http://'.", "Valid IP getter")
            Return
        End If
        Dim address As String = IpAddress.FindIn(HttpUtility.UrlDecode(WebPage.Download(IpGetter.Text)))
        If address <> "" Then
            Inform("IP getter is working." & vbCrLf & "Your IP is: " & address, "Valid IP getter")
        Else
            Inform("Not a valid IP getter." & vbCrLf & "Could not read your IP address out of the HTML page." & vbCrLf &
                   "Please try another one.", "Invalid IP getter")
        End If
    End Sub

#End Region

#Region "Creation and training"

    Private Sub CreateButton_Click(sender As Object, e As EventArgs) Handles CreateButton.Click
        StartCreation()
    End Sub

    Private Sub StartCreation()
        If creator.IsRunning OrElse isStopping OrElse Not CanCreate() Then Return
        ShowStatistics()
        control.Reset()
        If SinglePupil.Checked Then
            RunInBackground(Sub()
                                creator.RunOnce(singlePupilRequest)
                                RunOnWindow(Sub() SinglePupil.Checked = False)
                            End Sub)
        Else
            RunInBackground(Sub() creator.Run(Application.StartupPath))
        End If
    End Sub

    ''' <summary>Checks everything that the creation of pupils needs, and tells the user what is missing.</summary>
    Private Function CanCreate() As Boolean
        If IpGetter.Text.Trim() = "" OrElse IpResetter.Text.Trim() = "" Then
            Inform("You need to define an IP Getter and an IP Resetter.", "Missing configuration parameter")
            Return False
        End If
        If Not File.Exists(Path.Combine(Application.StartupPath, IpResetter.Text)) Then
            Inform("The IP resetter file was not found." & vbCrLf &
                   "Please be sure it is located in the same directory as this file and retry.", "IP resetter file not found")
            Return False
        End If
        If trainer.IsRunning Then
            Inform("Please first stop pupil training before starting pupil creation.", "Fights already running")
            Return False
        End If
        If HasUnsavedSettings() Then
            Select Case AskOrCancel("There were some unsaved configuration changes." & vbCrLf & "Do you want to:" & vbCrLf &
                                    " - save and use them (click on 'Yes')," & vbCrLf &
                                    " - discard and instead use the last saved configuration (click on 'No')," & vbCrLf &
                                    " - abort pupil creation (click on 'Cancel').", "Unsaved configuration changes")
                Case MsgBoxResult.Yes
                    SaveSettings()
                Case MsgBoxResult.No
                    Data.ReloadMain()
                    ShowSettings()
                Case Else
                    Return False
            End Select
        End If
        If Not Data.Main.HasEnabledMaster Then
            Inform("Not a single master was selected for pupilling." & vbCrLf &
                   "Please select at least one of them by enabling the corresponding checkbox.", "No master selected")
            Return False
        End If
        Return True
    End Function

    ''' <summary>The same button starts, pauses and resumes the training. It also ends a pause of the scheduler.</summary>
    Private Sub FightsButton_Click(sender As Object, e As EventArgs) Handles FightsButton.Click
        If isStopping Then Return
        If creator.IsWaitingForSchedule Then
            creator.LeavePause()
        ElseIf trainer.IsRunning Then
            control.IsPaused = Not control.IsPaused
            ShowTrainingState(If(control.IsPaused, WorkState.Paused, WorkState.Running))
            If control.IsPaused Then Log("Paused training at " & Date.Now & ". Paused at pupil " & trainer.Progress & ".")
        ElseIf creator.IsRunning AndAlso Not Data.Main.TrainWhileCreating Then
            Inform("Please first stop pupil creation before starting pupil training.", "Pupil creation already running")
        Else
            StartTraining()
        End If
    End Sub

    Private Sub StartTraining()
        If trainer.IsRunning OrElse Not ConfirmFights() Then Return
        If Not creator.IsRunning Then control.Reset()
        RunInBackground(Sub() trainer.Run(Data.Fights))
    End Sub

    Private Shared Sub RunInBackground(work As ThreadStart)
        Dim worker As New Thread(work) With {.IsBackground = True}
        worker.Start()
    End Sub

    Private Sub StopButton_Click(sender As Object, e As EventArgs) Handles StopButton.Click
        Dim wasCreating As Boolean = creator.IsRunning
        Dim wasTraining As Boolean = trainer.IsRunning
        If isStopping OrElse Not (wasCreating OrElse wasTraining) Then Return
        isStopping = True
        LogProgress("Aborting " & If(wasCreating, "pupilling", "training") & ". Please wait...")
        StopButton.BackColor = Color.Gray
        control.RequestStop()
        While creator.IsRunning OrElse trainer.IsRunning
            Application.DoEvents() ' The work shows its last messages in this window.
            Thread.Sleep(20)
        End While
        If wasCreating Then
            Log("Aborted pupilling at " & Date.Now & ". On the whole " & creator.CreatedCount.ToString("##,##0") & " XP pupils created.")
            ShowStatistics()
        End If
        If wasTraining Then Log("Aborted training at " & Date.Now & ". Stopped at pupil " & trainer.Progress & ".")
        StopButton.BackColor = Color.Maroon
        isStopping = False
    End Sub

#End Region

#Region "What the background work shows"

    ''' <summary>Runs an action on the thread of the window, without waiting for its end.</summary>
    Private Sub RunOnWindow(action As Action)
        If IsDisposed OrElse Not IsHandleCreated Then Return
        If InvokeRequired Then
            BeginInvoke(action)
        Else
            action()
        End If
    End Sub

    Public Sub Log(message As String) Implements IWorkView.Log
        RunOnWindow(Sub() AddToHistory(message, isTemporary:=False))
    End Sub

    Public Sub LogProgress(message As String) Implements IWorkView.LogProgress
        RunOnWindow(Sub() AddToHistory(message, isTemporary:=True))
    End Sub

    Private Sub AddToHistory(message As String, isTemporary As Boolean)
        history.Add(message, isTemporary)
        LogView.Text = history.ToString()
        LogView.Refresh()
    End Sub

    Public Sub ShowStatistics() Implements IWorkView.ShowStatistics
        RunOnWindow(Sub() StatisticsView.DocumentText = StatisticsPage.Build(Data.Database))
    End Sub

    Public Sub ShowCreationState(state As WorkState) Implements IWorkView.ShowCreationState
        RunOnWindow(Sub()
                 CreateButton.BackColor = If(state = WorkState.Idle, Color.Maroon, Color.DarkGreen)
                 ShowTrayIcon(state)
             End Sub)
    End Sub

    Public Sub ShowTrainingState(state As WorkState) Implements IWorkView.ShowTrainingState
        RunOnWindow(Sub()
                 FightsButton.Text = {"FIGHTS", "PAUSE", "RESUME"}(state)
                 FightsButton.BackColor = {Color.Maroon, Color.DarkGreen, Color.DarkBlue}(state)
                 ShowTrayIcon(If(state = WorkState.Idle AndAlso creator.IsRunning, WorkState.Running, state))
             End Sub)
    End Sub

    Private Sub ShowTrayIcon(state As WorkState)
        TrayIcon.Icon = {My.Resources.cone, My.Resources.cone2, My.Resources.cone3}(state)
    End Sub

    Public Function ConfirmFights() As Boolean Implements IWorkView.ConfirmFights
        If Not Data.Main.WarnBeforeFights Then Return True
        Return CBool(Invoke(Function() FightsWarningForm.Confirm(Data)))
    End Function

    Public Function ConfirmRemoval(missing As IReadOnlyList(Of Pupil)) As Boolean Implements IWorkView.ConfirmRemoval
        If Data.Main.EraseWithoutAsking Then Return True
        Return CBool(Invoke(Function() ConfirmDeletionForm.Confirm(Data, missing)))
    End Function

#End Region

#Region "Other windows and links"

    Private Sub RefreshStatistics_Click(sender As Object, e As EventArgs) Handles RefreshStatistics.Click
        ShowStatistics()
    End Sub

    Private Sub SinglePupil_CheckedChanged(sender As Object, e As EventArgs) Handles SinglePupil.CheckedChanged
        If Not SinglePupil.Checked Then Return
        Dim window As SinglePupilForm = SinglePupilForm
        window.Request = singlePupilRequest
        AddHandler window.FormClosed,
            Sub()
                singlePupilRequest = window.Request
                SinglePupil.Checked = window.IsAccepted
            End Sub
        window.Show()
    End Sub

    Private Sub OpenNames_Click(sender As Object, e As EventArgs) Handles OpenNames.Click
        NamesAndGraphicsForm.Show()
    End Sub

    Private Sub OpenFights_Click(sender As Object, e As EventArgs) Handles OpenFights.Click
        FightsForm.Show()
    End Sub

    Private Sub OpenDatabaseManager(sender As Object, e As EventArgs) Handles DatabaseButton.Click, DatabaseManagerMenuItem.Click
        DatabaseManagerForm.Show()
    End Sub

    Private Sub OpenFaqWindow(sender As Object, e As EventArgs) Handles OpenFaq.Click, FaqMenuItem.Click
        FaqForm.Show()
    End Sub

    Private Sub BruteManagerMenuItem_Click(sender As Object, e As EventArgs) Handles BruteManagerMenuItem.Click
        BruteManagerForm.Show()
    End Sub

    Private Sub SearchEngineMenuItem_Click(sender As Object, e As EventArgs) Handles SearchEngineMenuItem.Click
        SearchEngineForm.Show()
    End Sub

    Private Sub OfflinePredictorMenuItem_Click(sender As Object, e As EventArgs) Handles OfflinePredictorMenuItem.Click
        OfflinePredictorForm.Show()
    End Sub

    Private Sub VersionHistoryMenuItem_Click(sender As Object, e As EventArgs) Handles VersionHistoryMenuItem.Click
        VersionHistoryForm.Show()
    End Sub

    Private Sub AboutMenuItem_Click(sender As Object, e As EventArgs) Handles AboutMenuItem.Click
        AboutForm.Show()
    End Sub

    Private Sub StoredIpMenuItem_Click(sender As Object, e As EventArgs) Handles StoredIpMenuItem.Click
        Inform(New IpStore(Data.Database).BuildReport(), "IP persistent storage statistics")
    End Sub

    Private Sub ExitMenuItem_Click(sender As Object, e As EventArgs) Handles ExitMenuItem.Click
        Close()
    End Sub

    Private Sub LogMenu_Click(sender As Object, e As EventArgs) Handles LogMenu.Click
        LogView.Copy()
    End Sub

    ''' <summary>Gives their web pages to the menu entries that only open one.</summary>
    Private Sub ConnectMenuLinks()
        Const Forum As String = "http://" & ForumName & "/"
        Dim pages As New Dictionary(Of ToolStripMenuItem, String) From {
            {BrutalComboMenuItem, Forum & "cheats-scripts-f13/releasebrutal-combo-v1201-com-es-fr-t2713.htm"},
            {DatabaseAnalysisToolMenuItem, Forum & "general-discussion-f1/db-s-to-excel-t7084.htm#94120"},
            {ElBrutoManagerMenuItem, "http://userscripts.org/scripts/show/47494"},
            {EumigensBrutalComboDecrypterMenuItem, Forum & "cheats-scripts-f13/tutorial-eumigen-s-brutal-combo-decrypter-v-103-final-t6049.htm"},
            {IndreSimpleBruteTrainerMenuItem, Forum & "cheats-scripts-f13/simple-brute-trainer-t8335.htm"},
            {LaBruteManagerMenuItem, "http://userscripts.org/scripts/show/52894"},
            {ListOfAvailableToolsMenuItem, Forum & "general-discussion-f1/my-list-of-tools-and-valued-topics-t7926.htm"},
            {MyBruteAdvancedFAQMenuItem, Forum & "tips-tricks-f12/compilation-of-advanced-guides-t8715.htm"},
            {MyBruteBeginnersFAQMenuItem, Forum & "tips-tricks-f12/beginners-faq-t370.htm"},
            {MyBruteClanRankingsMenuItem, Forum & "t9775-release-mybrute-clan-ranking"},
            {MyBruteCloneSearcherMenuItem, Forum & "cheats-scripts-f13/how-to-find-your-dream-brute-without-analyzing-your-bc-database-t7272-15.htm#98673"},
            {MyBruteFightOfflineMenuItem, Forum & "general-discussion-f1/release-mybrute-fight-offline-t8621.htm#112220"},
            {MyBruteListManagerMenuItem, Forum & "t10439-release-mybrute-list-manager-xp-pupil-n-fights#140281"},
            {MyBruteManagerMenuItem, "http://userscripts.org/scripts/show/46848"},
            {MyBruteRankingsDIYMenuItem, Forum & "general-discussion-f1/release-mybrute-rankings-diy-do-it-yourself-t7508.htm#98170"},
            {MyBruteSearchEngineMenuItem, Forum & "cheats-scripts-f13/release-mybrute-search-engine-t7712.htm#100467"},
            {MyBruteTournamentTitleProbabilitiesMenuItem, Forum & "general-discussion-f1/release-mybrute-tournament-title-probabilities-t8414.htm#109276"},
            {MyBruteTournamentTrackerMenuItem, Forum & "general-discussion-f1/release-mybrute-tournament-tracker-t7509.htm#98171"},
            {OontackToolsMenuItem, Forum & "cheats-scripts-f13/final-fix-oontack-tools-t7381.htm#96687"},
            {PupillingScriptMenuItem, Forum & "t10032-com-fr-es-de-browser-pupilling-script-com-fr-es-de-server-free-bc-trainer#133907"},
            {UpdateMenuItem, Forum & "t12810-release-pupil-commander#174842"},
            {WincomboMenuItem, Forum & "t11323-wincombo-new-pupiling-program-english-tutorial#157694"}
        }
        For Each page As KeyValuePair(Of ToolStripMenuItem, String) In pages
            AddHandler page.Key.Click, Sub() OpenInBrowser(page.Value)
        Next
    End Sub

#End Region

End Class
