''' <summary>What the user asks for a pet or for a speciality.</summary>
Public Enum TraitCondition
    Ignored
    Wanted
    Refused
End Enum

''' <summary>The conditions of a search among the brutes. A brute must fulfil all of them.</summary>
Public Class SearchCriteria

    ''' <summary>False when the brutes must have at least the given numbers; true when they must have less.</summary>
    Public Property MustBeBelow As Boolean
    Public ReadOnly Property Points As New Dictionary(Of PointKind, Integer)
    Public ReadOnly Property Totals As New Dictionary(Of TotalKind, Integer)
    Public ReadOnly Property Specialities As New Dictionary(Of Speciality, TraitCondition)
    Public ReadOnly Property Pets As New Dictionary(Of Pet, TraitCondition)
    ''' <summary>The wanted weapons.</summary>
    Public ReadOnly Property Weapons As New List(Of Weapon)

    Public Function AreFulfilledBy(brute As Integer, forecast As BruteForecast) As Boolean
        For Each condition In Points
            If Not IsFulfilled(forecast.GetPoints(brute, condition.Key), condition.Value) Then Return False
        Next
        For Each condition In Totals
            If Not IsFulfilled(forecast.GetTotal(brute, condition.Key), condition.Value) Then Return False
        Next
        For Each condition In Specialities
            If Not IsFulfilled(forecast.Has(brute, condition.Key), condition.Value) Then Return False
        Next
        For Each condition In Pets
            If Not IsFulfilled(forecast.Has(brute, condition.Key), condition.Value) Then Return False
        Next
        For Each weapon As Weapon In Weapons
            If Not forecast.Has(brute, weapon) Then Return False
        Next
        Return True
    End Function

    Private Function IsFulfilled(value As Integer, limit As Integer) As Boolean
        Return If(MustBeBelow, value < limit, value >= limit)
    End Function

    Private Shared Function IsFulfilled(isPresent As Boolean, condition As TraitCondition) As Boolean
        Return condition = TraitCondition.Ignored OrElse isPresent = (condition = TraitCondition.Wanted)
    End Function

End Class
