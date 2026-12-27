<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FightsForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FightsForm))
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.OpponentsView = New System.Windows.Forms.WebBrowser
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.ExitButton = New System.Windows.Forms.Button
        Me.SaveButton = New System.Windows.Forms.Button
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.OpponentsText = New System.Windows.Forms.TextBox
        Me.CheckOpponentsButton = New System.Windows.Forms.Button
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.TrainedServers = New System.Windows.Forms.CheckedListBox
        Me.RefreshOpponents = New System.Windows.Forms.PictureBox
        Me.OpponentsHelp = New System.Windows.Forms.PictureBox
        Me.ThreadCount = New System.Windows.Forms.ComboBox
        Me.HoursBetween = New System.Windows.Forms.ComboBox
        Me.SkipTrained = New System.Windows.Forms.CheckBox
        Me.UseServerOrder = New System.Windows.Forms.CheckBox
        Me.ServerOrder = New System.Windows.Forms.ComboBox
        Me.SkipBanned = New System.Windows.Forms.CheckBox
        Me.HighestFirst = New System.Windows.Forms.CheckBox
        Me.EraseMissing = New System.Windows.Forms.CheckBox
        Me.StopWhenStuck = New System.Windows.Forms.CheckBox
        Me.FirstPause = New System.Windows.Forms.CheckBox
        Me.SecondPause = New System.Windows.Forms.CheckBox
        Me.HoursLabel = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label19 = New System.Windows.Forms.Label
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.SettingsTabs = New System.Windows.Forms.TabControl
        Me.TabPage1 = New System.Windows.Forms.TabPage
        Me.TabPage2 = New System.Windows.Forms.TabPage
        Me.TabPage3 = New System.Windows.Forms.TabPage
        Me.TabPage4 = New System.Windows.Forms.TabPage
        Me.TabPage5 = New System.Windows.Forms.TabPage
        Me.ToMinuteLabel2 = New System.Windows.Forms.Label
        Me.ToHourLabel2 = New System.Windows.Forms.Label
        Me.FromMinuteLabel2 = New System.Windows.Forms.Label
        Me.FromHourLabel2 = New System.Windows.Forms.Label
        Me.ToMinute2 = New System.Windows.Forms.NumericUpDown
        Me.ToHour2 = New System.Windows.Forms.NumericUpDown
        Me.FromMinute2 = New System.Windows.Forms.NumericUpDown
        Me.FromHour2 = New System.Windows.Forms.NumericUpDown
        Me.ToLabel2 = New System.Windows.Forms.Label
        Me.FromLabel2 = New System.Windows.Forms.Label
        Me.ToMinuteLabel1 = New System.Windows.Forms.Label
        Me.ToHourLabel1 = New System.Windows.Forms.Label
        Me.FromMinuteLabel1 = New System.Windows.Forms.Label
        Me.FromHourLabel1 = New System.Windows.Forms.Label
        Me.ToMinute1 = New System.Windows.Forms.NumericUpDown
        Me.ToHour1 = New System.Windows.Forms.NumericUpDown
        Me.FromMinute1 = New System.Windows.Forms.NumericUpDown
        Me.FromHour1 = New System.Windows.Forms.NumericUpDown
        Me.ToLabel1 = New System.Windows.Forms.Label
        Me.FromLabel1 = New System.Windows.Forms.Label
        Me.PauseLabel = New System.Windows.Forms.Label
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.RefreshOpponents, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OpponentsHelp, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SettingsTabs.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        Me.TabPage3.SuspendLayout()
        Me.TabPage4.SuspendLayout()
        Me.TabPage5.SuspendLayout()
        CType(Me.ToMinute2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToHour2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FromMinute2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FromHour2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToMinute1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToHour1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FromMinute1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FromHour1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox4.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox5
        '
        Me.GroupBox5.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox5.Controls.Add(Me.OpponentsView)
        Me.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox5.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox5.Location = New System.Drawing.Point(260, 40)
        Me.GroupBox5.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox5.Size = New System.Drawing.Size(286, 408)
        Me.GroupBox5.TabIndex = 93
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Ordered checked opponents list"
        '
        'OpponentsView
        '
        Me.OpponentsView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.OpponentsView.Location = New System.Drawing.Point(2, 14)
        Me.OpponentsView.Margin = New System.Windows.Forms.Padding(2)
        Me.OpponentsView.MinimumSize = New System.Drawing.Size(15, 16)
        Me.OpponentsView.Name = "OpponentsView"
        Me.OpponentsView.Size = New System.Drawing.Size(282, 392)
        Me.OpponentsView.TabIndex = 0
        Me.ToolTip1.SetToolTip(Me.OpponentsView, "This is the resulting opponents llist after their level was checked on MT server." & _
                " ")
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.ExitButton)
        Me.GroupBox2.Controls.Add(Me.SaveButton)
        Me.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(8, 450)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox2.Size = New System.Drawing.Size(538, 54)
        Me.GroupBox2.TabIndex = 92
        Me.GroupBox2.TabStop = False
        '
        'ExitButton
        '
        Me.ExitButton.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.ExitButton.BackColor = System.Drawing.Color.Maroon
        Me.ExitButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ExitButton.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.ExitButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.ExitButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.ExitButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ExitButton.ForeColor = System.Drawing.Color.White
        Me.ExitButton.Location = New System.Drawing.Point(290, 16)
        Me.ExitButton.Margin = New System.Windows.Forms.Padding(2)
        Me.ExitButton.Name = "ExitButton"
        Me.ExitButton.Size = New System.Drawing.Size(203, 25)
        Me.ExitButton.TabIndex = 87
        Me.ExitButton.Text = "EXIT"
        Me.ExitButton.UseVisualStyleBackColor = False
        '
        'SaveButton
        '
        Me.SaveButton.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.SaveButton.BackColor = System.Drawing.Color.Maroon
        Me.SaveButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.SaveButton.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.SaveButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.SaveButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.SaveButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SaveButton.ForeColor = System.Drawing.Color.White
        Me.SaveButton.Location = New System.Drawing.Point(16, 16)
        Me.SaveButton.Margin = New System.Windows.Forms.Padding(2)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(203, 25)
        Me.SaveButton.TabIndex = 86
        Me.SaveButton.Text = "SAVE CONFIG AND OPPONENTS"
        Me.SaveButton.UseVisualStyleBackColor = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.OpponentsText)
        Me.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(8, 33)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox1.Size = New System.Drawing.Size(248, 414)
        Me.GroupBox1.TabIndex = 91
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Edit your opponents list"
        '
        'OpponentsText
        '
        Me.OpponentsText.AllowDrop = True
        Me.OpponentsText.Dock = System.Windows.Forms.DockStyle.Fill
        Me.OpponentsText.Font = New System.Drawing.Font("Arial", 8.25!)
        Me.OpponentsText.Location = New System.Drawing.Point(2, 14)
        Me.OpponentsText.Margin = New System.Windows.Forms.Padding(2)
        Me.OpponentsText.MaxLength = 1000000
        Me.OpponentsText.Multiline = True
        Me.OpponentsText.Name = "OpponentsText"
        Me.OpponentsText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.OpponentsText.Size = New System.Drawing.Size(244, 398)
        Me.OpponentsText.TabIndex = 0
        Me.ToolTip1.SetToolTip(Me.OpponentsText, "Edit your opponents list here.")
        '
        'CheckOpponentsButton
        '
        Me.CheckOpponentsButton.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.CheckOpponentsButton.BackColor = System.Drawing.Color.Maroon
        Me.CheckOpponentsButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CheckOpponentsButton.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.CheckOpponentsButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.CheckOpponentsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.CheckOpponentsButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckOpponentsButton.ForeColor = System.Drawing.Color.White
        Me.CheckOpponentsButton.Location = New System.Drawing.Point(298, 12)
        Me.CheckOpponentsButton.Margin = New System.Windows.Forms.Padding(2)
        Me.CheckOpponentsButton.Name = "CheckOpponentsButton"
        Me.CheckOpponentsButton.Size = New System.Drawing.Size(203, 25)
        Me.CheckOpponentsButton.TabIndex = 94
        Me.CheckOpponentsButton.Text = "CHECK YOUR OPPONENTS"
        Me.ToolTip1.SetToolTip(Me.CheckOpponentsButton, "This will download all the cells of your opponents in order to update their level" & _
                " and check if they exist.")
        Me.CheckOpponentsButton.UseVisualStyleBackColor = False
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 35000
        Me.ToolTip1.InitialDelay = 250
        Me.ToolTip1.ReshowDelay = 100
        Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        '
        'TrainedServers
        '
        Me.TrainedServers.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.TrainedServers.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TrainedServers.CheckOnClick = True
        Me.TrainedServers.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TrainedServers.ForeColor = System.Drawing.Color.Maroon
        Me.TrainedServers.FormattingEnabled = True
        Me.TrainedServers.Items.AddRange(New Object() {"COM", "FR", "ES", "DE"})
        Me.TrainedServers.Location = New System.Drawing.Point(165, 13)
        Me.TrainedServers.Margin = New System.Windows.Forms.Padding(2)
        Me.TrainedServers.Name = "TrainedServers"
        Me.TrainedServers.Size = New System.Drawing.Size(59, 56)
        Me.TrainedServers.TabIndex = 99
        Me.ToolTip1.SetToolTip(Me.TrainedServers, "Select the servers for which you want the fights to run." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "If you deselect one ser" & _
                "ver it means that fights for all pupils on this server will be skipped.")
        '
        'RefreshOpponents
        '
        Me.RefreshOpponents.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RefreshOpponents.Cursor = System.Windows.Forms.Cursors.Hand
        Me.RefreshOpponents.Image = Global.PupilCommander.My.Resources.Resources.reload_icone_8857_32a
        Me.RefreshOpponents.Location = New System.Drawing.Point(529, 35)
        Me.RefreshOpponents.Margin = New System.Windows.Forms.Padding(2)
        Me.RefreshOpponents.Name = "RefreshOpponents"
        Me.RefreshOpponents.Size = New System.Drawing.Size(16, 18)
        Me.RefreshOpponents.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.RefreshOpponents.TabIndex = 91
        Me.RefreshOpponents.TabStop = False
        Me.ToolTip1.SetToolTip(Me.RefreshOpponents, "Refresh the database statistics")
        '
        'OpponentsHelp
        '
        Me.OpponentsHelp.Cursor = System.Windows.Forms.Cursors.Hand
        Me.OpponentsHelp.Image = Global.PupilCommander.My.Resources.Resources.Crystal_Clear_action_info
        Me.OpponentsHelp.Location = New System.Drawing.Point(236, 28)
        Me.OpponentsHelp.Margin = New System.Windows.Forms.Padding(2)
        Me.OpponentsHelp.Name = "OpponentsHelp"
        Me.OpponentsHelp.Size = New System.Drawing.Size(18, 18)
        Me.OpponentsHelp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.OpponentsHelp.TabIndex = 101
        Me.OpponentsHelp.TabStop = False
        Me.ToolTip1.SetToolTip(Me.OpponentsHelp, "Click here for explanations about opponents.")
        '
        'ThreadCount
        '
        Me.ThreadCount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ThreadCount.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ThreadCount.FormattingEnabled = True
        Me.ThreadCount.Items.AddRange(New Object() {"2", "4", "6", "8", "10", "12", "14"})
        Me.ThreadCount.Location = New System.Drawing.Point(433, 14)
        Me.ThreadCount.Margin = New System.Windows.Forms.Padding(2)
        Me.ThreadCount.Name = "ThreadCount"
        Me.ThreadCount.Size = New System.Drawing.Size(52, 21)
        Me.ThreadCount.TabIndex = 97
        Me.ToolTip1.SetToolTip(Me.ThreadCount, "For information about this parameter please read the Pupil Commander FAQ.")
        '
        'HoursBetween
        '
        Me.HoursBetween.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.HoursBetween.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HoursBetween.FormattingEnabled = True
        Me.HoursBetween.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23", "24"})
        Me.HoursBetween.Location = New System.Drawing.Point(212, 53)
        Me.HoursBetween.Margin = New System.Windows.Forms.Padding(2)
        Me.HoursBetween.Name = "HoursBetween"
        Me.HoursBetween.Size = New System.Drawing.Size(52, 21)
        Me.HoursBetween.TabIndex = 105
        Me.ToolTip1.SetToolTip(Me.HoursBetween, "For information about this parameter please read the Pupil Commander FAQ.")
        '
        'SkipTrained
        '
        Me.SkipTrained.AutoSize = True
        Me.SkipTrained.Location = New System.Drawing.Point(17, 37)
        Me.SkipTrained.Margin = New System.Windows.Forms.Padding(2)
        Me.SkipTrained.Name = "SkipTrained"
        Me.SkipTrained.Size = New System.Drawing.Size(191, 17)
        Me.SkipTrained.TabIndex = 106
        Me.SkipTrained.Text = "Skip pupils with fights already done"
        Me.ToolTip1.SetToolTip(Me.SkipTrained, resources.GetString("SkipTrained.ToolTip"))
        Me.SkipTrained.UseVisualStyleBackColor = True
        '
        'UseServerOrder
        '
        Me.UseServerOrder.AutoSize = True
        Me.UseServerOrder.Location = New System.Drawing.Point(243, 30)
        Me.UseServerOrder.Margin = New System.Windows.Forms.Padding(2)
        Me.UseServerOrder.Name = "UseServerOrder"
        Me.UseServerOrder.Size = New System.Drawing.Size(193, 17)
        Me.UseServerOrder.TabIndex = 107
        Me.UseServerOrder.Text = "Run fights with a given server order"
        Me.ToolTip1.SetToolTip(Me.UseServerOrder, "Click this option in order to first run fights of pupils on a given server order " & _
                "(on a server pupils are sorted by level ascending).")
        Me.UseServerOrder.UseVisualStyleBackColor = True
        '
        'ServerOrder
        '
        Me.ServerOrder.DropDownHeight = 212
        Me.ServerOrder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ServerOrder.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ServerOrder.FormattingEnabled = True
        Me.ServerOrder.IntegralHeight = False
        Me.ServerOrder.Items.AddRange(New Object() {"DE->ES->COM->FR", "DE->ES->FR->COM", "DE->COM->ES->FR", "DE->COM->FR->ES", "DE->FR->ES->COM", "DE->FR->COM->ES", "ES->DE->COM->FR", "ES->DE->FR->COM", "ES->COM->DE->FR", "ES->COM->FR->DE", "ES->FR->DE->COM", "ES->FR->COM->DE", "COM->ES->DE->FR", "COM->ES->FR->DE", "COM->DE->ES->FR", "COM->DE->FR->ES", "COM->FR->ES->DE", "COM->FR->DE->ES", "FR->ES->COM->DE", "FR->ES->DE->COM", "FR->COM->ES->DE", "FR->COM->DE->ES", "FR->DE->ES->COM", "FR->DE->COM->ES"})
        Me.ServerOrder.Location = New System.Drawing.Point(262, 48)
        Me.ServerOrder.Margin = New System.Windows.Forms.Padding(2)
        Me.ServerOrder.Name = "ServerOrder"
        Me.ServerOrder.Size = New System.Drawing.Size(174, 21)
        Me.ServerOrder.TabIndex = 108
        Me.ToolTip1.SetToolTip(Me.ServerOrder, "For information about this parameter please read the Pupil Commander FAQ.")
        '
        'SkipBanned
        '
        Me.SkipBanned.AutoSize = True
        Me.SkipBanned.Location = New System.Drawing.Point(17, 16)
        Me.SkipBanned.Margin = New System.Windows.Forms.Padding(2)
        Me.SkipBanned.Name = "SkipBanned"
        Me.SkipBanned.Size = New System.Drawing.Size(218, 17)
        Me.SkipBanned.TabIndex = 109
        Me.SkipBanned.Text = "Skip fights on a given server after IP ban"
        Me.ToolTip1.SetToolTip(Me.SkipBanned, resources.GetString("SkipBanned.ToolTip"))
        Me.SkipBanned.UseVisualStyleBackColor = True
        '
        'HighestFirst
        '
        Me.HighestFirst.AutoSize = True
        Me.HighestFirst.Location = New System.Drawing.Point(243, 12)
        Me.HighestFirst.Margin = New System.Windows.Forms.Padding(2)
        Me.HighestFirst.Name = "HighestFirst"
        Me.HighestFirst.Size = New System.Drawing.Size(234, 17)
        Me.HighestFirst.TabIndex = 110
        Me.HighestFirst.Text = "Run fights by pupil level in descending order"
        Me.ToolTip1.SetToolTip(Me.HighestFirst, resources.GetString("HighestFirst.ToolTip"))
        Me.HighestFirst.UseVisualStyleBackColor = True
        '
        'EraseMissing
        '
        Me.EraseMissing.AutoSize = True
        Me.EraseMissing.Location = New System.Drawing.Point(17, 16)
        Me.EraseMissing.Margin = New System.Windows.Forms.Padding(2)
        Me.EraseMissing.Name = "EraseMissing"
        Me.EraseMissing.Size = New System.Drawing.Size(231, 17)
        Me.EraseMissing.TabIndex = 111
        Me.EraseMissing.Text = "Erase from database pupils that do not exist"
        Me.ToolTip1.SetToolTip(Me.EraseMissing, resources.GetString("EraseMissing.ToolTip"))
        Me.EraseMissing.UseVisualStyleBackColor = True
        '
        'StopWhenStuck
        '
        Me.StopWhenStuck.AutoSize = True
        Me.StopWhenStuck.Location = New System.Drawing.Point(17, 16)
        Me.StopWhenStuck.Margin = New System.Windows.Forms.Padding(2)
        Me.StopWhenStuck.Name = "StopWhenStuck"
        Me.StopWhenStuck.Size = New System.Drawing.Size(259, 17)
        Me.StopWhenStuck.TabIndex = 112
        Me.StopWhenStuck.Text = "Exit fights if no pupils are trained after 15 seconds"
        Me.ToolTip1.SetToolTip(Me.StopWhenStuck, resources.GetString("StopWhenStuck.ToolTip"))
        Me.StopWhenStuck.UseVisualStyleBackColor = True
        '
        'FirstPause
        '
        Me.FirstPause.AutoSize = True
        Me.FirstPause.Location = New System.Drawing.Point(17, 16)
        Me.FirstPause.Margin = New System.Windows.Forms.Padding(2)
        Me.FirstPause.Name = "FirstPause"
        Me.FirstPause.Size = New System.Drawing.Size(108, 17)
        Me.FirstPause.TabIndex = 112
        Me.FirstPause.Text = "Enable scheduler"
        Me.ToolTip1.SetToolTip(Me.FirstPause, "Enabling this option will pause pupil creation in the specified time intervals.")
        Me.FirstPause.UseVisualStyleBackColor = True
        '
        'SecondPause
        '
        Me.SecondPause.AutoSize = True
        Me.SecondPause.Location = New System.Drawing.Point(300, 55)
        Me.SecondPause.Margin = New System.Windows.Forms.Padding(2)
        Me.SecondPause.Name = "SecondPause"
        Me.SecondPause.Size = New System.Drawing.Size(44, 17)
        Me.SecondPause.TabIndex = 122
        Me.SecondPause.Text = "and"
        Me.ToolTip1.SetToolTip(Me.SecondPause, "Check this if you want to define a second time interval.")
        Me.SecondPause.UseVisualStyleBackColor = True
        Me.SecondPause.Visible = False
        '
        'HoursLabel
        '
        Me.HoursLabel.AutoSize = True
        Me.HoursLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HoursLabel.Location = New System.Drawing.Point(41, 56)
        Me.HoursLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.HoursLabel.Name = "HoursLabel"
        Me.HoursLabel.Size = New System.Drawing.Size(167, 13)
        Me.HoursLabel.TabIndex = 98
        Me.HoursLabel.Text = "Retry fights after how many hours:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(6, 13)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(155, 13)
        Me.Label2.TabIndex = 100
        Me.Label2.Text = "Run fights for pupils on servers:"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(289, 17)
        Me.Label19.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(140, 13)
        Me.Label19.TabIndex = 104
        Me.Label19.Text = "Number of threads for fights:"
        '
        'GroupBox3
        '
        Me.GroupBox3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox3.Controls.Add(Me.Panel1)
        Me.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox3.Location = New System.Drawing.Point(9, 5)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox3.Size = New System.Drawing.Size(552, 139)
        Me.GroupBox3.TabIndex = 109
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Fights configuration"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.SettingsTabs)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(2, 15)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(548, 122)
        Me.Panel1.TabIndex = 0
        '
        'SettingsTabs
        '
        Me.SettingsTabs.Controls.Add(Me.TabPage1)
        Me.SettingsTabs.Controls.Add(Me.TabPage2)
        Me.SettingsTabs.Controls.Add(Me.TabPage3)
        Me.SettingsTabs.Controls.Add(Me.TabPage4)
        Me.SettingsTabs.Controls.Add(Me.TabPage5)
        Me.SettingsTabs.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SettingsTabs.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed
        Me.SettingsTabs.Location = New System.Drawing.Point(0, 0)
        Me.SettingsTabs.Margin = New System.Windows.Forms.Padding(2)
        Me.SettingsTabs.Multiline = True
        Me.SettingsTabs.Name = "SettingsTabs"
        Me.SettingsTabs.SelectedIndex = 0
        Me.SettingsTabs.Size = New System.Drawing.Size(548, 122)
        Me.SettingsTabs.SizeMode = System.Windows.Forms.TabSizeMode.FillToRight
        Me.SettingsTabs.TabIndex = 5
        '
        'TabPage1
        '
        Me.TabPage1.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.TabPage1.Controls.Add(Me.Label2)
        Me.TabPage1.Controls.Add(Me.TrainedServers)
        Me.TabPage1.Controls.Add(Me.HighestFirst)
        Me.TabPage1.Controls.Add(Me.ServerOrder)
        Me.TabPage1.Controls.Add(Me.UseServerOrder)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Margin = New System.Windows.Forms.Padding(2)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(540, 96)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Selected pupils"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'TabPage2
        '
        Me.TabPage2.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.TabPage2.Controls.Add(Me.SkipBanned)
        Me.TabPage2.Controls.Add(Me.ThreadCount)
        Me.TabPage2.Controls.Add(Me.SkipTrained)
        Me.TabPage2.Controls.Add(Me.HoursBetween)
        Me.TabPage2.Controls.Add(Me.Label19)
        Me.TabPage2.Controls.Add(Me.HoursLabel)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(540, 96)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Speed"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'TabPage3
        '
        Me.TabPage3.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.TabPage3.Controls.Add(Me.EraseMissing)
        Me.TabPage3.Location = New System.Drawing.Point(4, 22)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(540, 96)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Database cleanup"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'TabPage4
        '
        Me.TabPage4.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.TabPage4.Controls.Add(Me.StopWhenStuck)
        Me.TabPage4.Location = New System.Drawing.Point(4, 22)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage4.Size = New System.Drawing.Size(540, 96)
        Me.TabPage4.TabIndex = 3
        Me.TabPage4.Text = "Exception handling"
        Me.TabPage4.UseVisualStyleBackColor = True
        '
        'TabPage5
        '
        Me.TabPage5.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.TabPage5.Controls.Add(Me.ToMinuteLabel2)
        Me.TabPage5.Controls.Add(Me.ToHourLabel2)
        Me.TabPage5.Controls.Add(Me.FromMinuteLabel2)
        Me.TabPage5.Controls.Add(Me.FromHourLabel2)
        Me.TabPage5.Controls.Add(Me.ToMinute2)
        Me.TabPage5.Controls.Add(Me.ToHour2)
        Me.TabPage5.Controls.Add(Me.FromMinute2)
        Me.TabPage5.Controls.Add(Me.FromHour2)
        Me.TabPage5.Controls.Add(Me.ToLabel2)
        Me.TabPage5.Controls.Add(Me.FromLabel2)
        Me.TabPage5.Controls.Add(Me.ToMinuteLabel1)
        Me.TabPage5.Controls.Add(Me.ToHourLabel1)
        Me.TabPage5.Controls.Add(Me.FromMinuteLabel1)
        Me.TabPage5.Controls.Add(Me.FromHourLabel1)
        Me.TabPage5.Controls.Add(Me.ToMinute1)
        Me.TabPage5.Controls.Add(Me.ToHour1)
        Me.TabPage5.Controls.Add(Me.FromMinute1)
        Me.TabPage5.Controls.Add(Me.FromHour1)
        Me.TabPage5.Controls.Add(Me.SecondPause)
        Me.TabPage5.Controls.Add(Me.ToLabel1)
        Me.TabPage5.Controls.Add(Me.FromLabel1)
        Me.TabPage5.Controls.Add(Me.PauseLabel)
        Me.TabPage5.Controls.Add(Me.FirstPause)
        Me.TabPage5.Location = New System.Drawing.Point(4, 22)
        Me.TabPage5.Name = "TabPage5"
        Me.TabPage5.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage5.Size = New System.Drawing.Size(540, 96)
        Me.TabPage5.TabIndex = 4
        Me.TabPage5.Text = "Scheduler"
        Me.TabPage5.UseVisualStyleBackColor = True
        '
        'ToMinuteLabel2
        '
        Me.ToMinuteLabel2.AutoSize = True
        Me.ToMinuteLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToMinuteLabel2.Location = New System.Drawing.Point(490, 68)
        Me.ToMinuteLabel2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.ToMinuteLabel2.Name = "ToMinuteLabel2"
        Me.ToMinuteLabel2.Size = New System.Drawing.Size(43, 13)
        Me.ToMinuteLabel2.TabIndex = 140
        Me.ToMinuteLabel2.Text = "minutes"
        Me.ToMinuteLabel2.Visible = False
        '
        'ToHourLabel2
        '
        Me.ToHourLabel2.AutoSize = True
        Me.ToHourLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToHourLabel2.Location = New System.Drawing.Point(415, 68)
        Me.ToHourLabel2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.ToHourLabel2.Name = "ToHourLabel2"
        Me.ToHourLabel2.Size = New System.Drawing.Size(28, 13)
        Me.ToHourLabel2.TabIndex = 139
        Me.ToHourLabel2.Text = "hour"
        Me.ToHourLabel2.Visible = False
        '
        'FromMinuteLabel2
        '
        Me.FromMinuteLabel2.AutoSize = True
        Me.FromMinuteLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FromMinuteLabel2.Location = New System.Drawing.Point(490, 42)
        Me.FromMinuteLabel2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.FromMinuteLabel2.Name = "FromMinuteLabel2"
        Me.FromMinuteLabel2.Size = New System.Drawing.Size(43, 13)
        Me.FromMinuteLabel2.TabIndex = 138
        Me.FromMinuteLabel2.Text = "minutes"
        Me.FromMinuteLabel2.Visible = False
        '
        'FromHourLabel2
        '
        Me.FromHourLabel2.AutoSize = True
        Me.FromHourLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FromHourLabel2.Location = New System.Drawing.Point(415, 42)
        Me.FromHourLabel2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.FromHourLabel2.Name = "FromHourLabel2"
        Me.FromHourLabel2.Size = New System.Drawing.Size(28, 13)
        Me.FromHourLabel2.TabIndex = 137
        Me.FromHourLabel2.Text = "hour"
        Me.FromHourLabel2.Visible = False
        '
        'ToMinute2
        '
        Me.ToMinute2.Location = New System.Drawing.Point(448, 66)
        Me.ToMinute2.Maximum = New Decimal(New Integer() {60, 0, 0, 0})
        Me.ToMinute2.Minimum = New Decimal(New Integer() {1, 0, 0, -2147483648})
        Me.ToMinute2.Name = "ToMinute2"
        Me.ToMinute2.Size = New System.Drawing.Size(37, 20)
        Me.ToMinute2.TabIndex = 136
        Me.ToMinute2.Visible = False
        '
        'ToHour2
        '
        Me.ToHour2.Location = New System.Drawing.Point(373, 66)
        Me.ToHour2.Maximum = New Decimal(New Integer() {24, 0, 0, 0})
        Me.ToHour2.Minimum = New Decimal(New Integer() {1, 0, 0, -2147483648})
        Me.ToHour2.Name = "ToHour2"
        Me.ToHour2.Size = New System.Drawing.Size(37, 20)
        Me.ToHour2.TabIndex = 135
        Me.ToHour2.Visible = False
        '
        'FromMinute2
        '
        Me.FromMinute2.Location = New System.Drawing.Point(448, 40)
        Me.FromMinute2.Maximum = New Decimal(New Integer() {60, 0, 0, 0})
        Me.FromMinute2.Minimum = New Decimal(New Integer() {1, 0, 0, -2147483648})
        Me.FromMinute2.Name = "FromMinute2"
        Me.FromMinute2.Size = New System.Drawing.Size(37, 20)
        Me.FromMinute2.TabIndex = 134
        Me.FromMinute2.Visible = False
        '
        'FromHour2
        '
        Me.FromHour2.Location = New System.Drawing.Point(373, 40)
        Me.FromHour2.Maximum = New Decimal(New Integer() {24, 0, 0, 0})
        Me.FromHour2.Minimum = New Decimal(New Integer() {1, 0, 0, -2147483648})
        Me.FromHour2.Name = "FromHour2"
        Me.FromHour2.Size = New System.Drawing.Size(37, 20)
        Me.FromHour2.TabIndex = 133
        Me.FromHour2.Visible = False
        '
        'ToLabel2
        '
        Me.ToLabel2.AutoSize = True
        Me.ToLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToLabel2.Location = New System.Drawing.Point(350, 68)
        Me.ToLabel2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.ToLabel2.Name = "ToLabel2"
        Me.ToLabel2.Size = New System.Drawing.Size(19, 13)
        Me.ToLabel2.TabIndex = 132
        Me.ToLabel2.Text = "to:"
        Me.ToLabel2.Visible = False
        '
        'FromLabel2
        '
        Me.FromLabel2.AutoSize = True
        Me.FromLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FromLabel2.Location = New System.Drawing.Point(339, 42)
        Me.FromLabel2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.FromLabel2.Name = "FromLabel2"
        Me.FromLabel2.Size = New System.Drawing.Size(30, 13)
        Me.FromLabel2.TabIndex = 131
        Me.FromLabel2.Text = "from:"
        Me.FromLabel2.Visible = False
        '
        'ToMinuteLabel1
        '
        Me.ToMinuteLabel1.AutoSize = True
        Me.ToMinuteLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToMinuteLabel1.Location = New System.Drawing.Point(249, 68)
        Me.ToMinuteLabel1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.ToMinuteLabel1.Name = "ToMinuteLabel1"
        Me.ToMinuteLabel1.Size = New System.Drawing.Size(43, 13)
        Me.ToMinuteLabel1.TabIndex = 130
        Me.ToMinuteLabel1.Text = "minutes"
        Me.ToMinuteLabel1.Visible = False
        '
        'ToHourLabel1
        '
        Me.ToHourLabel1.AutoSize = True
        Me.ToHourLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToHourLabel1.Location = New System.Drawing.Point(174, 68)
        Me.ToHourLabel1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.ToHourLabel1.Name = "ToHourLabel1"
        Me.ToHourLabel1.Size = New System.Drawing.Size(28, 13)
        Me.ToHourLabel1.TabIndex = 129
        Me.ToHourLabel1.Text = "hour"
        Me.ToHourLabel1.Visible = False
        '
        'FromMinuteLabel1
        '
        Me.FromMinuteLabel1.AutoSize = True
        Me.FromMinuteLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FromMinuteLabel1.Location = New System.Drawing.Point(249, 42)
        Me.FromMinuteLabel1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.FromMinuteLabel1.Name = "FromMinuteLabel1"
        Me.FromMinuteLabel1.Size = New System.Drawing.Size(43, 13)
        Me.FromMinuteLabel1.TabIndex = 128
        Me.FromMinuteLabel1.Text = "minutes"
        Me.FromMinuteLabel1.Visible = False
        '
        'FromHourLabel1
        '
        Me.FromHourLabel1.AutoSize = True
        Me.FromHourLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FromHourLabel1.Location = New System.Drawing.Point(174, 42)
        Me.FromHourLabel1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.FromHourLabel1.Name = "FromHourLabel1"
        Me.FromHourLabel1.Size = New System.Drawing.Size(28, 13)
        Me.FromHourLabel1.TabIndex = 127
        Me.FromHourLabel1.Text = "hour"
        Me.FromHourLabel1.Visible = False
        '
        'ToMinute1
        '
        Me.ToMinute1.Location = New System.Drawing.Point(207, 66)
        Me.ToMinute1.Maximum = New Decimal(New Integer() {60, 0, 0, 0})
        Me.ToMinute1.Minimum = New Decimal(New Integer() {1, 0, 0, -2147483648})
        Me.ToMinute1.Name = "ToMinute1"
        Me.ToMinute1.Size = New System.Drawing.Size(37, 20)
        Me.ToMinute1.TabIndex = 126
        Me.ToMinute1.Visible = False
        '
        'ToHour1
        '
        Me.ToHour1.Location = New System.Drawing.Point(132, 66)
        Me.ToHour1.Maximum = New Decimal(New Integer() {24, 0, 0, 0})
        Me.ToHour1.Minimum = New Decimal(New Integer() {1, 0, 0, -2147483648})
        Me.ToHour1.Name = "ToHour1"
        Me.ToHour1.Size = New System.Drawing.Size(37, 20)
        Me.ToHour1.TabIndex = 125
        Me.ToHour1.Visible = False
        '
        'FromMinute1
        '
        Me.FromMinute1.Location = New System.Drawing.Point(207, 40)
        Me.FromMinute1.Maximum = New Decimal(New Integer() {60, 0, 0, 0})
        Me.FromMinute1.Minimum = New Decimal(New Integer() {1, 0, 0, -2147483648})
        Me.FromMinute1.Name = "FromMinute1"
        Me.FromMinute1.Size = New System.Drawing.Size(37, 20)
        Me.FromMinute1.TabIndex = 124
        Me.FromMinute1.Visible = False
        '
        'FromHour1
        '
        Me.FromHour1.Location = New System.Drawing.Point(132, 40)
        Me.FromHour1.Maximum = New Decimal(New Integer() {24, 0, 0, 0})
        Me.FromHour1.Minimum = New Decimal(New Integer() {1, 0, 0, -2147483648})
        Me.FromHour1.Name = "FromHour1"
        Me.FromHour1.Size = New System.Drawing.Size(37, 20)
        Me.FromHour1.TabIndex = 123
        Me.FromHour1.Visible = False
        '
        'ToLabel1
        '
        Me.ToLabel1.AutoSize = True
        Me.ToLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToLabel1.Location = New System.Drawing.Point(109, 68)
        Me.ToLabel1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.ToLabel1.Name = "ToLabel1"
        Me.ToLabel1.Size = New System.Drawing.Size(19, 13)
        Me.ToLabel1.TabIndex = 116
        Me.ToLabel1.Text = "to:"
        Me.ToLabel1.Visible = False
        '
        'FromLabel1
        '
        Me.FromLabel1.AutoSize = True
        Me.FromLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FromLabel1.Location = New System.Drawing.Point(98, 42)
        Me.FromLabel1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.FromLabel1.Name = "FromLabel1"
        Me.FromLabel1.Size = New System.Drawing.Size(30, 13)
        Me.FromLabel1.TabIndex = 115
        Me.FromLabel1.Text = "from:"
        Me.FromLabel1.Visible = False
        '
        'PauseLabel
        '
        Me.PauseLabel.AutoSize = True
        Me.PauseLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PauseLabel.Location = New System.Drawing.Point(129, 18)
        Me.PauseLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.PauseLabel.Name = "PauseLabel"
        Me.PauseLabel.Size = New System.Drawing.Size(230, 13)
        Me.PauseLabel.TabIndex = 114
        Me.PauseLabel.Text = "Do not create pupils during that time of the day:"
        Me.PauseLabel.Visible = False
        '
        'GroupBox4
        '
        Me.GroupBox4.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox4.Controls.Add(Me.OpponentsHelp)
        Me.GroupBox4.Controls.Add(Me.RefreshOpponents)
        Me.GroupBox4.Controls.Add(Me.CheckOpponentsButton)
        Me.GroupBox4.Controls.Add(Me.GroupBox5)
        Me.GroupBox4.Controls.Add(Me.GroupBox2)
        Me.GroupBox4.Controls.Add(Me.GroupBox1)
        Me.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox4.Location = New System.Drawing.Point(9, 147)
        Me.GroupBox4.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox4.Size = New System.Drawing.Size(552, 512)
        Me.GroupBox4.TabIndex = 110
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Opponents manager"
        '
        'FightsForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(570, 668)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox3)
        Me.ForeColor = System.Drawing.Color.Maroon
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "FightsForm"
        Me.Text = "AAAAAAAAAAAAAAAAAAA"
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.RefreshOpponents, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OpponentsHelp, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.SettingsTabs.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        Me.TabPage3.ResumeLayout(False)
        Me.TabPage3.PerformLayout()
        Me.TabPage4.ResumeLayout(False)
        Me.TabPage4.PerformLayout()
        Me.TabPage5.ResumeLayout(False)
        Me.TabPage5.PerformLayout()
        CType(Me.ToMinute2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToHour2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FromMinute2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FromHour2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToMinute1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToHour1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FromMinute1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FromHour1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox4.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents ExitButton As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents OpponentsView As System.Windows.Forms.WebBrowser
    Friend WithEvents OpponentsText As System.Windows.Forms.TextBox
    Friend WithEvents CheckOpponentsButton As System.Windows.Forms.Button
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents ThreadCount As System.Windows.Forms.ComboBox
    Friend WithEvents HoursLabel As System.Windows.Forms.Label
    Friend WithEvents TrainedServers As System.Windows.Forms.CheckedListBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents RefreshOpponents As System.Windows.Forms.PictureBox
    Friend WithEvents OpponentsHelp As System.Windows.Forms.PictureBox
    Friend WithEvents HoursBetween As System.Windows.Forms.ComboBox
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents SkipTrained As System.Windows.Forms.CheckBox
    Friend WithEvents UseServerOrder As System.Windows.Forms.CheckBox
    Friend WithEvents ServerOrder As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents SkipBanned As System.Windows.Forms.CheckBox
    Friend WithEvents EraseMissing As System.Windows.Forms.CheckBox
    Friend WithEvents HighestFirst As System.Windows.Forms.CheckBox
    Friend WithEvents StopWhenStuck As System.Windows.Forms.CheckBox
    Friend WithEvents SettingsTabs As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage3 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage4 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage5 As System.Windows.Forms.TabPage
    Friend WithEvents FirstPause As System.Windows.Forms.CheckBox
    Friend WithEvents ToLabel1 As System.Windows.Forms.Label
    Friend WithEvents FromLabel1 As System.Windows.Forms.Label
    Friend WithEvents PauseLabel As System.Windows.Forms.Label
    Friend WithEvents SecondPause As System.Windows.Forms.CheckBox
    Friend WithEvents FromHour1 As System.Windows.Forms.NumericUpDown
    Friend WithEvents ToMinuteLabel2 As System.Windows.Forms.Label
    Friend WithEvents ToHourLabel2 As System.Windows.Forms.Label
    Friend WithEvents FromMinuteLabel2 As System.Windows.Forms.Label
    Friend WithEvents FromHourLabel2 As System.Windows.Forms.Label
    Friend WithEvents ToMinute2 As System.Windows.Forms.NumericUpDown
    Friend WithEvents ToHour2 As System.Windows.Forms.NumericUpDown
    Friend WithEvents FromMinute2 As System.Windows.Forms.NumericUpDown
    Friend WithEvents FromHour2 As System.Windows.Forms.NumericUpDown
    Friend WithEvents ToLabel2 As System.Windows.Forms.Label
    Friend WithEvents FromLabel2 As System.Windows.Forms.Label
    Friend WithEvents ToMinuteLabel1 As System.Windows.Forms.Label
    Friend WithEvents ToHourLabel1 As System.Windows.Forms.Label
    Friend WithEvents FromMinuteLabel1 As System.Windows.Forms.Label
    Friend WithEvents FromHourLabel1 As System.Windows.Forms.Label
    Friend WithEvents ToMinute1 As System.Windows.Forms.NumericUpDown
    Friend WithEvents ToHour1 As System.Windows.Forms.NumericUpDown
    Friend WithEvents FromMinute1 As System.Windows.Forms.NumericUpDown
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
End Class
