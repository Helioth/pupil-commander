''' <summary>Messages and small behaviours that all the windows share.</summary>
Friend Module WindowTools

    Public Const ForumName As String = "mybrute.forumotion.com"

    ''' <summary>Name and version of the program, for the title of the windows.</summary>
    Public ReadOnly Property ProgramTitle As String
        Get
            Return "Pupil Commander " & My.Application.Info.Version.ToString(3) & " - by Sioc and niall0s"
        End Get
    End Property

    Public Sub Inform(message As String, title As String)
        MsgBox(message, MsgBoxStyle.OkOnly Or MsgBoxStyle.Information, title)
    End Sub

    ''' <summary>Asks a question and tells whether the user said yes.</summary>
    Public Function Ask(question As String, title As String) As Boolean
        Return MsgBox(question, MsgBoxStyle.YesNo Or MsgBoxStyle.Information, title) = MsgBoxResult.Yes
    End Function

    Public Function AskOrCancel(question As String, title As String) As MsgBoxResult
        Return MsgBox(question, MsgBoxStyle.YesNoCancel Or MsgBoxStyle.Information, title)
    End Function

    Public Sub ReportError(ex As Exception)
        Inform("Unhandled exception to report on " & ForumName & ": " & vbCrLf & vbCrLf & ex.ToString(), "BUG!")
    End Sub

    ''' <summary>Opens a page in the browser of the user.</summary>
    Public Sub OpenInBrowser(address As String)
        Try
            Process.Start(address)
        Catch ex As ComponentModel.Win32Exception
            Inform("The page could not be opened:" & vbCrLf & address & vbCrLf & vbCrLf & ex.Message, "Error")
        End Try
    End Sub

    ''' <summary>Opens the links of a text in the browser of the user.</summary>
    Public Sub OpenLinksOutside(text As RichTextBox)
        AddHandler text.LinkClicked, Sub(sender, e) OpenInBrowser(e.LinkText)
    End Sub

    ''' <summary>Opens the links of a page shown in a window in the browser of the user, not in this window.</summary>
    Public Sub OpenLinksOutside(view As WebBrowser)
        AddHandler view.Navigating,
            Sub(sender, e)
                ' The pages built by the program are loaded as about:blank.
                If e.Url.Scheme = "about" Then Return
                e.Cancel = True
                OpenInBrowser(e.Url.ToString())
            End Sub
    End Sub

    ''' <summary>Changes the picture of a button under the mouse.</summary>
    ''' <param name="highlighted">Position of the picture to show under the mouse; the other one is the normal picture.</param>
    Public Sub HighlightUnderMouse(button As PictureBox, images As ImageList, Optional highlighted As Integer = 1)
        AddHandler button.MouseEnter, Sub() button.Image = images.Images(highlighted)
        AddHandler button.MouseLeave, Sub() button.Image = images.Images(1 - highlighted)
    End Sub

    ''' <summary>Finds a control by its name, wherever it is in the window.</summary>
    <Extension>
    Public Function Find(Of T As Control)(window As Control, name As String) As T
        Return DirectCast(window.Controls.Find(name, True)(0), T)
    End Function

    <Extension>
    Public Sub SetVisible(controls As IEnumerable(Of Control), isVisible As Boolean)
        For Each control As Control In controls
            control.Visible = isVisible
        Next
    End Sub

    ''' <summary>Removes everything but the digits from what the user typed.</summary>
    Public Function DigitsOf(text As String) As String
        Return New String(text.Where(AddressOf Char.IsDigit).ToArray())
    End Function

End Module
