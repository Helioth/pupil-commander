<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AboutForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AboutForm))
        Me.OkButton = New System.Windows.Forms.Button
        Me.PresentationText = New System.Windows.Forms.RichTextBox
        Me.ShakeButton = New System.Windows.Forms.PictureBox
        Me.BallTimer = New System.Windows.Forms.Timer(Me.components)
        Me.CubeTimer = New System.Windows.Forms.Timer(Me.components)
        Me.BallImages = New System.Windows.Forms.ImageList(Me.components)
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.ShakeImages = New System.Windows.Forms.ImageList(Me.components)
        Me.CubesButton = New System.Windows.Forms.PictureBox
        CType(Me.ShakeButton, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CubesButton, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'OkButton
        '
        Me.OkButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.OkButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.OkButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.OkButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.OkButton.ForeColor = System.Drawing.Color.Maroon
        Me.OkButton.Location = New System.Drawing.Point(117, 204)
        Me.OkButton.Name = "OkButton"
        Me.OkButton.Size = New System.Drawing.Size(90, 37)
        Me.OkButton.TabIndex = 0
        Me.OkButton.Text = "OK !"
        Me.OkButton.UseVisualStyleBackColor = False
        '
        'PresentationText
        '
        Me.PresentationText.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.PresentationText.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.PresentationText.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PresentationText.ForeColor = System.Drawing.Color.Maroon
        Me.PresentationText.Location = New System.Drawing.Point(10, 11)
        Me.PresentationText.Name = "PresentationText"
        Me.PresentationText.ReadOnly = True
        Me.PresentationText.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None
        Me.PresentationText.Size = New System.Drawing.Size(328, 188)
        Me.PresentationText.TabIndex = 1
        Me.PresentationText.Text = resources.GetString("PresentationText.Text")
        '
        'ShakeButton
        '
        Me.ShakeButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.ShakeButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ShakeButton.Image = Global.PupilCommander.My.Resources.Resources.arb
        Me.ShakeButton.Location = New System.Drawing.Point(340, 12)
        Me.ShakeButton.Name = "ShakeButton"
        Me.ShakeButton.Size = New System.Drawing.Size(182, 230)
        Me.ShakeButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.ShakeButton.TabIndex = 2
        Me.ShakeButton.TabStop = False
        Me.ToolTip1.SetToolTip(Me.ShakeButton, "Click me to shake all balls" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "   ...or..." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "click on a given ball !")
        '
        'CubeTimer
        '
        Me.CubeTimer.Interval = 25
        '
        'BallTimer
        '
        '
        'BallImages
        '
        Me.BallImages.ImageStream = CType(resources.GetObject("BallImages.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.BallImages.TransparentColor = System.Drawing.Color.Transparent
        Me.BallImages.Images.SetKeyName(0, "amiga-boing-ball.png")
        Me.BallImages.Images.SetKeyName(1, "amiga-boing-ball2.png")
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 20000
        Me.ToolTip1.ForeColor = System.Drawing.Color.Maroon
        Me.ToolTip1.InitialDelay = 100
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.ReshowDelay = 50
        Me.ToolTip1.ShowAlways = True
        '
        'ShakeImages
        '
        Me.ShakeImages.ImageStream = CType(resources.GetObject("ShakeImages.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ShakeImages.TransparentColor = System.Drawing.Color.Transparent
        Me.ShakeImages.Images.SetKeyName(0, "arb.png")
        Me.ShakeImages.Images.SetKeyName(1, "arb2.png")
        '
        'CubesButton
        '
        Me.CubesButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CubesButton.Image = Global.PupilCommander.My.Resources.Resources.cube
        Me.CubesButton.Location = New System.Drawing.Point(507, 3)
        Me.CubesButton.Name = "CubesButton"
        Me.CubesButton.Size = New System.Drawing.Size(20, 21)
        Me.CubesButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.CubesButton.TabIndex = 70
        Me.CubesButton.TabStop = False
        '
        'AboutForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(530, 254)
        Me.Controls.Add(Me.CubesButton)
        Me.Controls.Add(Me.OkButton)
        Me.Controls.Add(Me.ShakeButton)
        Me.Controls.Add(Me.PresentationText)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "AboutForm"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Info"
        CType(Me.ShakeButton, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CubesButton, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents OkButton As System.Windows.Forms.Button
    Friend WithEvents PresentationText As System.Windows.Forms.RichTextBox
    Friend WithEvents ShakeButton As System.Windows.Forms.PictureBox
    Friend WithEvents BallTimer As System.Windows.Forms.Timer
    Friend WithEvents CubeTimer As System.Windows.Forms.Timer
    Friend WithEvents BallImages As System.Windows.Forms.ImageList
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents ShakeImages As System.Windows.Forms.ImageList
    Friend WithEvents CubesButton As System.Windows.Forms.PictureBox
End Class
