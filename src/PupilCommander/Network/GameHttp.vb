''' <summary>Answer of a server of the game.</summary>
Public Class GameResponse
    ''' <summary>Text of the page, empty when there was no answer.</summary>
    Public Property Body As String = ""
    ''' <summary>HTTP status, 0 when there was no answer.</summary>
    Public Property StatusCode As Integer
    ''' <summary>Cookie to send with the next requests of the same brute.</summary>
    Public Property Cookie As String = ""

    Public ReadOnly Property IsEmpty As Boolean
        Get
            Return String.IsNullOrWhiteSpace(Body)
        End Get
    End Property

    ''' <summary>True when the server answered that it cannot give the page.</summary>
    Public ReadOnly Property IsError As Boolean
        Get
            Return StatusCode >= 400
        End Get
    End Property
End Class

''' <summary>Talks to the servers of the game. A network error never raises an exception: the answer is empty.</summary>
''' <remarks>The game closed; these requests are the ones of version 1.2.11 and can no longer be tried on it.</remarks>
Public NotInheritable Class GameHttp

    Private Const DefaultTimeout As Integer = 100000

    Private Sub New()
    End Sub

    ''' <summary>Reads a page of a brute.</summary>
    ''' <param name="page">Page of the brute, for example "cellule"; empty for the first one.</param>
    Public Shared Function GetPage(server As GameServer, brute As String, page As String, Optional cookie As String = "",
                                   Optional followRedirects As Boolean = True, Optional timeout As Integer = DefaultTimeout) As GameResponse
        Dim request As HttpWebRequest = CreateRequest(server, brute & server.Domain, page, cookie)
        request.AllowAutoRedirect = followRedirects
        request.Timeout = timeout
        Return ReadResponse(request)
    End Function

    ''' <summary>Reads the first page of a server.</summary>
    Public Shared Function GetHomePage(server As GameServer) As GameResponse
        Dim request As HttpWebRequest = CreateRequest(server, server.Domain.TrimStart("."c), "", "")
        request.AllowAutoRedirect = False
        Return ReadResponse(request)
    End Function

    ''' <summary>Sends a form to a page of a brute.</summary>
    ''' <param name="form">Fields of the form, already encoded.</param>
    ''' <param name="magic">Value of the X-Http-Magic header, see <see cref="SecurityKeys.CreationMagic"/>.</param>
    Public Shared Function Post(server As GameServer, brute As String, page As String, form As String,
                                Optional magic As String = "", Optional cookie As String = "") As GameResponse
        Dim request As HttpWebRequest = CreateRequest(server, brute & server.Domain, page, cookie)
        Dim content As Byte() = Encoding.ASCII.GetBytes(form)
        request.Method = "POST"
        request.ContentType = "application/x-www-form-urlencoded"
        request.ContentLength = content.Length
        request.AllowAutoRedirect = False
        If magic <> "" Then request.Headers.Add("X-Http-Magic", magic)
        Return ReadResponse(request, content)
    End Function

    ''' <summary>Gives the password of a brute to its server.</summary>
    Public Shared Function LogIn(server As GameServer, brute As String, password As String, Optional cookie As String = "") As GameResponse
        Return Post(server, brute, "login", "pass=" & password & "&submit=Enter", cookie:=cookie)
    End Function

    Private Shared Function CreateRequest(server As GameServer, host As String, page As String, cookie As String) As HttpWebRequest
        Dim request As HttpWebRequest = DirectCast(WebRequest.Create("http://" & host & "/" & page), HttpWebRequest)
        request.Proxy = ServerProxies.Find(server)
        request.AutomaticDecompression = DecompressionMethods.GZip
        request.UserAgent = "Mozilla Gecko Firefox PupilCommander"
        request.Headers.Add("Accept-Language", "en-gb,en;q=0.5")
        request.Headers.Add("Accept-Charset", "ISO-8859-1,utf-8;q=0.7,*;q=0.7")
        If cookie <> "" Then request.Headers.Add("Cookie", cookie)
        Return request
    End Function

    Private Shared Function ReadResponse(request As HttpWebRequest, Optional content As Byte() = Nothing) As GameResponse
        Try
            If content IsNot Nothing Then
                Using stream As Stream = request.GetRequestStream()
                    stream.Write(content, 0, content.Length)
                End Using
            End If
            Using response As HttpWebResponse = DirectCast(request.GetResponse(), HttpWebResponse)
                Return Convert(response)
            End Using
        Catch ex As WebException When TypeOf ex.Response Is HttpWebResponse
            Using response As HttpWebResponse = DirectCast(ex.Response, HttpWebResponse)
                Return Convert(response)
            End Using
        Catch ex As Exception When IsNetworkError(ex)
            Return New GameResponse
        Finally
            request.Abort()
        End Try
    End Function

    Private Shared Function Convert(response As HttpWebResponse) As GameResponse
        Dim result As New GameResponse With {
            .StatusCode = CInt(response.StatusCode),
            .Cookie = If(response.GetResponseHeader("Set-Cookie"), "")
        }
        Try
            Using reader As New StreamReader(response.GetResponseStream())
                result.Body = reader.ReadToEnd()
            End Using
        Catch ex As Exception When IsNetworkError(ex)
            ' The connection broke in the middle of the page, which is then left empty.
        End Try
        Return result
    End Function

    Private Shared Function IsNetworkError(ex As Exception) As Boolean
        Return TypeOf ex Is WebException OrElse TypeOf ex Is IOException
    End Function

End Class

''' <summary>The addresses of the four servers, looked up once and then used as proxies.</summary>
''' <remarks>Every brute has its own host name. Without this, each request would first have to look up a new name.</remarks>
Public NotInheritable Class ServerProxies

    Private Const Attempts As Integer = 6

    Private Shared ReadOnly Proxies(3) As WebProxy

    Private Sub New()
    End Sub

    ''' <summary>Looks up the servers that are not known yet.</summary>
    Public Shared Sub Prepare()
        For Each server As GameServer In GameServer.All
            Dim attempt As Integer = 0
            While Proxies(server.Index) Is Nothing AndAlso attempt < Attempts
                Proxies(server.Index) = LookUp(server)
                attempt += 1
            End While
        Next
    End Sub

    ''' <returns>The proxy of a server, or Nothing to contact it directly.</returns>
    Public Shared Function Find(server As GameServer) As WebProxy
        Return Proxies(server.Index)
    End Function

    Private Shared Function LookUp(server As GameServer) As WebProxy
        Try
            Return New WebProxy(Dns.GetHostEntry("www" & server.Domain).AddressList(0).ToString())
        Catch ex As SocketException
            Return Nothing
        End Try
    End Function

End Class
