''' <summary>The settings of the names and of the look of the new pupils.</summary>
Public Class NamesAndGraphicsForm

    Private nameParts As CheckBox()
    Private sequenceKinds As CheckBox()
    Private graphicKinds As CheckBox()
    Private isAdjusting As Boolean = True

    Private ReadOnly Property Data As ProgramData
        Get
            Return ProgramData.Current
        End Get
    End Property

    Private Sub NamesAndGraphicsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = "Pupil names and graphics manager - " & ProgramTitle
        nameParts = {UseNumber, RandomSequence, Pronounceable}
        sequenceKinds = {LettersAndDigits, DigitsOnly, LettersOnly}
        graphicKinds = {UseRandomCode, UseSameCode, UseCodeList}
        HighlightUnderMouse(DownloadCode, SharedImages.Download)
        HighlightUnderMouse(AddCode, SharedImages.Add)
        HighlightUnderMouse(RemoveCode, SharedImages.Remove)
        OpenLinksOutside(CodeHelp)
        PrefixText.MaxLength = NameOptions.MaximumPrefixLength
        NumberMinimum.MaxLength = NameOptions.MaximumNumberLength
        NumberMaximum.MaxLength = NameOptions.MaximumNumberLength
        ShowSettings()
        ShowExample()
        isAdjusting = False
    End Sub

    Private Sub ShowSettings()
        Dim names As NameOptions = Data.Names.Names
        UsePrefix.Checked = names.HasPrefix
        PrefixText.Text = names.Prefix
        UseNumber.Checked = names.HasNumber
        NumberMinimum.Text = CStr(names.NumberMinimum)
        NumberMaximum.Text = CStr(names.NumberMaximum)
        RandomSequence.Checked = names.HasRandomSequence
        RandomLength.Text = CStr(names.RandomSequenceLength)
        LettersAndDigits.Checked = names.LettersAndDigits
        DigitsOnly.Checked = names.DigitsOnly
        LettersOnly.Checked = names.LettersOnly
        Pronounceable.Checked = names.IsPronounceable
        SyllablesMinimum.Text = CStr(names.SyllablesMinimum)
        SyllablesMaximum.Text = CStr(names.SyllablesMaximum)
        Dim graphics As GraphicOptions = Data.Names.Graphics
        UseRandomCode.Checked = graphics.UseRandom
        UseSameCode.Checked = graphics.UseSame
        SameCode.Text = graphics.SameCode
        UseCodeList.Checked = graphics.UseList
        For Each entry As GraphicCodeEntry In graphics.Codes
            CodeList.Items.Add(entry.Code, entry.Enabled)
            CodeToRemove.Items.Add(entry.Code)
        Next
    End Sub

    Private Function ReadFields() As NameSettings
        Dim settings As New NameSettings With {
            .Names = New NameOptions With {
                .HasPrefix = UsePrefix.Checked,
                .Prefix = PrefixText.Text,
                .HasNumber = UseNumber.Checked,
                .NumberMinimum = ReadNumber(NumberMinimum),
                .NumberMaximum = ReadNumber(NumberMaximum),
                .HasRandomSequence = RandomSequence.Checked,
                .RandomSequenceLength = CInt(RandomLength.Text),
                .LettersAndDigits = LettersAndDigits.Checked,
                .DigitsOnly = DigitsOnly.Checked,
                .LettersOnly = LettersOnly.Checked,
                .IsPronounceable = Pronounceable.Checked,
                .SyllablesMinimum = CInt(SyllablesMinimum.Text),
                .SyllablesMaximum = CInt(SyllablesMaximum.Text)
            },
            .Graphics = New GraphicOptions With {
                .UseRandom = UseRandomCode.Checked,
                .UseSame = UseSameCode.Checked,
                .SameCode = SameCode.Text,
                .UseList = UseCodeList.Checked
            }
        }
        For index As Integer = 0 To CodeList.Items.Count - 1
            settings.Graphics.Codes.Add(New GraphicCodeEntry With {
                .Code = CodeList.Items(index).ToString(), .Enabled = CodeList.GetItemChecked(index)})
        Next
        Return settings
    End Function

#Region "Saving"

    Private Sub SaveButton_Click(sender As Object, e As EventArgs) Handles SaveButton.Click
        SaveSettings()
        Inform("Configuration saved.", "Saved")
    End Sub

    Private Sub SaveSettings()
        If CodeList.Items.Count = 0 AndAlso UseCodeList.Checked Then UseRandomCode.Checked = True
        Data.Names = ReadFields()
        Data.Names.Save(Data.Database)
    End Sub

    Private Sub NamesAndGraphicsForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If ReadFields().IsSameAs(Data.Names) Then Return
        If Ask("There were some unsaved configuration changes." & vbCrLf & "Do you want to save them before closing the form?",
               "Unsaved configuration changes") Then SaveSettings()
    End Sub

    Private Sub ExitButton_Click(sender As Object, e As EventArgs) Handles ExitButton.Click
        Close()
    End Sub

#End Region

#Region "Names"

    ''' <summary>A name needs a number, a random sequence or syllables, and it cannot have a sequence and syllables together.</summary>
    Private Sub NameChoice_CheckedChanged(sender As Object, e As EventArgs) Handles UseNumber.CheckedChanged,
            RandomSequence.CheckedChanged, Pronounceable.CheckedChanged,
            LettersAndDigits.CheckedChanged, DigitsOnly.CheckedChanged, LettersOnly.CheckedChanged
        If isAdjusting Then Return
        isAdjusting = True
        Dim changed As CheckBox = DirectCast(sender, CheckBox)
        Dim isSequenceKind As Boolean = sequenceKinds.Contains(changed)
        KeepOneChecked(If(isSequenceKind, sequenceKinds, nameParts), changed)
        If isSequenceKind Then
            UncheckOthers(sequenceKinds, changed)
            RandomSequence.Checked = True
            Pronounceable.Checked = False
        ElseIf changed Is RandomSequence AndAlso changed.Checked Then
            Pronounceable.Checked = False
            KeepOneChecked(sequenceKinds, LettersAndDigits)
        ElseIf changed Is Pronounceable AndAlso changed.Checked Then
            RandomSequence.Checked = False
        End If
        isAdjusting = False
    End Sub

    ''' <summary>Checks a box again when no other one of its group is checked.</summary>
    Private Shared Sub KeepOneChecked(group As CheckBox(), candidate As CheckBox)
        If Not group.Any(Function(box) box.Checked) Then candidate.Checked = True
    End Sub

    Private Shared Sub UncheckOthers(group As CheckBox(), kept As CheckBox)
        If Not kept.Checked Then Return
        For Each box As CheckBox In group
            If box IsNot kept Then box.Checked = False
        Next
    End Sub

    Private Shared Function ReadNumber(field As TextBox) As Integer
        Dim number As Integer
        Integer.TryParse(field.Text, number)
        Return number
    End Function

    Private Sub Number_TextChanged(sender As Object, e As EventArgs) Handles NumberMinimum.TextChanged, NumberMaximum.TextChanged
        Dim field As TextBox = DirectCast(sender, TextBox)
        Dim digits As String = DigitsOf(field.Text)
        If digits <> field.Text Then field.Text = digits
    End Sub

    Private Sub NumberMinimum_Leave(sender As Object, e As EventArgs) Handles NumberMinimum.Leave
        NumberMinimum.Text = CStr(Math.Min(ReadNumber(NumberMinimum), ReadNumber(NumberMaximum)))
    End Sub

    Private Sub NumberMaximum_Leave(sender As Object, e As EventArgs) Handles NumberMaximum.Leave
        NumberMaximum.Text = CStr(Math.Max(ReadNumber(NumberMinimum), ReadNumber(NumberMaximum)))
    End Sub

    Private Sub SyllablesMinimum_SelectedIndexChanged(sender As Object, e As EventArgs) Handles SyllablesMinimum.SelectedIndexChanged
        If SyllablesMinimum.SelectedIndex > SyllablesMaximum.SelectedIndex AndAlso Not isAdjusting Then SyllablesMinimum.SelectedIndex = SyllablesMaximum.SelectedIndex
    End Sub

    Private Sub SyllablesMaximum_SelectedIndexChanged(sender As Object, e As EventArgs) Handles SyllablesMaximum.SelectedIndexChanged
        If SyllablesMaximum.SelectedIndex < SyllablesMinimum.SelectedIndex AndAlso Not isAdjusting Then SyllablesMaximum.SelectedIndex = SyllablesMinimum.SelectedIndex
    End Sub

    Private Sub ShowExample()
        NameExample.Text = NameGenerator.Generate(ReadFields().Names)
    End Sub

    Private Sub DrawName_Click(sender As Object, e As EventArgs) Handles DrawName.Click
        ThrowDice()
        ShowExample()
    End Sub

    ''' <summary>Shows one of the pictures of the dice; the first one is the picture at rest.</summary>
    Private Sub ThrowDice() Handles DrawName.MouseEnter
        DrawName.Image = DiceImages.Images(RandomNumbers.Between(1, DiceImages.Images.Count - 1))
    End Sub

    Private Sub DrawName_MouseLeave(sender As Object, e As EventArgs) Handles DrawName.MouseLeave
        DrawName.Image = DiceImages.Images(0)
    End Sub

