''' <summary>Erases a single pupil from the database.</summary>
Public Class RemovePupilForm

    Private Sub RemoveButton_Click(sender As Object, e As EventArgs) Handles RemoveButton.Click
        Dim server As GameServer = GameServer.FromCode(ServerChoice.Text)
        If PupilName.Text.Trim() = "" OrElse server Is Nothing Then
            Inform("You must first mention a pupil and a server." & vbCrLf & "Nothing erased from the database.", "Error")
        ElseIf New PupilStore(ProgramData.Current.Database).Remove(PupilName.Text, server) Then
            DatabaseManagerForm.ShowChanges()
            Inform("The pupil " & PupilName.Text & " on " & server.Code & " was erased from the database.", "Pupil erased")
        Else
            Inform("The pupil " & PupilName.Text & " doesn't exist in the database on " & server.Code & "." & vbCrLf &
                   "Nothing erased from the database.", "Error")
        End If
    End Sub

    Private Sub ExitButton_Click(sender As Object, e As EventArgs) Handles ExitButton.Click
        Close()
    End Sub

End Class
