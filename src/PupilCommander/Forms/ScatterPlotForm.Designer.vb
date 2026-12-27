<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ScatterPlotForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ScatterPlotForm))
        Me.PlotPanel = New System.Windows.Forms.Panel
        Me.SuspendLayout()
        '
        'PlotPanel
        '
        Me.PlotPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PlotPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PlotPanel.Location = New System.Drawing.Point(0, 0)
        Me.PlotPanel.Name = "PlotPanel"
        Me.PlotPanel.Size = New System.Drawing.Size(681, 572)
        Me.PlotPanel.TabIndex = 4
        '
        'ScatterPlotForm
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(681, 572)
        Me.Controls.Add(Me.PlotPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ScatterPlotForm"
        Me.Text = "Scatter plot"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PlotPanel As System.Windows.Forms.Panel
End Class
