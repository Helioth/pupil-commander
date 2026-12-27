<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DatabaseManagerForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DatabaseManagerForm))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.RefreshStatistics = New System.Windows.Forms.PictureBox
        Me.EraseButton = New System.Windows.Forms.Button
        Me.ExportButton = New System.Windows.Forms.Button
        Me.ImportPupils = New System.Windows.Forms.PictureBox
        Me.AddPupil = New System.Windows.Forms.PictureBox
        Me.RemovePupil = New System.Windows.Forms.PictureBox
        Me.ServerList = New System.Windows.Forms.ListBox
        Me.SortDirection = New System.Windows.Forms.PictureBox
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.LevelList = New System.Windows.Forms.ListBox
        Me.ByLevelButton = New System.Windows.Forms.Button
        Me.MasterList = New System.Windows.Forms.ListBox
        Me.ByMasterButton = New System.Windows.Forms.Button
        Me.ByServerButton = New System.Windows.Forms.Button
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.SelectionText = New System.Windows.Forms.RichTextBox
        Me.SelectionMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.CopyMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.AllButton = New System.Windows.Forms.Button
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.SortColumn = New System.Windows.Forms.ComboBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.GroupColumn = New System.Windows.Forms.ComboBox
        Me.Label10 = New System.Windows.Forms.Label
        Me.StatisticsView = New System.Windows.Forms.WebBrowser
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.ImportDialog = New System.Windows.Forms.OpenFileDialog
        Me.SortImages = New System.Windows.Forms.ImageList(Me.components)
        CType(Me.RefreshStatistics, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ImportPupils, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AddPupil, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RemovePupil, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SortDirection, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SelectionMenu.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.SuspendLayout()
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 35000
        Me.ToolTip1.InitialDelay = 250
        Me.ToolTip1.ReshowDelay = 100
        Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        '
        'RefreshStatistics
        '
        Me.RefreshStatistics.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RefreshStatistics.Cursor = System.Windows.Forms.Cursors.Hand
        Me.RefreshStatistics.Image = Global.PupilCommander.My.Resources.Resources.reload_icone_8857_32a
        Me.RefreshStatistics.Location = New System.Drawing.Point(281, 0)
        Me.RefreshStatistics.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.RefreshStatistics.Name = "RefreshStatistics"
        Me.RefreshStatistics.Size = New System.Drawing.Size(16, 18)
        Me.RefreshStatistics.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.RefreshStatistics.TabIndex = 90
        Me.RefreshStatistics.TabStop = False
        Me.ToolTip1.SetToolTip(Me.RefreshStatistics, "Refresh the database statistics")
        '
        'EraseButton
        '
        Me.EraseButton.BackColor = System.Drawing.Color.Maroon
        Me.EraseButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.EraseButton.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.EraseButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.EraseButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.EraseButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EraseButton.ForeColor = System.Drawing.Color.White
        Me.EraseButton.Location = New System.Drawing.Point(80, 52)
        Me.EraseButton.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.EraseButton.Name = "EraseButton"
        Me.EraseButton.Size = New System.Drawing.Size(203, 25)
        Me.EraseButton.TabIndex = 87
        Me.EraseButton.Text = "ERASE FROM DATABASE"
        Me.ToolTip1.SetToolTip(Me.EraseButton, "This will erase all pupils corresponding to the selection above. Beware: you cann" & _
                "ot undo this deletion!")
        Me.EraseButton.UseVisualStyleBackColor = False
        '
        'ExportButton
        '
        Me.ExportButton.BackColor = System.Drawing.Color.Maroon
        Me.ExportButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ExportButton.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.ExportButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.ExportButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.ExportButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ExportButton.ForeColor = System.Drawing.Color.White
        Me.ExportButton.Location = New System.Drawing.Point(80, 21)
        Me.ExportButton.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ExportButton.Name = "ExportButton"
        Me.ExportButton.Size = New System.Drawing.Size(203, 25)
        Me.ExportButton.TabIndex = 86
        Me.ExportButton.Text = "EXPORT TO PLAIN TEXT"
        Me.ToolTip1.SetToolTip(Me.ExportButton, "This will export to a plain text file all data corresponding to the selection abo" & _
                "ve." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "You can then browse this data with the MyBrute Search Engine or process it " & _
                "with the MyBrute List Manager.")
        Me.ExportButton.UseVisualStyleBackColor = False
        '
        'ImportPupils
        '
        Me.ImportPupils.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ImportPupils.Image = CType(resources.GetObject("ImportPupils.Image"), System.Drawing.Image)
        Me.ImportPupils.Location = New System.Drawing.Point(332, 8)
        Me.ImportPupils.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ImportPupils.Name = "ImportPupils"
        Me.ImportPupils.Size = New System.Drawing.Size(24, 24)
        Me.ImportPupils.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.ImportPupils.TabIndex = 77
        Me.ImportPupils.TabStop = False
        Me.ToolTip1.SetToolTip(Me.ImportPupils, resources.GetString("ImportPupils.ToolTip"))
        '
        'AddPupil
        '
        Me.AddPupil.Cursor = System.Windows.Forms.Cursors.Hand
        Me.AddPupil.Image = Global.PupilCommander.My.Resources.Resources.Crystal_Clear_action_edit_add
        Me.AddPupil.Location = New System.Drawing.Point(304, 35)
        Me.AddPupil.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.AddPupil.Name = "AddPupil"
        Me.AddPupil.Size = New System.Drawing.Size(24, 24)
        Me.AddPupil.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.AddPupil.TabIndex = 80
        Me.AddPupil.TabStop = False
        Me.ToolTip1.SetToolTip(Me.AddPupil, "Click to add a single pupil to the database.")
        '
        'RemovePupil
        '
        Me.RemovePupil.Cursor = System.Windows.Forms.Cursors.Hand
        Me.RemovePupil.Image = Global.PupilCommander.My.Resources.Resources.Crystal_Clear_action_edit_remove
        Me.RemovePupil.Location = New System.Drawing.Point(332, 35)
        Me.RemovePupil.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.RemovePupil.Name = "RemovePupil"
        Me.RemovePupil.Size = New System.Drawing.Size(24, 24)
        Me.RemovePupil.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.RemovePupil.TabIndex = 81
        Me.RemovePupil.TabStop = False
        Me.ToolTip1.SetToolTip(Me.RemovePupil, "Click to remove a single pupil from the database.")
        '
        'ServerList
        '
        Me.ServerList.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ServerList.FormattingEnabled = True
        Me.ServerList.Items.AddRange(New Object() {"COM", "FR", "ES", "DE"})
        Me.ServerList.Location = New System.Drawing.Point(95, 46)
        Me.ServerList.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ServerList.Name = "ServerList"
        Me.ServerList.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.ServerList.Size = New System.Drawing.Size(85, 69)
        Me.ServerList.TabIndex = 92
        Me.ToolTip1.SetToolTip(Me.ServerList, "Refresh")
        '
        'SortDirection
        '
        Me.SortDirection.Cursor = System.Windows.Forms.Cursors.Hand
        Me.SortDirection.Image = Global.PupilCommander.My.Resources.Resources.sortdown1
        Me.SortDirection.Location = New System.Drawing.Point(266, 16)
        Me.SortDirection.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.SortDirection.Name = "SortDirection"
        Me.SortDirection.Size = New System.Drawing.Size(18, 20)
        Me.SortDirection.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.SortDirection.TabIndex = 103
        Me.SortDirection.TabStop = False
        Me.ToolTip1.SetToolTip(Me.SortDirection, "Sort in Descending / Ascending order.")
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.LevelList)
        Me.GroupBox1.Controls.Add(Me.ByLevelButton)
        Me.GroupBox1.Controls.Add(Me.MasterList)
        Me.GroupBox1.Controls.Add(Me.ByMasterButton)
        Me.GroupBox1.Controls.Add(Me.ByServerButton)
        Me.GroupBox1.Controls.Add(Me.ServerList)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.AllButton)
        Me.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(9, 81)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox1.Size = New System.Drawing.Size(364, 440)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "1) Selection of data"
        '
        'LevelList
        '
        Me.LevelList.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LevelList.FormattingEnabled = True
        Me.LevelList.Location = New System.Drawing.Point(272, 46)
        Me.LevelList.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.LevelList.Name = "LevelList"
        Me.LevelList.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.LevelList.Size = New System.Drawing.Size(85, 69)
        Me.LevelList.TabIndex = 97
        '
        'ByLevelButton
        '
        Me.ByLevelButton.BackColor = System.Drawing.Color.Maroon
        Me.ByLevelButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ByLevelButton.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.ByLevelButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.ByLevelButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.ByLevelButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ByLevelButton.ForeColor = System.Drawing.Color.White
        Me.ByLevelButton.Location = New System.Drawing.Point(272, 17)
        Me.ByLevelButton.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ByLevelButton.Name = "ByLevelButton"
        Me.ByLevelButton.Size = New System.Drawing.Size(84, 25)
        Me.ByLevelButton.TabIndex = 96
        Me.ByLevelButton.Text = "BY LEVEL"
        Me.ByLevelButton.UseVisualStyleBackColor = False
        '
        'MasterList
        '
        Me.MasterList.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MasterList.FormattingEnabled = True
        Me.MasterList.Location = New System.Drawing.Point(184, 46)
        Me.MasterList.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.MasterList.Name = "MasterList"
        Me.MasterList.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.MasterList.Size = New System.Drawing.Size(85, 69)
        Me.MasterList.TabIndex = 95
        '
        'ByMasterButton
        '
        Me.ByMasterButton.BackColor = System.Drawing.Color.Maroon
        Me.ByMasterButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ByMasterButton.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.ByMasterButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.ByMasterButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.ByMasterButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ByMasterButton.ForeColor = System.Drawing.Color.White
        Me.ByMasterButton.Location = New System.Drawing.Point(184, 17)
        Me.ByMasterButton.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ByMasterButton.Name = "ByMasterButton"
        Me.ByMasterButton.Size = New System.Drawing.Size(84, 25)
        Me.ByMasterButton.TabIndex = 94
        Me.ByMasterButton.Text = "BY MASTER"
        Me.ByMasterButton.UseVisualStyleBackColor = False
        '
        'ByServerButton
        '
        Me.ByServerButton.BackColor = System.Drawing.Color.Maroon
        Me.ByServerButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ByServerButton.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.ByServerButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.ByServerButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.ByServerButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ByServerButton.ForeColor = System.Drawing.Color.White
        Me.ByServerButton.Location = New System.Drawing.Point(95, 17)
        Me.ByServerButton.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ByServerButton.Name = "ByServerButton"
        Me.ByServerButton.Size = New System.Drawing.Size(84, 25)
        Me.ByServerButton.TabIndex = 93
        Me.ByServerButton.Text = "BY SERVER"
        Me.ByServerButton.UseVisualStyleBackColor = False
        '
        'GroupBox3
        '
        Me.GroupBox3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.GroupBox3.Controls.Add(Me.SelectionText)
        Me.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox3.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(7, 119)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox3.Size = New System.Drawing.Size(350, 317)
        Me.GroupBox3.TabIndex = 91
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Overview of selected data"
        '
        'SelectionText
        '
        Me.SelectionText.ContextMenuStrip = Me.SelectionMenu
        Me.SelectionText.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SelectionText.Font = New System.Drawing.Font("Arial", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SelectionText.Location = New System.Drawing.Point(2, 14)
        Me.SelectionText.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.SelectionText.Name = "SelectionText"
        Me.SelectionText.Size = New System.Drawing.Size(346, 301)
        Me.SelectionText.TabIndex = 91
        Me.SelectionText.Text = ""
        '
        'SelectionMenu
        '
        Me.SelectionMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CopyMenuItem})
        Me.SelectionMenu.Name = "ContextMenuStrip1"
        Me.SelectionMenu.ShowImageMargin = False
        Me.SelectionMenu.Size = New System.Drawing.Size(75, 26)
        '
        'CopyMenuItem
        '
        Me.CopyMenuItem.Name = "CopyMenuItem"
        Me.CopyMenuItem.Size = New System.Drawing.Size(74, 22)
        Me.CopyMenuItem.Text = "Copy"
        '
        'AllButton
        '
        Me.AllButton.BackColor = System.Drawing.Color.Maroon
        Me.AllButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.AllButton.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.AllButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.AllButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.AllButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AllButton.ForeColor = System.Drawing.Color.White
        Me.AllButton.Location = New System.Drawing.Point(7, 17)
        Me.AllButton.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.AllButton.Name = "AllButton"
        Me.AllButton.Size = New System.Drawing.Size(84, 25)
        Me.AllButton.TabIndex = 87
        Me.AllButton.Text = "ALL DATA"
        Me.AllButton.UseVisualStyleBackColor = False
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.EraseButton)
        Me.GroupBox2.Controls.Add(Me.ExportButton)
        Me.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(9, 526)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox2.Size = New System.Drawing.Size(364, 93)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "2) Actions on selected data"
        '
        'GroupBox5
        '
        Me.GroupBox5.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox5.Controls.Add(Me.SortDirection)
        Me.GroupBox5.Controls.Add(Me.SortColumn)
        Me.GroupBox5.Controls.Add(Me.Label2)
        Me.GroupBox5.Controls.Add(Me.GroupColumn)
        Me.GroupBox5.Controls.Add(Me.Label10)
        Me.GroupBox5.Controls.Add(Me.RefreshStatistics)
        Me.GroupBox5.Controls.Add(Me.StatisticsView)
        Me.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox5.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox5.Location = New System.Drawing.Point(377, 10)
        Me.GroupBox5.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox5.Size = New System.Drawing.Size(299, 609)
        Me.GroupBox5.TabIndex = 90
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Current database statistics"
        '
        'SortColumn
        '
        Me.SortColumn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.SortColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.SortColumn.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SortColumn.FormattingEnabled = True
        Me.SortColumn.Items.AddRange(New Object() {"Server", "Master", "# pupils"})
        Me.SortColumn.Location = New System.Drawing.Point(184, 16)
        Me.SortColumn.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.SortColumn.Name = "SortColumn"
        Me.SortColumn.Size = New System.Drawing.Size(79, 21)
        Me.SortColumn.TabIndex = 102
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Maroon
        Me.Label2.Location = New System.Drawing.Point(132, 20)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(47, 13)
        Me.Label2.TabIndex = 101
        Me.Label2.Text = "Order by"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'GroupColumn
        '
        Me.GroupColumn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.GroupColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.GroupColumn.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupColumn.FormattingEnabled = True
        Me.GroupColumn.Items.AddRange(New Object() {"Server", "Pupil level"})
        Me.GroupColumn.Location = New System.Drawing.Point(50, 16)
        Me.GroupColumn.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupColumn.Name = "GroupColumn"
        Me.GroupColumn.Size = New System.Drawing.Size(79, 21)
        Me.GroupColumn.TabIndex = 100
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Maroon
        Me.Label10.Location = New System.Drawing.Point(4, 20)
        Me.Label10.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(41, 13)
        Me.Label10.TabIndex = 99
        Me.Label10.Text = "Split by"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'StatisticsView
        '
        Me.StatisticsView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.StatisticsView.Location = New System.Drawing.Point(2, 41)
        Me.StatisticsView.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.StatisticsView.MinimumSize = New System.Drawing.Size(15, 16)
        Me.StatisticsView.Name = "StatisticsView"
        Me.StatisticsView.Size = New System.Drawing.Size(295, 567)
        Me.StatisticsView.TabIndex = 0
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.RemovePupil)
        Me.GroupBox4.Controls.Add(Me.AddPupil)
        Me.GroupBox4.Controls.Add(Me.Label1)
        Me.GroupBox4.Controls.Add(Me.Label9)
        Me.GroupBox4.Controls.Add(Me.ImportPupils)
        Me.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox4.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox4.Location = New System.Drawing.Point(9, 10)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox4.Size = New System.Drawing.Size(364, 67)
        Me.GroupBox4.TabIndex = 91
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Import data"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(7, 41)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(169, 13)
        Me.Label1.TabIndex = 79
        Me.Label1.Text = "Single pupil manual import / delete"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(4, 16)
        Me.Label9.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(307, 13)
        Me.Label9.TabIndex = 78
        Me.Label9.Text = "Plain text file with for each row: name;id;master;server;password"
        '
        'ImportDialog
        '
        Me.ImportDialog.FileName = "OpenFileDialog1"
        '
        'SortImages
        '
        Me.SortImages.ImageStream = CType(resources.GetObject("SortImages.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.SortImages.TransparentColor = System.Drawing.Color.Transparent
        Me.SortImages.Images.SetKeyName(0, "sortdown1.png")
        Me.SortImages.Images.SetKeyName(1, "sortdown2.png")
        Me.SortImages.Images.SetKeyName(2, "sortup1.png")
        Me.SortImages.Images.SetKeyName(3, "sortup2.png")
        '
        'DatabaseManagerForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(682, 623)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox5)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.ForeColor = System.Drawing.Color.Maroon
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "DatabaseManagerForm"
        Me.Text = "AAAAAAAAAAAAAAAAA"
        CType(Me.RefreshStatistics, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ImportPupils, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AddPupil, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RemovePupil, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SortDirection, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.SelectionMenu.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents EraseButton As System.Windows.Forms.Button
    Friend WithEvents ExportButton As System.Windows.Forms.Button
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents RefreshStatistics As System.Windows.Forms.PictureBox
    Friend WithEvents StatisticsView As System.Windows.Forms.WebBrowser
    Friend WithEvents AllButton As System.Windows.Forms.Button
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents MasterList As System.Windows.Forms.ListBox
    Friend WithEvents ByMasterButton As System.Windows.Forms.Button
    Friend WithEvents ByServerButton As System.Windows.Forms.Button
    Friend WithEvents ServerList As System.Windows.Forms.ListBox
    Friend WithEvents SelectionText As System.Windows.Forms.RichTextBox
    Friend WithEvents SelectionMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents CopyMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents ImportPupils As System.Windows.Forms.PictureBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents ImportDialog As System.Windows.Forms.OpenFileDialog
    Friend WithEvents ByLevelButton As System.Windows.Forms.Button
    Friend WithEvents LevelList As System.Windows.Forms.ListBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents RemovePupil As System.Windows.Forms.PictureBox
    Friend WithEvents AddPupil As System.Windows.Forms.PictureBox
    Friend WithEvents GroupColumn As System.Windows.Forms.ComboBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents SortColumn As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents SortDirection As System.Windows.Forms.PictureBox
    Friend WithEvents SortImages As System.Windows.Forms.ImageList

End Class
