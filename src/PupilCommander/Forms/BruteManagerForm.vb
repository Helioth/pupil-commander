''' <summary>Shows everything about a brute and its tournament of the day, tests or changes its password, registers it for the next
''' tournament and adds it to the database.</summary>
Public Class BruteManagerForm

    Private Const MinimumPassword As Integer = 4
    Private Const MaximumPassword As Integer = 20

    Private Shared ReadOnly EmptyCell As Color = Color.FromArgb(250, 242, 175)
    Private Shared ReadOnly GoodCell As Color = Color.LightGreen
    Private Shared ReadOnly NeutralCell As Color = Color.Yellow
    Private Shared ReadOnly BadCell As Color = Color.Salmon

    ' From the best title, number 0, to number 10.
    Private Shared ReadOnly TitlePictures As Image() = {
        My.Resources.r21, My.Resources.r20, My.Resources.r19, My.Resources.r18, My.Resources.r17, My.Resources.r16,
        My.Resources.r15, My.Resources.r14, My.Resources.r13, My.Resources.r12, My.Resources.r11
    }

    ' The brute that was downloaded, or Nothing.
    Private cell As CellPage
    Private tournament As Tournament
    Private isInDatabase As Boolean

    Private Sub BruteManagerForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = "Brute Manager - " & ProgramTitle
        HighlightUnderMouse(OpenPredictor, SharedImages.Chart)
        For hour As Integer = Tournament.FirstHour To Tournament.LastHour
            Dim fightHour As Integer = hour
            React(HourCell(hour), Sub() ShowFight(fightHour))
            React(LevelCell(hour), Sub() ShowOpponent(fightHour))
            React(NameCell(hour), Sub() ShowOpponent(fightHour))
        Next
        PasswordText.Text = ""
        NewPasswordText.Text = ""
        Forget()
        Activate()
    End Sub

    ''' <summary>Opens the window with the name of a brute.</summary>
    Public Sub ShowBrute(name As String, server As GameServer)
        Show()
        NameText.Text = name
        ServerChoice.SelectedItem = server.Code
        ReadStoredPassword()
        Activate()
    End Sub

    Private ReadOnly Property Server As GameServer
        Get
            Return GameServer.FromCode(CStr(ServerChoice.SelectedItem))
        End Get
    End Property

    Private ReadOnly Property Brute As String
        Get
            Return BruteName.Normalize(NameText.Text)
        End Get
    End Property

    Private ReadOnly Property IsBruteChosen As Boolean
        Get
            Return NameText.Text.Trim() <> "" AndAlso Server IsNot Nothing
        End Get
    End Property

#Region "Tournament cells"

    Private Function HourCell(hour As Integer) As Label
        Return Me.Find(Of Label)("Hour" & hour)
    End Function

    Private Function LevelCell(hour As Integer) As Label
        Return Me.Find(Of Label)("Level" & hour)
    End Function

    Private Function NameCell(hour As Integer) As Label
        Return Me.Find(Of Label)("Name" & hour)
    End Function

    ''' <summary>Makes a cell lighter under the mouse and lets the user click on it.</summary>
    Private Shared Sub React(label As Label, onClick As Action)
        Dim normalColor As Color
        AddHandler label.MouseEnter,
            Sub()
                normalColor = label.BackColor
                label.BackColor = Color.FromArgb(Lighten(normalColor.R), Lighten(normalColor.G), Lighten(normalColor.B))
            End Sub
        AddHandler label.MouseLeave, Sub() label.BackColor = normalColor
        AddHandler label.Click, Sub() onClick()
    End Sub

    Private Shared Function Lighten(component As Byte) As Integer
        Return Math.Min(component + 50, 250)
    End Function

    Private Function FindFight(hour As Integer) As TournamentFight
        Dim fight As TournamentFight = Nothing
        If tournament IsNot Nothing Then tournament.Fights.TryGetValue(hour, fight)
        Return If(fight Is Nothing OrElse fight.OpponentName = "", Nothing, fight)
    End Function

    ''' <summary>Shows the opponent in the offline predictor.</summary>
    Private Sub ShowOpponent(hour As Integer)
        Dim fight As TournamentFight = FindFight(hour)
        If fight IsNot Nothing Then OfflinePredictorForm.ShowBrute(fight.OpponentId, fight.OpponentName, Server.Code, fight.OpponentLevel)
    End Sub

    ''' <summary>Shows the fight in the browser, or a simulation of it when it is still to come.</summary>
    Private Sub ShowFight(hour As Integer)
        Dim fight As TournamentFight = FindFight(hour)
        If fight Is Nothing Then Return
        If fight.Url <> "" Then
            OpenInBrowser(fight.Url)
        ElseIf fight.Outcome = FightOutcome.Upcoming Then
            OpenInBrowser("http://labrutetools.fr.cr/?page=simuoff&seed=" & RandomNumbers.Between(1, 999999) &
                          "&nombrutea1=" & Brute & "&nombrutea2=" & fight.OpponentName &
                          "&gfxa1=" & HttpUtility.UrlEncode(cell.GraphicCode) & "&gfxa2=" & HttpUtility.UrlEncode(fight.OpponentGraphicCode) &
                          "&levela1=" & cell.Level & "&levela2=" & fight.OpponentLevel & "&ida1=" & cell.Id & "&ida2=" & fight.OpponentId &
                          "&nombruteb1=&nombruteb2=&gfxb1=&gfxb2=&levelb1=&levelb2=&idb1=&idb2=")
        End If
    End Sub

    Private Sub ShowFightRow(hour As Integer, fight As TournamentFight)
        HourCell(hour).BackColor = If(fight.Outcome = FightOutcome.Won, GoodCell, If(fight.Outcome = FightOutcome.Lost, BadCell, NeutralCell))
        LevelCell(hour).BackColor = If(fight.OpponentLevel > cell.Level, BadCell, If(fight.OpponentLevel < cell.Level, GoodCell, NeutralCell))
        LevelCell(hour).Text = fight.OpponentLevel.ToString()
        NameCell(hour).Text = fight.OpponentName
        For Each label As Label In {HourCell(hour), LevelCell(hour), NameCell(hour)}
            OpponentTip.SetToolTip(label, fight.OpponentName)
        Next
    End Sub

