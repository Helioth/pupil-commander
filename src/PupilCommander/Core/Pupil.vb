''' <summary>A pupil of the database.</summary>
Public Class Pupil

    ''' <summary>Level written in the database as long as the real one is unknown.</summary>
    Public Const UnknownLevel As Integer = -1

    ''' <summary>Key of the row in the database.</summary>
    Public Property RowId As Long
    ''' <summary>Number of the brute in the game.</summary>
    Public Property Id As Long
    Public Property Name As String = ""
    Public Property Master As String = ""
    Public Property Server As GameServer
    Public Property Password As String = ""
    Public Property Level As Integer = UnknownLevel
    ''' <summary>Moment of the last training, see <see cref="TrainingClock"/>.</summary>
    Public Property LastTraining As Long

End Class

''' <summary>A brute that the pupils may fight against.</summary>
Public Class Opponent
    Public Property Name As String = ""
    Public Property Level As Integer = Pupil.UnknownLevel
    ''' <summary>Short name of the server. The user types it, so it may be unknown.</summary>
    Public Property ServerCode As String = ""
End Class

''' <summary>The clock of the database: seconds since 1 January 2011, 01:01:01.</summary>
Public NotInheritable Class TrainingClock

    Private Shared ReadOnly Origin As New Date(2011, 1, 1, 1, 1, 1)

    Private Sub New()
    End Sub

    Public Shared Function Now() As Long
        Return CLng(Math.Truncate((Date.Now - Origin).TotalSeconds))
    End Function

End Class
