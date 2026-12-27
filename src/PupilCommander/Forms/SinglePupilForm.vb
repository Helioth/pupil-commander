''' <summary>Describes entirely a single pupil to create.</summary>
Public Class SinglePupilForm

    ''' <summary>The pupil: what the window shows first, then what the user entered.</summary>
    Public Property Request As PupilRequest
    ''' <summary>True when the user confirmed a pupil that can be created.</summary>
    Public Property IsAccepted As Boolean

    Private Sub SinglePupilForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PupilName.Text = Request.Name
        ServerChoice.SelectedIndex = If(Request.Server Is Nothing, 0, Request.Server.Index)
        MasterName.Text = Request.Master
        PasswordText.Text = Request.Password
        HighlightUnderMouse(OpenNames, SharedImages.Graphics)
    End Sub

    Private Sub AbandonButton_Click(sender As Object, e As EventArgs) Handles AbandonButton.Click
        Close()
    End Sub

    Private Sub OpenNames_Click(sender As Object, e As EventArgs) Handles OpenNames.Click
        NamesAndGraphicsForm.Show()
    End Sub

    Private Sub OkButton_Click(sender As Object, e As EventArgs) Handles OkButton.Click
        Request = New PupilRequest With {
            .Name = BruteName.Normalize(PupilName.Text),
            .Server = GameServer.FromCode(ServerChoice.Text),
            .Master = MasterName.Text.Trim(),
            .Password = PasswordText.Text.Trim(),
            .GraphicCode = GraphicCode.Choose(ProgramData.Current.Names.Graphics)
        }
        IsAccepted = IsPossible(Request)
        If IsAccepted Then Close()
    End Sub

    ''' <summary>Checks that nothing is missing, that the master exists and that the name of the pupil is free.</summary>
    Private Shared Function IsPossible(request As PupilRequest) As Boolean
        If request.Name = "" Then
            Inform("You must enter a name for your brute." & vbCrLf & "Please change parameters and retry.", "Enter a brute name")
        ElseIf request.Server Is Nothing Then
            Inform("You must select a server for your brute." & vbCrLf & "Please change parameters and retry.", "Select a server")
        ElseIf request.Master = "" Then
            Inform("You must enter a name for your master." & vbCrLf & "Please change parameters and retry.", "Enter a master name")
        ElseIf CheckAndReport(request.Server, request.Master, "Master") Then
            If BruteCheck.Run(request.Server, request.Name).Status <> BruteStatus.Found Then Return True
            Inform("Brute '" & request.Name & "' already exists on " & request.Server.Code & "." & vbCrLf &
                   "Please change parameters and retry.", "Brute already exists")
        End If
        Return False
    End Function

End Class
