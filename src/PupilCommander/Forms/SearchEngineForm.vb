''' <summary>Searches the brutes that will have what the user wants at a level, among the ones of the database or among all the
''' brutes of the game.</summary>
Public Class SearchEngineForm

    Private Const MaximumShown As Integer = 999
    ' Up to this number of results, the colours are added without asking.
    Private Const MaximumColored As Integer = 20
    Private Const ManyResults As Integer = 200
    Private Const LevelMessage As String = "You must enter a valid target level first."
    Private Const IdLabel As String = " ID:"

    Private Shared ReadOnly PointLabels As New Dictionary(Of PointKind, String) From {
        {PointKind.Health, " HP:"}, {PointKind.Strength, " STR:"}, {PointKind.Agility, " AGI:"}, {PointKind.Speed, " SPD:"}
    }

    Private board As TraitBoard
    Private pointFields As Dictionary(Of PointKind, TextBox)
    Private totalFields As Dictionary(Of TotalKind, TextBox)

    Private forecast As BruteForecast
    ' True when the forecast belongs to the target level.
    Private isComputed As Boolean
    ' The brutes that fulfil the conditions of the last search.
    Private found As List(Of Integer)
    Private isSearching As Boolean
    Private plot As ScatterPlotForm

    Private Sub SearchEngineForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = "Search Engine (Sioc & Taitoune) - " & ProgramTitle
        MinimumSize = Size
        Comparison.SelectedIndex = 0
        pointFields = New Dictionary(Of PointKind, TextBox) From {
            {PointKind.Health, HealthText}, {PointKind.Strength, StrengthText}, {PointKind.Agility, AgilityText}, {PointKind.Speed, SpeedText}
        }
        totalFields = New Dictionary(Of TotalKind, TextBox) From {
            {TotalKind.Pets, PetsText}, {TotalKind.Specialities, SpecialitiesText}, {TotalKind.PetsAndSpecialities, PetsAndSpecialitiesText},
            {TotalKind.Weapons, WeaponsText}, {TotalKind.Points, PointsText}
        }
        For Each field As TextBox In pointFields.Values.Concat(totalFields.Values)
            AddHandler field.TextChanged, Sub() CheckNumber(field)
        Next
        PrepareBoard()
        OpenPlot.Image = SharedImages.Chart.Images(0)
        HighlightUnderMouse(OpenPlot, SharedImages.Chart)
        LoadBrutes()
        LevelText.Select()
        Activate()
    End Sub

    Private Sub PrepareBoard()
        board = New TraitBoard(Me)
        For Each picture As TraitPicture In board.Specialities.Values
            picture.React(AddressOf picture.MoveToNextCondition)
        Next
        For Each entry In board.Pets
            If entry.Key <= Pet.ThirdDog Then
                entry.Value.React(Sub() ClickOnDog(entry.Key))
            Else
                entry.Value.React(AddressOf entry.Value.MoveToNextCondition)
            End If
        Next
        For Each box As CheckBox In board.Weapons.Values
            AddHandler box.CheckedChanged, Sub() TraitBoard.ColorWeapon(box)
        Next
    End Sub

    ''' <summary>Changes the condition of a dog. The second dog cannot come without the first one, nor the third one without
    ''' the second one.</summary>
    Private Sub ClickOnDog(clicked As Pet)
        Dim isWanted As Boolean = board.Pets(clicked).Condition = TraitCondition.Ignored
        If Not isWanted Then board.Pets(clicked).MoveToNextCondition()
        For dog As Pet = Pet.FirstDog To Pet.ThirdDog
            If dog > clicked Then
                board.Pets(dog).Condition = TraitCondition.Ignored
            ElseIf isWanted Then
                board.Pets(dog).Condition = TraitCondition.Wanted
            End If
        Next
    End Sub

    Private Shared Sub CheckNumber(field As TextBox)
        Dim number As Integer
        If field.Text <> "" AndAlso Not Integer.TryParse(field.Text, number) Then Inform("You must enter a valid numeric value.", "Error")
    End Sub

    Private Sub WholeGame_CheckedChanged(sender As Object, e As EventArgs) Handles WholeGame.CheckedChanged
        LoadBrutes()
    End Sub

    ''' <summary>Takes the brutes of the database or all the ones of the game.</summary>
    Private Sub LoadBrutes()
        forecast?.StopCalculation()
        If WholeGame.Checked Then
            forecast = BruteForecast.OfWholeGame()
        Else
            Dim pupils As List(Of Pupil) = New PupilStore(ProgramData.Current.Database).Read(New PupilFilter)
            forecast = BruteForecast.OfPupils(pupils.OrderBy(Function(pupil) pupil.Name, StringComparer.Ordinal).ToList())
        End If
        StartAgain()
        If WholeGame.Checked Then
            StatusLabel.Text = forecast.Count.ToString("#,#") & " distinct brutes in the game."
        ElseIf forecast.Count > 0 Then
            StatusLabel.Text = forecast.Count.ToString("#,#") & " brutes found in database."
        Else
            StatusLabel.Text = "No brutes found in database."
        End If
    End Sub

    ''' <summary>Forgets the last results: the next search will compute everything again.</summary>
    Private Sub StartAgain()
        forecast.StopCalculation()
        isComputed = False
        found = Enumerable.Range(0, forecast.Count).ToList()
        SearchButton.Text = "Start search"
        StatusLabel.Text = "Ready."
        ResultsText.Text = ""
        AddColors.Visible = False
        OpenPlot.Visible = False
        If plot IsNot Nothing Then plot.Close()
    End Sub

    Private Sub LevelText_TextChanged(sender As Object, e As EventArgs) Handles LevelText.TextChanged
        StartAgain()
        If LevelText.Text <> "" AndAlso ReadLevel() Is Nothing Then Inform(LevelMessage, "Error")
    End Sub

    ''' <returns>The target level, or Nothing when it is not valid.</returns>
    Private Function ReadLevel() As Integer?
        Dim level As Integer
        If Integer.TryParse(LevelText.Text, level) AndAlso level >= 0 Then Return level
        Return Nothing
    End Function

    Private Sub SearchButton_Click(sender As Object, e As EventArgs) Handles SearchButton.Click
        Search(Enumerable.Range(0, forecast.Count).ToList())
    End Sub

    Private Sub RefineButton_Click(sender As Object, e As EventArgs) Handles RefineButton.Click
        Search(found)
    End Sub

    ''' <summary>Keeps the brutes that fulfil the conditions.</summary>
    Private Sub Search(candidates As List(Of Integer))
        Dim level As Integer? = ReadLevel()
        If isSearching Then Return
        If forecast.Count = 0 Then Inform("You must first have pupils in your database.", "Error")
        If level Is Nothing Then Inform(LevelMessage, "Error")
        If forecast.Count = 0 OrElse level Is Nothing Then Return
        isSearching = True
        SearchButton.Text = "Restart search"
        ResultsText.Text = ""
        Refresh()
        Dim searched As BruteForecast = forecast
        If Not isComputed Then
            isComputed = searched.Compute(level.Value, AddressOf ShowProgress) AndAlso searched Is forecast
        End If
        isSearching = False
        If Not isComputed Then Return ' The user chose another level or other brutes, or closed the window.
        Dim criteria As SearchCriteria = ReadCriteria()
        found = candidates.Where(Function(brute) criteria.AreFulfilledBy(brute, forecast)).ToList()
        ShowResults()
    End Sub

    Private Sub ShowProgress(percentage As Integer)
        StatusLabel.Text = "Computing stats for brute " & (percentage * CLng(forecast.Count) \ 100).ToString("#,#") & " / " &
                           forecast.Count.ToString("#,#") & " (" & percentage & "% done)."
    End Sub

    Private Function ReadCriteria() As SearchCriteria
        Dim criteria As New SearchCriteria With {.MustBeBelow = Comparison.SelectedIndex = 1}
        ReadNumbers(pointFields, criteria.Points)
        ReadNumbers(totalFields, criteria.Totals)
        For Each entry In board.Specialities
            criteria.Specialities.Add(entry.Key, entry.Value.Condition)
        Next
        For Each entry In board.Pets
            criteria.Pets.Add(entry.Key, entry.Value.Condition)
        Next
        criteria.Weapons.AddRange(board.Weapons.Keys.Where(Function(weapon) board.Weapons(weapon).Checked))
        Return criteria
    End Function

    ''' <summary>Reads the fields that contain a number above 0; the other ones do not give any condition.</summary>
    Private Shared Sub ReadNumbers(Of T)(fields As Dictionary(Of T, TextBox), numbers As Dictionary(Of T, Integer))
        For Each entry In fields
            Dim number As Integer
            If Integer.TryParse(entry.Value.Text, number) AndAlso number > 0 Then numbers.Add(entry.Key, number)
        Next
    End Sub

    Private Sub ShowResults()
        Dim total As String = forecast.Count.ToString("#,#")
        Dim text As New StringBuilder
        For row As Integer = 0 To Math.Min(found.Count, MaximumShown) - 1
            text.Append(row + 1).Append(") ").Append(forecast.GetName(found(row))).Append(ServerPartOf(found(row)))
            text.Append(IdLabel).Append(forecast.GetId(found(row)))
            For Each label In PointLabels
                text.Append(label.Value).Append(forecast.GetPoints(found(row), label.Key))
            Next
            text.Append(vbCrLf)
        Next
        If found.Count > MaximumShown Then text.Append("MORE THAN 1'000 BRUTES FOUND: PLEASE REFINE YOUR SEARCH.")
        ResultsText.Text = text.ToString()
        If found.Count > 0 Then
            StatusLabel.Text = "Found " & found.Count.ToString("#,#") & " brutes out of a database of " & total & " brutes."
            If found.Count <= MaximumColored Then ColorResults()
        Else
            StatusLabel.Text = "No match found in a database of " & total & " brutes. Please restart!"
        End If
        OpenPlot.Visible = found.Count > 0
        AddColors.Visible = found.Count > MaximumColored
    End Sub

    Private Function ServerPartOf(brute As Integer) As String
        Dim code As String = forecast.GetServerCode(brute)
        Return If(code = "", "", " (" & code & ")")
    End Function

    Private Sub AddColors_Click(sender As Object, e As EventArgs) Handles AddColors.Click
        Dim shown As Integer = Math.Min(found.Count, MaximumShown)
        If shown <= ManyResults OrElse Ask("There are " & shown & " brutes in the list." & vbCrLf & "Adding colors may take quite some time." & vbCrLf & vbCrLf &
                                           "Are you sure you want to add colors?", "Confirmation needed") Then ColorResults()
    End Sub

    ''' <summary>Turns the names into links, shows the best points in green and the worst ones in red, and the identifiers of the
    ''' clones in italics.</summary>
    Private Sub ColorResults()
        Dim shown As List(Of Integer) = found.Take(MaximumShown).ToList()
        Dim clones As New HashSet(Of String)(shown.GroupBy(AddressOf forecast.GetId).Where(Function(brutes) brutes.Count() > 1).
                                             Select(Function(brutes) brutes.Key))
        Dim best As New Dictionary(Of PointKind, Integer)
        Dim worst As New Dictionary(Of PointKind, Integer)
        If shown.Count > 1 Then
            For Each kind As PointKind In PointLabels.Keys
                Dim points As List(Of Integer) = shown.Select(Function(brute) forecast.GetPoints(brute, kind)).ToList()
                best.Add(kind, points.IndexOf(points.Max()))
                worst.Add(kind, points.IndexOf(points.Min()))
            Next
        End If
        For row As Integer = 0 To shown.Count - 1
            Dim brute As Integer = shown(row)
            Dim position As Integer = ResultsText.GetFirstCharIndexFromLine(row) + (row + 1).ToString().Length + ") ".Length
            Format(position, forecast.GetName(brute), FontStyle.Underline, Color.Blue)
            position += forecast.GetName(brute).Length + ServerPartOf(brute).Length + IdLabel.Length
            If clones.Contains(forecast.GetId(brute)) Then Format(position, forecast.GetId(brute), FontStyle.Italic, ResultsText.ForeColor)
            position += forecast.GetId(brute).Length
            For Each label In PointLabels
                Dim points As String = forecast.GetPoints(brute, label.Key).ToString()
                Dim textColor As Color = ResultsText.ForeColor
                If best.ContainsKey(label.Key) AndAlso best(label.Key) = row Then textColor = Color.FromArgb(27, 212, 48)
                If worst.ContainsKey(label.Key) AndAlso worst(label.Key) = row Then textColor = Color.FromArgb(206, 43, 43)
                position += label.Value.Length
                Format(position, points, FontStyle.Bold, textColor)
                position += points.Length
            Next
        Next
        ResultsText.Select(0, 0)
    End Sub

    Private Sub Format(position As Integer, text As String, style As FontStyle, textColor As Color)
        ResultsText.Select(position, text.Length)
        ResultsText.SelectionFont = New Font(ResultsText.Font, style)
        ResultsText.SelectionColor = textColor
    End Sub

    ''' <summary>Opens the brute whose blue name was clicked in the offline predictor.</summary>
    Private Sub ResultsText_Click(sender As Object, e As EventArgs) Handles ResultsText.Click
        If ResultsText.SelectionColor <> Color.Blue Then Return
        Dim row As Integer = ResultsText.GetLineFromCharIndex(ResultsText.SelectionStart)
        If row >= found.Count OrElse ReadLevel() Is Nothing Then Return
        Dim brute As Integer = found(row)
        OfflinePredictorForm.ShowBrute(CLng(forecast.GetId(brute)), If(WholeGame.Checked, "", forecast.GetName(brute)),
                                       forecast.GetServerCode(brute), ReadLevel().Value)
    End Sub

    Private Sub CopyMenuItem_Click(sender As Object, e As EventArgs) Handles CopyMenuItem.Click
        ResultsText.Copy()
    End Sub

    ''' <summary>Shows all the brutes on a plot, not only the ones that were found.</summary>
    Private Sub OpenPlot_Click(sender As Object, e As EventArgs) Handles OpenPlot.Click
        If isSearching Then Return
        If plot IsNot Nothing AndAlso Not plot.IsDisposed Then
            plot.Activate()
            Return
        End If
        plot = New ScatterPlotForm(Enumerable.Range(0, forecast.Count).Select(AddressOf ToPlottedBrute).ToList(), ReadLevel().Value)
        plot.Show()
    End Sub

    Private Function ToPlottedBrute(brute As Integer) As PlottedBrute
        Return New PlottedBrute With {
            .Name = forecast.GetName(brute), .Id = forecast.GetId(brute),
            .Points = forecast.GetTotal(brute, TotalKind.Points), .PetsAndSpecialities = forecast.GetTotal(brute, TotalKind.PetsAndSpecialities)
        }
    End Function

    Private Sub SearchEngineForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        forecast.StopCalculation()
        If plot IsNot Nothing Then plot.Close()
    End Sub

End Class
