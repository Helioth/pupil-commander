''' <summary>Warns the user before the fights begin.</summary>
Public Class FightsWarningForm

    ''' <summary>Shows the warning and waits for the answer.</summary>
    ''' <returns>True when the fights may begin.</returns>
    Public Shared Function Confirm(data As ProgramData) As Boolean
        Using window As New FightsWarningForm
            If window.ShowDialog() <> DialogResult.OK Then Return False
            If window.NeverWarn.Checked Then
                data.Main.WarnBeforeFights = False
                data.Main.Save(data.Database)
            End If
            Return True
        End Using
    End Function

    Private Sub ContinueButton_Click(sender As Object, e As EventArgs) Handles ContinueButton.Click
        DialogResult = DialogResult.OK
    End Sub

    Private Sub AbandonButton_Click(sender As Object, e As EventArgs) Handles AbandonButton.Click
        DialogResult = DialogResult.Cancel
    End Sub

End Class
