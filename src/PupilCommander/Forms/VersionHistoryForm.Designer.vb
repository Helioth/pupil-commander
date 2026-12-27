<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class VersionHistoryForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(VersionHistoryForm))
        Me.ExitButton = New System.Windows.Forms.Button
        Me.HistoryText = New System.Windows.Forms.RichTextBox
        Me.HistoryMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.CopyMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.HistoryMenu.SuspendLayout()
        Me.SuspendLayout()
        '
        'ExitButton
        '
        Me.ExitButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.ExitButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.ExitButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ExitButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ExitButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ExitButton.ForeColor = System.Drawing.Color.Maroon
        Me.ExitButton.Location = New System.Drawing.Point(295, 619)
        Me.ExitButton.Name = "ExitButton"
        Me.ExitButton.Size = New System.Drawing.Size(90, 37)
        Me.ExitButton.TabIndex = 4
        Me.ExitButton.Text = "OK !"
        Me.ExitButton.UseVisualStyleBackColor = False
        '
        'HistoryText
        '
        Me.HistoryText.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HistoryText.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.HistoryText.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.HistoryText.ContextMenuStrip = Me.HistoryMenu
        Me.HistoryText.ForeColor = System.Drawing.Color.Maroon
        Me.HistoryText.Location = New System.Drawing.Point(9, 10)
        Me.HistoryText.Margin = New System.Windows.Forms.Padding(2)
        Me.HistoryText.Name = "HistoryText"
        Me.HistoryText.ReadOnly = True
        Me.HistoryText.Size = New System.Drawing.Size(662, 604)
        Me.HistoryText.TabIndex = 5
        Me.HistoryText.Text = ""
        '
        'HistoryMenu
        '
        Me.HistoryMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CopyMenuItem})
        Me.HistoryMenu.Name = "ContextMenuStrip1"
        Me.HistoryMenu.ShowImageMargin = False
        Me.HistoryMenu.Size = New System.Drawing.Size(86, 26)
        '
        'CopyMenuItem
        '
        Me.CopyMenuItem.Name = "CopyMenuItem"
        Me.CopyMenuItem.Size = New System.Drawing.Size(85, 22)
        Me.CopyMenuItem.Text = "Copy"
        '
        'VersionHistoryForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(680, 667)
        Me.Controls.Add(Me.ExitButton)
        Me.Controls.Add(Me.HistoryText)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.Name = "VersionHistoryForm"
        Me.Text = "Version history"
        Me.HistoryMenu.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ExitButton As System.Windows.Forms.Button
    Friend WithEvents HistoryText As System.Windows.Forms.RichTextBox
    Friend WithEvents HistoryMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents CopyMenuItem As System.Windows.Forms.ToolStripMenuItem
End Class
