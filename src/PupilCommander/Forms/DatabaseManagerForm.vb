''' <summary>Shows, exports, imports and erases the pupils of the database.</summary>
Public Class DatabaseManagerForm

    Private Const RowsShownAtOnce As Integer = 50000

    Private ReadOnly pupils As New PupilStore(ProgramData.Current.Database)
    ''' <summary>The pupils listed in the window; nothing before the first choice of the user.</summary>
    Private selection As PupilFilter
    Private isDescending As Boolean = True
    Private isImporting As Boolean

    Private Sub DatabaseManagerForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Text = "Database Manager - " & ProgramTitle
        HighlightUnderMouse(ImportPupils, SharedImages.Folder)
        HighlightUnderMouse(AddPupil, SharedImages.Add)
        HighlightUnderMouse(RemovePupil, SharedImages.Remove)
        HighlightUnderMouse(RefreshStatistics, SharedImages.Refresh)
        OpenLinksOutside(StatisticsView)
        GroupColumn.SelectedIndex = 0
        SortColumn.SelectedIndex = 2
        ShowStatistics()
    End Sub

    ''' <summary>Shows the pupils again after a change in the database.</summary>
    Public Sub ShowChanges()
        If Not Visible Then Return ' It reads the database when it opens.
        ShowStatistics()
        ShowSelection()
    End Sub

#Region "Statistics"

    Private Sub ShowStatistics() Handles RefreshStatistics.Click, SortColumn.SelectionChangeCommitted
        Dim group As String = {StatisticsPage.ServerColumn, StatisticsPage.LevelColumn}(GroupColumn.SelectedIndex)
        Dim sort As String = {group, StatisticsPage.MasterColumn, StatisticsPage.NumberColumn}(SortColumn.SelectedIndex)
        StatisticsView.DocumentText = StatisticsPage.Build(ProgramData.Current.Database, group, sort, isDescending)
    End Sub

    Private Sub GroupColumn_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles GroupColumn.SelectionChangeCommitted
        SortColumn.Items(0) = GroupColumn.Text
        ShowStatistics()
    End Sub

    Private Sub SortDirection_Click(sender As Object, e As EventArgs) Handles SortDirection.Click
        isDescending = Not isDescending
        SortDirection.Image = SortImages.Images(If(isDescending, 0, 2))
        ShowStatistics()
    End Sub

    Private Sub SortDirection_MouseEnter(sender As Object, e As EventArgs) Handles SortDirection.MouseEnter
        SortDirection.Image = SortImages.Images(If(isDescending, 3, 1)) ' The arrow of the other direction.
    End Sub

    Private Sub SortDirection_MouseLeave(sender As Object, e As EventArgs) Handles SortDirection.MouseLeave
        SortDirection.Image = SortImages.Images(If(isDescending, 0, 2))
    End Sub

#End Region

#Region "Selection"

    ''' <summary>The colour of a button of this group tells whether its choice is active.</summary>
    Private Shared Function IsOn(button As Button) As Boolean
        Return button.BackColor = Color.DarkGreen
    End Function

    Private Shared Sub TurnOn(button As Button, value As Boolean)
        button.BackColor = If(value, Color.DarkGreen, Color.Maroon)
    End Sub

    Private Sub AllButton_Click(sender As Object, e As EventArgs) Handles AllButton.Click
        TurnOn(AllButton, Not IsOn(AllButton))
        If IsOn(AllButton) Then
            TurnOn(ByServerButton, False)
            TurnOn(ByMasterButton, False)
            TurnOn(ByLevelButton, False)
        End If
        ListMasters()
        ListLevels()
        ShowSelection()
    End Sub

    Private Sub FilterButton_Click(sender As Object, e As EventArgs) Handles ByServerButton.Click, ByMasterButton.Click, ByLevelButton.Click
        Dim button As Button = DirectCast(sender, Button)
        TurnOn(button, Not IsOn(button))
        If IsOn(button) Then TurnOn(AllButton, False)
        If button Is ByServerButton Then ListMasters()
        If button IsNot ByLevelButton Then ListLevels()
        ShowSelection()
    End Sub

    Private Sub ServerList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ServerList.SelectedIndexChanged
        ListMasters()
        ListLevels()
        If IsOn(ByServerButton) Then ShowSelection()
    End Sub

    Private Sub MasterList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles MasterList.SelectedIndexChanged
        ListLevels()
        If IsOn(ByMasterButton) Then ShowSelection()
    End Sub

    Private Sub LevelList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles LevelList.SelectedIndexChanged
        If IsOn(ByLevelButton) Then ShowSelection()
    End Sub

    ''' <summary>The chosen rows of a list, or nothing when its button is off.</summary>
    Private Shared Function ChosenIn(list As ListBox, button As Button) As List(Of String)
        If Not IsOn(button) Then Return Nothing
        Return list.SelectedItems.Cast(Of Object).Select(Function(item) item.ToString()).ToList()
    End Function

    ''' <summary>Lists the masters of the chosen servers.</summary>
    Private Sub ListMasters()
        MasterList.Items.Clear()
        Dim servers As List(Of String) = ChosenIn(ServerList, ByServerButton)
        If Not IsOn(AllButton) AndAlso (servers Is Nothing OrElse servers.Count = 0) Then Return
        MasterList.Items.AddRange(pupils.ReadMasters(New PupilFilter With {.ServerCodes = servers}).ToArray())
    End Sub

    ''' <summary>Lists the levels of the pupils of the chosen servers and masters.</summary>
    Private Sub ListLevels()
        LevelList.Items.Clear()
        Dim filter As New PupilFilter
        Dim servers As List(Of String) = ChosenIn(ServerList, ByServerButton)
        Dim masters As List(Of String) = ChosenIn(MasterList, ByMasterButton)
        If servers IsNot Nothing AndAlso servers.Count > 0 Then filter.ServerCodes = servers
        If masters IsNot Nothing AndAlso masters.Count > 0 Then filter.Masters = masters
        If Not IsOn(AllButton) AndAlso filter.ServerCodes Is Nothing AndAlso filter.Masters Is Nothing Then Return
        LevelList.Items.AddRange(pupils.ReadLevels(filter).Cast(Of Object).ToArray())
    End Sub

    Private Sub ShowSelection()
        SelectionText.Text = "Please wait..."
        Refresh()
        selection = New PupilFilter With {
            .ServerCodes = ChosenIn(ServerList, ByServerButton),
            .Masters = ChosenIn(MasterList, ByMasterButton),
            .Levels = ChosenIn(LevelList, ByLevelButton)?.Select(Function(level) CInt(level)).ToList()
        }
        Dim selected As List(Of Pupil) = pupils.Read(selection)
        Dim limit As String = RowsShownAtOnce.ToString("##,##0")
        If selected.Count > RowsShownAtOnce AndAlso Not Ask(
                "There are more than " & limit & " rows of data." & vbCrLf &
                "Do you want to show all data (YES) or only the first " & limit & " rows (NO)?", "More than " & limit & " rows") Then
            selected.RemoveRange(RowsShownAtOnce, selected.Count - RowsShownAtOnce)
        End If
        Dim text As New StringBuilder("Server | Pupil name | ID | Master | Pupil level" & vbCrLf)
        For index As Integer = 0 To selected.Count - 1
            Dim pupil As Pupil = selected(index)
            text.Append(index + 1).Append(") ").
                 Append(String.Join(" | ", pupil.Server.Code, pupil.Name, pupil.Id, pupil.Master, pupil.Level)).Append(vbCrLf)
        Next
        SelectionText.Text = text.ToString()
    End Sub

    Private Sub SelectionMenu_Click(sender As Object, e As EventArgs) Handles SelectionMenu.Click
        SelectionText.Copy()
    End Sub

#End Region

#Region "Actions on the pupils"

    Private Function HasSelection() As Boolean
        Return selection IsNot Nothing AndAlso Not selection.IsEmpty
    End Function

    Private Sub ExportButton_Click(sender As Object, e As EventArgs) Handles ExportButton.Click
        If Not HasSelection() Then
            Inform("Nothing to export: the selection of pupils above is empty.", "Nothing to export")
            Return
        End If
        Dim exported As List(Of Pupil) = pupils.Read(selection)
        Dim file As String = Path.ChangeExtension(ProgramData.Current.Database.FileName, ".EXPORT.TXT")
        IO.File.WriteAllText(file, PupilFile.Format(exported))
        Inform(exported.Count & " pupils exported to " & file, "Data exported")
    End Sub

    Private Sub EraseButton_Click(sender As Object, e As EventArgs) Handles EraseButton.Click
        If Not HasSelection() Then
            Inform("Nothing to erase: the selection of pupils above is empty.", "Nothing to delete")
            Return
        End If
        If MsgBox("You are going to erase from the database all pupils of the selection above." & vbCrLf &
                  "Are you sure you want to delete them?" & vbCrLf & vbCrLf &
                  "('YES' to delete / 'YES' pour effacer / 'YES' um zu loeschen / 'YES' para borrar)",
                  MsgBoxStyle.YesNo Or MsgBoxStyle.Exclamation, "Confirmation required") <> MsgBoxResult.Yes Then Return
        pupils.Remove(selection)
        ListMasters()
        ListLevels()
        ShowChanges()
    End Sub

    Private Sub AddPupil_Click(sender As Object, e As EventArgs) Handles AddPupil.Click
        AddPupilForm.Show()
    End Sub

    Private Sub RemovePupil_Click(sender As Object, e As EventArgs) Handles RemovePupil.Click
        RemovePupilForm.Show()
    End Sub

    Private Sub ImportPupils_Click(sender As Object, e As EventArgs) Handles ImportPupils.Click
        If isImporting Then Return
        ImportDialog.Title = "Please select the text file to import to your database"
        ImportDialog.InitialDirectory = Application.StartupPath
        ImportDialog.FileName = ""
        If ImportDialog.ShowDialog() <> DialogResult.OK Then Return
        isImporting = True
        Dim file As String = ImportDialog.FileName
        Dim worker As New Thread(Sub() Import(file)) With {.IsBackground = True}
        worker.Start()
    End Sub

    ''' <summary>Imports a file, on a thread of its own.</summary>
    Private Sub Import(file As String)
        Try
            ShowProgress("Please wait while adding the pupils to the database.<br><br>This can take a while...")
            Dim imported As List(Of Pupil) = PupilFile.Parse(IO.File.ReadAllText(file))
            pupils.Import(imported,
                Sub(count) ShowProgress("Please wait while adding the pupils to the database<br><br>This can take a while...<br><br>Inserting pupil " &
                                        count.ToString("##,##0") & "/" & imported.Count.ToString("##,##0") & " (" & (count / imported.Count).ToString("0.0%") & ")"))
            ShowProgress("Cleaning duplicate pupils from the database.<br><br>This can take a while...")
            pupils.RemoveDuplicates()
            EndImport(Sub()
                          ShowChanges()
                          Inform("File successfully imported.", "Import finished")
                      End Sub)
        Catch ex As Exception
            EndImport(Sub()
                          ShowStatistics()
                          Inform("Error during import: " & ex.Message & vbCrLf & vbCrLf &
                                 "You need to import a plain text file with each row containing:" & vbCrLf & vbCrLf &
                                 "name;id;master;server;password" & vbCrLf & vbCrLf &
                                 "If you don't know the id, just put random numbers (the ID will be updated when the pupil level changes during fights)." & vbCrLf &
                                 "Example of an import file:" & vbCrLf & vbCrLf &
                                 "sioc-nut14;856729;spczpdygj;COM;mypassword" & vbCrLf & "sioc-dwqr;532666;sioc;DE;mypassword" & vbCrLf &
                                 "sioc-aafe3;11111;sioc;ES;mypassword" & vbCrLf & "sioc-se33sa;11111;sioc;FR;mypassword", "ERROR")
                      End Sub)
        End Try
    End Sub

    Private Sub EndImport(show As Action)
        isImporting = False
        If IsHandleCreated Then BeginInvoke(show)
    End Sub

    Private Sub ShowProgress(message As String)
        If IsHandleCreated Then BeginInvoke(Sub() StatisticsView.DocumentText = HtmlPage.Message(message))
    End Sub

#End Region

End Class
