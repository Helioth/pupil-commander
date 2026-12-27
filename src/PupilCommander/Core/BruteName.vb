''' <summary>Rules for the names of the brutes, which are also the first part of their web address.</summary>
Public NotInheritable Class BruteName

    Private Const MaximumLength As Integer = 16

    ' The class also lets the ^ character through.
    Private Shared ReadOnly InvalidCharacters As New Regex("[^-^\.^0-9^A-Z^a-z]")
    Private Shared ReadOnly HtmlEntities As New Regex("(&lt;|gt;|quot;|frasl;|amp;)")
    Private Shared ReadOnly Spaces As New Regex("(\.\s|\s+)")
    Private Shared ReadOnly RepeatedDots As New Regex("\.{2,}")
    Private Shared ReadOnly RepeatedHyphens As New Regex("-{2,}")
    Private Shared ReadOnly EdgeSeparators As New Regex("(^-|^\.|-$|\.$)")

    Private Sub New()
    End Sub

    Public Shared Function HasInvalidCharacters(name As String) As Boolean
        Return InvalidCharacters.IsMatch(name)
    End Function

    ''' <summary>Turns the name of a brute into the form used in web addresses.</summary>
    Public Shared Function Normalize(name As String) As String
        Dim result As String = If(name, "").Trim(" "c)
        ' Twice, because a replacement can bring two separators together.
        For pass As Integer = 1 To 2
            result = Spaces.Replace(result, "-")
            result = RepeatedDots.Replace(result, ".")
            result = RepeatedHyphens.Replace(result, "-")
        Next
        result = HtmlEntities.Replace(result, "")
        result = InvalidCharacters.Replace(result, "")
        ' Twice, because the name can start or end with ".-" or "-.".
        For pass As Integer = 1 To 2
            result = EdgeSeparators.Replace(result, "-")
        Next
        If result.Length > MaximumLength Then
            Dim hyphen As Integer = result.IndexOf("-"c)
            If hyphen >= 0 Then result = result.Substring(0, hyphen)
        End If
        Return result.ToLower()
    End Function

    ''' <summary>Normalizes a name only when it contains characters that a web address cannot have.</summary>
    Public Shared Function NormalizeIfInvalid(name As String) As String
        Return If(HasInvalidCharacters(name), Normalize(name), name)
    End Function

End Class
