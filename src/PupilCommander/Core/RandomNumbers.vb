''' <summary>Random numbers shared by the name generator, the graphic codes and the keys. Safe to call from any thread.</summary>
Public NotInheritable Class RandomNumbers

    Private Shared ReadOnly Generator As New Random(CInt(Date.Now.Ticks Mod Integer.MaxValue))

    Private Sub New()
    End Sub

    ''' <summary>Draws a number from <paramref name="lowest"/> to <paramref name="highest"/>, both included.</summary>
    ''' <returns>The number, or 0 when the highest value is below the lowest one.</returns>
    Public Shared Function Between(lowest As Integer, highest As Integer) As Integer
        If highest < lowest Then Return 0
        SyncLock Generator
            ' Generator.Next(lowest, highest + 1) would fail with the highest possible Integer.
            Return CInt(lowest + Math.Floor(Generator.NextDouble() * (CLng(highest) - lowest + 1)))
        End SyncLock
    End Function

    ''' <summary>Draws a character of a text.</summary>
    Public Shared Function CharacterOf(text As String) As Char
        Return text(Between(0, text.Length - 1))
    End Function

    ''' <summary>Draws an item of a list.</summary>
    Public Shared Function ItemOf(items As IReadOnlyList(Of String)) As String
        Return items(Between(0, items.Count - 1))
    End Function

End Class
