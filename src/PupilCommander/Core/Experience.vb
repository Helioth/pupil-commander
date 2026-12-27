''' <summary>Experience points: a brute reaches level n with n to the power 2.3 points.</summary>
Public NotInheritable Class Experience

    Private Const Exponent As Double = 2.3

    Private Sub New()
    End Sub

    ''' <summary>Points needed to go from a level to the next one.</summary>
    Public Shared Function PointsOfLevel(level As Integer) As Long
        Return CLng(Math.Round(WidthOfLevel(level)))
    End Function

    ''' <summary>Points that a brute still needs to reach the next level.</summary>
    ''' <param name="progress">Percentage of the level already done.</param>
    Public Shared Function PointsToNextLevel(level As Integer, progress As Integer) As Long
        Return CLng(Math.Round((100 - progress) / 100 * WidthOfLevel(level)))
    End Function

    ''' <summary>All the points of a brute.</summary>
    ''' <param name="progress">Percentage of the level already done.</param>
    Public Shared Function TotalPoints(level As Integer, progress As Integer) As Long
        Return CLng(Math.Floor(level ^ Exponent) + Math.Round(progress / 100 * WidthOfLevel(level)))
    End Function

    Private Shared Function WidthOfLevel(level As Integer) As Double
        Return (level + 1.0) ^ Exponent - level ^ Exponent
    End Function

End Class
