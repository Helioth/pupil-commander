''' <summary>Reads the cell of a brute, the page with its level, its master, its pupils and its tournament.</summary>
''' <remarks>A fact that the page does not give is returned as 0, as an empty text or, for the level, as -1.</remarks>
Public Class CellPage

    Private Const StatisticsMarker As String = "<div class=""headStats headStats1"">"

    ' Written in place of the arena when the visitor has to log in, in the four languages.
    Private Shared ReadOnly LoginMessages As String() = {
        "Login to go to the Arena", "identifier pour aller dans l",
        "Identificarse para ir a la arena", "Sich einloggen und die Arena betreten"
    }

    Private ReadOnly html As String
    Private ReadOnly server As GameServer

    ''' <param name="source">Text of the page as received.</param>
    Public Sub New(source As String, server As GameServer)
        html = If(HttpUtility.UrlDecode(source), "")
        Me.server = server
    End Sub

    Public ReadOnly Property IsEmpty As Boolean
        Get
            Return String.IsNullOrWhiteSpace(html)
        End Get
    End Property

    ''' <summary>True when the page belongs to an existing brute.</summary>
    Public ReadOnly Property HasBrute As Boolean
        Get
            Return IdPattern.IsMatch(html)
        End Get
    End Property

    ''' <summary>True when the brute is protected by a password and the visitor did not give it.</summary>
    Public ReadOnly Property AsksForPassword As Boolean
        Get
            Return LoginMessages.Any(Function(message) html.Contains(message))
        End Get
    End Property

    ''' <summary>True during a "brutal error" or a technical maintenance of the server.</summary>
    Public ReadOnly Property IsServerDown As Boolean
        Get
            Return html.Contains("<div class=""classicFoot"">")
        End Get
    End Property

    ''' <summary>True when the server offers to create the brute, which means that it does not exist.</summary>
    Public ReadOnly Property IsCreationForm As Boolean
        Get
            Return html.Contains("<div id=""swf_create_form"" class=""swf"">")
        End Get
    End Property

    Private Shared ReadOnly IdPattern As New Regex("_idi([0-9]+)")
    Public ReadOnly Property Id As Long
        Get
            Return ToNumber(IdPattern.Match(html).Groups(1).Value)
        End Get
    End Property

    Public ReadOnly Property Level As Integer
        Get
            Dim page As New PageReader(html)
            If page.SkipTo("<div class=""objects"">") AndAlso page.SkipTo(server.LevelLabel) Then
                Dim number As Integer
                If Integer.TryParse(page.ReadUntil("</span>"), number) Then Return number
            End If
            Return Pupil.UnknownLevel
        End Get
    End Property

    ''' <summary>Percentage of the current level already done, or Nothing.</summary>
    Public ReadOnly Property LevelProgress As Integer?
        Get
            Dim page As New PageReader(html)
            If Not page.SkipTo("<div class=""levelBarContainer"">") OrElse Not page.SkipTo("width: ") Then Return Nothing
            Dim width As Double
            If Not Double.TryParse(page.ReadUntil("%"), NumberStyles.Float, CultureInfo.InvariantCulture, width) Then Return Nothing
            Return CInt(width)
        End Get
    End Property

    ''' <summary>Name of the master in lower case.</summary>
    Public ReadOnly Property Master As String
        Get
            Dim page As New PageReader(html)
            If Not page.SkipTo("<div class=""value valueRef""") OrElse Not page.SkipTo("/cellule"">") Then Return ""
            Return page.ReadUntil("</a></div>").Replace("&nbsp;", "").Trim().ToLower()
        End Get
    End Property

    Private Shared ReadOnly RemainingFightsPattern As New Regex(" ([1-6]) ")
    ''' <summary>Number of fights that the brute can still do today.</summary>
    Public ReadOnly Property RemainingFights As Integer
        Get
            ' This block says when new fights will be available: none is left today.
            If html.Contains("<div class=""areneDetails"">") Then Return 0
            Dim page As New PageReader(html)
            If Not page.SkipTo("<div class=""areneInfos"">") Then Return 0
            Return CInt(ToNumber(RemainingFightsPattern.Match(page.ReadUntil("</div>")).Groups(1).Value))
        End Get
    End Property

    Public ReadOnly Property Victories As Long
        Get
            Return ReadStatistic("onmouseout=""mt.js.Tip.hide()"">")
        End Get
    End Property

    Public ReadOnly Property PupilCount As Long
        Get
            Return ReadStatistic("<a href=""/dojo"">")
        End Get
    End Property

    ''' <summary>Position of the brute among the brutes of the same rank.</summary>
    Public ReadOnly Property Ranking As Long
        Get
            Dim page As New PageReader(html)
            If Not page.SkipTo(RankingLink) OrElse Not page.SkipTo(RankingLink) OrElse Not page.SkipTo(">") Then Return 0
            Return ToNumber(page.ReadUntil("<").Replace("&nbsp;", ""))
        End Get
    End Property

    Private Const RankingLink As String = "<a href=""/ranking"
    ''' <summary>Number of the title of the brute, from "10" to "0" (the best), or "null" for the beginners.</summary>
    Public ReadOnly Property Rank As String
        Get
            Dim page As New PageReader(html)
            If Not page.SkipTo(RankingLink) OrElse Not page.SkipTo("?r=") Then Return ""
            Return page.ReadUntil(""">")
        End Get
    End Property

    Public ReadOnly Property GraphicCode As String
        Get
            Dim page As New PageReader(html)
            If Not page.SkipTo(";gfx=") AndAlso Not page.SkipTo("gfx=") Then Return ""
            Return page.ReadUntil(";flip=").Replace("&amp", "")
        End Get
    End Property

    Public ReadOnly Property Clan As String
        Get
            Dim page As New PageReader(html)
            If Not page.SkipTo("/team/") OrElse Not page.SkipTo("<div>Clan ") Then Return ""
            Return page.ReadUntil("</div>")
        End Get
    End Property

    ''' <summary>True when the list of the pupils of this brute says that one of them gave experience.</summary>
    Public Function GaveExperience(pupilName As String) As Boolean
        Dim page As New PageReader(html)
        Return page.SkipTo(" " & pupilName) AndAlso page.SkipTo("<div class=""") AndAlso page.ReadUntil(""">") = "ldetails"
    End Function

    ''' <summary>Reads the tournament of the day.</summary>
    Public Function ReadTournament(bruteName As String) As Tournament
        Return Tournament.Read(html, server, bruteName)
    End Function

    ''' <summary>Reads the number that follows the second occurrence of a marker in the statistics.</summary>
    Private Function ReadStatistic(marker As String) As Long
        Dim page As New PageReader(html)
        If Not page.SkipTo(StatisticsMarker) OrElse Not page.SkipTo(marker) OrElse Not page.SkipTo(marker) Then Return 0
        Return ToNumber(page.ReadUntil("<"))
    End Function

    Private Shared Function ToNumber(text As String) As Long
        Dim number As Long
        Return If(Long.TryParse(text, number), number, 0)
    End Function

End Class

''' <summary>Goes through a page from marker to marker. Capital letters do not matter in the markers.</summary>
Friend Class PageReader

    Private ReadOnly text As String
    Private position As Integer

    Public Sub New(text As String)
        Me.text = text
    End Sub

    ''' <summary>Moves right after the next occurrence of a marker.</summary>
    ''' <returns>False when there is none; the position does not change then.</returns>
    Public Function SkipTo(marker As String) As Boolean
        Dim found As Integer = text.IndexOf(marker, position, StringComparison.OrdinalIgnoreCase)
        If found < 0 Then Return False
        position = found + marker.Length
        Return True
    End Function

    ''' <summary>Reads the text before a marker, without moving.</summary>
    ''' <returns>The text, or an empty text when the marker is missing.</returns>
    Public Function ReadUntil(marker As String) As String
        Dim found As Integer = text.IndexOf(marker, position, StringComparison.OrdinalIgnoreCase)
        Return If(found < 0, "", text.Substring(position, found - position))
    End Function

End Class
