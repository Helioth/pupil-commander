''' <summary>Presents the authors. The balls bounce around the text; the small picture replaces them with cubes.</summary>
Public Class AboutForm

    Private Const BallCount As Integer = 47
    Private Const BallDiameter As Integer = 12
    Private Const FramesPerSecond As Integer = 25
    Private Const ForceOnAll As Single = 8
    Private Const ForceOnOne As Single = 60

    Private ReadOnly pictures As New List(Of PictureBox)
    Private balls As BouncingBalls
    Private cubes As SpinningCubes

    Private Sub AboutForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer, True)
        balls = New BouncingBalls(BallCount, BallDiameter, Width, Height)
        For index As Integer = 0 To BallCount - 1
            AddBall(index)
        Next
        CubesButton.BringToFront()
        HighlightUnderMouse(ShakeButton, ShakeImages)
        OpenLinksOutside(PresentationText)
        BallTimer.Interval = 1000 \ FramesPerSecond
        BallTimer.Start()
    End Sub

    Private Sub AddBall(index As Integer)
        Dim picture As New PictureBox With {
            .Image = BallImages.Images(0), .Size = New Size(BallDiameter, BallDiameter), .SizeMode = PictureBoxSizeMode.Zoom,
            .Location = balls.LocationOf(index), .Cursor = Cursors.Hand
        }
        HighlightUnderMouse(picture, BallImages)
        AddHandler picture.Click, Sub() balls.Kick(index, ForceOnOne)
        pictures.Add(picture)
        Controls.Add(picture)
        picture.BringToFront()
    End Sub

    Private Sub BallTimer_Tick(sender As Object, e As EventArgs) Handles BallTimer.Tick
        balls.Move()
        SuspendLayout()
        For index As Integer = 0 To BallCount - 1
            pictures(index).Location = balls.LocationOf(index)
        Next
        ResumeLayout()
    End Sub

    Private Sub CubeTimer_Tick(sender As Object, e As EventArgs) Handles CubeTimer.Tick
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        If cubes IsNot Nothing Then
            cubes.Draw(e.Graphics, New PointF(CSng(ClientSize.Width / 2 + ShakeButton.Width * 0.9), CSng(ClientSize.Height / 2)))
        End If
        e.Graphics.DrawRectangle(Pens.Black, 0, 0, Width - 1, Height - 1)
    End Sub

    Private Sub ShakeButton_Click(sender As Object, e As EventArgs) Handles ShakeButton.Click
        For index As Integer = 0 To BallCount - 1
            balls.Kick(index, ForceOnAll)
        Next
    End Sub

    ''' <summary>Goes from the balls to the cubes and back.</summary>
    Private Sub CubesButton_Click(sender As Object, e As EventArgs) Handles CubesButton.Click
        Dim showCubes As Boolean = cubes Is Nothing
        cubes = If(showCubes, New SpinningCubes, Nothing)
        CubesButton.Image = If(showCubes, My.Resources.ballicon, My.Resources.cube)
        BallTimer.Enabled = Not showCubes
        CubeTimer.Enabled = showCubes
        pictures.SetVisible(Not showCubes)
        ShakeButton.Visible = Not showCubes
        Refresh()
    End Sub

    Private Sub OkButton_Click(sender As Object, e As EventArgs) Handles OkButton.Click
        Close()
    End Sub

End Class
