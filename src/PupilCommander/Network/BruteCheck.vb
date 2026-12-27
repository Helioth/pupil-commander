Public Enum BruteStatus
    ''' <summary>The brute exists and the server works.</summary>
    Found
    Missing
    ''' <summary>"Brutal error" or technical maintenance.</summary>
    ServerDown
    ''' <summary>The server does not answer: it does so when it bans an internet address.</summary>
    IpBanned
    ''' <summary>The server answered with an unknown page.</summary>
    UnknownPage
End Enum

''' <summary>Result of the visit to the first page of a brute.</summary>
Public Class BruteCheck

    Private Const Timeout As Integer = 15000
    Private Shared ReadOnly MasterKeyPattern As New Regex("_mi([0-9]+)")

    Public Property Status As BruteStatus
    ''' <summary>Number written in the page of the brute. It is needed to create a pupil.</summary>
    Public Property MasterKey As String = ""
    ''' <summary>Description of an unknown page, for the log.</summary>
    Public Property Details As String = ""

    ''' <summary>Visits the first page of a brute until two visits in a row give the same result, so that a passing
    ''' error does not count.</summary>
    Public Shared Function Run(server As GameServer, brute As String) As BruteCheck
        Dim previous As BruteCheck
        Dim current As BruteCheck = Visit(server, brute)
        Do
            previous = current
            current = Visit(server, brute)
        Loop Until current.Status = previous.Status AndAlso current.MasterKey = previous.MasterKey
        Return current
    End Function

    Private Shared Function Visit(server As GameServer, brute As String) As BruteCheck
        Dim response As GameResponse = GameHttp.GetPage(server, brute, "", timeout:=Timeout)
        Dim check As New BruteCheck
        Dim html As String = HttpUtility.UrlDecode(response.Body)
        If response.IsEmpty Then
            check.Status = BruteStatus.IpBanned
        ElseIf html.Contains("<div class=""bversusContainer"">") Then
            check.MasterKey = MasterKeyPattern.Match(html).Groups(1).Value
            check.Status = If(check.MasterKey = "", BruteStatus.ServerDown, BruteStatus.Found)
        ElseIf html.Contains("<div class=""teasing_date"">") Then
            check.Status = BruteStatus.Missing
        ElseIf html.Contains("<div class=""classicFoot"">") Then
            check.Status = BruteStatus.ServerDown
        Else
            check.Status = BruteStatus.UnknownPage
            check.Details = "Server response: " & response.StatusCode & " | Server: " & server.Code & " | Master: " & brute
        End If
        Return check
    End Function

End Class
