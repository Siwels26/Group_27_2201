<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSplash
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        lblTitle = New Label()
        lblSubtitle = New Label()
        picLogo = New PictureBox()
        progressLoading = New ProgressBar()
        lblStatus = New Label()
        tmrSplash = New Timer(components)
        pnlTopAccent = New Panel()
        pnlBottomAccent = New Panel()
        picSpinner = New PictureBox()
        lblCheck = New Label()
        lblWelcome = New Label()
        lblVersion = New Label()
        lblCopyright = New Label()
        tmrAnimation = New Timer(components)
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        CType(picSpinner, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.Font = New Font("Kristen ITC", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.DarkSlateBlue
        lblTitle.Location = New Point(130, 11)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(433, 45)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Kids Weekly Schedule Planner"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.Font = New Font("Segoe UI", 10.0F)
        lblSubtitle.ForeColor = Color.DimGray
        lblSubtitle.Location = New Point(184, 112)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(323, 30)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "Organizing little schedules, creating happier days."
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' picLogo
        ' 
        picLogo.Image = My.Resources.Resources.Kids_Weekly_Schedule_Planner
        picLogo.Location = New Point(280, 59)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(100, 50)
        picLogo.SizeMode = PictureBoxSizeMode.Zoom
        picLogo.TabIndex = 2
        picLogo.TabStop = False
        ' 
        ' progressLoading
        ' 
        progressLoading.Location = New Point(280, 318)
        progressLoading.MarqueeAnimationSpeed = 30
        progressLoading.Name = "progressLoading"
        progressLoading.Size = New Size(100, 23)
        progressLoading.Style = ProgressBarStyle.Marquee
        progressLoading.TabIndex = 3
        ' 
        ' lblStatus
        ' 
        lblStatus.ForeColor = Color.DimGray
        lblStatus.Location = New Point(240, 256)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(179, 26)
        lblStatus.TabIndex = 4
        lblStatus.Text = "Checking database connection..."
        lblStatus.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' tmrSplash
        ' 
        tmrSplash.Interval = 1000
        ' 
        ' pnlTopAccent
        ' 
        pnlTopAccent.BackColor = Color.DarkSlateBlue
        pnlTopAccent.Dock = DockStyle.Top
        pnlTopAccent.Location = New Point(0, 0)
        pnlTopAccent.Name = "pnlTopAccent"
        pnlTopAccent.Size = New Size(734, 8)
        pnlTopAccent.TabIndex = 5
        ' 
        ' pnlBottomAccent
        ' 
        pnlBottomAccent.BackColor = Color.MediumTurquoise
        pnlBottomAccent.Dock = DockStyle.Bottom
        pnlBottomAccent.Location = New Point(0, 453)
        pnlBottomAccent.Name = "pnlBottomAccent"
        pnlBottomAccent.Size = New Size(734, 8)
        pnlBottomAccent.TabIndex = 6
        ' 
        ' picSpinner
        ' 
        picSpinner.BackColor = Color.White
        picSpinner.Location = New Point(222, 160)
        picSpinner.Name = "picSpinner"
        picSpinner.Size = New Size(70, 70)
        picSpinner.SizeMode = PictureBoxSizeMode.CenterImage
        picSpinner.TabIndex = 7
        picSpinner.TabStop = False
        ' 
        ' lblCheck
        ' 
        lblCheck.Font = New Font("Segoe UI", 42.0F)
        lblCheck.ForeColor = Color.ForestGreen
        lblCheck.Location = New Point(339, 160)
        lblCheck.Name = "lblCheck"
        lblCheck.Size = New Size(80, 80)
        lblCheck.TabIndex = 8
        lblCheck.Text = "✓"
        lblCheck.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Segoe UI", 12.0F)
        lblWelcome.ForeColor = Color.ForestGreen
        lblWelcome.Location = New Point(199, 364)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(308, 21)
        lblWelcome.TabIndex = 9
        lblWelcome.Text = vbTab & "Welcome to Kids Weekly Schedule Planner!"
        lblWelcome.TextAlign = ContentAlignment.MiddleCenter
        lblWelcome.Visible = False
        ' 
        ' lblVersion
        ' 
        lblVersion.AutoSize = True
        lblVersion.Font = New Font("Segoe UI", 8.0F)
        lblVersion.ForeColor = Color.Gray
        lblVersion.Location = New Point(10, 427)
        lblVersion.Name = "lblVersion"
        lblVersion.Size = New Size(72, 13)
        lblVersion.TabIndex = 10
        lblVersion.Text = "Version 1.0.0"
        ' 
        ' lblCopyright
        ' 
        lblCopyright.AutoSize = True
        lblCopyright.Font = New Font("Segoe UI", 8.0F)
        lblCopyright.ForeColor = Color.Gray
        lblCopyright.Location = New Point(517, 427)
        lblCopyright.Name = "lblCopyright"
        lblCopyright.Size = New Size(200, 13)
        lblCopyright.TabIndex = 11
        lblCopyright.Text = "© 2026 Kids Weekly Schedule Planner"
        ' 
        ' tmrAnimation
        ' 
        tmrAnimation.Interval = 60
        ' 
        ' frmSplash
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(734, 461)
        ControlBox = False
        Controls.Add(lblCopyright)
        Controls.Add(lblVersion)
        Controls.Add(lblWelcome)
        Controls.Add(lblCheck)
        Controls.Add(picSpinner)
        Controls.Add(pnlBottomAccent)
        Controls.Add(pnlTopAccent)
        Controls.Add(lblStatus)
        Controls.Add(progressLoading)
        Controls.Add(picLogo)
        Controls.Add(lblSubtitle)
        Controls.Add(lblTitle)
        Font = New Font("Segoe UI", 9.0F)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmSplash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Kids Weekly Schedule Planner"
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        CType(picSpinner, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents progressLoading As ProgressBar
    Friend WithEvents lblStatus As Label
    Friend WithEvents tmrSplash As Timer
    Friend WithEvents pnlTopAccent As Panel
    Friend WithEvents pnlBottomAccent As Panel
    Friend WithEvents picSpinner As PictureBox
    Friend WithEvents lblCheck As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblVersion As Label
    Friend WithEvents lblCopyright As Label
    Friend WithEvents tmrAnimation As Timer

End Class
