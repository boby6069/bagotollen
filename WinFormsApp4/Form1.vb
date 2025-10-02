Public Class Form1


    Private ActiveButton As Button = Nothing

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For Each btn As Button In Panel1.Controls.OfType(Of Button)()
            AddHandler btn.Click, AddressOf Button_Clicked
            AddHandler btn.Enter, AddressOf Button_Focus
            AddHandler btn.Leave, AddressOf Button_Unfocus
            AddHandler btn.MouseEnter, AddressOf Button_Hover
            AddHandler btn.MouseLeave, AddressOf Button_Normal
        Next
    End Sub
    ' When button is clicked → make it the active one
    Private Sub Button_Clicked(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)

        ' Reset old active button
        If ActiveButton IsNot Nothing Then
            ActiveButton.BackColor = Color.FromArgb(64, 64, 64) ' normal gray
        End If

        ' Set new active button
        ActiveButton = btn
        btn.BackColor = Color.DarkOrange
    End Sub

    ' Focused (via Tab key)
    Private Sub Button_Focus(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        If ActiveButton Is Nothing OrElse btn IsNot ActiveButton Then
            btn.BackColor = Color.DarkOrange
        End If
    End Sub

    ' Unfocused
    Private Sub Button_Unfocus(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        If ActiveButton Is Nothing OrElse btn IsNot ActiveButton Then
            btn.BackColor = Color.FromArgb(64, 64, 64)
        End If
    End Sub

    ' Mouse hover
    Private Sub Button_Hover(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        If ActiveButton Is Nothing OrElse btn IsNot ActiveButton Then
            btn.BackColor = Color.Orange
        End If
    End Sub

    ' Mouse leave
    Private Sub Button_Normal(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        If ActiveButton Is Nothing OrElse btn IsNot ActiveButton Then
            btn.BackColor = Color.FromArgb(64, 64, 64)
        End If
    End Sub


End Class