#End Region

#Region "Graphics"

    ''' <summary>The look comes from exactly one source.</summary>
    Private Sub GraphicChoice_CheckedChanged(sender As Object, e As EventArgs) Handles UseRandomCode.CheckedChanged,
            UseSameCode.CheckedChanged, UseCodeList.CheckedChanged
        If isAdjusting Then Return
        isAdjusting = True
        Dim changed As CheckBox = DirectCast(sender, CheckBox)
        KeepOneChecked(graphicKinds, changed)
        UncheckOthers(graphicKinds, changed)
        isAdjusting = False
    End Sub

    Private Sub AddCode_Click(sender As Object, e As EventArgs) Handles AddCode.Click
        If Not GraphicCode.IsValid(NewCode.Text) Then
            Inform("Nothing added: you have entered an invalid GFX code." & vbCrLf &
                   "The GFX code consists of a list of 16 integers separated by a semicolumn." & vbCrLf & vbCrLf &
                   "Please correct the code and retry.", "Invalid GFX code")
            Return
        End If
        Dim code As String = GraphicCode.Truncate(NewCode.Text)
        CodeList.Items.Add(code, True)
        CodeToRemove.Items.Add(code)
        Inform("Graphic code added and enabled.", "GFX added")
    End Sub

    Private Sub RemoveCode_Click(sender As Object, e As EventArgs) Handles RemoveCode.Click
        Dim code As String = CodeToRemove.Text
        CodeToRemove.Items.Remove(code)
        CodeList.Items.Remove(code)
    End Sub

    Private Sub CodeList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CodeList.SelectedIndexChanged
        If CodeList.SelectedItem IsNot Nothing Then CodeToRemove.Text = CodeList.SelectedItem.ToString()
    End Sub

    Private Sub CodeMenu_Click(sender As Object, e As EventArgs) Handles CodeMenu.Click
        If CodeList.SelectedItem IsNot Nothing Then Clipboard.SetText(CodeList.SelectedItem.ToString())
    End Sub

    ''' <summary>Takes the graphic code of an existing brute.</summary>
    Private Sub DownloadCode_Click(sender As Object, e As EventArgs) Handles DownloadCode.Click
        Dim server As GameServer = If(GameServer.FromCode(BruteServer.Text), GameServer.All(0))
        Dim code As String = GraphicCode.FindIn(WebPage.Download("http://" & BruteName.Normalize(BruteNameText.Text) & server.Domain))
        If code <> "" Then
            SameCode.Text = code
        Else
            Inform("Could not download the brute cell in order to get the graphic code." & vbCrLf &
                   "Please be sure the server is not in Brutal Error or Technical Maintenance, and that the brute exists on this server.", "Error")
        End If
    End Sub

#End Region

End Class
