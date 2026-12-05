Imports System.Security.Cryptography
Imports System.Text
Imports MySql.Data.MySqlClient
Imports dotenv.net




Public Class frmLogin

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnLogin
        lb1Error.Visible = False
    End Sub




    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub




    Private Async Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        lb1Error.Visible = False


        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text


        If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
            ShowError("Please enter both your ID/Registration Number and password.")
            Return
        End If




        btnLogin.Enabled = False
        btnLogin.Text = "Signing in..."



        Try
            dotenv.net.DotEnv.Load()
            Dim connStr As String = $"Server={Environment.GetEnvironmentVariable("DB_HOST")};" &
                                    $"Port={Environment.GetEnvironmentVariable("DB_PORT")};" &
                                    $"Database={Environment.GetEnvironmentVariable("DB_NAME")};" &
                                    $"Uid={Environment.GetEnvironmentVariable("DB_USER")};" &
                                    $"Pwd={Environment.GetEnvironmentVariable("DB_PASS")};"

            Dim hashedInput As String = ComputeSha256Hash(password)

            Using conn As New MySqlConnection(connStr)
                Await conn.OpenAsync()


                Dim sql As String = "SELECT user_id, full_name, role FROM users WHERE username = @username AND password_hash = @password LIMIT 1"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@username", username)
                    cmd.Parameters.AddWithValue("@password", hashedInput)



                    Using reader = Await cmd.ExecuteReaderAsync()
                        If Await reader.ReadAsync() Then
                            Dim fullName As String = reader("full_name").ToString()
                            Dim role As String = reader("role").ToString()

                            MessageBox.Show($"Welcome, {fullName}! ({role})", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            ' Next step: open frmDashboard here!
                        Else
                            ShowError("Invalid ID/Registration Number or password.")
                        End If


                    End Using
                End Using
            End Using



        Catch ex As Exception
            ShowError("Login error: " & ex.Message)
        Finally
            btnLogin.Enabled = True
            btnLogin.Text = "Sign In"
        End Try
    End Sub





    Private Function ComputeSha256Hash(rawData As String) As String
        Using sha256Hash As SHA256 = SHA256.Create()
            Dim bytes As Byte() = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData))
            Dim builder As New StringBuilder()
            For Each b As Byte In bytes
                builder.Append(b.ToString("x2"))
            Next
            Return builder.ToString()
        End Using
    End Function




    Private Sub ShowError(message As String)
        lb1Error.Text = message
        lb1Error.Visible = True
    End Sub




    Private Sub frmLogin_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.Exit()
    End Sub

End Class


