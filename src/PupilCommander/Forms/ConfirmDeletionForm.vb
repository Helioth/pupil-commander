''' <summary>Asks before the pupils that no longer exist are erased from the database.</summary>
Public Class ConfirmDeletionForm

    ''' <summary>Shows the pupils and waits for the answer.</summary>
    ''' <returns>True when they may be erased.</returns>
    Public Shared Function Confirm(data As ProgramData, pupils As IReadOnlyList(Of Pupil)) As Boolean
        Using window As New ConfirmDeletionForm
            window.Question.Text = "Are you sure you want to delete from your database the following " & pupils.Count & " non existing pupils?"
            window.PupilLinks.Text = String.Concat(pupils.Select(Function(pupil) pupil.Server.CellUrl(pupil.Name) & vbCrLf))
            If window.ShowDialog() <> DialogResult.Yes Then Return False
            If window.NeverAsk.Checked Then
                data.Main.EraseWithoutAsking = True
                data.Main.Save(data.Database)
            End If
            Return True
        End Using
    End Function

    Private Sub ConfirmDeletionForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        OpenLinksOutside(PupilLinks)
    End Sub

    Private Sub YesButton_Click(sender As Object, e As EventArgs) Handles YesButton.Click
        DialogResult = DialogResult.Yes
    End Sub

    Private Sub NoButton_Click(sender As Object, e As EventArgs) Handles NoButton.Click
        DialogResult = DialogResult.No
    End Sub

    Private Sub NeverAsk_CheckedChanged(sender As Object, e As EventArgs) Handles NeverAsk.CheckedChanged
        If Not NeverAsk.Checked Then Return
        NeverAsk.Checked = Ask(
            "Pupil Commander will not prompt anymore for confirmation before deleting from database the pupils that do not exist!" & vbCrLf &
            "In case for some reason (?) Pupil Commander is erroneously reporting non existing pupils they will be deleted from your database without confirmation!" & vbCrLf &
            "Moreover if you want to show again this configuration change you'll have to use SQLiteAdministrator to change value of field 'autodelete' in table 'config' to 0." & vbCrLf &
            "Note that this configuration change will be saved to the database only when you click on 'YES' after closing this popup." & vbCrLf & vbCrLf &
            "Are you sure you do not want to see this confirmation screen anymore?", "Warning")
    End Sub

    Private Sub LinksMenu_Click(sender As Object, e As EventArgs) Handles LinksMenu.Click
        PupilLinks.Copy()
    End Sub

End Class
