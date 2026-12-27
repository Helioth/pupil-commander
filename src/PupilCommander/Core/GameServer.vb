''' <summary>One of the four servers of the game, each with its own language and its own brutes.</summary>
Public NotInheritable Class GameServer

    ''' <summary>The four servers, in the order used everywhere in the program and in its database.</summary>
    Public Shared ReadOnly All As IReadOnlyList(Of GameServer) = {
        New GameServer(0, "COM", ".mybrute.com", "Level "),
        New GameServer(1, "FR", ".labrute.fr", "Niveau "),
        New GameServer(2, "ES", ".elbruto.es", "Nivel "),
        New GameServer(3, "DE", ".meinbrutalo.de", "Level ")
    }

    ''' <summary>Position in <see cref="All"/>.</summary>
    Public ReadOnly Property Index As Integer
    ''' <summary>Short name written in the database: COM, FR, ES or DE.</summary>
    Public ReadOnly Property Code As String
    ''' <summary>Domain with its leading dot: the page of a brute is its name followed by this domain.</summary>
    Public ReadOnly Property Domain As String
    ''' <summary>Word written before the level in the page of a brute.</summary>
    Public ReadOnly Property LevelLabel As String

    Private Sub New(index As Integer, code As String, domain As String, levelLabel As String)
        Me.Index = index
        Me.Code = code
        Me.Domain = domain
        Me.LevelLabel = levelLabel
    End Sub

    ''' <summary>Finds a server by its short name.</summary>
    ''' <returns>The server, or Nothing when the name is unknown.</returns>
    Public Shared Function FromCode(code As String) As GameServer
        Return All.FirstOrDefault(Function(server) server.Code = code)
    End Function

    ''' <summary>Address of the cell of a brute, the page with its level, its master and its pupils.</summary>
    Public Function CellUrl(bruteName As String) As String
        Return "http://" & bruteName & Domain & "/cellule"
    End Function

    Public Overrides Function ToString() As String
        Return Code
    End Function

End Class
