''' <summary>The internet addresses already used to create pupils.</summary>
''' <remarks>A new pupil gives experience to its master only when its address is new for this master and when no more
''' than one other pupil came from this address on the same server.</remarks>
Public Class IpStore

    Private Const PupilsPerServer As Integer = 2

    Private ReadOnly database As Database

    Public Sub New(database As Database)
        Me.database = database
    End Sub

    ''' <summary>True when a pupil created from this address can still give experience to this master.</summary>
    Public Function CanGiveExperience(ip As String, server As GameServer, master As String) As Boolean
        Return database.QueryNumber("SELECT COUNT(*) FROM ips WHERE ip = @1 AND server = @2", ip, server.Code) < PupilsPerServer AndAlso
               database.QueryNumber("SELECT COUNT(*) FROM ips WHERE ip = @1 AND server = @2 AND master = @3", ip, server.Code, master) = 0
    End Function

    Public Sub Add(ip As String, server As GameServer, master As String, gaveExperience As Boolean)
        database.Execute("INSERT INTO ips (ip, server, master, xp) VALUES (@1, @2, @3, @4)", ip, server.Code, master, gaveExperience)
    End Sub

    ''' <summary>Describes the addresses already used and estimates how many the internet provider can still give.</summary>
    Public Function BuildReport() As String
        Dim usedCount As Long = database.QueryNumber("SELECT COUNT(DISTINCT ip) FROM ips")
        If usedCount = 0 Then Return "You have no saved IPs."

        Dim report As New StringBuilder
        Dim poolSize As Long = AppendPoolEstimate(report)
        For Each server As GameServer In GameServer.All
            AppendRemaining(report, server, poolSize)
        Next
        report.AppendLine().Append("You have used and saved ").Append(usedCount.ToString("##,##0")).
               AppendLine(" IPs for the following masters:").AppendLine()
        For Each line As String In database.Query(
            "SELECT server, master, COUNT(DISTINCT ip) number FROM ips GROUP BY server, master ORDER BY number DESC",
            Function(row) row.Text("master") & " (" & row.Text("server") & "): " & row.Number("number") & " IP")
            report.AppendLine(line)
        Next
        Return report.ToString()
    End Function

    ''' <summary>Estimates the number of addresses of the provider from the networks already seen: each one counts for
    ''' 255 addresses, and the fewer networks there are among the addresses, the better they are all known.</summary>
    Private Function AppendPoolEstimate(report As StringBuilder) As Long
        Dim addresses As List(Of String) = database.Query("SELECT DISTINCT ip FROM ips", Function(row) row.Text("ip")).
            Where(Function(ip) ip.Contains(".")).ToList()
        Dim networks As Integer = addresses.Select(Function(ip) String.Join(".", ip.Split("."c).Take(3))).Distinct().Count()
        Dim poolSize As Long = 0
        If addresses.Count > 0 Then
            ' As long as every address has its own network, the pool would look infinite: one of them is then left out.
            Dim unknownShare As Double = Math.Min(networks, addresses.Count - 1) / addresses.Count
            poolSize = CLng(Math.Round(networks * 255L / (1.0 - unknownShare)))
        End If
        report.Append("Based on stored IPs, the estimate of your IP pool size is ").Append(poolSize.ToString("##,##0")).
               Append(" IPs (").Append(addresses.Count).Append(" distinct IPs split into ").Append(networks).
               AppendLine(" distinct first three octets).").AppendLine()
        Return poolSize
    End Function

    Private Sub AppendRemaining(report As StringBuilder, server As GameServer, poolSize As Long)
        Dim successful As Long = CountByResult(server, True)
        If successful = 0 Then Return
        Dim failed As Long = CountByResult(server, False)
        ' An address is used up after two pupils with experience or after one pupil without.
        Dim usedUp As Long = failed + database.QueryNumber(
            "SELECT COUNT(DISTINCT ip) FROM ips WHERE server = @1 " &
            "AND ip NOT IN (SELECT ip FROM ips WHERE xp = 0 AND server = @1) " &
            "AND ip NOT IN (SELECT ip FROM ips WHERE xp = 1 AND server = @1 GROUP BY ip HAVING COUNT(ip) < 2)", server.Code)
        Dim successRate As Double = successful / (failed + successful)
        Dim remaining As Long = CLng(Math.Max((poolSize - usedUp) * successRate, 0))
        report.Append("The estimate of the remaining number of XP IPs on ").Append(server.Code).Append(" is ").
               Append(remaining.ToString("##,##0")).Append(" (unused XP ratio of ").
               Append((remaining / Math.Max(poolSize, 1)).ToString("##0%")).AppendLine(").")
    End Sub

    Private Function CountByResult(server As GameServer, gaveExperience As Boolean) As Long
        Return database.QueryNumber("SELECT COUNT(DISTINCT ip) FROM ips WHERE xp = @1 AND server = @2", gaveExperience, server.Code)
    End Function

End Class
