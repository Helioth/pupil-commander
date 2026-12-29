''' <summary>How many opponents the pupils need, and at which levels.</summary>
''' <remarks>Do not mix up the level of a pupil and the level of its opponents, two levels lower. The pupils up to level 2 need
''' six opponents, and all of them look at level 0: a list needs six opponents at level 0 and three at each other level.</remarks>
Public NotInheritable Class OpponentRules

    ''' <summary>The opponents are chosen this number of levels below the pupil: they are easier to beat and still give two points.</summary>
    Public Const LevelsBelowPupil As Integer = 2

    ' A pupil has six fights on its first day, when it can already reach level 2, and three on the other days.
    Private Const FightsOnFirstDay As Integer = 6
    Private Const FightsOnOtherDays As Integer = 3
    Private Const HighestLevelOnFirstDay As Integer = 2

    Private Sub New()
    End Sub

    ''' <summary>Number of opponents that a pupil of this level needs.</summary>
    Public Shared Function NeededByPupil(pupilLevel As Integer) As Integer
        Return If(pupilLevel <= HighestLevelOnFirstDay, FightsOnFirstDay, FightsOnOtherDays)
    End Function

    ''' <summary>Number of opponents of this level that the list needs, so that no pupil misses any.</summary>
    Public Shared Function NeededAtLevel(opponentLevel As Integer) As Integer
        Return NeededByPupil(opponentLevel + LevelsBelowPupil)
    End Function

End Class
