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
        lblJuego = New Label()
        btn1 = New Button()
        btn2 = New Button()
        btn3 = New Button()
        btn4 = New Button()
        btn5 = New Button()
        btn6 = New Button()
        btn7 = New Button()
        btn8 = New Button()
        btn9 = New Button()
        Label1 = New Label()
        Label2 = New Label()
        lblX = New Label()
        lblO = New Label()
        btnReinicio = New Button()
        Label3 = New Label()
        lblEmpates = New Label()
        SuspendLayout()
        ' 
        ' lblJuego
        ' 
        lblJuego.AutoSize = True
        lblJuego.Font = New Font("Times New Roman", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblJuego.ForeColor = SystemColors.ButtonFace
        lblJuego.Location = New Point(76, 20)
        lblJuego.Margin = New Padding(4, 0, 4, 0)
        lblJuego.Name = "lblJuego"
        lblJuego.Size = New Size(102, 19)
        lblJuego.TabIndex = 0
        lblJuego.Text = "TIC TAC TOE"
        ' 
        ' btn1
        ' 
        btn1.Font = New Font("Consolas", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btn1.Location = New Point(26, 56)
        btn1.Margin = New Padding(4)
        btn1.Name = "btn1"
        btn1.Size = New Size(62, 61)
        btn1.TabIndex = 1
        btn1.UseVisualStyleBackColor = True
        ' 
        ' btn2
        ' 
        btn2.Font = New Font("Consolas", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btn2.Location = New Point(95, 56)
        btn2.Margin = New Padding(4)
        btn2.Name = "btn2"
        btn2.Size = New Size(62, 61)
        btn2.TabIndex = 2
        btn2.UseVisualStyleBackColor = True
        ' 
        ' btn3
        ' 
        btn3.Location = New Point(165, 56)
        btn3.Margin = New Padding(4)
        btn3.Name = "btn3"
        btn3.Size = New Size(62, 61)
        btn3.TabIndex = 3
        btn3.UseVisualStyleBackColor = True
        ' 
        ' btn4
        ' 
        btn4.Location = New Point(26, 124)
        btn4.Margin = New Padding(4)
        btn4.Name = "btn4"
        btn4.Size = New Size(62, 61)
        btn4.TabIndex = 4
        btn4.UseVisualStyleBackColor = True
        ' 
        ' btn5
        ' 
        btn5.Location = New Point(95, 124)
        btn5.Margin = New Padding(4)
        btn5.Name = "btn5"
        btn5.Size = New Size(62, 61)
        btn5.TabIndex = 5
        btn5.UseVisualStyleBackColor = True
        ' 
        ' btn6
        ' 
        btn6.Location = New Point(165, 124)
        btn6.Margin = New Padding(4)
        btn6.Name = "btn6"
        btn6.Size = New Size(62, 61)
        btn6.TabIndex = 6
        btn6.UseVisualStyleBackColor = True
        ' 
        ' btn7
        ' 
        btn7.Location = New Point(26, 193)
        btn7.Margin = New Padding(4)
        btn7.Name = "btn7"
        btn7.Size = New Size(62, 61)
        btn7.TabIndex = 7
        btn7.UseVisualStyleBackColor = True
        ' 
        ' btn8
        ' 
        btn8.Location = New Point(95, 193)
        btn8.Margin = New Padding(4)
        btn8.Name = "btn8"
        btn8.Size = New Size(62, 61)
        btn8.TabIndex = 8
        btn8.UseVisualStyleBackColor = True
        ' 
        ' btn9
        ' 
        btn9.Location = New Point(165, 193)
        btn9.Margin = New Padding(4)
        btn9.Name = "btn9"
        btn9.Size = New Size(62, 61)
        btn9.TabIndex = 9
        btn9.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.ForeColor = SystemColors.ButtonFace
        Label1.Location = New Point(293, 56)
        Label1.Name = "Label1"
        Label1.Size = New Size(108, 19)
        Label1.TabIndex = 10
        Label1.Text = "Puntaje ""X"""
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.ForeColor = SystemColors.ButtonFace
        Label2.Location = New Point(293, 109)
        Label2.Name = "Label2"
        Label2.Size = New Size(108, 19)
        Label2.TabIndex = 11
        Label2.Text = "Puntaje ""O"""
        ' 
        ' lblX
        ' 
        lblX.AutoSize = True
        lblX.ForeColor = SystemColors.ButtonFace
        lblX.Location = New Point(293, 87)
        lblX.Name = "lblX"
        lblX.Size = New Size(0, 19)
        lblX.TabIndex = 12
        ' 
        ' lblO
        ' 
        lblO.AutoSize = True
        lblO.ForeColor = SystemColors.ButtonFace
        lblO.Location = New Point(293, 128)
        lblO.Name = "lblO"
        lblO.Size = New Size(0, 19)
        lblO.TabIndex = 13
        ' 
        ' btnReinicio
        ' 
        btnReinicio.BackColor = SystemColors.ControlLightLight
        btnReinicio.Font = New Font("Times New Roman", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnReinicio.Location = New Point(76, 270)
        btnReinicio.Name = "btnReinicio"
        btnReinicio.Size = New Size(100, 31)
        btnReinicio.TabIndex = 14
        btnReinicio.Text = "Reiniciar juego"
        btnReinicio.UseVisualStyleBackColor = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.ForeColor = SystemColors.ButtonFace
        Label3.Location = New Point(293, 160)
        Label3.Name = "Label3"
        Label3.Size = New Size(72, 19)
        Label3.TabIndex = 15
        Label3.Text = "Empates"
        ' 
        ' lblEmpates
        ' 
        lblEmpates.AutoSize = True
        lblEmpates.ForeColor = SystemColors.ButtonFace
        lblEmpates.Location = New Point(293, 193)
        lblEmpates.Name = "lblEmpates"
        lblEmpates.Size = New Size(0, 19)
        lblEmpates.TabIndex = 16
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(9.0F, 19.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaptionText
        ClientSize = New Size(458, 355)
        Controls.Add(lblEmpates)
        Controls.Add(Label3)
        Controls.Add(btnReinicio)
        Controls.Add(lblO)
        Controls.Add(lblX)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btn9)
        Controls.Add(btn8)
        Controls.Add(btn7)
        Controls.Add(btn6)
        Controls.Add(btn5)
        Controls.Add(btn4)
        Controls.Add(btn3)
        Controls.Add(btn2)
        Controls.Add(btn1)
        Controls.Add(lblJuego)
        Font = New Font("Consolas", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(4)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJuego As Label
    Friend WithEvents btn1 As Button
    Friend WithEvents btn2 As Button
    Friend WithEvents btn3 As Button
    Friend WithEvents btn4 As Button
    Friend WithEvents btn5 As Button
    Friend WithEvents btn6 As Button
    Friend WithEvents btn7 As Button
    Friend WithEvents btn8 As Button
    Friend WithEvents btn9 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblX As Label
    Friend WithEvents lblO As Label
    Friend WithEvents btnReinicio As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents lblEmpates As Label

End Class
