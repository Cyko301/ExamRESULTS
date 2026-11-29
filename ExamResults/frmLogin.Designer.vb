<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLogin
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
        pn1Header = New Panel()
        lb1HeaderTitle = New Label()
        lb1Username = New Label()
        txtUsername = New TextBox()
        lb1Password = New Label()
        txtPassword = New TextBox()
        chkShowPassword = New CheckBox()
        btnLogin = New Button()
        lb1Error = New Label()
        pn1Header.SuspendLayout()
        SuspendLayout()
        ' 
        ' pn1Header
        ' 
        pn1Header.BackColor = Color.FromArgb(CByte(27), CByte(54), CByte(93))
        pn1Header.Controls.Add(lb1HeaderTitle)
        pn1Header.Dock = DockStyle.Top
        pn1Header.Location = New Point(0, 0)
        pn1Header.Name = "pn1Header"
        pn1Header.Size = New Size(800, 80)
        pn1Header.TabIndex = 0
        ' 
        ' lb1HeaderTitle
        ' 
        lb1HeaderTitle.AutoSize = True
        lb1HeaderTitle.Font = New Font("Segoe UI", 18F)
        lb1HeaderTitle.ForeColor = Color.White
        lb1HeaderTitle.Location = New Point(23, 18)
        lb1HeaderTitle.Name = "lb1HeaderTitle"
        lb1HeaderTitle.Size = New Size(317, 48)
        lb1HeaderTitle.TabIndex = 1
        lb1HeaderTitle.Text = "ExamResults Portal"
        ' 
        ' lb1Username
        ' 
        lb1Username.AutoSize = True
        lb1Username.Location = New Point(12, 83)
        lb1Username.Name = "lb1Username"
        lb1Username.Size = New Size(252, 25)
        lb1Username.TabIndex = 1
        lb1Username.Text = "Staff ID / Registration Number"
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Segoe UI", 11F)
        txtUsername.Location = New Point(270, 83)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(320, 37)
        txtUsername.TabIndex = 2
        ' 
        ' lb1Password
        ' 
        lb1Password.AutoSize = True
        lb1Password.Location = New Point(33, 136)
        lb1Password.Name = "lb1Password"
        lb1Password.Size = New Size(87, 25)
        lb1Password.TabIndex = 3
        lb1Password.Text = "Password"
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Segoe UI", 11F)
        txtPassword.Location = New Point(270, 124)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(320, 37)
        txtPassword.TabIndex = 4
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' chkShowPassword
        ' 
        chkShowPassword.AutoSize = True
        chkShowPassword.Location = New Point(270, 178)
        chkShowPassword.Name = "chkShowPassword"
        chkShowPassword.Size = New Size(157, 29)
        chkShowPassword.TabIndex = 5
        chkShowPassword.Text = "ShowPassword"
        chkShowPassword.UseVisualStyleBackColor = True
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(27), CByte(54), CByte(93))
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(297, 377)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(320, 40)
        btnLogin.TabIndex = 6
        btnLogin.Text = "Sign In"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' lb1Error
        ' 
        lb1Error.AutoSize = True
        lb1Error.ForeColor = Color.Firebrick
        lb1Error.Location = New Point(672, 385)
        lb1Error.Name = "lb1Error"
        lb1Error.Size = New Size(31, 25)
        lb1Error.TabIndex = 7
        lb1Error.Text = """ """
        lb1Error.Visible = False
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(249))
        ClientSize = New Size(800, 552)
        Controls.Add(lb1Error)
        Controls.Add(btnLogin)
        Controls.Add(chkShowPassword)
        Controls.Add(txtPassword)
        Controls.Add(lb1Password)
        Controls.Add(txtUsername)
        Controls.Add(lb1Username)
        Controls.Add(pn1Header)
        Name = "frmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ExamResults - Sign In"
        pn1Header.ResumeLayout(False)
        pn1Header.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pn1Header As Panel
    Friend WithEvents lb1HeaderTitle As Label
    Friend WithEvents lb1Username As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lb1Password As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents chkShowPassword As CheckBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents lb1Error As Label
End Class