#End Region

    Private Sub DownloadButton_Click(sender As Object, e As EventArgs) Handles DownloadButton.Click
        If Not CheckBrute() Then Return
        Dim page As New CellPage(WebPage.Download(Server.CellUrl(Brute)), Server)
        If Not page.HasBrute Then
            Inform("The specified brute doesn't exist on that server." & vbCrLf & "Nothing downloaded.", "Brute does not exist")
            Return
        End If
        Forget()
        cell = page
        tournament = cell.ReadTournament(Brute)
        If tournament.Status = TournamentStatus.Ongoing Then CellDownload.ReadOpponents(tournament, Server)
        ShowInformation()
        ReadStoredPassword()
    End Sub

    ''' <summary>Checks that the fields are filled in, that the server works and that the brute exists.</summary>
    Private Function CheckBrute() As Boolean
        NameText.Text = Brute
        If NameText.Text = "" Then
            Inform("You must enter a name for your brute." & vbCrLf & "Please change parameters and retry.", "Enter a brute name")
            Return False
        End If
        If Server Is Nothing Then
            Inform("You must select a server for your brute." & vbCrLf & "Please change parameters and retry.", "Select a server")
            Return False
        End If
        Return CheckAndReport(Server, Brute, "Brute")
    End Function

    Private Sub ShowInformation()
        Dim level As Integer = Math.Max(0, cell.Level)
        IdText.Text = cell.Id.ToString()
        MasterText.Text = cell.Master
        LevelText.Text = level.ToString("#,##0")
        GraphicText.Text = cell.GraphicCode
        VictoriesText.Text = cell.Victories.ToString("#,##0")
        PupilsText.Text = cell.PupilCount.ToString("#,##0")
        ClanText.Text = cell.Clan
        RankingText.Text = cell.Ranking.ToString("#,##0")
        If cell.LevelProgress IsNot Nothing Then
            TotalPointsText.Text = Experience.TotalPoints(level, cell.LevelProgress.Value).ToString("#,##0")
            PointsToNextLevelText.Text = Experience.PointsToNextLevel(level, cell.LevelProgress.Value).ToString("#,##0")
            PointsOfLevelText.Text = Experience.PointsOfLevel(level).ToString("#,##0")
        End If
        Dim title As Integer
        Dim hasTitle As Boolean = Integer.TryParse(cell.Rank, title) AndAlso title < TitlePictures.Length
        TitlePanel.BackgroundImage = If(hasTitle, TitlePictures(title), My.Resources.r10)

        Select Case tournament.Status
            Case TournamentStatus.NotRegistered : StatusText.Text = "Not registered"
            Case TournamentStatus.Registered : StatusText.Text = "Registered"
            Case TournamentStatus.Ongoing
                StatusText.Text = "Tournament ongoing"
                NextOpponentText.Text = tournament.NextOpponent
                If tournament.Hour IsNot Nothing Then StageText.Text = tournament.Hour & "h"
                For hour As Integer = Tournament.FirstHour To Tournament.LastHour
                    If FindFight(hour) IsNot Nothing Then ShowFightRow(hour, FindFight(hour))
                Next
        End Select
        OpenPredictor.Visible = True
    End Sub

    ''' <summary>Clears what was downloaded.</summary>
    Private Sub Forget()
        cell = Nothing
        tournament = Nothing
        For Each box As TextBox In {IdText, MasterText, LevelText, GraphicText, VictoriesText, PupilsText, ClanText, RankingText, TotalPointsText,
                                    PointsToNextLevelText, PointsOfLevelText, StatusText, StageText, NextOpponentText}
            box.Text = ""
        Next
        TitlePanel.BackgroundImage = Nothing
        OpponentTip.RemoveAll()
        For hour As Integer = Tournament.FirstHour To Tournament.LastHour
            LevelCell(hour).Text = ""
            NameCell(hour).Text = ""
            HourCell(hour).BackColor = EmptyCell
            LevelCell(hour).BackColor = EmptyCell
        Next
        OpenPredictor.Visible = False
        isInDatabase = False
        UpdateButtons()
    End Sub

    Private Sub NameText_TextChanged(sender As Object, e As EventArgs) Handles NameText.TextChanged
        If cell IsNot Nothing OrElse isInDatabase Then Forget() Else UpdateButtons()
    End Sub

    Private Sub ServerChoice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ServerChoice.SelectedIndexChanged
        NameText.Text = Brute
        Forget()
    End Sub

    Private Sub Brute_Leave(sender As Object, e As EventArgs) Handles NameText.Leave, ServerChoice.Leave
        ReadStoredPassword()
    End Sub

    ''' <summary>Fills in the password when the database knows the brute.</summary>
    Private Sub ReadStoredPassword()
        If Not IsBruteChosen Then Return
        Dim pupils As New PupilStore(ProgramData.Current.Database)
        isInDatabase = pupils.Exists(Brute, Server)
        PasswordText.Text = If(isInDatabase, pupils.FindPassword(Brute, Server), "")
        UpdateButtons()
    End Sub

    Private Sub Password_TextChanged(sender As Object, e As EventArgs) Handles PasswordText.TextChanged, NewPasswordText.TextChanged
        UpdateButtons()
    End Sub

#Region "Buttons"

    ''' <summary>Shows in maroon the buttons that can be used and in grey the other ones.</summary>
    Private Sub UpdateButtons()
        ' A downloaded brute can be tested without password: some do not have any.
        Dim canTest As Boolean = HasValidLength(PasswordText.Text) OrElse (cell IsNot Nothing AndAlso PasswordText.Text.Trim() = "")
        SetActive(TestPasswordButton, IsBruteChosen AndAlso canTest)
        SetActive(ChangePasswordButton, IsBruteChosen AndAlso HasValidLength(PasswordText.Text) AndAlso HasValidLength(NewPasswordText.Text))
        SetActive(AddToDatabaseButton, IsBruteChosen AndAlso Not isInDatabase)
        SetActive(RegisterButton, IsBruteChosen AndAlso (tournament Is Nothing OrElse tournament.Status = TournamentStatus.NotRegistered))
    End Sub

    Private Shared Function HasValidLength(password As String) As Boolean
        Return password.Trim().Length >= MinimumPassword AndAlso password.Trim().Length <= MaximumPassword
    End Function

    Private Shared Sub SetActive(button As Button, isActive As Boolean)
        button.BackColor = If(isActive, Color.Maroon, Color.Gray)
    End Sub

    Private Shared Function IsActive(button As Button) As Boolean
        Return button.BackColor = Color.Maroon
    End Function

    ''' <summary>Gives the password to the server.</summary>
    ''' <returns>The cookie of the brute, or Nothing when the password was refused; the user knows why.</returns>
    Private Function LogIn() As String
        Dim response As GameResponse = GameHttp.LogIn(Server, Brute, PasswordText.Text)
        If response.StatusCode > 0 AndAlso Not response.IsError AndAlso Not response.Body.StartsWith("ERR", StringComparison.Ordinal) Then
            Dim page As New CellPage(GameHttp.GetPage(Server, Brute, "cellule", response.Cookie).Body, Server)
            If Not page.IsEmpty AndAlso Not page.AsksForPassword Then Return response.Cookie
        End If
        Dim message As String = "The password '" & PasswordText.Text & "' for brute '" & Brute & "' is NOT correct."
        If PasswordText.Text.Trim() = "" Then
            message = "The brute '" & Brute & "' is password protected." & vbCrLf & "You must define a password in order to log in this brute."
        End If
        MsgBox(message, MsgBoxStyle.OkOnly Or MsgBoxStyle.Exclamation, "Wrong password")
        Return Nothing
    End Function

    Private Sub TestPasswordButton_Click(sender As Object, e As EventArgs) Handles TestPasswordButton.Click
        If Not IsActive(TestPasswordButton) OrElse Not CheckBrute() OrElse LogIn() Is Nothing Then Return
        Inform("The password '" & PasswordText.Text & "' for brute '" & Brute & "' is correct.", "Correct password")
    End Sub

    Private Sub ChangePasswordButton_Click(sender As Object, e As EventArgs) Handles ChangePasswordButton.Click
        If Not IsActive(ChangePasswordButton) OrElse Not CheckBrute() Then Return
        Dim cookie As String = LogIn()
        If cookie Is Nothing Then Return
        Dim password As String = NewPasswordText.Text
        Dim response As GameResponse = GameHttp.GetPage(
            Server, Brute, "setPass?oldPass=" & PasswordText.Text & "&pass=" & password & "&pass2=" & password, cookie)
        If response.IsEmpty OrElse response.IsError OrElse New CellPage(response.Body, Server).AsksForPassword Then
            Inform("The server did not accept the new password.", "Nothing changed")
            Return
        End If
        PasswordText.Text = password
        Dim message As String = "The password for brute '" & Brute & "' was changed to '" & password & "'."
        Dim pupils As New PupilStore(ProgramData.Current.Database)
        If pupils.Exists(Brute, Server) Then
            pupils.SetPassword(Brute, Server, password)
            message &= vbCrLf & "The password for this brute was updated in the database as well."
        End If
        Inform(message, "Password changed")
    End Sub

    Private Sub RegisterButton_Click(sender As Object, e As EventArgs) Handles RegisterButton.Click
        If Not IsActive(RegisterButton) OrElse Not CheckBrute() Then Return
        Dim cookie As String = LogIn()
        If cookie Is Nothing Then Return
        Dim page As String = GameHttp.GetPage(Server, Brute, "sub", cookie).Body
        Dim message As String = "The server did not confirm the registration of brute '" & Brute & "' on '" & Server.Code & "'."
        Dim title As String = "Not registered"
        If Tournament.ConfirmsRegistration(page, Server) Then
            message = "Brute '" & Brute & "' was successfully registered on '" & Server.Code & "'."
            title = "Successful tournament registration"
        ElseIf Tournament.IsMentionedIn(page, Server) Then
            message = "Brute '" & Brute & "' is already currently running a tournament on '" & Server.Code & "'."
            title = "Tournament already ongoing"
        End If
        DownloadButton.PerformClick()
        Inform(message, title)
    End Sub

    Private Sub AddToDatabaseButton_Click(sender As Object, e As EventArgs) Handles AddToDatabaseButton.Click
        If Not IsActive(AddToDatabaseButton) OrElse Not CheckBrute() OrElse LogIn() Is Nothing Then Return
        AddPupilForm.Store(New Pupil With {.Name = Brute, .Server = Server, .Master = MasterText.Text, .Password = PasswordText.Text})
        ReadStoredPassword()
    End Sub

    Private Sub OpenPredictor_Click(sender As Object, e As EventArgs) Handles OpenPredictor.Click
        OfflinePredictorForm.ShowBrute(cell.Id, Brute, Server.Code, Math.Max(0, cell.Level))
    End Sub

    Private Sub ExitButton_Click(sender As Object, e As EventArgs) Handles ExitButton.Click
        Close()
    End Sub

#End Region

End Class
