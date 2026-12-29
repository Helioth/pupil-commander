''' <summary>Rules for the names of the brutes, which are also the first part of their web address.</summary>
Public NotInheritable Class BruteName

    ''' <summary>Length of the longest names of the game. Only the names invented by the program are kept within it: a name
    ''' that already exists is never shortened, because it would then belong to another brute.</summary>
    Public Const MaximumLength As Integer = 16

    Private Shared ReadOnly InvalidCharacters As New Regex("[^-.0-9A-Za-z]")
    Private Shared ReadOnly HtmlEntities As New Regex("(&lt;|gt;|quot;|frasl;|amp;)")
    Private Shared ReadOnly Spaces As New Regex("(\.\s|\s+)")
    Private Shared ReadOnly RepeatedDots As New Regex("\.{2,}")
    Private Shared ReadOnly RepeatedHyphens As New Regex("-{2,}")
    Private Shared ReadOnly EdgeDots As New Regex("(^\.|\.$)")

    Private Sub New()
    End Sub

    Public Shared Function HasInvalidCharacters(name As String) As Boolean
        Return InvalidCharacters.IsMatch(name)
    End Function

    ''' <summary>Turns the name of a brute into the form used in web addresses. A name already in that form does not change.</summary>
    Public Shared Function Normalize(name As String) As String
        Dim result As String = Spaces.Replace(If(name, "").Trim(" "c), "-")
        result = HtmlEntities.Replace(result, "")
        result = InvalidCharacters.Replace(result, "")
        ' Only now, because what was removed can leave two separators together.
        result = RepeatedDots.Replace(result, ".")
        result = RepeatedHyphens.Replace(result, "-")
        ' Hyphens again, because the name can start or end with ".-" or "-.".
        result = EdgeDots.Replace(result, "-")
        result = RepeatedHyphens.Replace(result, "-")
        Return result.ToLower()
    End Function

    ''' <summary>Normalizes a name only when it contains characters that a web address cannot have.</summary>
    Public Shared Function NormalizeIfInvalid(name As String) As String
        Return If(HasInvalidCharacters(name), Normalize(name), name)
    End Function

End Class
