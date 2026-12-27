''' <summary>The settings of the fights and the list of opponents.</summary>
Public Class FightsForm

    ''' <summary>The four fields of a daily pause.</summary>
    Private Class PauseFields
        Public Property FromHour As NumericUpDown
        Public Property FromMinute As NumericUpDown
        Public Property ToHour As NumericUpDown
        Public Property ToMinute As NumericUpDown

        Public ReadOnly Property All As NumericUpDown()
            Get
                Return {FromHour, FromMinute, ToHour, ToMinute}
            End Get
        End Property

        Public Sub Show(pause As DailyPause)
            FromHour.Value = pause.FromHour
            FromMinute.Value = pause.FromMinute
            ToHour.Value = pause.ToHour
            ToMinute.Value = pause.ToMinute
        End Sub

        Public Function Read(isEnabled As Boolean) As DailyPause
            Return New DailyPause With {
                .IsEnabled = isEnabled,
                .FromHour = CInt(FromHour.Value), .FromMinute = CInt(FromMinute.Value),
                .ToHour = CInt(ToHour.Value), .ToMinute = CInt(ToMinute.Value)
            }
        End Function
    End Class

    Private firstPauseFields As PauseFields
    Private secondPauseFields As PauseFields
    Private firstPauseControls As Control()
    Private secondPauseControls As Control()
    Private savedText As String
    ''' <summary>True when the user changed the opponents without checking their levels.</summary>
    Private areLevelsOutdated As Boolean
    Private isLoading As Boolean = True
    Private isChecking As Boolean

    Private ReadOnly Property Data As ProgramData
        Get
            Return ProgramData.Current
        End Get
    End Property

#Region "Opening and closing"

    Private Sub FightsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = "Fights and opponents manager - " & ProgramTitle
        firstPauseFields = New PauseFields With {
            .FromHour = FromHour1, .FromMinute = FromMinute1, .ToHour = ToHour1, .ToMinute = ToMinute1}
        secondPauseFields = New PauseFields With {
            .FromHour = FromHour2, .FromMinute = FromMinute2, .ToHour = ToHour2, .ToMinute = ToMinute2}
        firstPauseControls = {PauseLabel, FromLabel1, ToLabel1, FromHourLabel1, FromMinuteLabel1, ToHourLabel1, ToMinuteLabel1, SecondPause}
        firstPauseControls = firstPauseControls.Concat(firstPauseFields.All).ToArray()
        secondPauseControls = {FromLabel2, ToLabel2, FromHourLabel2, FromMinuteLabel2, ToHourLabel2, ToMinuteLabel2}
        secondPauseControls = secondPauseControls.Concat(secondPauseFields.All).ToArray()
        HighlightUnderMouse(RefreshOpponents, SharedImages.Refresh)
        HighlightUnderMouse(OpponentsHelp, SharedImages.Help)
        OpenLinksOutside(OpponentsView)
        ShowSettings()
        ShowOpponents(Data.Opponents)
        savedText = OpponentsText.Text
        ConnectPauseFields(firstPauseFields)
        ConnectPauseFields(secondPauseFields)
        ActiveControl = OpponentsText
        OpponentsText.Select(OpponentsText.Text.Length, 0)
        isLoading = False
    End Sub

    Private Sub FightsForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If isChecking Then
            e.Cancel = True
            Return
        End If
        If ReadFields().IsSameAs(Data.Fights) AndAlso OpponentsText.Text = savedText Then Return
        If Not Ask("There were some unsaved configuration changes." & vbCrLf & "Do you want to save them before closing the form?",
                   "Unsaved configuration changes") Then Return
        If areLevelsOutdated AndAlso Ask(
            "You changed the opponents on the left pane, but you didn't update their levels by clicking on 'CHECK YOUR OPPONENTS'." & vbCrLf &
            "Click on 'No' to save them as they are or click on 'YES' to first update the levels of your opponents list before save.",
            "Unsaved configuration changes") Then CheckOpponents()
        SaveAll()
    End Sub

    Private Sub ExitButton_Click(sender As Object, e As EventArgs) Handles ExitButton.Click
        Close()
    End Sub

#End Region

#Region "Settings"

    Private Sub ShowSettings()
        Dim settings As FightSettings = Data.Fights
        ThreadCount.Text = CStr(settings.ThreadCount)
        SkipTrained.Checked = settings.SkipRecentlyTrained
        HoursBetween.Text = CStr(settings.HoursBetweenTrainings)
        SkipBanned.Checked = settings.SkipBannedServers
        HighestFirst.Checked = settings.HighestLevelFirst
        EraseMissing.Checked = settings.EraseMissingPupils
        StopWhenStuck.Checked = settings.StopWhenStuck
        UseServerOrder.Checked = settings.UseServerOrder
        ServerOrder.Text = settings.ServerOrder
        FirstPause.Checked = settings.FirstPause.IsEnabled
        SecondPause.Checked = settings.SecondPause.IsEnabled
        firstPauseFields.Show(settings.FirstPause)
        secondPauseFields.Show(settings.SecondPause)
        TrainedServers.Items.Clear()
        For Each server As GameServer In GameServer.All
            TrainedServers.Items.Add(server.Code, settings.TrainedServers(server.Index))
        Next
        ShowUsefulFields()
    End Sub

    Private Function ReadFields() As FightSettings
        Return New FightSettings With {
            .ThreadCount = CInt(ThreadCount.Text),
            .SkipRecentlyTrained = SkipTrained.Checked,
            .HoursBetweenTrainings = CInt(HoursBetween.Text),
            .SkipBannedServers = SkipBanned.Checked,
            .HighestLevelFirst = HighestFirst.Checked,
            .EraseMissingPupils = EraseMissing.Checked,
            .StopWhenStuck = StopWhenStuck.Checked,
            .TrainedServers = GameServer.All.Select(Function(server) TrainedServers.GetItemChecked(server.Index)).ToArray(),
            .UseServerOrder = UseServerOrder.Checked,
            .ServerOrder = ServerOrder.Text,
            .FirstPause = firstPauseFields.Read(FirstPause.Checked),
            .SecondPause = secondPauseFields.Read(SecondPause.Checked)
        }
    End Function

    ''' <summary>Hides the fields that the current choices make useless.</summary>
    Private Sub ShowUsefulFields() Handles SkipTrained.CheckedChanged, UseServerOrder.CheckedChanged,
                                           FirstPause.CheckedChanged, SecondPause.CheckedChanged
        If firstPauseControls Is Nothing Then Return
        HoursLabel.Visible = SkipTrained.Checked
        HoursBetween.Visible = SkipTrained.Checked
        ServerOrder.Visible = UseServerOrder.Checked
        firstPauseControls.SetVisible(FirstPause.Checked)
        secondPauseControls.SetVisible(FirstPause.Checked AndAlso SecondPause.Checked)
    End Sub

    Private Sub ConnectPauseFields(fields As PauseFields)
        For Each field As NumericUpDown In fields.All
            AddHandler field.ValueChanged, Sub(sender, e) CorrectPause(fields, DirectCast(sender, NumericUpDown))
        Next
    End Sub

    ''' <summary>Goes from 23 to 0 for the hours and from 59 to 0 for the minutes, and keeps the end after the start.</summary>
    Private Shared Sub CorrectPause(fields As PauseFields, changed As NumericUpDown)
        Dim isHour As Boolean = changed Is fields.FromHour OrElse changed Is fields.ToHour
        Dim limit As Integer = If(isHour, 24, 60)
        If changed.Value >= limit Then changed.Value = 0
        If changed.Value < 0 Then changed.Value = limit - 1
        Dim start As Decimal = fields.FromHour.Value * 60 + fields.FromMinute.Value
        If start <= fields.ToHour.Value * 60 + fields.ToMinute.Value Then Return
        If changed Is fields.FromHour OrElse changed Is fields.FromMinute Then
            fields.FromHour.Value = fields.ToHour.Value
            fields.FromMinute.Value = fields.ToMinute.Value
        Else
            fields.ToHour.Value = fields.FromHour.Value
            fields.ToMinute.Value = fields.FromMinute.Value
        End If
    End Sub

    Private Sub SaveButton_Click(sender As Object, e As EventArgs) Handles SaveButton.Click
        If isChecking Then Return
        If areLevelsOutdated Then
            Select Case AskOrCancel(
                "You changed the opponents on the left pane, but you didn't update their levels by clicking on 'CHECK YOUR OPPONENTS'." & vbCrLf &
                "Click on:" & vbCrLf & vbCrLf & "  'NO' to save them as they are," & vbCrLf &
                "  'YES' to first update the levels of your opponents list before save" & vbCrLf &
                "  'CANCEL' to abort saving anything", "Unsaved configuration changes")
                Case MsgBoxResult.Yes
                    CheckOpponents()
                Case MsgBoxResult.Cancel
                    Return
            End Select
        End If
        SaveAll()
    End Sub

    Private Sub SaveAll()
        Data.Fights = ReadFields()
        Data.Fights.Save(Data.Database)
        Data.Opponents = OpponentList.Parse(OpponentsText.Text)
        Call New OpponentStore(Data.Database).ReplaceAll(Data.Opponents)
        savedText = OpponentsText.Text
        Inform("Configuration and opponents saved.", "Saved")
    End Sub

#End Region

#Region "Opponents"

    ''' <summary>Shows sorted opponents, as a text on the left and as a page on the right.</summary>
    Private Sub ShowOpponents(opponents As IReadOnlyList(Of Opponent))
        OpponentsText.Text = OpponentList.ToText(opponents)
        OpponentsView.DocumentText = OpponentsPage.Build(opponents)
        areLevelsOutdated = False
    End Sub

    Private Sub OpponentsText_TextChanged(sender As Object, e As EventArgs) Handles OpponentsText.TextChanged
        areLevelsOutdated = True
    End Sub

    Private Sub RefreshOpponents_Click(sender As Object, e As EventArgs) Handles RefreshOpponents.Click
        OpponentsView.DocumentText = OpponentsPage.Build(OpponentList.Sort(OpponentList.Parse(OpponentsText.Text)))
    End Sub

    Private Sub CheckOpponentsButton_Click(sender As Object, e As EventArgs) Handles CheckOpponentsButton.Click
        If Not isChecking Then CheckOpponents()
    End Sub

    ''' <summary>Reads the current level of every opponent and sorts the list again.</summary>
    Private Sub CheckOpponents()
        Dim opponents As List(Of Opponent) = OpponentList.Parse(OpponentsText.Text)
        If opponents.Count = 0 Then Return
        isChecking = True
        Try
            ShowProgress("Please wait while downloading " & opponents.Count & " opponents...")
            CellDownload.ReadLevels(opponents, CInt(ThreadCount.Text),
                Sub(count) ShowProgress("Downloading opponent<br>" & count & "/" & opponents.Count & " (" & (count / opponents.Count).ToString("0.0%") & ")"))
            ShowOpponents(OpponentList.Sort(opponents))
        Catch ex As Exception
            ReportError(ex)
        Finally
            isChecking = False
        End Try
    End Sub

    Private Sub ShowProgress(message As String)
        OpponentsView.DocumentText = HtmlPage.Message(message)
        Application.DoEvents()
    End Sub

    Private Sub OpponentsHelp_Click(sender As Object, e As EventArgs) Handles OpponentsHelp.Click
        Inform("In order to properly run fights, you need for each server 6 opponents at level 0 and 3 opponents at level > 0." & vbCrLf &
               "In order to maximize chances of winning against an opponent and still get 2 points for a victory, if n is the level of your pupil " &
               "then it will fight against opponents of level n-2 >= 0.", "Information")
    End Sub

#End Region

    ''' <summary>Draws the tabs in the colours of the program; Windows would draw them in grey.</summary>
    Private Sub SettingsTabs_DrawItem(sender As Object, e As DrawItemEventArgs) Handles SettingsTabs.DrawItem
        Dim lightColor As Color = Color.FromArgb(250, 248, 195)
        Dim isSelected As Boolean = (e.State And DrawItemState.Selected) <> 0
        Dim tab As Rectangle = SettingsTabs.GetTabRect(e.Index)
        If isSelected Then tab.Inflate(2, 2)
        Dim lastTab As Rectangle = SettingsTabs.GetTabRect(SettingsTabs.TabCount - 1)
        Dim emptyPart As New Rectangle(lastTab.Right, lastTab.Y - 5, SettingsTabs.Width - lastTab.Right, lastTab.Height + 5)
        Using light As New SolidBrush(lightColor), dark As New SolidBrush(Color.Maroon),
              centered As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            e.Graphics.FillRectangle(If(isSelected, dark, light), tab)
            e.Graphics.DrawString(SettingsTabs.TabPages(e.Index).Text, e.Font, If(isSelected, light, dark), tab, centered)
            e.Graphics.FillRectangle(light, emptyPart)
        End Using
    End Sub

End Class
