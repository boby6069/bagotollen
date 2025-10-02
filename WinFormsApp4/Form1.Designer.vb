<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        Panel1 = New Panel()
        transbtn = New Button()
        parkbtn = New Button()
        dashbtn = New Button()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        Panel1.Controls.Add(transbtn)
        Panel1.Controls.Add(parkbtn)
        Panel1.Controls.Add(dashbtn)
        Panel1.Location = New Point(-2, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(223, 640)
        Panel1.TabIndex = 0
        ' 
        ' transbtn
        ' 
        transbtn.BackColor = Color.Transparent
        transbtn.FlatAppearance.BorderSize = 0
        transbtn.FlatStyle = FlatStyle.Flat
        transbtn.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        transbtn.ForeColor = Color.Silver
        transbtn.Location = New Point(46, 234)
        transbtn.Name = "transbtn"
        transbtn.Size = New Size(141, 34)
        transbtn.TabIndex = 2
        transbtn.Text = "Transactions"
        transbtn.UseVisualStyleBackColor = False
        ' 
        ' parkbtn
        ' 
        parkbtn.BackColor = Color.Transparent
        parkbtn.FlatAppearance.BorderSize = 0
        parkbtn.FlatStyle = FlatStyle.Flat
        parkbtn.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        parkbtn.ForeColor = Color.Silver
        parkbtn.Location = New Point(46, 153)
        parkbtn.Name = "parkbtn"
        parkbtn.Size = New Size(141, 54)
        parkbtn.TabIndex = 1
        parkbtn.Text = "Parking Management "
        parkbtn.UseVisualStyleBackColor = False
        ' 
        ' dashbtn
        ' 
        dashbtn.BackColor = Color.Transparent
        dashbtn.FlatAppearance.BorderSize = 0
        dashbtn.FlatStyle = FlatStyle.Flat
        dashbtn.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dashbtn.ForeColor = Color.Silver
        dashbtn.Location = New Point(46, 87)
        dashbtn.Name = "dashbtn"
        dashbtn.Size = New Size(141, 34)
        dashbtn.TabIndex = 0
        dashbtn.Text = "Dashboard"
        dashbtn.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Goldenrod
        ClientSize = New Size(1436, 634)
        Controls.Add(Panel1)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form1"
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents parkbtn As Button
    Friend WithEvents dashbtn As Button
    Friend WithEvents transbtn As Button

End Class
