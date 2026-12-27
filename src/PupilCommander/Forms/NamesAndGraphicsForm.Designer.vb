<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NamesAndGraphicsForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(NamesAndGraphicsForm))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.ExitButton = New System.Windows.Forms.Button
        Me.SaveButton = New System.Windows.Forms.Button
        Me.UsePrefix = New System.Windows.Forms.CheckBox
        Me.UseNumber = New System.Windows.Forms.CheckBox
        Me.Pronounceable = New System.Windows.Forms.CheckBox
        Me.UseSameCode = New System.Windows.Forms.CheckBox
        Me.UseCodeList = New System.Windows.Forms.CheckBox
        Me.DownloadCode = New System.Windows.Forms.PictureBox
        Me.UseRandomCode = New System.Windows.Forms.CheckBox
        Me.AddCode = New System.Windows.Forms.PictureBox
        Me.RemoveCode = New System.Windows.Forms.PictureBox
        Me.RandomSequence = New System.Windows.Forms.CheckBox
        Me.DrawName = New System.Windows.Forms.PictureBox
        Me.BruteServer = New System.Windows.Forms.ComboBox
        Me.BruteNameText = New System.Windows.Forms.TextBox
        Me.SameCode = New System.Windows.Forms.TextBox
        Me.RandomLength = New System.Windows.Forms.ComboBox
        Me.LettersAndDigits = New System.Windows.Forms.CheckBox
        Me.DigitsOnly = New System.Windows.Forms.CheckBox
        Me.LettersOnly = New System.Windows.Forms.CheckBox
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.SyllablesMaximum = New System.Windows.Forms.ComboBox
        Me.SyllablesMinimum = New System.Windows.Forms.ComboBox
        Me.Label19 = New System.Windows.Forms.Label
        Me.NameExample = New System.Windows.Forms.Label
        Me.Label17 = New System.Windows.Forms.Label
        Me.NumberMaximum = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.NumberMinimum = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.PrefixText = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.CodeHelp = New System.Windows.Forms.RichTextBox
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.Label16 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.NewCode = New System.Windows.Forms.TextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.CodeList = New System.Windows.Forms.CheckedListBox
        Me.CodeMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.CopyMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.TextBox10 = New System.Windows.Forms.TextBox
        Me.Label15 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.CodeToRemove = New System.Windows.Forms.ComboBox
        Me.DiceImages = New System.Windows.Forms.ImageList(Me.components)
        CType(Me.DownloadCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AddCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RemoveCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DrawName, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.CodeMenu.SuspendLayout()
        Me.SuspendLayout()
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 35000
        Me.ToolTip1.InitialDelay = 250
        Me.ToolTip1.ReshowDelay = 100
        Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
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
        Me.ExitButton.Location = New System.Drawing.Point(500, 18)
        Me.ExitButton.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.ExitButton.Name = "ExitButton"
        Me.ExitButton.Size = New System.Drawing.Size(271, 31)
        Me.ExitButton.TabIndex = 87
        Me.ExitButton.Text = "EXIT"
        Me.ToolTip1.SetToolTip(Me.ExitButton, "Close this form.")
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
        Me.SaveButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SaveButton.ForeColor = System.Drawing.Color.White
        Me.SaveButton.Location = New System.Drawing.Point(212, 18)
        Me.SaveButton.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(271, 31)
        Me.SaveButton.TabIndex = 86
        Me.SaveButton.Text = "SAVE THE CONFIGURATION"
        Me.ToolTip1.SetToolTip(Me.SaveButton, "Save the configuration changes to the database.")
        Me.SaveButton.UseVisualStyleBackColor = False
        '
        'UsePrefix
        '
        Me.UsePrefix.AutoSize = True
        Me.UsePrefix.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UsePrefix.Location = New System.Drawing.Point(5, 21)
        Me.UsePrefix.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.UsePrefix.Name = "UsePrefix"
        Me.UsePrefix.Size = New System.Drawing.Size(102, 21)
        Me.UsePrefix.TabIndex = 0
        Me.UsePrefix.Text = "Use a prefix"
        Me.ToolTip1.SetToolTip(Me.UsePrefix, "For example ""sioc-...""")
        Me.UsePrefix.UseVisualStyleBackColor = True
        '
        'UseNumber
        '
        Me.UseNumber.AutoSize = True
        Me.UseNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UseNumber.Location = New System.Drawing.Point(5, 75)
        Me.UseNumber.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.UseNumber.Name = "UseNumber"
        Me.UseNumber.Size = New System.Drawing.Size(263, 21)
        Me.UseNumber.TabIndex = 3
        Me.UseNumber.Text = "Use a number at the end of the name"
        Me.ToolTip1.SetToolTip(Me.UseNumber, "For example ""...564""")
        Me.UseNumber.UseVisualStyleBackColor = True
        '
        'Pronounceable
        '
        Me.Pronounceable.AutoSize = True
        Me.Pronounceable.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Pronounceable.Location = New System.Drawing.Point(5, 282)
        Me.Pronounceable.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Pronounceable.Name = "Pronounceable"
        Me.Pronounceable.Size = New System.Drawing.Size(327, 21)
        Me.Pronounceable.TabIndex = 12
        Me.Pronounceable.Text = "Use a random pronounceable names generator"
        Me.ToolTip1.SetToolTip(Me.Pronounceable, "Select this if you want that the names of your pupils are randomly created using " & _
                "a more advanced algorythm that creates names that are more or less pronounceable" & _
                ".")
        Me.Pronounceable.UseVisualStyleBackColor = True
        '
        'UseSameCode
        '
        Me.UseSameCode.AutoSize = True
        Me.UseSameCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UseSameCode.Location = New System.Drawing.Point(5, 96)
        Me.UseSameCode.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.UseSameCode.Name = "UseSameCode"
        Me.UseSameCode.Size = New System.Drawing.Size(245, 21)
        Me.UseSameCode.TabIndex = 3
        Me.UseSameCode.Text = "Use the same graphic for all pupils"
        Me.ToolTip1.SetToolTip(Me.UseSameCode, "You define the same graphic code for all your pupils")
        Me.UseSameCode.UseVisualStyleBackColor = True
        '
        'UseCodeList
        '
        Me.UseCodeList.AutoSize = True
        Me.UseCodeList.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UseCodeList.Location = New System.Drawing.Point(5, 194)
        Me.UseCodeList.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.UseCodeList.Name = "UseCodeList"
        Me.UseCodeList.Size = New System.Drawing.Size(335, 21)
        Me.UseCodeList.TabIndex = 4
        Me.UseCodeList.Text = "Randomly select graphics among an editable list:"
        Me.ToolTip1.SetToolTip(Me.UseCodeList, "Graphic codes will be selected at random among a predefined list.")
        Me.UseCodeList.UseVisualStyleBackColor = True
        '
        'DownloadCode
        '
        Me.DownloadCode.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DownloadCode.Cursor = System.Windows.Forms.Cursors.Hand
        Me.DownloadCode.Image = Global.PupilCommander.My.Resources.Resources.min_24_a
        Me.DownloadCode.Location = New System.Drawing.Point(363, 157)
        Me.DownloadCode.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.DownloadCode.Name = "DownloadCode"
        Me.DownloadCode.Size = New System.Drawing.Size(24, 22)
        Me.DownloadCode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.DownloadCode.TabIndex = 90
        Me.DownloadCode.TabStop = False
        Me.ToolTip1.SetToolTip(Me.DownloadCode, "Download the graphic code of the specified brute.")
        '
        'UseRandomCode
        '
        Me.UseRandomCode.AutoSize = True
        Me.UseRandomCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UseRandomCode.Location = New System.Drawing.Point(5, 69)
        Me.UseRandomCode.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.UseRandomCode.Name = "UseRandomCode"
        Me.UseRandomCode.Size = New System.Drawing.Size(162, 21)
        Me.UseRandomCode.TabIndex = 95
        Me.UseRandomCode.Text = "Use random graphics"
        Me.ToolTip1.SetToolTip(Me.UseRandomCode, "The graphic codes will be fully random")
        Me.UseRandomCode.UseVisualStyleBackColor = True
        '
        'AddCode
        '
        Me.AddCode.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.AddCode.Cursor = System.Windows.Forms.Cursors.Hand
        Me.AddCode.Image = Global.PupilCommander.My.Resources.Resources.Crystal_Clear_action_edit_add
        Me.AddCode.Location = New System.Drawing.Point(363, 375)
        Me.AddCode.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.AddCode.Name = "AddCode"
        Me.AddCode.Size = New System.Drawing.Size(24, 22)
        Me.AddCode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.AddCode.TabIndex = 96
        Me.AddCode.TabStop = False
        Me.ToolTip1.SetToolTip(Me.AddCode, "Add this graphic code to the list of codes above that may be picked up at random " & _
                "when creating pupils.")
        '
        'RemoveCode
        '
        Me.RemoveCode.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RemoveCode.Cursor = System.Windows.Forms.Cursors.Hand
        Me.RemoveCode.Image = Global.PupilCommander.My.Resources.Resources.Crystal_Clear_action_edit_remove
        Me.RemoveCode.Location = New System.Drawing.Point(363, 420)
        Me.RemoveCode.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.RemoveCode.Name = "RemoveCode"
        Me.RemoveCode.Size = New System.Drawing.Size(24, 22)
        Me.RemoveCode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.RemoveCode.TabIndex = 97
        Me.RemoveCode.TabStop = False
        Me.ToolTip1.SetToolTip(Me.RemoveCode, resources.GetString("RemoveCode.ToolTip"))
        '
        'RandomSequence
        '
        Me.RandomSequence.AutoSize = True
        Me.RandomSequence.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RandomSequence.Location = New System.Drawing.Point(5, 139)
        Me.RandomSequence.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.RandomSequence.Name = "RandomSequence"
        Me.RandomSequence.Size = New System.Drawing.Size(335, 21)
        Me.RandomSequence.TabIndex = 92
        Me.RandomSequence.Text = "Use a totally random sequence names generator"
        Me.ToolTip1.SetToolTip(Me.RandomSequence, "For example ""dja73idw""")
        Me.RandomSequence.UseVisualStyleBackColor = True
        '
        'DrawName
        '
        Me.DrawName.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DrawName.Cursor = System.Windows.Forms.Cursors.Hand
        Me.DrawName.Image = Global.PupilCommander.My.Resources.Resources.dice
        Me.DrawName.Location = New System.Drawing.Point(27, 374)
        Me.DrawName.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.DrawName.Name = "DrawName"
        Me.DrawName.Size = New System.Drawing.Size(52, 33)
        Me.DrawName.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.DrawName.TabIndex = 95
        Me.DrawName.TabStop = False
        Me.ToolTip1.SetToolTip(Me.DrawName, "Test the random names")
        '
        'BruteServer
        '
        Me.BruteServer.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BruteServer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.BruteServer.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BruteServer.FormattingEnabled = True
        Me.BruteServer.Items.AddRange(New Object() {"COM", "FR", "ES", "DE"})
        Me.BruteServer.Location = New System.Drawing.Point(269, 171)
        Me.BruteServer.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.BruteServer.Name = "BruteServer"
        Me.BruteServer.Size = New System.Drawing.Size(85, 24)
        Me.BruteServer.TabIndex = 94
        Me.ToolTip1.SetToolTip(Me.BruteServer, "Specify the server where that brute exists.")
        '
        'BruteNameText
        '
        Me.BruteNameText.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BruteNameText.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BruteNameText.Location = New System.Drawing.Point(269, 145)
        Me.BruteNameText.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.BruteNameText.Name = "BruteNameText"
        Me.BruteNameText.Size = New System.Drawing.Size(85, 22)
        Me.BruteNameText.TabIndex = 92
        Me.ToolTip1.SetToolTip(Me.BruteNameText, "Give the brute name (must already exist and the server must be reachable)")
        '
        'SameCode
        '
        Me.SameCode.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SameCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SameCode.Location = New System.Drawing.Point(131, 118)
        Me.SameCode.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.SameCode.Multiline = True
        Me.SameCode.Name = "SameCode"
        Me.SameCode.Size = New System.Drawing.Size(257, 22)
        Me.SameCode.TabIndex = 19
        Me.SameCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.ToolTip1.SetToolTip(Me.SameCode, resources.GetString("SameCode.ToolTip"))
        '
        'RandomLength
        '
        Me.RandomLength.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RandomLength.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.RandomLength.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RandomLength.FormattingEnabled = True
        Me.RandomLength.Items.AddRange(New Object() {"4", "5", "6", "7", "8", "9"})
        Me.RandomLength.Location = New System.Drawing.Point(288, 161)
        Me.RandomLength.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.RandomLength.Name = "RandomLength"
        Me.RandomLength.Size = New System.Drawing.Size(68, 24)
        Me.RandomLength.TabIndex = 96
        '
        'LettersAndDigits
        '
        Me.LettersAndDigits.AutoSize = True
        Me.LettersAndDigits.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LettersAndDigits.Location = New System.Drawing.Point(29, 191)
        Me.LettersAndDigits.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.LettersAndDigits.Name = "LettersAndDigits"
        Me.LettersAndDigits.Size = New System.Drawing.Size(444, 21)
        Me.LettersAndDigits.TabIndex = 8
        Me.LettersAndDigits.Text = "The random name contains numbers and characters (e.g. ""6wtr7"")"
        Me.LettersAndDigits.UseVisualStyleBackColor = True
        '
        'DigitsOnly
        '
        Me.DigitsOnly.AutoSize = True
        Me.DigitsOnly.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DigitsOnly.Location = New System.Drawing.Point(29, 218)
        Me.DigitsOnly.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.DigitsOnly.Name = "DigitsOnly"
        Me.DigitsOnly.Size = New System.Drawing.Size(389, 21)
        Me.DigitsOnly.TabIndex = 10
        Me.DigitsOnly.Text = "The random name contains only numbers (e.g. ""536720"")"
        Me.DigitsOnly.UseVisualStyleBackColor = True
        '
        'LettersOnly
        '
        Me.LettersOnly.AutoSize = True
        Me.LettersOnly.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LettersOnly.Location = New System.Drawing.Point(29, 245)
        Me.LettersOnly.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.LettersOnly.Name = "LettersOnly"
        Me.LettersOnly.Size = New System.Drawing.Size(389, 21)
        Me.LettersOnly.TabIndex = 11
        Me.LettersOnly.Text = "The random name contains only characters (e.g. ""fjaure"")"
        Me.LettersOnly.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.SyllablesMaximum)
        Me.GroupBox1.Controls.Add(Me.SyllablesMinimum)
        Me.GroupBox1.Controls.Add(Me.DrawName)
        Me.GroupBox1.Controls.Add(Me.RandomLength)
        Me.GroupBox1.Controls.Add(Me.Label19)
        Me.GroupBox1.Controls.Add(Me.RandomSequence)
        Me.GroupBox1.Controls.Add(Me.NameExample)
        Me.GroupBox1.Controls.Add(Me.Label17)
        Me.GroupBox1.Controls.Add(Me.NumberMaximum)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Pronounceable)
        Me.GroupBox1.Controls.Add(Me.LettersOnly)
        Me.GroupBox1.Controls.Add(Me.DigitsOnly)
        Me.GroupBox1.Controls.Add(Me.LettersAndDigits)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.NumberMinimum)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.UseNumber)
        Me.GroupBox1.Controls.Add(Me.PrefixText)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.UsePrefix)
        Me.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox1.Size = New System.Drawing.Size(489, 465)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Pupil names"
        '
        'SyllablesMaximum
        '
        Me.SyllablesMaximum.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SyllablesMaximum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.SyllablesMaximum.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SyllablesMaximum.FormattingEnabled = True
        Me.SyllablesMaximum.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9"})
        Me.SyllablesMaximum.Location = New System.Drawing.Point(211, 330)
        Me.SyllablesMaximum.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.SyllablesMaximum.Name = "SyllablesMaximum"
        Me.SyllablesMaximum.Size = New System.Drawing.Size(68, 24)
        Me.SyllablesMaximum.TabIndex = 98
        '
        'SyllablesMinimum
        '
        Me.SyllablesMinimum.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SyllablesMinimum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.SyllablesMinimum.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SyllablesMinimum.FormattingEnabled = True
        Me.SyllablesMinimum.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9"})
        Me.SyllablesMinimum.Location = New System.Drawing.Point(211, 304)
        Me.SyllablesMinimum.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.SyllablesMinimum.Name = "SyllablesMinimum"
        Me.SyllablesMinimum.Size = New System.Drawing.Size(68, 24)
        Me.SyllablesMinimum.TabIndex = 97
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(27, 162)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(255, 17)
        Me.Label19.TabIndex = 93
        Me.Label19.Text = "Number of characters in random name:"
        '
        'NameExample
        '
        Me.NameExample.AutoSize = True
        Me.NameExample.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NameExample.Location = New System.Drawing.Point(323, 385)
        Me.NameExample.Name = "NameExample"
        Me.NameExample.Size = New System.Drawing.Size(74, 17)
        Me.NameExample.TabIndex = 91
        Me.NameExample.Text = "sioc-TEST"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(80, 385)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(245, 17)
        Me.Label17.TabIndex = 90
        Me.Label17.Text = "Click for an example of random name:"
        '
        'NumberMaximum
        '
        Me.NumberMaximum.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NumberMaximum.Location = New System.Drawing.Point(307, 98)
        Me.NumberMaximum.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.NumberMaximum.Name = "NumberMaximum"
        Me.NumberMaximum.Size = New System.Drawing.Size(49, 22)
        Me.NumberMaximum.TabIndex = 18
        Me.NumberMaximum.Text = "999"
        Me.NumberMaximum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(24, 332)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(167, 17)
        Me.Label4.TabIndex = 17
        Me.Label4.Text = "Max. number of syllables:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(24, 306)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(164, 17)
        Me.Label5.TabIndex = 13
        Me.Label5.Text = "Min. number of syllables:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(283, 103)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(20, 17)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "to"
        '
        'NumberMinimum
        '
        Me.NumberMinimum.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NumberMinimum.Location = New System.Drawing.Point(229, 98)
        Me.NumberMinimum.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.NumberMinimum.Name = "NumberMinimum"
        Me.NumberMinimum.Size = New System.Drawing.Size(49, 22)
        Me.NumberMinimum.TabIndex = 5
        Me.NumberMinimum.Text = "0"
        Me.NumberMinimum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(23, 103)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(204, 17)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "The random number goes from"
        '
        'PrefixText
        '
        Me.PrefixText.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PrefixText.Location = New System.Drawing.Point(288, 46)
        Me.PrefixText.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PrefixText.Name = "PrefixText"
        Me.PrefixText.Size = New System.Drawing.Size(68, 22)
        Me.PrefixText.TabIndex = 2
        Me.PrefixText.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(23, 46)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(259, 17)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Type your prefix (max length = 5 chars):"
        '
        'CodeHelp
        '
        Me.CodeHelp.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CodeHelp.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.CodeHelp.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.CodeHelp.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CodeHelp.ForeColor = System.Drawing.Color.Maroon
        Me.CodeHelp.Location = New System.Drawing.Point(5, 20)
        Me.CodeHelp.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.CodeHelp.Name = "CodeHelp"
        Me.CodeHelp.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None
        Me.CodeHelp.Size = New System.Drawing.Size(380, 43)
        Me.CodeHelp.TabIndex = 96
        Me.CodeHelp.Text = "To define graphic codes use this online generator:" & Global.Microsoft.VisualBasic.ChrW(10) & "      http://labrutetools.fr.c" & _
            "r/?page=genegfx"
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.ExitButton)
        Me.GroupBox2.Controls.Add(Me.SaveButton)
        Me.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(12, 482)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox2.Size = New System.Drawing.Size(888, 66)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        '
        'GroupBox5
        '
        Me.GroupBox5.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox5.Controls.Add(Me.CodeHelp)
        Me.GroupBox5.Controls.Add(Me.RemoveCode)
        Me.GroupBox5.Controls.Add(Me.AddCode)
        Me.GroupBox5.Controls.Add(Me.UseRandomCode)
        Me.GroupBox5.Controls.Add(Me.DownloadCode)
        Me.GroupBox5.Controls.Add(Me.Label16)
        Me.GroupBox5.Controls.Add(Me.BruteServer)
        Me.GroupBox5.Controls.Add(Me.Label9)
        Me.GroupBox5.Controls.Add(Me.Label8)
        Me.GroupBox5.Controls.Add(Me.Label10)
        Me.GroupBox5.Controls.Add(Me.BruteNameText)
        Me.GroupBox5.Controls.Add(Me.NewCode)
        Me.GroupBox5.Controls.Add(Me.Label7)
        Me.GroupBox5.Controls.Add(Me.CodeList)
        Me.GroupBox5.Controls.Add(Me.TextBox10)
        Me.GroupBox5.Controls.Add(Me.Label15)
        Me.GroupBox5.Controls.Add(Me.SameCode)
        Me.GroupBox5.Controls.Add(Me.Label6)
        Me.GroupBox5.Controls.Add(Me.UseCodeList)
        Me.GroupBox5.Controls.Add(Me.UseSameCode)
        Me.GroupBox5.Controls.Add(Me.CodeToRemove)
        Me.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox5.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox5.Location = New System.Drawing.Point(507, 12)
        Me.GroupBox5.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox5.Size = New System.Drawing.Size(393, 465)
        Me.GroupBox5.TabIndex = 90
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Pupil graphics"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(27, 147)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(186, 17)
        Me.Label16.TabIndex = 27
        Me.Label16.Text = "Get it from an existing brute:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(27, 218)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(314, 17)
        Me.Label9.TabIndex = 26
        Me.Label9.Text = "Select the codes you would like to randomly use:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(27, 400)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(282, 17)
        Me.Label8.TabIndex = 25
        Me.Label8.Text = "Remove a graphic code from the list above:"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Maroon
        Me.Label10.Location = New System.Drawing.Point(213, 171)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(50, 17)
        Me.Label10.TabIndex = 93
        Me.Label10.Text = "Server"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'NewCode
        '
        Me.NewCode.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.NewCode.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NewCode.Location = New System.Drawing.Point(29, 375)
        Me.NewCode.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.NewCode.Name = "NewCode"
        Me.NewCode.Size = New System.Drawing.Size(327, 22)
        Me.NewCode.TabIndex = 24
        Me.NewCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(27, 354)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(314, 17)
        Me.Label7.TabIndex = 23
        Me.Label7.Text = "Add this new graphic in the selectable list above:"
        '
        'CodeList
        '
        Me.CodeList.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CodeList.CheckOnClick = True
        Me.CodeList.ContextMenuStrip = Me.CodeMenu
        Me.CodeList.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CodeList.FormattingEnabled = True
        Me.CodeList.Location = New System.Drawing.Point(29, 239)
        Me.CodeList.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.CodeList.Name = "CodeList"
        Me.CodeList.Size = New System.Drawing.Size(359, 106)
        Me.CodeList.TabIndex = 22
        '
        'CodeMenu
        '
        Me.CodeMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CopyMenuItem})
        Me.CodeMenu.Name = "CodeMenu"
        Me.CodeMenu.ShowImageMargin = False
        Me.CodeMenu.Size = New System.Drawing.Size(100, 26)
        '
        'CopyMenuItem
        '
        Me.CopyMenuItem.Name = "CopyMenuItem"
        Me.CopyMenuItem.Size = New System.Drawing.Size(99, 22)
        Me.CopyMenuItem.Text = "Copy"
        '
        'TextBox10
        '
        Me.TextBox10.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.TextBox10.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox10.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox10.ForeColor = System.Drawing.Color.Maroon
        Me.TextBox10.Location = New System.Drawing.Point(27, 260)
        Me.TextBox10.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TextBox10.Multiline = True
        Me.TextBox10.Name = "TextBox10"
        Me.TextBox10.Size = New System.Drawing.Size(355, 42)
        Me.TextBox10.TabIndex = 21
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.Maroon
        Me.Label15.Location = New System.Drawing.Point(213, 147)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(45, 17)
        Me.Label15.TabIndex = 91
        Me.Label15.Text = "Name"
        Me.Label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(27, 120)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(97, 17)
        Me.Label6.TabIndex = 18
        Me.Label6.Text = "Graphic code:"
        '
        'CodeToRemove
        '
        Me.CodeToRemove.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CodeToRemove.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CodeToRemove.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CodeToRemove.FormattingEnabled = True
        Me.CodeToRemove.Location = New System.Drawing.Point(29, 420)
        Me.CodeToRemove.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.CodeToRemove.Name = "CodeToRemove"
        Me.CodeToRemove.Size = New System.Drawing.Size(327, 24)
        Me.CodeToRemove.TabIndex = 2
        '
        'DiceImages
        '
        Me.DiceImages.ImageStream = CType(resources.GetObject("DiceImages.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.DiceImages.TransparentColor = System.Drawing.Color.Transparent
        Me.DiceImages.Images.SetKeyName(0, "random.PNG")
        Me.DiceImages.Images.SetKeyName(1, "die_01_01_42137_mth.png")
        Me.DiceImages.Images.SetKeyName(2, "die_01_02_42138_mth.png")
        Me.DiceImages.Images.SetKeyName(3, "die_02_02_42139_mth.png")
        Me.DiceImages.Images.SetKeyName(4, "die_03_01_42140_mth.png")
        Me.DiceImages.Images.SetKeyName(5, "die_03_02_42141_mth.png")
        Me.DiceImages.Images.SetKeyName(6, "die_03_03_42142_mth.png")
        Me.DiceImages.Images.SetKeyName(7, "die_04_01_42143_mth.png")
        Me.DiceImages.Images.SetKeyName(8, "die_04_02_42144_mth.png")
        Me.DiceImages.Images.SetKeyName(9, "die_04_03_42145_mth.png")
        Me.DiceImages.Images.SetKeyName(10, "die_04_04_42146_mth.png")
        Me.DiceImages.Images.SetKeyName(11, "die_05_01_42147_mth.png")
        Me.DiceImages.Images.SetKeyName(12, "die_05_02_42148_mth.png")
        Me.DiceImages.Images.SetKeyName(13, "die_05_03_42149_mth.png")
        Me.DiceImages.Images.SetKeyName(14, "die_05_04_42150_mth.png")
        Me.DiceImages.Images.SetKeyName(15, "die_05_05_42151_mth.png")
        Me.DiceImages.Images.SetKeyName(16, "die_06_01_42152_mth.png")
        Me.DiceImages.Images.SetKeyName(17, "die_06_02_42153_mth.png")
        Me.DiceImages.Images.SetKeyName(18, "die_06_03_42154_mth.png")
        Me.DiceImages.Images.SetKeyName(19, "die_06_04_42155_mth.png")
        Me.DiceImages.Images.SetKeyName(20, "die_06_05_42156_mth.png")
        Me.DiceImages.Images.SetKeyName(21, "die_06_06_42157_mth.png")
        '
        'NamesAndGraphicsForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(912, 560)
        Me.Controls.Add(Me.GroupBox5)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.ForeColor = System.Drawing.Color.Maroon
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "NamesAndGraphicsForm"
        Me.Text = "AAAAAAAAAAAAAAAAA"
        CType(Me.DownloadCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AddCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RemoveCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DrawName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.CodeMenu.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents ExitButton As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents UseNumber As System.Windows.Forms.CheckBox
    Friend WithEvents PrefixText As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents UsePrefix As System.Windows.Forms.CheckBox
    Friend WithEvents LettersAndDigits As System.Windows.Forms.CheckBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents NumberMinimum As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents LettersOnly As System.Windows.Forms.CheckBox
    Friend WithEvents DigitsOnly As System.Windows.Forms.CheckBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Pronounceable As System.Windows.Forms.CheckBox
    Friend WithEvents NumberMaximum As System.Windows.Forms.TextBox
    Friend WithEvents SameCode As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents UseCodeList As System.Windows.Forms.CheckBox
    Friend WithEvents UseSameCode As System.Windows.Forms.CheckBox
    Friend WithEvents TextBox10 As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents NewCode As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents CodeList As System.Windows.Forms.CheckedListBox
    Friend WithEvents DownloadCode As System.Windows.Forms.PictureBox
    Friend WithEvents BruteServer As System.Windows.Forms.ComboBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents BruteNameText As System.Windows.Forms.TextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents NameExample As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents UseRandomCode As System.Windows.Forms.CheckBox
    Friend WithEvents RemoveCode As System.Windows.Forms.PictureBox
    Friend WithEvents AddCode As System.Windows.Forms.PictureBox
    Friend WithEvents CodeToRemove As System.Windows.Forms.ComboBox
    Friend WithEvents CodeMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents CopyMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents RandomSequence As System.Windows.Forms.CheckBox
    Friend WithEvents DrawName As System.Windows.Forms.PictureBox
    Friend WithEvents DiceImages As System.Windows.Forms.ImageList
    Friend WithEvents CodeHelp As System.Windows.Forms.RichTextBox
    Friend WithEvents RandomLength As System.Windows.Forms.ComboBox
    Friend WithEvents SyllablesMaximum As System.Windows.Forms.ComboBox
    Friend WithEvents SyllablesMinimum As System.Windows.Forms.ComboBox

End Class
