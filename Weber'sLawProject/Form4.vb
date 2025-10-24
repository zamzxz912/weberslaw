Imports System.Drawing.Drawing2D
Imports Guna.UI2.WinForms

Public Class Form4
    Private rnd As New Random()
    Private countdown As New Timer()
    Private delay_timer As New Timer()
    Private time_remain As Integer = 5
    Private pre_time_remain As Integer = 2
    Private selected_btn As Guna.UI2.WinForms.Guna2CircleButton = Nothing
    Private game_active As Boolean = False
    Private choice As Guna.UI2.WinForms.Guna2CircleButton = Nothing
    Private btncolors_dict As New Dictionary(Of Guna.UI2.WinForms.Guna2CircleButton, Color)
    Private result_timer As New Timer()
    Private first_play As Boolean = True
    Private gradient_offset As Integer = 0
    Private direction As Integer = -1
    Private WithEvents gradientbg_timer As New Timer()
    Private test_count As Integer = 0
    Private correct_answers As Integer = 0

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        StartBtn.Cursor = Cursors.Hand
        ResultLbl.Text = ""

        For Each btn As Guna.UI2.WinForms.Guna2CircleButton In {Guna2CircleButton1, Guna2CircleButton2, Guna2CircleButton3, Guna2CircleButton4, Guna2CircleButton5, Guna2CircleButton6, Guna2CircleButton7, Guna2CircleButton8}
            btn.Visible = False
            btncolors_dict(btn) = btn.FillColor
            btn.Cursor = Cursors.Hand
            AddHandler btn.Click, AddressOf Button_Click
        Next

        TimeLbl.Visible = False
        Guna2CircleProgressBar1.Visible = False

        countdown.Interval = 1000
        AddHandler countdown.Tick, AddressOf CDTime

        result_timer.Interval = 1000
        AddHandler result_timer.Tick, AddressOf StartBtnVisible

        delay_timer.Interval = 1000
        AddHandler delay_timer.Tick, AddressOf DelayCD

        gradientbg_timer.Interval = 50
        gradientbg_timer.Start()

        MinzButton.FlatAppearance.BorderSize = 0
        MinzButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        MinzButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        CloseButton.FlatAppearance.BorderSize = 0
        CloseButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        CloseButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        MaxzButton.FlatAppearance.BorderSize = 0
        MaxzButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        MaxzButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        BackButton.FlatAppearance.BorderSize = 0
        BackButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        BackButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        AddHandler MinzButton.MouseEnter, AddressOf IconButtonMinimize_MouseEnter
        AddHandler MinzButton.MouseLeave, AddressOf IconButtonMinimize_MouseLeave
        AddHandler MinzButton.MouseDown, AddressOf IconButtonMinimize_MouseDown
        AddHandler MinzButton.MouseUp, AddressOf IconButtonMinimize_MouseUp
        AddHandler CloseButton.MouseEnter, AddressOf IconButtonClose_MouseEnter
        AddHandler CloseButton.MouseLeave, AddressOf IconButtonClose_MouseLeave
        AddHandler CloseButton.MouseDown, AddressOf IconButtonClose_MouseDown
        AddHandler CloseButton.MouseUp, AddressOf IconButtonClose_MouseUp
        AddHandler MinzButton.Click, AddressOf IconButtonMinimize_Click
        AddHandler CloseButton.Click, AddressOf IconButtonClose_Click
        AddHandler MaxzButton.MouseEnter, AddressOf IconButtonMaximize_MouseEnter
        AddHandler MaxzButton.MouseLeave, AddressOf IconButtonMaximize_MouseLeave
        AddHandler MaxzButton.MouseDown, AddressOf IconButtonMaximize_MouseDown
        AddHandler MaxzButton.MouseUp, AddressOf IconButtonMaximize_MouseUp
        AddHandler MaxzButton.Click, AddressOf IconButtonMaximize_Click
        AddHandler BackButton.MouseEnter, AddressOf IconButtonBack_MouseEnter
        AddHandler BackButton.MouseLeave, AddressOf IconButtonBack_MouseLeave
        AddHandler BackButton.MouseDown, AddressOf IconButtonBack_MouseDown
        AddHandler BackButton.MouseUp, AddressOf IconButtonBack_MouseUp
        AddHandler BackButton.Click, AddressOf BackButton_Click
    End Sub

    Private Sub gradientbg_timer_Tick(sender As Object, e As EventArgs) Handles gradientbg_timer.Tick

        gradient_offset += direction * 2

        If gradient_offset <= -Me.Height / 2 Then
            direction = 1
        ElseIf gradient_offset >= 0 Then
            direction = -1
        End If

        Me.Invalidate()
    End Sub
    Private Sub Form4_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint

        Dim rect As New Rectangle(0, gradient_offset, Me.Width, Me.Height * 2)

        Dim blend As New ColorBlend()
        blend.Colors = {
            Color.FromArgb(50, 50, 50),
            Color.FromArgb(90, 95, 80),
            Color.FromArgb(100, 120, 85),
            Color.FromArgb(85, 140, 95),
            Color.FromArgb(75, 120, 85)
        }
        blend.Positions = {0.0F, 0.35F, 0.65F, 0.85F, 1.0F}

        Dim brush As New LinearGradientBrush(rect, Color.Gray, Color.LightGray, LinearGradientMode.Vertical)
        brush.InterpolationColors = blend
        e.Graphics.FillRectangle(brush, New Rectangle(0, 0, Me.Width, Me.Height))
    End Sub

    Private Sub StartBtn_Click(sender As Object, e As EventArgs) Handles StartBtn.Click
        If test_count >= 10 Then Exit Sub

        test_count += 1
        StartBtn.Visible = False
        ReadyLbl.Text = "Siap?"
        ReadyLbl.TextAlign = ContentAlignment.MiddleCenter
        BtnColorReset()
        choice = Nothing
        game_active = True
        Guna2CircleProgressBar1.Value = 0

        Dim baseColor As Color = GenerateBaseColor()
        For Each btn As Guna2CircleButton In {Guna2CircleButton1, Guna2CircleButton2, Guna2CircleButton3, Guna2CircleButton4,
                                          Guna2CircleButton5, Guna2CircleButton6, Guna2CircleButton7, Guna2CircleButton8}
            btn.FillColor = baseColor
            btncolors_dict(btn) = baseColor
            btn.Visible = True
        Next

        NonactiveBtn()

        TimeLbl.Visible = True
        Guna2CircleProgressBar1.Visible = True

        pre_time_remain = 3
        TimeLbl.Text = pre_time_remain.ToString()
        delay_timer.Start()

        ResultLbl.Text = "Tes: " & test_count & " dari 10"
        ResultLbl.TextAlign = ContentAlignment.MiddleCenter
        ResultLbl.Visible = True

        If test_count = 1 Then
            StartBtn.Text = "Lanjut"
        End If
    End Sub

    Private Sub DelayCD(sender As Object, e As EventArgs)
        pre_time_remain -= 1
        TimeLbl.Text = pre_time_remain.ToString()
        Guna2CircleProgressBar1.Value += 33
        Guna2CircleProgressBar1.ProgressColor = Color.Red
        Guna2CircleProgressBar1.ProgressColor2 = Color.Red

        If pre_time_remain <= 0 Then
            delay_timer.Stop()
            Guna2CircleProgressBar1.Value = 0
            TimeLbl.Text = "5"
            StartGame(Nothing, Nothing)
        End If
    End Sub

    Private Sub StartGame(sender As Object, e As EventArgs)
        ReadyLbl.Text = "Pilih lingkaran yang warnanya berubah!"
        ReadyLbl.TextAlign = ContentAlignment.MiddleCenter

        Dim btn_list As New List(Of Guna2CircleButton) From {
            Guna2CircleButton1, Guna2CircleButton2, Guna2CircleButton3, Guna2CircleButton4,
            Guna2CircleButton5, Guna2CircleButton6, Guna2CircleButton7, Guna2CircleButton8
        }

        EnableBtn()

        selected_btn = btn_list(rnd.Next(btn_list.Count))

        Dim base_color As Color = btncolors_dict(selected_btn)
        Dim shift As Integer = 20
        Dim new_color As Color = Color.FromArgb(
            Math.Max(0, Math.Min(255, base_color.R + If(rnd.Next(2) = 0, shift, -shift))),
            Math.Max(0, Math.Min(255, base_color.G + If(rnd.Next(2) = 0, shift, -shift))),
            Math.Max(0, Math.Min(255, base_color.B + If(rnd.Next(2) = 0, shift, -shift)))
        )

        selected_btn.FillColor = new_color

        time_remain = 5
        countdown.Start()
    End Sub

    Private Sub CDTime(sender As Object, e As EventArgs)
        time_remain -= 1
        TimeLbl.Text = time_remain.ToString()
        Guna2CircleProgressBar1.Value += 20
        Guna2CircleProgressBar1.ProgressColor = Color.FromArgb(0, 255, 255)
        Guna2CircleProgressBar1.ProgressColor2 = Color.FromArgb(255, 20, 147)

        If time_remain <= 0 Then
            countdown.Stop()
            Result()
            SelectNonactive()
            result_timer.Start()
        End If
    End Sub

    Private Sub Button_Click(sender As Object, e As EventArgs)
        If Not game_active Then Exit Sub
        Dim clicked_btn As Guna2CircleButton = CType(sender, Guna2CircleButton)
        If choice Is clicked_btn Then
            clicked_btn.FillColor = btncolors_dict(clicked_btn)
            choice = Nothing
        Else
            BtnColorReset()
            clicked_btn.FillColor = Color.Green
            choice = clicked_btn
        End If
    End Sub

    Private Sub Result()
        If choice Is Nothing Then
            ReadyLbl.Text = "Pilihan tidak ada."
        ElseIf choice Is selected_btn Then
            ReadyLbl.Text = "Mantap, pilihan benar!"
            correct_answers += 1
        Else
            ReadyLbl.Text = "Pilihan salah. Coba lagi!"
        End If

        ReadyLbl.TextAlign = ContentAlignment.MiddleCenter

        If test_count >= 10 Then
            FinalResult()
        End If
    End Sub

    Private Sub FinalResult()
        Dim result_message As String = "Jawaban yang benar: " & correct_answers & " dari 10 tes. "

        Select Case correct_answers
            Case 10
                result_message &= "Luar biasa!"
            Case 9
                result_message &= "Hebat!"
            Case 8
                result_message &= "Sangat baik!"
            Case 7
                result_message &= "Baik!"
            Case 6
                result_message &= "Cukup baik!"
            Case 5
                result_message &= "Lumayan!"
            Case 4
                result_message &= "Kurang baik!"
            Case 3
                result_message &= "Perlu latihan lagi!"
            Case 2
                result_message &= "Kurang latihan!"
            Case 1
                result_message &= "Harus banyak belajar!"
            Case Else
                result_message &= "Sangat buruk!"
        End Select

        ResultLbl.Text = result_message
        ResultLbl.TextAlign = ContentAlignment.MiddleCenter
        ResultLbl.Visible = True

        StartBtn.Text = "Main Lagi"
        StartBtn.Width = 200
        StartBtn.Left = (Me.Width - StartBtn.Width) \ 2
        StartBtn.Visible = True
        StartBtn.Enabled = True

        test_count = 0
        correct_answers = 0
    End Sub

    Private Sub NonactiveBtn()
        For Each btn As Guna.UI2.WinForms.Guna2CircleButton In {Guna2CircleButton1, Guna2CircleButton2, Guna2CircleButton3, Guna2CircleButton4,
                                                             Guna2CircleButton5, Guna2CircleButton6, Guna2CircleButton7, Guna2CircleButton8}
            RemoveHandler btn.Click, AddressOf Button_Click
        Next
    End Sub

    Private Sub EnableBtn()
        For Each btn As Guna.UI2.WinForms.Guna2CircleButton In {Guna2CircleButton1, Guna2CircleButton2, Guna2CircleButton3, Guna2CircleButton4,
                                                             Guna2CircleButton5, Guna2CircleButton6, Guna2CircleButton7, Guna2CircleButton8}
            AddHandler btn.Click, AddressOf Button_Click
        Next
    End Sub

    Private Sub StartBtnVisible(sender As Object, e As EventArgs)
        StartBtn.Visible = True
        result_timer.Stop()
    End Sub

    Private Sub SelectNonactive()
        game_active = False
    End Sub

    Private Sub BtnColorReset()
        For Each btn In btncolors_dict.Keys
            btn.FillColor = btncolors_dict(btn)
        Next
    End Sub

    Private Function GenerateBaseColor() As Color
        Dim red As Integer = rnd.Next(100, 200)
        Dim green As Integer = rnd.Next(100, 200)
        Dim blue As Integer = rnd.Next(100, 200)

        Return Color.FromArgb(255, red, green, blue)
    End Function


    Private Sub IconButtonMinimize_Click(sender As Object, e As EventArgs)
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub IconButtonClose_Click(sender As Object, e As EventArgs)
        Application.Exit()
    End Sub

    Private Sub IconButtonMinimize_MouseEnter(sender As Object, e As EventArgs)
        MinzButton.IconColor = Color.LightGreen
    End Sub

    Private Sub IconButtonMinimize_MouseLeave(sender As Object, e As EventArgs)
        MinzButton.IconColor = Color.White
    End Sub

    Private Sub IconButtonMinimize_MouseDown(sender As Object, e As MouseEventArgs)
        MinzButton.IconColor = Color.DarkGreen
    End Sub

    Private Sub IconButtonMinimize_MouseUp(sender As Object, e As MouseEventArgs)
        MinzButton.IconColor = Color.Green
    End Sub

    Private Sub IconButtonClose_MouseEnter(sender As Object, e As EventArgs)
        CloseButton.IconColor = Color.Red
    End Sub

    Private Sub IconButtonClose_MouseLeave(sender As Object, e As EventArgs)
        CloseButton.IconColor = Color.White
    End Sub

    Private Sub IconButtonClose_MouseDown(sender As Object, e As MouseEventArgs)
        CloseButton.IconColor = Color.DarkRed
    End Sub

    Private Sub IconButtonClose_MouseUp(sender As Object, e As MouseEventArgs)
        CloseButton.IconColor = Color.Red
    End Sub

    Private Sub IconButtonMaximize_MouseEnter(sender As Object, e As EventArgs)
        MaxzButton.IconColor = Color.LightBlue
    End Sub

    Private Sub IconButtonMaximize_MouseLeave(sender As Object, e As EventArgs)
        MaxzButton.IconColor = Color.White
    End Sub

    Private Sub IconButtonMaximize_MouseDown(sender As Object, e As MouseEventArgs)
        MaxzButton.IconColor = Color.DarkBlue
    End Sub

    Private Sub IconButtonMaximize_MouseUp(sender As Object, e As MouseEventArgs)
        MaxzButton.IconColor = Color.Blue
    End Sub

    Private Sub IconButtonMaximize_Click(sender As Object, e As EventArgs)
        If Me.WindowState = FormWindowState.Normal Then
            Me.WindowState = FormWindowState.Maximized
            MaxzButton.IconColor = Color.DarkBlue
        Else
            Me.WindowState = FormWindowState.Normal
            MaxzButton.IconColor = Color.Blue
        End If
    End Sub

    Private Sub IconButtonBack_MouseEnter(sender As Object, e As EventArgs)
        BackButton.IconColor = Color.Cyan
    End Sub

    Private Sub IconButtonBack_MouseLeave(sender As Object, e As EventArgs)
        BackButton.IconColor = Color.White
    End Sub

    Private Sub IconButtonBack_MouseDown(sender As Object, e As MouseEventArgs)
        BackButton.IconColor = Color.DarkCyan
    End Sub

    Private Sub IconButtonBack_MouseUp(sender As Object, e As MouseEventArgs)
        BackButton.IconColor = Color.LightCyan

    End Sub

    Private Sub BackButton_Click(sender As Object, e As EventArgs)
        For Each form As Form In Application.OpenForms
            If TypeOf form Is Form1 Then
                form.Show()
                Me.Close()
                Return
            End If
        Next

        Dim form1 As New Form1()
        form1.Show()
        Me.Close()
    End Sub

End Class
