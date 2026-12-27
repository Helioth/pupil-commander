''' <summary>Shows the changes of every version.</summary>
Public Class VersionHistoryForm

    Private Sub VersionHistoryForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using reader As New StreamReader(GetType(VersionHistoryForm).Assembly.GetManifestResourceStream("PupilCommander.VersionHistory.txt"))
            HistoryText.Text = reader.ReadToEnd()
        End Using
    End Sub

    Private Sub ExitButton_Click(sender As Object, e As EventArgs) Handles ExitButton.Click
        Close()
    End Sub

    Private Sub HistoryMenu_Click(sender As Object, e As EventArgs) Handles HistoryMenu.Click
        HistoryText.Copy()
    End Sub

End Class
