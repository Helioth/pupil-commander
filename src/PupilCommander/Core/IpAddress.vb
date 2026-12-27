''' <summary>Finds an internet address in the page of a site that shows the address of its visitors.</summary>
Public NotInheritable Class IpAddress

    Private Const NumberPattern As String = "(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)"
    Private Shared ReadOnly Pattern As New Regex("\b(?:" & NumberPattern & "\.){3}" & NumberPattern & "\b")

    Private Sub New()
    End Sub

    ''' <returns>The first address of the text, or an empty text.</returns>
    Public Shared Function FindIn(text As String) As String
        Return Pattern.Match(If(text, "")).Value
    End Function

End Class
