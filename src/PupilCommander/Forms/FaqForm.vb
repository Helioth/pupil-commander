''' <summary>The frequently asked questions.</summary>
Public Class FaqForm

    Private Sub FaqForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FaqText.ReadOnly = True
        OpenLinksOutside(FaqText)
    End Sub

    Private Sub ExitButton_Click(sender As Object, e As EventArgs) Handles ExitButton.Click
        Close()
    End Sub

    Private Sub FaqMenu_Click(sender As Object, e As EventArgs) Handles FaqMenu.Click
        FaqText.Copy()
    End Sub

End Class
