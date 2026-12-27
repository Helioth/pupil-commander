<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FaqForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FaqForm))
        Me.ExitButton = New System.Windows.Forms.Button
        Me.FaqText = New System.Windows.Forms.RichTextBox
        Me.FaqMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.CopyMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.FaqMenu.SuspendLayout()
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
        Me.ExitButton.Location = New System.Drawing.Point(388, 785)
        Me.ExitButton.Margin = New System.Windows.Forms.Padding(4)
        Me.ExitButton.Name = "ExitButton"
        Me.ExitButton.Size = New System.Drawing.Size(120, 46)
        Me.ExitButton.TabIndex = 1
        Me.ExitButton.Text = "OK !"
        Me.ExitButton.UseVisualStyleBackColor = False
        '
        'FaqText
        '
        Me.FaqText.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.FaqText.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.FaqText.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.FaqText.ContextMenuStrip = Me.FaqMenu
        Me.FaqText.ForeColor = System.Drawing.Color.Maroon
        Me.FaqText.Location = New System.Drawing.Point(12, 12)
        Me.FaqText.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.FaqText.Name = "FaqText"
        Me.FaqText.Size = New System.Drawing.Size(873, 767)
        Me.FaqText.TabIndex = 3
        Me.FaqText.Text = resources.GetString("FaqText.Text")
        '
        'FaqMenu
        '
        Me.FaqMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CopyMenuItem})
        Me.FaqMenu.Name = "ContextMenuStrip1"
        Me.FaqMenu.ShowImageMargin = False
        Me.FaqMenu.Size = New System.Drawing.Size(100, 26)
        '
        'CopyMenuItem
        '
        Me.CopyMenuItem.Name = "CopyMenuItem"
        Me.CopyMenuItem.Size = New System.Drawing.Size(99, 22)
        Me.CopyMenuItem.Text = "Copy"
        '
        'FaqForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(897, 844)
        Me.Controls.Add(Me.ExitButton)
        Me.Controls.Add(Me.FaqText)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.Name = "FaqForm"
        Me.Text = "Frequently asked questions"
        Me.FaqMenu.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ExitButton As System.Windows.Forms.Button
    Friend WithEvents FaqText As System.Windows.Forms.RichTextBox
    Friend WithEvents FaqMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents CopyMenuItem As System.Windows.Forms.ToolStripMenuItem
End Class
