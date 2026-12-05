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
        pn1TopAccent = New FlowLayoutPanel()
        pn1BottomAccent = New Panel()
        lb1Title = New Label()
        lb1Subtitle = New Label()
        lb1Status = New Label()
        lb1Dots = New Label()
        lb1Check = New Label()
        lb1Welcome = New Label()
        lb1Version = New Label()
        lb1Copyright = New Label()
        picSpinner = New PictureBox()
        tmrAnimation = New Timer(components)
        CType(picSpinner, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pn1TopAccent
        ' 
        pn1TopAccent.BackColor = Color.FromArgb(CByte(27), CByte(54), CByte(93))
        pn1TopAccent.Dock = DockStyle.Top
        pn1TopAccent.Location = New Point(0, 0)
        pn1TopAccent.Name = "pn1TopAccent"
        pn1TopAccent.Size = New Size(904, 8)
        pn1TopAccent.TabIndex = 0
        ' 
        ' pn1BottomAccent
        ' 
        pn1BottomAccent.BackColor = Color.FromArgb(CByte(27), CByte(54), CByte(93))
        pn1BottomAccent.Dock = DockStyle.Bottom
        pn1BottomAccent.Location = New Point(0, 767)
        pn1BottomAccent.Name = "pn1BottomAccent"
        pn1BottomAccent.Size = New Size(904, 6)
        pn1BottomAccent.TabIndex = 1
        ' 
        ' lb1Title
        ' 
        lb1Title.AutoSize = True
        lb1Title.Font = New Font("Segoe UI", 36.0F)
        lb1Title.ForeColor = Color.FromArgb(CByte(27), CByte(54), CByte(93))
        lb1Title.Location = New Point(36, 11)
        lb1Title.Name = "lb1Title"
        lb1Title.Size = New Size(431, 96)
        lb1Title.TabIndex = 2
        lb1Title.Text = "ExamResults"
        ' 
        ' lb1Subtitle
        ' 
        lb1Subtitle.AutoSize = True
        lb1Subtitle.Font = New Font("Segoe UI", 12.0F)
        lb1Subtitle.Location = New Point(58, 107)
        lb1Subtitle.Name = "lb1Subtitle"
        lb1Subtitle.Size = New Size(383, 32)
        lb1Subtitle.TabIndex = 3
        lb1Subtitle.Text = "AcademicRecords & Transcript Portal"
        ' 
        ' lb1Status
        ' 
        lb1Status.AutoSize = True
        lb1Status.Location = New Point(58, 166)
        lb1Status.Name = "lb1Status"
        lb1Status.Size = New Size(203, 25)
        lb1Status.TabIndex = 4
        lb1Status.Text = "Connecting to Database"
        ' 
        ' lb1Dots
        ' 
        lb1Dots.AutoSize = True
        lb1Dots.Location = New Point(293, 139)
        lb1Dots.Name = "lb1Dots"
        lb1Dots.Size = New Size(12, 25)
        lb1Dots.TabIndex = 5
        lb1Dots.Text = vbCrLf
        ' 
        ' lb1Check
        ' 
        lb1Check.AutoSize = True
        lb1Check.Font = New Font("Segoe UI", 24.0F)
        lb1Check.ForeColor = Color.ForestGreen
        lb1Check.Location = New Point(83, 223)
        lb1Check.Name = "lb1Check"
        lb1Check.Size = New Size(64, 65)
        lb1Check.TabIndex = 6
        lb1Check.Text = "✓"
        lb1Check.Visible = False
        ' 
        ' lb1Welcome
        ' 
        lb1Welcome.AutoSize = True
        lb1Welcome.Location = New Point(58, 335)
        lb1Welcome.Name = "lb1Welcome"
        lb1Welcome.Size = New Size(249, 25)
        lb1Welcome.TabIndex = 7
        lb1Welcome.Text = "Connected! Loading Portal......."
        lb1Welcome.Visible = False
        ' 
        ' lb1Version
        ' 
        lb1Version.AutoSize = True
        lb1Version.Location = New Point(36, 559)
        lb1Version.Name = "lb1Version"
        lb1Version.Size = New Size(113, 25)
        lb1Version.TabIndex = 8
        lb1Version.Text = "Version 1.0.0"
        ' 
        ' lb1Copyright
        ' 
        lb1Copyright.AutoSize = True
        lb1Copyright.Location = New Point(36, 593)
        lb1Copyright.Name = "lb1Copyright"
        lb1Copyright.Size = New Size(237, 25)
        lb1Copyright.TabIndex = 9
        lb1Copyright.Text = "© 2026 ExamResults System"
        ' 
        ' picSpinner
        ' 
        picSpinner.Location = New Point(227, 240)
        picSpinner.Name = "picSpinner"
        picSpinner.Size = New Size(48, 48)
        picSpinner.TabIndex = 10
        picSpinner.TabStop = False
        ' 
        ' tmrAnimation
        ' 
        tmrAnimation.Interval = 60
        ' 
        ' frmSplash
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ButtonFace
        ClientSize = New Size(904, 773)
        Controls.Add(picSpinner)
        Controls.Add(lb1Copyright)
        Controls.Add(lb1Version)
        Controls.Add(lb1Welcome)
        Controls.Add(lb1Check)
        Controls.Add(lb1Dots)
        Controls.Add(lb1Status)
        Controls.Add(lb1Subtitle)
        Controls.Add(lb1Title)
        Controls.Add(pn1BottomAccent)
        Controls.Add(pn1TopAccent)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmSplash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form1"
        CType(picSpinner, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pn1TopAccent As FlowLayoutPanel
    Friend WithEvents pn1BottomAccent As Panel
    Friend WithEvents lb1Title As Label
    Friend WithEvents lb1Subtitle As Label
    Friend WithEvents lb1Status As Label
    Friend WithEvents lb1Dots As Label
    Friend WithEvents lb1Check As Label
    Friend WithEvents lb1Welcome As Label
    Friend WithEvents lb1Version As Label
    Friend WithEvents lb1Copyright As Label
    Friend WithEvents picSpinner As PictureBox
    Friend WithEvents tmrAnimation As Timer

End Class
