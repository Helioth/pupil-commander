''' <summary>Look of the small pages shown inside the windows.</summary>
Friend NotInheritable Class HtmlPage

    Private Const Header As String =
        "<html><body bgcolor='#000000' link='#F0BF2B' vlink='#F0BF2B' alink='#C36A00'>" &
        "<basefont size='-2' color='#FFFFFF' face='Verdana, Arial, Helvetica, sans-serif'><p align='center'>"
    Private Const Footer As String = "</p></font></body></html>"

    Public Const White As String = "#FFFFFF"
    Public Const Red As String = "#FF0000"
    Public Const TableStart As String = "<table cellspacing='1' cellpadding='1' border='2' bordercolor='#4C4A54'>"
    Public Const TableEnd As String = "</tbody></table>"

    Private Sub New()
    End Sub

    Public Shared Function Wrap(content As String) As String
        Return Header & content & Footer
    End Function

    ''' <summary>A page with a single message.</summary>
    Public Shared Function Message(text As String) As String
        Return Wrap(Colored(text, White) & "<br>")
    End Function

    Public Shared Function Colored(text As String, color As String) As String
        Return "<font size='-2' color='" & color & "'>" & text & "</font>"
    End Function

    Public Shared Function TitleCell(text As String, Optional color As String = White) As String
        Return "<th><font size='-2' color='" & color & "'>" & text & "</th>"
    End Function

    Public Shared Function Cell(text As String, Optional color As String = White) As String
        Return "<td><font size='-2' color='" & color & "'><p align='center'>" & text & "</p></td>"
    End Function

    ''' <summary>Name of a brute with a link to its cell.</summary>
    Public Shared Function BruteLink(name As String, server As GameServer) As String
        Dim domain As String = If(server Is Nothing, "", server.Domain)
        Return "<a href=http://" & name & domain & "/cellule>" & name & "</a>"
    End Function

End Class

''' <summary>Shows the opponents by server and level, and says which ones are missing.</summary>
Public NotInheritable Class OpponentsPage

    ''' <summary>A pupil has six fights on its first day and three on the other days.</summary>
    Private Const NeededAtLevelZero As Integer = 6
    Private Const NeededAtOtherLevels As Integer = 3

    Private Sub New()
    End Sub

    ''' <param name="opponents">Opponents sorted by server and level.</param>
    Public Shared Function Build(opponents As IReadOnlyList(Of Opponent)) As String
        Dim page As New StringBuilder
        Dim previous As Opponent = Nothing
        Dim countAtLevel As Integer = 0
        For Each opponent As Opponent In opponents
            Dim isNewServer As Boolean = previous Is Nothing OrElse previous.ServerCode <> opponent.ServerCode
            If isNewServer OrElse opponent.Level > previous.Level Then
                If previous IsNot Nothing Then EndLevel(page, previous.Level, countAtLevel)
                If isNewServer Then
                    StartServer(page, opponent)
                Else
                    For level As Integer = previous.Level + 1 To opponent.Level - 1
                        AppendMissing(page, NeededAtOtherLevels, level)
                    Next
                    page.Append("<br>")
                End If
                StartLevel(page, opponent.Level)
                countAtLevel = 0
            End If
            page.Append("<tr>" & HtmlPage.Cell(HtmlPage.BruteLink(opponent.Name, GameServer.FromCode(opponent.ServerCode))) & "</tr>")
            countAtLevel += 1
            previous = opponent
        Next
        If previous IsNot Nothing Then EndLevel(page, previous.Level, countAtLevel)
        Return HtmlPage.Wrap(page.ToString())
    End Function

    Private Shared Sub StartServer(page As StringBuilder, first As Opponent)
        page.Append("<br><br><font size='+2' color='#49F460'>" & first.ServerCode & " SERVER</font><br><br>")
        If first.Level = Pupil.UnknownLevel Then
            page.Append(HtmlPage.Colored("The following brutes could not be downloaded either due to a BE/TM or because they do not exist on server " &
                                         first.ServerCode & ".", HtmlPage.Red) & "<br><br>")
        End If
    End Sub

    Private Shared Sub StartLevel(page As StringBuilder, level As Integer)
        Dim title As String = If(level = Pupil.UnknownLevel, "Unknown brutes", "Level " & level)
        page.Append(HtmlPage.TableStart & "<thead><tr>" & HtmlPage.TitleCell(title) & "</tr></thead><tbody>")
    End Sub

    Private Shared Sub EndLevel(page As StringBuilder, level As Integer, count As Integer)
        page.Append(HtmlPage.TableEnd & "<br>")
        Dim needed As Integer = If(level = 0, NeededAtLevelZero, NeededAtOtherLevels)
        If level <> Pupil.UnknownLevel AndAlso count < needed Then AppendMissing(page, needed - count, level)
    End Sub

    Private Shared Sub AppendMissing(page As StringBuilder, count As Integer, level As Integer)
        page.Append(HtmlPage.Colored("Missing " & count & " opponents at level " & level & "!", HtmlPage.Red) & "<br>")
    End Sub

End Class
