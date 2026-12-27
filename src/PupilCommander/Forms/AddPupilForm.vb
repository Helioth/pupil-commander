''' <summary>Adds an existing pupil to the database.</summary>
Public Class AddPupilForm

    Private Sub AddPupilForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        HighlightUnderMouse(DownloadMaster, SharedImages.Download)
    End Sub

    Private Sub ExitButton_Click(sender As Object, e As EventArgs) Handles ExitButton.Click
        Close()
    End Sub

    ''' <summary>Fills in the name of the master from the cell of the pupil.</summary>
    Private Sub DownloadMaster_Click(sender As Object, e As EventArgs) Handles DownloadMaster.Click
        Dim pupil As Pupil = ReadFields()
        If pupil IsNot Nothing AndAlso Complete(pupil) Then MasterName.Text = pupil.Master
    End Sub

    Private Sub AddButton_Click(sender As Object, e As EventArgs) Handles AddButton.Click
        Dim pupil As Pupil = ReadFields()
        If pupil Is Nothing Then Return
        Store(pupil)
        MasterName.Text = pupil.Master
    End Sub

    ''' <summary>Reads the cell of a pupil, stores the pupil in the database and tells the user.</summary>
    Friend Shared Sub Store(pupil As Pupil)
        Dim pupils As New PupilStore(ProgramData.Current.Database)
        If pupils.Exists(pupil.Name, pupil.Server) Then
            Inform("The pupil '" & pupil.Name & "' on '" & pupil.Server.Code & "' already exists in the database." & vbCrLf & "Nothing saved.", "Pupil not saved")
            Return
        End If
        If Not Complete(pupil) Then Return
        Dim levelInCell As Integer = pupil.Level
        pupil.Level = Pupil.UnknownLevel ' The first training must update the pupil.
        pupil.LastTraining = 1
        pupils.Add(pupil)
        DatabaseManagerForm.ShowChanges()
        Inform("Pupil saved:" & vbCrLf & vbCrLf & "  Name: " & pupil.Name & vbCrLf & "  Master: " & pupil.Master & vbCrLf &
               "  ID: " & pupil.Id & vbCrLf & "  Level: " & levelInCell & vbCrLf & "  Server: " & pupil.Server.Code & vbCrLf &
               "  Password: " & pupil.Password, "Pupil saved")
    End Sub

    ''' <summary>Reads the fields, after correcting the names.</summary>
    ''' <returns>The pupil, or nothing when the name or the server is missing.</returns>
    Private Function ReadFields() As Pupil
        PupilName.Text = BruteName.Normalize(PupilName.Text)
        MasterName.Text = BruteName.Normalize(MasterName.Text)
        PasswordText.Text = PasswordText.Text.Trim()
        Dim server As GameServer = GameServer.FromCode(ServerChoice.Text)
        If PupilName.Text = "" OrElse server Is Nothing Then
            Inform("You must specify the pupil name and server first.", "Error")
            Return Nothing
        End If
        Return New Pupil With {.Name = PupilName.Text, .Server = server, .Master = MasterName.Text, .Password = PasswordText.Text}
    End Function

    ''' <summary>Reads the identifier, the level and the master in the cell of the pupil.</summary>
    ''' <returns>False when the pupil does not exist. When the server does not answer, the pupil stays as it is.</returns>
    Private Shared Function Complete(pupil As Pupil) As Boolean
        Dim cell As New CellPage(WebPage.Download(pupil.Server.CellUrl(pupil.Name)), pupil.Server)
        If cell.HasBrute Then
            pupil.Id = cell.Id
            pupil.Level = cell.Level
            If cell.Master <> "" Then pupil.Master = cell.Master
        ElseIf Not cell.IsEmpty Then
            Inform("The specified pupil doesn't exist on that server." & vbCrLf & "Nothing saved.", "Pupil not saved")
            Return False
        End If
        Return True
    End Function

End Class
