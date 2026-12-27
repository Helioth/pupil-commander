''' <summary>Explains to the user why a brute cannot be used.</summary>
Friend Module BruteStatusMessages

    ''' <summary>Visits a brute and tells the user when something is wrong with it or with its server.</summary>
    ''' <param name="description">What this brute is, for the message: "Brute" or "Master".</param>
    ''' <returns>True when the brute exists and the server works.</returns>
    Public Function CheckAndReport(server As GameServer, brute As String, description As String) As Boolean
        Select Case BruteCheck.Run(server, brute).Status
            Case BruteStatus.Found
                Return True
            Case BruteStatus.ServerDown
                Inform("There is a brutal error / technical maintenance on " & server.Code & "." & vbCrLf &
                       "You will not be able to create a brute on this server at the moment.", "Brutal error / technical maintenance")
            Case BruteStatus.IpBanned
                Inform("Your IP is banned on the server " & server.Code & "." & vbCrLf &
                       "You will not be able to create a brute on this server at the moment.", "IP Ban")
            Case BruteStatus.Missing
                Inform(description & " '" & brute & "' doesn't exist on " & server.Code & "." & vbCrLf &
                       "Please change parameters and retry.", description & " doesn't exist")
            Case Else
                Inform("The server " & server.Code & " gave an unknown answer about the brute '" & brute & "'.", "Network exception!")
        End Select
        Return False
    End Function

End Module
