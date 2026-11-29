Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Threading.Tasks
Imports MySql.Data.MySqlClient
Imports dotenv.net
Imports Org.BouncyCastle.Crypto.Modes

Public Class frmSplash
    Private dots As Integer = 0
    Private spinnerAngle As Single = 0F

    Private Sub frmSplash_load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.KeyPreview = True
        tmrAnimation.Start()
    End Sub

    Private Async Sub frmSplash_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Await TestDatabaseConnectionAsync()
    End Sub

    Private Sub tmrAnimation_Tick(sender As Object, e As EventArgs) Handles tmrAnimation.Tick
        dots = (dots + 1) Mod 4
        lb1Dots.Text = New String("."c, dots)

        spinnerAngle = (spinnerAngle + 15.0F) Mod 360.0F
        picSpinner.Invalidate()
    End Sub

    Private Sub picSpinner_Paint(sender As Object, e As PaintEventArgs) Handles picSpinner.Paint
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(6, 6, picSpinner.Width - 12, picSpinner.Height - 12)


        Using bgPen As New Pen(Color.FromArgb(220, 225, 235), 4.0F)
            e.Graphics.DrawEllipse(bgPen, rect)
        End Using


        Using activePen As New Pen(Color.FromArgb(27, 54, 93), 4.0F)
            activePen.StartCap = LineCap.Round
            activePen.EndCap = LineCap.Round
            e.Graphics.DrawArc(activePen, rect, spinnerAngle, 110.0F)

        End Using

    End Sub


    Private Async Function TestDatabaseConnectionAsync() As Task
        Try
            dotenv.net.DotEnv.Load()
            Dim host As String = Environment.GetEnvironmentVariable("DB_HOST")
            Dim port As String = Environment.GetEnvironmentVariable("DB_PORT")
            Dim dbName As String = Environment.GetEnvironmentVariable("DB_NAME")
            Dim dbUser As String = Environment.GetEnvironmentVariable("DB_USER")
            Dim dbPass As String = Environment.GetEnvironmentVariable("DB_PASS")

            Dim connStr As String = $"Server={host}; Port={port}; Database={dbName}; Uid={dbUser}; Pwd={dbPass};"

            Using conn As New MySqlConnection(connStr)
                Await conn.OpenAsync()
            End Using

            'Brief pause so user sees the loading animation
            Await Task.Delay(1200)

            tmrAnimation.Stop()
            picSpinner.Visible = False
            lb1Dots.Visible = False
            lb1Status.Text = "Database Connected"
            lb1Check.Visible = True
            lb1Welcome.Visible = True

            Await Task.Delay(1500)
            Dim loginForm As New frmLogin()
            loginForm.Show()
            Me.Hide()
            ' Next step : open frmLogin here!

        Catch ex As Exception
            tmrAnimation.Stop()
            lb1Dots.Visible = False
            lb1Status.ForeColor = Color.Firebrick
            lb1Status.Text = "Connection failed: " & ex.Message
        End Try
    End Function


    Private Sub frmSplash_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Application.Exit()
        End If
    End Sub


End Class

