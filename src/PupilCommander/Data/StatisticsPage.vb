''' <summary>Shows the number of pupils by server, then by server or level and by master.</summary>
Public NotInheritable Class StatisticsPage

    ''' <summary>The columns that the page may be grouped or sorted by.</summary>
    Public Const ServerColumn As String = "server"
    Public Const LevelColumn As String = "level"
    Public Const MasterColumn As String = "master"
    Public Const NumberColumn As String = "number"

    Private Shared ReadOnly KnownColumns As String() = {ServerColumn, LevelColumn, MasterColumn, NumberColumn}

    Private Sub New()
    End Sub

    ''' <param name="groupColumn"><see cref="ServerColumn"/> or <see cref="LevelColumn"/>.</param>
    ''' <param name="sortColumn">The group column, <see cref="MasterColumn"/> or <see cref="NumberColumn"/>.</param>
    Public Shared Function Build(database As Database, Optional groupColumn As String = ServerColumn,
                                 Optional sortColumn As String = NumberColumn, Optional descending As Boolean = True) As String
        ' These names become part of the request.
        If Not KnownColumns.Contains(groupColumn) OrElse Not KnownColumns.Contains(sortColumn) Then Throw New ArgumentException("Unknown column.")
        Dim page As New StringBuilder
        AppendSummary(page, database)
        page.Append("<br>")
        AppendDetail(page, database, groupColumn, sortColumn, descending)
        Return HtmlPage.Wrap(page.ToString())
    End Function

    Private Shared Sub AppendSummary(page As StringBuilder, database As Database)
        page.Append(HtmlPage.Colored("Summary by server:", HtmlPage.White) & "<br>" & HtmlPage.TableStart & "<thead><tr>")
        For Each server As GameServer In GameServer.All
            page.Append(HtmlPage.TitleCell(server.Code))
        Next
        page.Append(HtmlPage.TitleCell("TOTAL", HtmlPage.Red) & "</tr></thead><tbody><tr>")
        For Each server As GameServer In GameServer.All
            page.Append(HtmlPage.Cell(CStr(database.QueryNumber("SELECT COUNT(*) FROM pupils WHERE server = @1", server.Code))))
        Next
        page.Append(HtmlPage.Cell(CStr(database.QueryNumber("SELECT COUNT(*) FROM pupils")), HtmlPage.Red) & "</tr>" & HtmlPage.TableEnd)
    End Sub

    Private Shared Sub AppendDetail(page As StringBuilder, database As Database, groupColumn As String, sortColumn As String, descending As Boolean)
        page.Append(HtmlPage.Colored("Detail by " & groupColumn & " and master:", HtmlPage.White) & "<br>" & HtmlPage.TableStart & "<thead><tr>" &
                    HtmlPage.TitleCell(StrConv(groupColumn, VbStrConv.ProperCase)) & HtmlPage.TitleCell("Master") & HtmlPage.TitleCell("# pupils") &
                    "</tr></thead><tbody>")
        Dim request As String = "SELECT server, level, master, COUNT(*) number FROM pupils GROUP BY " & groupColumn & ", master ORDER BY " &
                                sortColumn & If(descending, " DESC", " ASC")
        For Each line As String In database.Query(request, Function(row) BuildLine(row, groupColumn))
            page.Append(line)
        Next
        page.Append(HtmlPage.TableEnd)
    End Sub

    Private Shared Function BuildLine(row As IDataRecord, groupColumn As String) As String
        Return "<tr>" & HtmlPage.Cell(row.Text(groupColumn)) &
               HtmlPage.Cell(HtmlPage.BruteLink(row.Text("master"), GameServer.FromCode(row.Text("server")))) &
               HtmlPage.Cell(row.Text("number")) & "</tr>"
    End Function

End Class
