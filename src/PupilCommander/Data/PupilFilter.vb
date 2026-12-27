''' <summary>Chooses pupils by server, by master and by level. A list left to Nothing does not filter; an empty list
''' keeps no pupil at all.</summary>
Public Class PupilFilter

    Public Property ServerCodes As IReadOnlyList(Of String)
    Public Property Masters As IReadOnlyList(Of String)
    Public Property Levels As IReadOnlyList(Of Integer)

    ''' <summary>True when nothing can match the filter.</summary>
    Public ReadOnly Property IsEmpty As Boolean
        Get
            Return IsEmptyList(ServerCodes) OrElse IsEmptyList(Masters) OrElse (Levels IsNot Nothing AndAlso Levels.Count = 0)
        End Get
    End Property

    Private Shared Function IsEmptyList(list As IReadOnlyList(Of String)) As Boolean
        Return list IsNot Nothing AndAlso list.Count = 0
    End Function

    ''' <summary>Writes the condition of the request.</summary>
    ''' <param name="values">Receives the values of its parameters.</param>
    ''' <returns>The WHERE part, or an empty text when nothing is filtered.</returns>
    Friend Function BuildCondition(values As List(Of Object)) As String
        Dim conditions As New List(Of String)
        AddCondition(conditions, values, "server", ServerCodes)
        AddCondition(conditions, values, "master", Masters)
        AddCondition(conditions, values, "level", Levels?.Cast(Of Object)())
        Return If(conditions.Count = 0, "", " WHERE " & String.Join(" AND ", conditions))
    End Function

    ''' <summary>Writes the order of the pupils: by the filtered columns, or by server, master and name.</summary>
    Friend Function BuildOrder() As String
        Dim columns As New List(Of String)
        If ServerCodes IsNot Nothing Then columns.Add("server")
        If Masters IsNot Nothing Then columns.Add("master")
        If Levels IsNot Nothing Then columns.Add("level")
        If columns.Count = 0 Then columns.AddRange({"server", "master", "name"})
        Return " ORDER BY " & String.Join(", ", columns)
    End Function

    Private Shared Sub AddCondition(conditions As List(Of String), values As List(Of Object), column As String, accepted As IEnumerable(Of Object))
        If accepted Is Nothing Then Return
        Dim names As New List(Of String)
        For Each value As Object In accepted
            values.Add(value)
            names.Add("@" & values.Count)
        Next
        conditions.Add(column & " IN (" & String.Join(", ", names) & ")")
    End Sub

End Class
