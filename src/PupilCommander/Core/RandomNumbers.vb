''' <summary>Random numbers shared by the name generator, the graphic codes and the keys. Safe to call from any thread.</summary>
Public NotInheritable Class RandomNumbers

    Private Shared ReadOnly Generator As New Random(CInt(Date.Now.Ticks Mod Integer.MaxValue))

    Private Sub New()
    End Sub

    ''' <summary>Draws a number from <paramref name="lowest"/> to <paramref name="limit"/> - 1.</summary>
    ''' <remarks>The limit itself is never drawn, except when both values are equal. Version 1.2.11 worked
    ''' this way everywhere, and the ranges written in the callers rely on it.</remarks>
    ''' <returns>The number, or 0 when the limit is below the lowest value.</returns>
    Public Shared Function Between(lowest As Integer, limit As Integer) As Integer
        If limit < lowest Then Return 0
        SyncLock Generator
            Return Generator.Next(lowest, limit)
        End SyncLock
    End Function

    ''' <summary>Draws a character of a text. The last one is never drawn, see <see cref="Between"/>.</summary>
    Public Shared Function CharacterOf(text As String) As Char
        Return text(Between(1, text.Length) - 1)
    End Function

    ''' <summary>Draws an item of a list. The last one is never drawn unless it is alone, see <see cref="Between"/>.</summary>
    Public Shared Function ItemOf(items As IReadOnlyList(Of String)) As String
        Return items(Between(0, items.Count - 1))
    End Function

End Class
