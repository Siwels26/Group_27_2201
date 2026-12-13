Imports System.Threading.Tasks
Imports System.Drawing.Drawing2D

Public Class frmSplash

    Private countdown As Integer = 2
    Private spinnerAngle As Integer = 0

    Private Async Sub frmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Initial appearance
        lblStatus.Text = "Checking database connection..."
        lblCheck.Visible = False
        lblWelcome.Visible = False

        picLogo.Visible = True
        picSpinner.Visible = True

        ' Start loading progress and spinner
        progressLoading.Style = ProgressBarStyle.Marquee
        tmrAnimation.Start()

        ' Check database connection
        Dim connected As Boolean = Await Task.Run(Function()

                                                      Try
                                                          Using conn = DatabaseConnection.GetConnection()
                                                              conn.Open()
                                                              Return True
                                                          End Using

                                                      Catch ex As Exception
                                                          Return False

                                                      End Try

                                                  End Function)

        ' Stop spinner animation
        tmrAnimation.Stop()
        picSpinner.Visible = False

        If connected Then

            lblStatus.Text = "Connected successfully!"
            lblCheck.Visible = True
            lblWelcome.Visible = True

            progressLoading.Style = ProgressBarStyle.Continuous
            progressLoading.Value = 100

        Else

            lblStatus.Text = "Experiencing problems connecting to the database"

            lblCheck.Visible = False
            lblWelcome.Visible = False

            progressLoading.Style = ProgressBarStyle.Continuous
            progressLoading.Value = 0

        End If

        ' Continue to login after countdown
        tmrSplash.Start()

    End Sub

    ' Spinner animation
    Private Sub tmrAnimation_Tick(sender As Object, e As EventArgs) Handles tmrAnimation.Tick

        spinnerAngle += 45

        If spinnerAngle >= 360 Then
            spinnerAngle = 0
        End If

        picSpinner.Invalidate()

    End Sub

    ' Draw spinner
    Private Sub picSpinner_Paint(sender As Object, e As PaintEventArgs) Handles picSpinner.Paint

        Dim graphics As Graphics = e.Graphics

        graphics.SmoothingMode = SmoothingMode.AntiAlias

        Dim centerX As Single = picSpinner.Width / 2
        Dim centerY As Single = picSpinner.Height / 2

        Dim radius As Single = 25
        Dim dotSize As Single = 8

        For i As Integer = 0 To 7

            Dim angle As Double = (i * 45 + spinnerAngle) * Math.PI / 180

            Dim x As Single = centerX + CSng(Math.Cos(angle) * radius) - dotSize / 2
            Dim y As Single = centerY + CSng(Math.Sin(angle) * radius) - dotSize / 2

            Dim alpha As Integer = 40 + (i * 28)

            Using brush As New SolidBrush(Color.FromArgb(alpha, 72, 61, 139))

                graphics.FillEllipse(brush, x, y, dotSize, dotSize)

            End Using

        Next

    End Sub

    ' Existing splash countdown
    Private Sub tmrSplash_Tick(sender As Object, e As EventArgs) Handles tmrSplash.Tick

        countdown -= 1

        If countdown <= 0 Then

            tmrSplash.Stop()

            Dim login As New frmLogin()
            login.Show()

            Me.Hide()

        End If

    End Sub


End Class