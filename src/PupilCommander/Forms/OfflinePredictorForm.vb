''' <summary>Shows what a brute will have at any level.</summary>
Public Class OfflinePredictorForm

    ' After this level, the count starts again from 0.
    Private Const LevelLimit As Integer = 9999

    Private board As TraitBoard
    Private isFilling As Boolean
    Private mustComputeAgain As Boolean

    Private Sub OfflinePredictorForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = "Predict the future of brutes - " & ProgramTitle
        MinimumSize = Size
        board = New TraitBoard(Me)
        HighlightUnderMouse(DownloadId, SharedImages.Download)
        ChangeLevelWith(Back100Button, -100)
        ChangeLevelWith(Back10Button, -10)
        ChangeLevelWith(Back1Button, -1)
        ChangeLevelWith(Forward1Button, 1)
        ChangeLevelWith(Forward10Button, 10)
        ChangeLevelWith(Forward100Button, 100)
        For Each button As Button In {Level100Button, Level200Button, Level400Button, Level600Button}
            AddHandler button.Click, Sub() LevelText.Text = button.Text
        Next
        ShowReady()
    End Sub

    ''' <summary>Opens the window with a brute.</summary>
    ''' <param name="name">Name of the brute, or an empty text when only its identifier is known.</param>
    Public Sub ShowBrute(id As Long, name As String, serverCode As String, level As Integer)
        Show()
        isFilling = True
        IdText.Text = id.ToString()
        NameText.Text = name
        ServerChoice.SelectedItem = If(serverCode = "", Nothing, serverCode)
        LevelText.Text = level.ToString()
        isFilling = False
        ShowReady()
        ShowForecast()
        Activate()
    End Sub

    Private Sub ShowReady()
        MessageLabel.Text = If(IdText.Text <> "", "Ready.", "Please enter a brute ID or a valid brute name with its server.")
    End Sub

    Private Sub ChangeLevelWith(button As Button, change As Integer)
        AddHandler button.Click, Sub() LevelText.Text = ChangeLevel(change).ToString()
    End Sub

    ''' <summary>Reads the level and changes it. It stays between 0 and 9998.</summary>
    Private Function ChangeLevel(change As Integer) As Integer
        Dim level As Integer
        If Not Integer.TryParse(LevelText.Text, level) Then Return 0
        If level + change < 0 Then Return LevelLimit + change
        Return (level + change) Mod LevelLimit
    End Function

    Private Sub LevelText_TextChanged(sender As Object, e As EventArgs) Handles LevelText.TextChanged
        If Correct(LevelText, ChangeLevel(0).ToString()) Then ShowForecast()
    End Sub

    Private Sub IdText_TextChanged(sender As Object, e As EventArgs) Handles IdText.TextChanged
        If Correct(IdText, DigitsOf(IdText.Text)) Then ShowForecast()
    End Sub

    ''' <summary>Replaces a text that is not correct.</summary>
    ''' <returns>True when there was nothing to replace; otherwise the replacement raises the event of the text again.</returns>
    Private Shared Function Correct(box As TextBox, text As String) As Boolean
        If box.Text = text Then Return True
        box.Text = text
        box.SelectionStart = text.Length
        Return False
    End Function

    Private Sub ShowForecast()
        Dim id As Integer
        If isFilling OrElse Not Integer.TryParse(IdText.Text, id) Then Return
        Dim forecast As BruteForecast = BruteForecast.OfBrute(id)
        If forecast.Compute(ChangeLevel(0)) Then
            ShowResults(forecast)
        Else
            MessageLabel.Text = "The search engine is computing. Please try again when it has finished."
        End If
    End Sub

    Private Sub ShowResults(forecast As BruteForecast)
        HealthLabel.Text = forecast.GetPoints(0, PointKind.Health).ToString()
        ShowPoints(StrengthLabel, StrengthBar, forecast.GetPoints(0, PointKind.Strength))
        ShowPoints(AgilityLabel, AgilityBar, forecast.GetPoints(0, PointKind.Agility))
        ShowPoints(SpeedLabel, SpeedBar, forecast.GetPoints(0, PointKind.Speed))
        For Each entry In board.Specialities
            entry.Value.Condition = If(forecast.Has(0, entry.Key), TraitCondition.Wanted, TraitCondition.Ignored)
        Next
        For Each entry In board.Pets
            entry.Value.Condition = If(forecast.Has(0, entry.Key), TraitCondition.Wanted, TraitCondition.Ignored)
        Next
        For Each entry In board.Weapons
            entry.Value.Checked = forecast.Has(0, entry.Key)
            TraitBoard.ColorWeapon(entry.Value)
        Next
    End Sub

    Private Shared Sub ShowPoints(label As Label, bar As PointsBar, points As Integer)
        label.Text = points.ToString()
        bar.Points = points
    End Sub

    Private Sub DownloadId_Click(sender As Object, e As EventArgs) Handles DownloadId.Click
        FindId()
    End Sub

    Private Sub ServerChoice_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles ServerChoice.SelectionChangeCommitted
        If NameText.Text.Trim() <> "" Then FindId()
    End Sub

    Private Sub NameText_Leave(sender As Object, e As EventArgs) Handles NameText.Leave
        If NameText.Text.Trim() <> "" AndAlso ServerChoice.SelectedIndex >= 0 Then FindId()
    End Sub

    ''' <summary>Reads the identifier in the cell of the brute.</summary>
    Private Sub FindId()
        Dim server As GameServer = GameServer.FromCode(CStr(ServerChoice.SelectedItem))
        If NameText.Text = "" OrElse server Is Nothing Then
            MessageLabel.Text = "You must specify a brute name and server in order to find its ID."
            Return
        End If
        Dim cell As New CellPage(WebPage.Download(server.CellUrl(BruteName.Normalize(NameText.Text))), server)
        If cell.HasBrute Then
            IdText.Text = cell.Id.ToString()
            MessageLabel.Text = "ID successfully downloaded."
        Else
            MessageLabel.Text = "ID not downloaded: brute does not exist on " & server.Code & " or " & server.Code & " is in BE/TM" &
                                If(cell.IsEmpty, " or your IP was banned.", ".")
        End If
    End Sub

    Private Sub ExitButton_Click(sender As Object, e As EventArgs) Handles ExitButton.Click
        Close()
    End Sub

End Class
