''' <summary>A graphic code kept in the list of the user, and whether new pupils may use it.</summary>
Public Class GraphicCodeEntry
    Public Property Code As String
    Public Property Enabled As Boolean
End Class

''' <summary>Choices of the user for the look of the new pupils.</summary>
Public Class GraphicOptions
    ''' <summary>Draws every part of the look at random.</summary>
    Public Property UseRandom As Boolean
    ''' <summary>Gives <see cref="SameCode"/> to every pupil.</summary>
    Public Property UseSame As Boolean
    Public Property SameCode As String = ""
    ''' <summary>Draws one of the enabled codes of <see cref="Codes"/>.</summary>
    Public Property UseList As Boolean
    Public Property Codes As New List(Of GraphicCodeEntry)
End Class

''' <summary>The look of a brute: 16 numbers separated by semicolons.</summary>
''' <remarks>
''' In order: sex (0 male, 1 female); kind of clothes; muscles (0 to 7); hair (0 to 11); beard of the men or hair
''' decoration of the women (0 to 5); T-shirt of the men; length of the shorts; overall dress (0 to 6); three unknown
''' numbers, always 0; skin (-1 black, up to 5); colour of the hair (-1 to 9); first colour of the clothes (-1 to 19);
''' second colour of the clothes and of the eyes (-1 to 19); colour of the T-shirt (-1 to 19).
''' </remarks>
Public NotInheritable Class GraphicCode

    Private Const PartCount As Integer = 16

    ' First value that is never drawn for each part; 0 stands for a part that never changes.
    Private Shared ReadOnly Limits As Integer() = {1, 1, 7, 11, 5, 1, 1, 6, 0, 0, 0, 5, 9, 19, 19, 19}

    Private Sub New()
    End Sub

    Public Shared Function IsValid(code As String) As Boolean
        If String.IsNullOrWhiteSpace(code) Then Return False
        Dim parts As String() = code.Split(";"c)
        Return parts.Length >= PartCount AndAlso parts.Take(PartCount).All(Function(part) IsNumeric(part))
    End Function

    ''' <summary>Drops whatever follows the sixteenth number.</summary>
    Public Shared Function Truncate(code As String) As String
        Return String.Join(";", code.Split(";"c).Take(PartCount))
    End Function

    ''' <summary>Finds the graphic code in the first page of a brute.</summary>
    ''' <returns>The code, or an empty text.</returns>
    Public Shared Function FindIn(html As String) As String
        Dim code As String = Regex.Match(If(HttpUtility.UrlDecode(html), ""), ";gfx=([0-9;,-]+)").Groups(1).Value
        Return If(IsValid(code), Truncate(code), "")
    End Function

    ''' <summary>Chooses the look of a new pupil.</summary>
    Public Shared Function Choose(options As GraphicOptions) As String
        Dim code As String = ""
        If options.UseSame Then code = options.SameCode
        If options.UseRandom Then code = DrawRandom()
        If options.UseList Then
            Dim enabledCodes As List(Of String) = options.Codes.Where(Function(entry) entry.Enabled).Select(Function(entry) entry.Code).ToList()
            If enabledCodes.Count > 0 Then code = RandomNumbers.ItemOf(enabledCodes)
        End If
        Return If(String.IsNullOrWhiteSpace(code), DrawRandom(), code)
    End Function

    Private Shared Function DrawRandom() As String
        Return String.Join(";", Limits.Select(Function(limit) If(limit = 0, 0, RandomNumbers.Between(0, limit))))
    End Function

End Class
