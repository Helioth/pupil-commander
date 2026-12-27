''' <summary>Reads pages of ordinary web sites, such as the one that shows the internet address.</summary>
Public NotInheritable Class WebPage

    Private Sub New()
    End Sub

    ''' <summary>Reads a page, with several attempts.</summary>
    ''' <param name="mustStop">Asked before each attempt.</param>
    ''' <param name="onFailure">Called after a failed attempt with its number.</param>
    ''' <returns>The text of the page, or an empty text.</returns>
    Public Shared Function Download(url As String, Optional timeout As Integer = 10000, Optional attempts As Integer = 10,
                                    Optional mustStop As Func(Of Boolean) = Nothing, Optional onFailure As Action(Of Integer) = Nothing,
                                    Optional pauseAfterFailure As Integer = 1000) As String
        For attempt As Integer = 1 To attempts
            If mustStop IsNot Nothing AndAlso mustStop() Then Exit For
            Try
                Dim text As String = Read(url, timeout)
                If text.Trim() <> "" Then Return text
            Catch ex As Exception When TypeOf ex Is WebException OrElse TypeOf ex Is IOException OrElse TypeOf ex Is UriFormatException
                If onFailure IsNot Nothing Then onFailure(attempt)
                Thread.Sleep(pauseAfterFailure)
            End Try
        Next
        Return ""
    End Function

    Private Shared Function Read(url As String, timeout As Integer) As String
        Dim request As HttpWebRequest = DirectCast(WebRequest.Create(url), HttpWebRequest)
        request.AutomaticDecompression = DecompressionMethods.GZip Or DecompressionMethods.Deflate
        request.Headers.Add("Accept-Language", "en-US,en;q=0.8")
        request.Timeout = timeout
        Using response As WebResponse = request.GetResponse(), reader As New StreamReader(response.GetResponseStream())
            Return reader.ReadToEnd()
        End Using
    End Function

End Class
