<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMain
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.tabMain = New System.Windows.Forms.TabControl()
        Me.tabDashboard = New System.Windows.Forms.TabPage()
        Me.pnlRecentActivity = New System.Windows.Forms.Panel()
        Me.lvRecentActivity = New System.Windows.Forms.ListView()
        Me.lblRecentActivity = New System.Windows.Forms.Label()
        Me.pnlTotalSkills = New System.Windows.Forms.Panel()
        Me.lblActive = New System.Windows.Forms.Label()
        Me.lblTotalSkills = New System.Windows.Forms.Label()
        Me.pnlTotalRequests = New System.Windows.Forms.Panel()
        Me.lblApproved = New System.Windows.Forms.Label()
        Me.lblPending = New System.Windows.Forms.Label()
        Me.lblTotalRequests = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.pnlBanner = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblGreeting = New System.Windows.Forms.Label()
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.tabMySkills = New System.Windows.Forms.TabPage()
        Me.dgvMySkills = New System.Windows.Forms.DataGridView()
        Me.btnDeleteSkill = New System.Windows.Forms.Button()
        Me.btnUpdateSkill = New System.Windows.Forms.Button()
        Me.btnAddSkill = New System.Windows.Forms.Button()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.cmbCategory = New System.Windows.Forms.ComboBox()
        Me.txtSkillName = New System.Windows.Forms.TextBox()
        Me.tabFindStudents = New System.Windows.Forms.TabPage()
        Me.dgvStudents = New System.Windows.Forms.DataGridView()
        Me.btnSendRequest = New System.Windows.Forms.Button()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.cmbSearchCategory = New System.Windows.Forms.ComboBox()
        Me.txtSearchSkill = New System.Windows.Forms.TextBox()
        Me.tabRequests = New System.Windows.Forms.TabPage()
        Me.dgvRequests = New System.Windows.Forms.DataGridView()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.btnReject = New System.Windows.Forms.Button()
        Me.btnAccept = New System.Windows.Forms.Button()
        Me.tabProfile = New System.Windows.Forms.TabPage()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.cmbProgramme = New System.Windows.Forms.ComboBox()
        Me.txtStudentID = New System.Windows.Forms.TextBox()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblRequestCount = New System.Windows.Forms.Label()
        Me.lblSkillCount = New System.Windows.Forms.Label()
        Me.pnlSkillForm = New System.Windows.Forms.Panel()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.pnlSkillLists = New System.Windows.Forms.Panel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lblSkillCountFooter = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pnlStudentResults = New System.Windows.Forms.Panel()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.cmbSkilllevel = New System.Windows.Forms.ComboBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Column7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.pnlProfileCard = New System.Windows.Forms.Panel()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.tabMain.SuspendLayout()
        Me.tabDashboard.SuspendLayout()
        Me.pnlRecentActivity.SuspendLayout()
        Me.pnlTotalSkills.SuspendLayout()
        Me.pnlTotalRequests.SuspendLayout()
        Me.pnlBanner.SuspendLayout()
        Me.tabMySkills.SuspendLayout()
        CType(Me.dgvMySkills, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabFindStudents.SuspendLayout()
        CType(Me.dgvStudents, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabRequests.SuspendLayout()
        CType(Me.dgvRequests, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabProfile.SuspendLayout()
        Me.pnlSkillForm.SuspendLayout()
        Me.pnlSkillLists.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.pnlStudentResults.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.pnlProfileCard.SuspendLayout()
        Me.SuspendLayout()
        '
        'tabMain
        '
        Me.tabMain.Controls.Add(Me.tabDashboard)
        Me.tabMain.Controls.Add(Me.tabMySkills)
        Me.tabMain.Controls.Add(Me.tabFindStudents)
        Me.tabMain.Controls.Add(Me.tabRequests)
        Me.tabMain.Controls.Add(Me.tabProfile)
        Me.tabMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabMain.ItemSize = New System.Drawing.Size(140, 20)
        Me.tabMain.Location = New System.Drawing.Point(0, 0)
        Me.tabMain.Name = "tabMain"
        Me.tabMain.SelectedIndex = 0
        Me.tabMain.Size = New System.Drawing.Size(989, 566)
        Me.tabMain.TabIndex = 0
        '
        'tabDashboard
        '
        Me.tabDashboard.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.tabDashboard.Controls.Add(Me.pnlRecentActivity)
        Me.tabDashboard.Controls.Add(Me.pnlTotalSkills)
        Me.tabDashboard.Controls.Add(Me.pnlTotalRequests)
        Me.tabDashboard.Controls.Add(Me.Label4)
        Me.tabDashboard.Controls.Add(Me.pnlBanner)
        Me.tabDashboard.Controls.Add(Me.lblWelcome)
        Me.tabDashboard.Location = New System.Drawing.Point(4, 24)
        Me.tabDashboard.Name = "tabDashboard"
        Me.tabDashboard.Padding = New System.Windows.Forms.Padding(3)
        Me.tabDashboard.Size = New System.Drawing.Size(981, 538)
        Me.tabDashboard.TabIndex = 0
        Me.tabDashboard.Text = "Dashboard"
        '
        'pnlRecentActivity
        '
        Me.pnlRecentActivity.BackColor = System.Drawing.Color.White
        Me.pnlRecentActivity.Controls.Add(Me.lvRecentActivity)
        Me.pnlRecentActivity.Controls.Add(Me.lblRecentActivity)
        Me.pnlRecentActivity.Location = New System.Drawing.Point(36, 334)
        Me.pnlRecentActivity.Name = "pnlRecentActivity"
        Me.pnlRecentActivity.Size = New System.Drawing.Size(923, 187)
        Me.pnlRecentActivity.TabIndex = 9
        '
        'lvRecentActivity
        '
        Me.lvRecentActivity.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lvRecentActivity.FullRowSelect = True
        Me.lvRecentActivity.HideSelection = False
        Me.lvRecentActivity.Location = New System.Drawing.Point(7, 43)
        Me.lvRecentActivity.Name = "lvRecentActivity"
        Me.lvRecentActivity.Size = New System.Drawing.Size(902, 131)
        Me.lvRecentActivity.TabIndex = 4
        Me.lvRecentActivity.UseCompatibleStateImageBehavior = False
        '
        'lblRecentActivity
        '
        Me.lblRecentActivity.AutoSize = True
        Me.lblRecentActivity.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRecentActivity.Location = New System.Drawing.Point(13, 10)
        Me.lblRecentActivity.Name = "lblRecentActivity"
        Me.lblRecentActivity.Size = New System.Drawing.Size(160, 30)
        Me.lblRecentActivity.TabIndex = 3
        Me.lblRecentActivity.Text = "Recent Activity"
        '
        'pnlTotalSkills
        '
        Me.pnlTotalSkills.BackColor = System.Drawing.Color.White
        Me.pnlTotalSkills.Controls.Add(Me.lblSkillCount)
        Me.pnlTotalSkills.Controls.Add(Me.lblActive)
        Me.pnlTotalSkills.Controls.Add(Me.lblTotalSkills)
        Me.pnlTotalSkills.Location = New System.Drawing.Point(561, 185)
        Me.pnlTotalSkills.Name = "pnlTotalSkills"
        Me.pnlTotalSkills.Size = New System.Drawing.Size(398, 134)
        Me.pnlTotalSkills.TabIndex = 10
        '
        'lblActive
        '
        Me.lblActive.AutoSize = True
        Me.lblActive.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblActive.ForeColor = System.Drawing.Color.Gray
        Me.lblActive.Location = New System.Drawing.Point(16, 104)
        Me.lblActive.Name = "lblActive"
        Me.lblActive.Size = New System.Drawing.Size(108, 15)
        Me.lblActive.TabIndex = 3
        Me.lblActive.Text = "Active Skills shared"
        '
        'lblTotalSkills
        '
        Me.lblTotalSkills.AutoSize = True
        Me.lblTotalSkills.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalSkills.Location = New System.Drawing.Point(15, 12)
        Me.lblTotalSkills.Name = "lblTotalSkills"
        Me.lblTotalSkills.Size = New System.Drawing.Size(85, 21)
        Me.lblTotalSkills.TabIndex = 1
        Me.lblTotalSkills.Text = "Total Skills"
        '
        'pnlTotalRequests
        '
        Me.pnlTotalRequests.BackColor = System.Drawing.Color.White
        Me.pnlTotalRequests.Controls.Add(Me.lblRequestCount)
        Me.pnlTotalRequests.Controls.Add(Me.lblApproved)
        Me.pnlTotalRequests.Controls.Add(Me.lblPending)
        Me.pnlTotalRequests.Controls.Add(Me.lblTotalRequests)
        Me.pnlTotalRequests.Location = New System.Drawing.Point(36, 185)
        Me.pnlTotalRequests.Name = "pnlTotalRequests"
        Me.pnlTotalRequests.Size = New System.Drawing.Size(414, 134)
        Me.pnlTotalRequests.TabIndex = 9
        '
        'lblApproved
        '
        Me.lblApproved.AutoSize = True
        Me.lblApproved.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblApproved.ForeColor = System.Drawing.Color.Gray
        Me.lblApproved.Location = New System.Drawing.Point(106, 104)
        Me.lblApproved.Name = "lblApproved"
        Me.lblApproved.Size = New System.Drawing.Size(62, 15)
        Me.lblApproved.TabIndex = 5
        Me.lblApproved.Text = "Approved:"
        '
        'lblPending
        '
        Me.lblPending.AutoSize = True
        Me.lblPending.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPending.ForeColor = System.Drawing.Color.Gray
        Me.lblPending.Location = New System.Drawing.Point(4, 104)
        Me.lblPending.Name = "lblPending"
        Me.lblPending.Size = New System.Drawing.Size(57, 15)
        Me.lblPending.TabIndex = 4
        Me.lblPending.Text = "Pending: "
        '
        'lblTotalRequests
        '
        Me.lblTotalRequests.AutoSize = True
        Me.lblTotalRequests.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalRequests.Location = New System.Drawing.Point(3, 12)
        Me.lblTotalRequests.Name = "lblTotalRequests"
        Me.lblTotalRequests.Size = New System.Drawing.Size(116, 21)
        Me.lblTotalRequests.TabIndex = 2
        Me.lblTotalRequests.Text = "Total Requests"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Gray
        Me.Label4.Location = New System.Drawing.Point(33, 156)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(206, 15)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Hello, Peer-to-peer Exchange Student"
        '
        'pnlBanner
        '
        Me.pnlBanner.BackColor = System.Drawing.Color.White
        Me.pnlBanner.Controls.Add(Me.Label3)
        Me.pnlBanner.Controls.Add(Me.Label2)
        Me.pnlBanner.Controls.Add(Me.Label1)
        Me.pnlBanner.Controls.Add(Me.lblGreeting)
        Me.pnlBanner.Location = New System.Drawing.Point(36, 27)
        Me.pnlBanner.Name = "pnlBanner"
        Me.pnlBanner.Size = New System.Drawing.Size(923, 71)
        Me.pnlBanner.TabIndex = 4
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Gray
        Me.Label3.Location = New System.Drawing.Point(798, 41)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(96, 15)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Your Dashboard!"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(793, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(116, 25)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "User Profile"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Gray
        Me.Label1.Location = New System.Drawing.Point(76, 39)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(268, 15)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Welcome back to Peer-to-peer Student Exchange"
        '
        'lblGreeting
        '
        Me.lblGreeting.AutoSize = True
        Me.lblGreeting.Font = New System.Drawing.Font("Segoe UI", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGreeting.Location = New System.Drawing.Point(76, 16)
        Me.lblGreeting.Name = "lblGreeting"
        Me.lblGreeting.Size = New System.Drawing.Size(164, 23)
        Me.lblGreeting.TabIndex = 5
        Me.lblGreeting.Text = "Welcome, Student!"
        '
        'lblWelcome
        '
        Me.lblWelcome.AutoSize = True
        Me.lblWelcome.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWelcome.Location = New System.Drawing.Point(30, 124)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(135, 32)
        Me.lblWelcome.TabIndex = 0
        Me.lblWelcome.Text = "Welcome!!"
        '
        'tabMySkills
        '
        Me.tabMySkills.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.tabMySkills.Controls.Add(Me.pnlSkillLists)
        Me.tabMySkills.Controls.Add(Me.pnlSkillForm)
        Me.tabMySkills.Location = New System.Drawing.Point(4, 24)
        Me.tabMySkills.Name = "tabMySkills"
        Me.tabMySkills.Padding = New System.Windows.Forms.Padding(3)
        Me.tabMySkills.Size = New System.Drawing.Size(981, 538)
        Me.tabMySkills.TabIndex = 1
        Me.tabMySkills.Text = "My Skills"
        '
        'dgvMySkills
        '
        Me.dgvMySkills.AllowUserToAddRows = False
        Me.dgvMySkills.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvMySkills.BackgroundColor = System.Drawing.Color.White
        Me.dgvMySkills.BorderStyle = System.Windows.Forms.BorderStyle.None
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(252, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvMySkills.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvMySkills.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvMySkills.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3})
        Me.dgvMySkills.EnableHeadersVisualStyles = False
        Me.dgvMySkills.GridColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.dgvMySkills.Location = New System.Drawing.Point(15, 75)
        Me.dgvMySkills.Name = "dgvMySkills"
        Me.dgvMySkills.ReadOnly = True
        Me.dgvMySkills.RowHeadersVisible = False
        Me.dgvMySkills.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvMySkills.Size = New System.Drawing.Size(524, 379)
        Me.dgvMySkills.TabIndex = 6
        '
        'btnDeleteSkill
        '
        Me.btnDeleteSkill.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnDeleteSkill.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(202, Byte), Integer))
        Me.btnDeleteSkill.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDeleteSkill.ForeColor = System.Drawing.Color.FromArgb(CType(CType(185, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.btnDeleteSkill.Location = New System.Drawing.Point(19, 445)
        Me.btnDeleteSkill.Name = "btnDeleteSkill"
        Me.btnDeleteSkill.Size = New System.Drawing.Size(324, 33)
        Me.btnDeleteSkill.TabIndex = 5
        Me.btnDeleteSkill.Text = "Delete Skill"
        Me.btnDeleteSkill.UseVisualStyleBackColor = False
        '
        'btnUpdateSkill
        '
        Me.btnUpdateSkill.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnUpdateSkill.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnUpdateSkill.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdateSkill.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(175, Byte), Integer))
        Me.btnUpdateSkill.Location = New System.Drawing.Point(19, 408)
        Me.btnUpdateSkill.Name = "btnUpdateSkill"
        Me.btnUpdateSkill.Size = New System.Drawing.Size(324, 31)
        Me.btnUpdateSkill.TabIndex = 4
        Me.btnUpdateSkill.Text = "Update Skill"
        Me.btnUpdateSkill.UseVisualStyleBackColor = False
        '
        'btnAddSkill
        '
        Me.btnAddSkill.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.btnAddSkill.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.btnAddSkill.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAddSkill.ForeColor = System.Drawing.Color.White
        Me.btnAddSkill.Location = New System.Drawing.Point(18, 365)
        Me.btnAddSkill.Name = "btnAddSkill"
        Me.btnAddSkill.Size = New System.Drawing.Size(325, 37)
        Me.btnAddSkill.TabIndex = 3
        Me.btnAddSkill.Text = "Add Skill"
        Me.btnAddSkill.UseVisualStyleBackColor = False
        '
        'txtDescription
        '
        Me.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDescription.Location = New System.Drawing.Point(18, 272)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(325, 83)
        Me.txtDescription.TabIndex = 2
        '
        'cmbCategory
        '
        Me.cmbCategory.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbCategory.FormattingEnabled = True
        Me.cmbCategory.ItemHeight = 23
        Me.cmbCategory.Location = New System.Drawing.Point(17, 184)
        Me.cmbCategory.Name = "cmbCategory"
        Me.cmbCategory.Size = New System.Drawing.Size(326, 29)
        Me.cmbCategory.TabIndex = 1
        '
        'txtSkillName
        '
        Me.txtSkillName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSkillName.Location = New System.Drawing.Point(17, 99)
        Me.txtSkillName.Multiline = True
        Me.txtSkillName.Name = "txtSkillName"
        Me.txtSkillName.Size = New System.Drawing.Size(326, 29)
        Me.txtSkillName.TabIndex = 0
        '
        'tabFindStudents
        '
        Me.tabFindStudents.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.tabFindStudents.Controls.Add(Me.pnlStudentResults)
        Me.tabFindStudents.Controls.Add(Me.Panel1)
        Me.tabFindStudents.Location = New System.Drawing.Point(4, 24)
        Me.tabFindStudents.Name = "tabFindStudents"
        Me.tabFindStudents.Padding = New System.Windows.Forms.Padding(3)
        Me.tabFindStudents.Size = New System.Drawing.Size(981, 538)
        Me.tabFindStudents.TabIndex = 2
        Me.tabFindStudents.Text = "Find Students"
        '
        'dgvStudents
        '
        Me.dgvStudents.AllowUserToAddRows = False
        Me.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvStudents.BackgroundColor = System.Drawing.Color.White
        Me.dgvStudents.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvStudents.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(252, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvStudents.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvStudents.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column4, Me.Column5, Me.Column6})
        Me.dgvStudents.EnableHeadersVisualStyles = False
        Me.dgvStudents.GridColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.dgvStudents.Location = New System.Drawing.Point(25, 81)
        Me.dgvStudents.Name = "dgvStudents"
        Me.dgvStudents.ReadOnly = True
        Me.dgvStudents.RowHeadersVisible = False
        Me.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvStudents.Size = New System.Drawing.Size(379, 362)
        Me.dgvStudents.TabIndex = 4
        '
        'btnSendRequest
        '
        Me.btnSendRequest.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnSendRequest.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(191, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.btnSendRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSendRequest.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSendRequest.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(175, Byte), Integer))
        Me.btnSendRequest.Location = New System.Drawing.Point(19, 404)
        Me.btnSendRequest.Name = "btnSendRequest"
        Me.btnSendRequest.Size = New System.Drawing.Size(366, 39)
        Me.btnSendRequest.TabIndex = 3
        Me.btnSendRequest.Text = "Send Request"
        Me.btnSendRequest.UseVisualStyleBackColor = False
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearch.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.ForeColor = System.Drawing.Color.White
        Me.btnSearch.Location = New System.Drawing.Point(19, 341)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(368, 42)
        Me.btnSearch.TabIndex = 2
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'cmbSearchCategory
        '
        Me.cmbSearchCategory.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbSearchCategory.FormattingEnabled = True
        Me.cmbSearchCategory.ItemHeight = 25
        Me.cmbSearchCategory.Location = New System.Drawing.Point(19, 200)
        Me.cmbSearchCategory.Name = "cmbSearchCategory"
        Me.cmbSearchCategory.Size = New System.Drawing.Size(368, 31)
        Me.cmbSearchCategory.TabIndex = 1
        '
        'txtSearchSkill
        '
        Me.txtSearchSkill.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearchSkill.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchSkill.ForeColor = System.Drawing.Color.Gray
        Me.txtSearchSkill.Location = New System.Drawing.Point(19, 112)
        Me.txtSearchSkill.Multiline = True
        Me.txtSearchSkill.Name = "txtSearchSkill"
        Me.txtSearchSkill.Size = New System.Drawing.Size(368, 33)
        Me.txtSearchSkill.TabIndex = 0
        Me.txtSearchSkill.Text = "Enter student name..."
        '
        'tabRequests
        '
        Me.tabRequests.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.tabRequests.Controls.Add(Me.Panel2)
        Me.tabRequests.Location = New System.Drawing.Point(4, 24)
        Me.tabRequests.Name = "tabRequests"
        Me.tabRequests.Padding = New System.Windows.Forms.Padding(3)
        Me.tabRequests.Size = New System.Drawing.Size(981, 538)
        Me.tabRequests.TabIndex = 3
        Me.tabRequests.Text = "Requests"
        '
        'dgvRequests
        '
        Me.dgvRequests.AllowUserToAddRows = False
        Me.dgvRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRequests.BackgroundColor = System.Drawing.Color.White
        Me.dgvRequests.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvRequests.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(252, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvRequests.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvRequests.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column7, Me.Column8, Me.Column9, Me.Column10})
        Me.dgvRequests.EnableHeadersVisualStyles = False
        Me.dgvRequests.GridColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.dgvRequests.Location = New System.Drawing.Point(33, 79)
        Me.dgvRequests.Name = "dgvRequests"
        Me.dgvRequests.ReadOnly = True
        Me.dgvRequests.RowHeadersVisible = False
        Me.dgvRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRequests.Size = New System.Drawing.Size(815, 273)
        Me.dgvRequests.TabIndex = 3
        '
        'btnCancel
        '
        Me.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(203, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCancel.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.btnCancel.Location = New System.Drawing.Point(710, 373)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(138, 51)
        Me.btnCancel.TabIndex = 2
        Me.btnCancel.Text = "Cancel / Close"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'btnReject
        '
        Me.btnReject.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnReject.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(254, Byte), Integer), CType(CType(202, Byte), Integer), CType(CType(202, Byte), Integer))
        Me.btnReject.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReject.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReject.ForeColor = System.Drawing.Color.FromArgb(CType(CType(185, Byte), Integer), CType(CType(28, Byte), Integer), CType(CType(28, Byte), Integer))
        Me.btnReject.Location = New System.Drawing.Point(248, 373)
        Me.btnReject.Name = "btnReject"
        Me.btnReject.Size = New System.Drawing.Size(184, 51)
        Me.btnReject.TabIndex = 1
        Me.btnReject.Text = "Decline Request"
        Me.btnReject.UseVisualStyleBackColor = False
        '
        'btnAccept
        '
        Me.btnAccept.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.btnAccept.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.btnAccept.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAccept.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAccept.ForeColor = System.Drawing.Color.White
        Me.btnAccept.Location = New System.Drawing.Point(33, 373)
        Me.btnAccept.Name = "btnAccept"
        Me.btnAccept.Size = New System.Drawing.Size(187, 51)
        Me.btnAccept.TabIndex = 0
        Me.btnAccept.Text = "Accept Request"
        Me.btnAccept.UseVisualStyleBackColor = False
        '
        'tabProfile
        '
        Me.tabProfile.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.tabProfile.Controls.Add(Me.pnlProfileCard)
        Me.tabProfile.Location = New System.Drawing.Point(4, 24)
        Me.tabProfile.Name = "tabProfile"
        Me.tabProfile.Padding = New System.Windows.Forms.Padding(3)
        Me.tabProfile.Size = New System.Drawing.Size(981, 538)
        Me.tabProfile.TabIndex = 4
        Me.tabProfile.Text = "Profile"
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(637, 406)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(118, 50)
        Me.btnSave.TabIndex = 5
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'btnEdit
        '
        Me.btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(203, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEdit.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.btnEdit.Location = New System.Drawing.Point(489, 406)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(118, 50)
        Me.btnEdit.TabIndex = 4
        Me.btnEdit.Text = "Edit"
        Me.btnEdit.UseVisualStyleBackColor = True
        '
        'cmbProgramme
        '
        Me.cmbProgramme.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable
        Me.cmbProgramme.FormattingEnabled = True
        Me.cmbProgramme.ItemHeight = 25
        Me.cmbProgramme.Location = New System.Drawing.Point(363, 337)
        Me.cmbProgramme.Name = "cmbProgramme"
        Me.cmbProgramme.Size = New System.Drawing.Size(392, 31)
        Me.cmbProgramme.TabIndex = 3
        '
        'txtStudentID
        '
        Me.txtStudentID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStudentID.Location = New System.Drawing.Point(363, 181)
        Me.txtStudentID.Multiline = True
        Me.txtStudentID.Name = "txtStudentID"
        Me.txtStudentID.Size = New System.Drawing.Size(392, 33)
        Me.txtStudentID.TabIndex = 2
        '
        'txtEmail
        '
        Me.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmail.Location = New System.Drawing.Point(363, 257)
        Me.txtEmail.Multiline = True
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(392, 33)
        Me.txtEmail.TabIndex = 1
        '
        'txtName
        '
        Me.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtName.Location = New System.Drawing.Point(363, 107)
        Me.txtName.Multiline = True
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(392, 31)
        Me.txtName.TabIndex = 0
        '
        'lblRequestCount
        '
        Me.lblRequestCount.AutoSize = True
        Me.lblRequestCount.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRequestCount.ForeColor = System.Drawing.Color.Gray
        Me.lblRequestCount.Location = New System.Drawing.Point(4, 67)
        Me.lblRequestCount.Name = "lblRequestCount"
        Me.lblRequestCount.Size = New System.Drawing.Size(0, 15)
        Me.lblRequestCount.TabIndex = 6
        '
        'lblSkillCount
        '
        Me.lblSkillCount.AutoSize = True
        Me.lblSkillCount.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSkillCount.ForeColor = System.Drawing.Color.Gray
        Me.lblSkillCount.Location = New System.Drawing.Point(25, 67)
        Me.lblSkillCount.Name = "lblSkillCount"
        Me.lblSkillCount.Size = New System.Drawing.Size(0, 15)
        Me.lblSkillCount.TabIndex = 7
        '
        'pnlSkillForm
        '
        Me.pnlSkillForm.BackColor = System.Drawing.Color.White
        Me.pnlSkillForm.Controls.Add(Me.Label9)
        Me.pnlSkillForm.Controls.Add(Me.Label8)
        Me.pnlSkillForm.Controls.Add(Me.Label7)
        Me.pnlSkillForm.Controls.Add(Me.btnDeleteSkill)
        Me.pnlSkillForm.Controls.Add(Me.Label6)
        Me.pnlSkillForm.Controls.Add(Me.btnUpdateSkill)
        Me.pnlSkillForm.Controls.Add(Me.Label5)
        Me.pnlSkillForm.Controls.Add(Me.btnAddSkill)
        Me.pnlSkillForm.Controls.Add(Me.txtSkillName)
        Me.pnlSkillForm.Controls.Add(Me.txtDescription)
        Me.pnlSkillForm.Controls.Add(Me.cmbCategory)
        Me.pnlSkillForm.Location = New System.Drawing.Point(19, 18)
        Me.pnlSkillForm.Name = "pnlSkillForm"
        Me.pnlSkillForm.Size = New System.Drawing.Size(362, 496)
        Me.pnlSkillForm.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(13, 14)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(111, 25)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "Skill Details"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(13, 75)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(86, 21)
        Me.Label6.TabIndex = 1
        Me.Label6.Text = "Skill Name"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(13, 160)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(133, 21)
        Me.Label7.TabIndex = 2
        Me.Label7.Text = "Proficiency Level"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(14, 248)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(94, 21)
        Me.Label8.TabIndex = 3
        Me.Label8.Text = "Description"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Gray
        Me.Label9.Location = New System.Drawing.Point(16, 39)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(143, 15)
        Me.Label9.TabIndex = 8
        Me.Label9.Text = "Add or edit your expertise"
        '
        'pnlSkillLists
        '
        Me.pnlSkillLists.BackColor = System.Drawing.Color.White
        Me.pnlSkillLists.Controls.Add(Me.lblSkillCountFooter)
        Me.pnlSkillLists.Controls.Add(Me.Label11)
        Me.pnlSkillLists.Controls.Add(Me.Label10)
        Me.pnlSkillLists.Controls.Add(Me.dgvMySkills)
        Me.pnlSkillLists.Location = New System.Drawing.Point(402, 18)
        Me.pnlSkillLists.Name = "pnlSkillLists"
        Me.pnlSkillLists.Size = New System.Drawing.Size(552, 495)
        Me.pnlSkillLists.TabIndex = 8
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(10, 14)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(183, 25)
        Me.Label10.TabIndex = 9
        Me.Label10.Text = "My Registered Skills"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Gray
        Me.Label11.Location = New System.Drawing.Point(12, 39)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(154, 15)
        Me.Label11.TabIndex = 9
        Me.Label11.Text = "Currently sharing with peers"
        '
        'Column1
        '
        Me.Column1.HeaderText = "Skill Name"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        '
        'Column2
        '
        Me.Column2.HeaderText = "Level"
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        '
        'Column3
        '
        Me.Column3.HeaderText = "Status"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'lblSkillCountFooter
        '
        Me.lblSkillCountFooter.AutoSize = True
        Me.lblSkillCountFooter.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSkillCountFooter.ForeColor = System.Drawing.Color.Gray
        Me.lblSkillCountFooter.Location = New System.Drawing.Point(12, 463)
        Me.lblSkillCountFooter.Name = "lblSkillCountFooter"
        Me.lblSkillCountFooter.Size = New System.Drawing.Size(36, 15)
        Me.lblSkillCountFooter.TabIndex = 10
        Me.lblSkillCountFooter.Text = "Total:"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.cmbSkilllevel)
        Me.Panel1.Controls.Add(Me.Label16)
        Me.Panel1.Controls.Add(Me.Label15)
        Me.Panel1.Controls.Add(Me.Label14)
        Me.Panel1.Controls.Add(Me.Label13)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Controls.Add(Me.txtSearchSkill)
        Me.Panel1.Controls.Add(Me.cmbSearchCategory)
        Me.Panel1.Controls.Add(Me.btnSendRequest)
        Me.Panel1.Controls.Add(Me.btnSearch)
        Me.Panel1.Location = New System.Drawing.Point(21, 23)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(410, 483)
        Me.Panel1.TabIndex = 5
        '
        'pnlStudentResults
        '
        Me.pnlStudentResults.BackColor = System.Drawing.Color.White
        Me.pnlStudentResults.Controls.Add(Me.Label18)
        Me.pnlStudentResults.Controls.Add(Me.Label17)
        Me.pnlStudentResults.Controls.Add(Me.dgvStudents)
        Me.pnlStudentResults.Location = New System.Drawing.Point(464, 23)
        Me.pnlStudentResults.Name = "pnlStudentResults"
        Me.pnlStudentResults.Size = New System.Drawing.Size(419, 483)
        Me.pnlStudentResults.TabIndex = 6
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(37, 19)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(170, 25)
        Me.Label12.TabIndex = 4
        Me.Label12.Text = "Find Peer Students"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.Gray
        Me.Label13.Location = New System.Drawing.Point(16, 44)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(223, 15)
        Me.Label13.TabIndex = 9
        Me.Label13.Text = "Search and connect with exchange peers"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(15, 88)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(121, 21)
        Me.Label14.TabIndex = 10
        Me.Label14.Text = "Search Student"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(15, 176)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(102, 21)
        Me.Label15.TabIndex = 11
        Me.Label15.Text = "Filter by Skill"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(15, 263)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(81, 21)
        Me.Label16.TabIndex = 12
        Me.Label16.Text = "Skill Level"
        '
        'cmbSkilllevel
        '
        Me.cmbSkilllevel.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbSkilllevel.FormattingEnabled = True
        Me.cmbSkilllevel.ItemHeight = 25
        Me.cmbSkilllevel.Location = New System.Drawing.Point(19, 287)
        Me.cmbSkilllevel.Name = "cmbSkilllevel"
        Me.cmbSkilllevel.Size = New System.Drawing.Size(368, 31)
        Me.cmbSkilllevel.TabIndex = 13
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(20, 19)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(173, 25)
        Me.Label17.TabIndex = 14
        Me.Label17.Text = "Matching Students"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.Color.Gray
        Me.Label18.Location = New System.Drawing.Point(22, 44)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(129, 15)
        Me.Label18.TabIndex = 14
        Me.Label18.Text = "Available student peers"
        '
        'Column4
        '
        Me.Column4.HeaderText = "Name"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        '
        'Column5
        '
        Me.Column5.HeaderText = "Skill"
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        '
        'Column6
        '
        Me.Column6.HeaderText = "Level"
        Me.Column6.Name = "Column6"
        Me.Column6.ReadOnly = True
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.Controls.Add(Me.Label20)
        Me.Panel2.Controls.Add(Me.Label19)
        Me.Panel2.Controls.Add(Me.dgvRequests)
        Me.Panel2.Controls.Add(Me.btnAccept)
        Me.Panel2.Controls.Add(Me.btnCancel)
        Me.Panel2.Controls.Add(Me.btnReject)
        Me.Panel2.Location = New System.Drawing.Point(42, 33)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(885, 467)
        Me.Panel2.TabIndex = 5
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(28, 22)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(167, 25)
        Me.Label19.TabIndex = 5
        Me.Label19.Text = "Exchange Request"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.ForeColor = System.Drawing.Color.Gray
        Me.Label20.Location = New System.Drawing.Point(30, 47)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(293, 15)
        Me.Label20.TabIndex = 10
        Me.Label20.Text = "Manage incoming and outgoing peer tutoring request"
        '
        'Column7
        '
        Me.Column7.HeaderText = "Student name"
        Me.Column7.Name = "Column7"
        Me.Column7.ReadOnly = True
        '
        'Column8
        '
        Me.Column8.HeaderText = "Skill Request"
        Me.Column8.Name = "Column8"
        Me.Column8.ReadOnly = True
        '
        'Column9
        '
        Me.Column9.HeaderText = "Requested Date"
        Me.Column9.Name = "Column9"
        Me.Column9.ReadOnly = True
        '
        'Column10
        '
        Me.Column10.HeaderText = "Status"
        Me.Column10.Name = "Column10"
        Me.Column10.ReadOnly = True
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Segoe UI Semibold", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.Location = New System.Drawing.Point(35, 16)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(139, 25)
        Me.Label21.TabIndex = 6
        Me.Label21.Text = "Student Profile"
        '
        'pnlProfileCard
        '
        Me.pnlProfileCard.BackColor = System.Drawing.Color.White
        Me.pnlProfileCard.Controls.Add(Me.Label26)
        Me.pnlProfileCard.Controls.Add(Me.Label25)
        Me.pnlProfileCard.Controls.Add(Me.Label24)
        Me.pnlProfileCard.Controls.Add(Me.Label23)
        Me.pnlProfileCard.Controls.Add(Me.Label22)
        Me.pnlProfileCard.Controls.Add(Me.Label21)
        Me.pnlProfileCard.Controls.Add(Me.txtName)
        Me.pnlProfileCard.Controls.Add(Me.btnSave)
        Me.pnlProfileCard.Controls.Add(Me.txtEmail)
        Me.pnlProfileCard.Controls.Add(Me.btnEdit)
        Me.pnlProfileCard.Controls.Add(Me.txtStudentID)
        Me.pnlProfileCard.Controls.Add(Me.cmbProgramme)
        Me.pnlProfileCard.Location = New System.Drawing.Point(86, 22)
        Me.pnlProfileCard.Name = "pnlProfileCard"
        Me.pnlProfileCard.Size = New System.Drawing.Size(802, 480)
        Me.pnlProfileCard.TabIndex = 8
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.ForeColor = System.Drawing.Color.Gray
        Me.Label22.Location = New System.Drawing.Point(37, 52)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(317, 15)
        Me.Label22.TabIndex = 10
        Me.Label22.Text = "Manage your personal information and student credentials"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(359, 83)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(82, 21)
        Me.Label23.TabIndex = 11
        Me.Label23.Text = "Full Name"
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.Location = New System.Drawing.Point(359, 157)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(112, 21)
        Me.Label24.TabIndex = 12
        Me.Label24.Text = "Email Address"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(359, 233)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(88, 21)
        Me.Label25.TabIndex = 13
        Me.Label25.Text = "Student ID"
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.Location = New System.Drawing.Point(359, 313)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(99, 21)
        Me.Label26.TabIndex = 14
        Me.Label26.Text = "Major / Year"
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(989, 566)
        Me.Controls.Add(Me.tabMain)
        Me.Name = "frmMain"
        Me.Text = "frmMain"
        Me.tabMain.ResumeLayout(False)
        Me.tabDashboard.ResumeLayout(False)
        Me.tabDashboard.PerformLayout()
        Me.pnlRecentActivity.ResumeLayout(False)
        Me.pnlRecentActivity.PerformLayout()
        Me.pnlTotalSkills.ResumeLayout(False)
        Me.pnlTotalSkills.PerformLayout()
        Me.pnlTotalRequests.ResumeLayout(False)
        Me.pnlTotalRequests.PerformLayout()
        Me.pnlBanner.ResumeLayout(False)
        Me.pnlBanner.PerformLayout()
        Me.tabMySkills.ResumeLayout(False)
        CType(Me.dgvMySkills, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabFindStudents.ResumeLayout(False)
        CType(Me.dgvStudents, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabRequests.ResumeLayout(False)
        CType(Me.dgvRequests, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabProfile.ResumeLayout(False)
        Me.pnlSkillForm.ResumeLayout(False)
        Me.pnlSkillForm.PerformLayout()
        Me.pnlSkillLists.ResumeLayout(False)
        Me.pnlSkillLists.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.pnlStudentResults.ResumeLayout(False)
        Me.pnlStudentResults.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.pnlProfileCard.ResumeLayout(False)
        Me.pnlProfileCard.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents tabMain As TabControl
    Friend WithEvents tabDashboard As TabPage
    Friend WithEvents tabMySkills As TabPage
    Friend WithEvents lblRecentActivity As Label
    Friend WithEvents lblTotalRequests As Label
    Friend WithEvents lblTotalSkills As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents tabFindStudents As TabPage
    Friend WithEvents tabRequests As TabPage
    Friend WithEvents tabProfile As TabPage
    Friend WithEvents dgvMySkills As DataGridView
    Friend WithEvents btnDeleteSkill As Button
    Friend WithEvents btnUpdateSkill As Button
    Friend WithEvents btnAddSkill As Button
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents cmbCategory As ComboBox
    Friend WithEvents txtSkillName As TextBox
    Friend WithEvents dgvStudents As DataGridView
    Friend WithEvents btnSendRequest As Button
    Friend WithEvents btnSearch As Button
    Friend WithEvents cmbSearchCategory As ComboBox
    Friend WithEvents txtSearchSkill As TextBox
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnReject As Button
    Friend WithEvents btnAccept As Button
    Friend WithEvents dgvRequests As DataGridView
    Friend WithEvents btnSave As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents cmbProgramme As ComboBox
    Friend WithEvents txtStudentID As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtName As TextBox
    Friend WithEvents pnlBanner As Panel
    Friend WithEvents lblGreeting As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents pnlTotalSkills As Panel
    Friend WithEvents pnlTotalRequests As Panel
    Friend WithEvents pnlRecentActivity As Panel
    Friend WithEvents lblActive As Label
    Friend WithEvents lvRecentActivity As ListView
    Friend WithEvents lblApproved As Label
    Friend WithEvents lblPending As Label
    Friend WithEvents lblRequestCount As Label
    Friend WithEvents lblSkillCount As Label
    Friend WithEvents pnlSkillForm As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents pnlSkillLists As Panel
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents lblSkillCountFooter As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents pnlStudentResults As Panel
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents cmbSkilllevel As ComboBox
    Friend WithEvents Label16 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label20 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Column7 As DataGridViewTextBoxColumn
    Friend WithEvents Column8 As DataGridViewTextBoxColumn
    Friend WithEvents Column9 As DataGridViewTextBoxColumn
    Friend WithEvents Column10 As DataGridViewTextBoxColumn
    Friend WithEvents pnlProfileCard As Panel
    Friend WithEvents Label22 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents Label25 As Label
End Class
