''' <summary>The numbered messages of the log window, the most recent one first.</summary>
Public Class LogHistory

    Private Const MaximumLines As Integer = 1000

    Private ReadOnly lines As New LinkedList(Of String)
    Private lineCount As Long
    Private lastIsTemporary As Boolean

    ''' <summary>Adds a message.</summary>
    ''' <param name="isTemporary">The next message takes the place and the number of this one, as for a progress.</param>
    Public Sub Add(message As String, isTemporary As Boolean)
        If lastIsTemporary Then
            lines.RemoveFirst()
        Else
            lineCount += 1
        End If
        lines.AddFirst(lineCount & ") " & message & vbCrLf)
        If lines.Count > MaximumLines Then lines.RemoveLast()
        lastIsTemporary = isTemporary
    End Sub

    Public Overrides Function ToString() As String
        Return String.Concat(lines)
    End Function

End Class
