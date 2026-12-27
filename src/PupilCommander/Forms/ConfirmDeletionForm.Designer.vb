<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ConfirmDeletionForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ConfirmDeletionForm))
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.NoButton = New System.Windows.Forms.Button
        Me.YesButton = New System.Windows.Forms.Button
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.PupilLinks = New System.Windows.Forms.RichTextBox
        Me.LinksMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.CopyMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.Question = New System.Windows.Forms.RichTextBox
        Me.NeverAsk = New System.Windows.Forms.CheckBox
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.LinksMenu.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.NoButton)
        Me.GroupBox2.Controls.Add(Me.YesButton)
        Me.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox2.Location = New System.Drawing.Point(12, 444)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(378, 71)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        '
        'NoButton
        '
        Me.NoButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.NoButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.NoButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.NoButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NoButton.ForeColor = System.Drawing.Color.Maroon
        Me.NoButton.Location = New System.Drawing.Point(197, 17)
        Me.NoButton.Margin = New System.Windows.Forms.Padding(4)
        Me.NoButton.Name = "NoButton"
        Me.NoButton.Size = New System.Drawing.Size(120, 46)
        Me.NoButton.TabIndex = 3
        Me.NoButton.Text = "NO"
        Me.NoButton.UseVisualStyleBackColor = False
        '
        'YesButton
        '
        Me.YesButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.YesButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.YesButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.YesButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.YesButton.ForeColor = System.Drawing.Color.Maroon
        Me.YesButton.Location = New System.Drawing.Point(61, 17)
        Me.YesButton.Margin = New System.Windows.Forms.Padding(4)
        Me.YesButton.Name = "YesButton"
        Me.YesButton.Size = New System.Drawing.Size(120, 46)
        Me.YesButton.TabIndex = 2
        Me.YesButton.Text = "YES"
        Me.YesButton.UseVisualStyleBackColor = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.PupilLinks)
        Me.GroupBox1.Controls.Add(Me.Question)
        Me.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(378, 402)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        '
        'PupilLinks
        '
        Me.PupilLinks.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PupilLinks.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.PupilLinks.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.PupilLinks.ContextMenuStrip = Me.LinksMenu
        Me.PupilLinks.ForeColor = System.Drawing.Color.Maroon
        Me.PupilLinks.Location = New System.Drawing.Point(7, 69)
        Me.PupilLinks.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PupilLinks.Name = "PupilLinks"
        Me.PupilLinks.ReadOnly = True
        Me.PupilLinks.Size = New System.Drawing.Size(364, 328)
        Me.PupilLinks.TabIndex = 6
        Me.PupilLinks.Text = ""
        '
        'LinksMenu
        '
        Me.LinksMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CopyMenuItem})
        Me.LinksMenu.Name = "ContextMenuStrip1"
        Me.LinksMenu.ShowImageMargin = False
        Me.LinksMenu.Size = New System.Drawing.Size(100, 26)
        '
        'CopyMenuItem
        '
        Me.CopyMenuItem.Name = "CopyMenuItem"
        Me.CopyMenuItem.Size = New System.Drawing.Size(99, 22)
        Me.CopyMenuItem.Text = "Copy"
        '
        'Question
        '
        Me.Question.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Question.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.Question.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.Question.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Question.ForeColor = System.Drawing.Color.Maroon
        Me.Question.Location = New System.Drawing.Point(7, 22)
        Me.Question.Margin = New System.Windows.Forms.Padding(4)
        Me.Question.Name = "Question"
        Me.Question.ReadOnly = True
        Me.Question.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None
        Me.Question.Size = New System.Drawing.Size(364, 41)
        Me.Question.TabIndex = 3
        Me.Question.Text = ""
        '
        'NeverAsk
        '
        Me.NeverAsk.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.NeverAsk.AutoSize = True
        Me.NeverAsk.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NeverAsk.ForeColor = System.Drawing.Color.Maroon
        Me.NeverAsk.Location = New System.Drawing.Point(16, 421)
        Me.NeverAsk.Name = "NeverAsk"
        Me.NeverAsk.Size = New System.Drawing.Size(323, 21)
        Me.NeverAsk.TabIndex = 4
        Me.NeverAsk.Text = "Never show this again and delete automatically"
        Me.NeverAsk.UseVisualStyleBackColor = True
        '
        'ConfirmDeletionForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(402, 527)
        Me.Controls.Add(Me.NeverAsk)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.Name = "ConfirmDeletionForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Confirmation required before deletion"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.LinksMenu.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents NoButton As System.Windows.Forms.Button
    Friend WithEvents YesButton As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Question As System.Windows.Forms.RichTextBox
    Friend WithEvents PupilLinks As System.Windows.Forms.RichTextBox
    Friend WithEvents LinksMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents CopyMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents NeverAsk As System.Windows.Forms.CheckBox
End Class
