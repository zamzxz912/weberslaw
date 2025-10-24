Imports System.Drawing.Drawing2D
Imports Guna.UI2.WinForms

Public Class Form1
    Private gradient_offset As Integer = 0
    Private direction As Integer = -1
    Private WithEvents gradientbg_timer As New Timer()

    Private Sub gradientbg_timer_Tick(sender As Object, e As EventArgs) Handles gradientbg_timer.Tick

        gradient_offset += direction * 2

        If gradient_offset <= -Me.Height / 2 Then
            direction = 1
        ElseIf gradient_offset >= 0 Then
            direction = -1
        End If

        Me.Invalidate()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        RSPlayBtn.Cursor = Cursors.Hand
        CSPlayBtn.Cursor = Cursors.Hand
        COPlayBtn.Cursor = Cursors.Hand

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

        AddHandler RSPlayBtn.Click, AddressOf RSPlayBtn_Click
        AddHandler CSPlayBtn.Click, AddressOf CSPlayBtn_Click
        AddHandler COPlayBtn.Click, AddressOf COPlayBtn_Click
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
    End Sub

    Private Sub Form2_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint

        Dim rect As New Rectangle(0, gradient_offset, Me.Width, Me.Height * 2)
        Dim blend As New ColorBlend()
        blend.Colors = {
            Color.FromArgb(50, 50, 50),
            Color.FromArgb(80, 80, 80),
            Color.FromArgb(140, 140, 140),
            Color.FromArgb(180, 180, 180),
            Color.FromArgb(100, 100, 100)
        }
        blend.Positions = {0.0F, 0.3F, 0.6F, 0.8F, 1.0F}

        Dim brush As New LinearGradientBrush(rect, Color.Gray, Color.LightGray, LinearGradientMode.Vertical)
        brush.InterpolationColors = blend
        e.Graphics.FillRectangle(brush, New Rectangle(0, 0, Me.Width, Me.Height))
    End Sub

    Private Sub RSPlayBtn_Click(sender As Object, e As EventArgs)
        Dim form2 As New Form2()
        form2.Show()
        Me.Hide()
    End Sub

    Private Sub CSPlayBtn_Click(sender As Object, e As EventArgs)
        Dim form3 As New Form3()
        form3.Show()
        Me.Hide()
    End Sub

    Private Sub COPlayBtn_Click(sender As Object, e As EventArgs)
        Dim form4 As New Form4()
        form4.Show()
        Me.Hide()
    End Sub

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
End Class