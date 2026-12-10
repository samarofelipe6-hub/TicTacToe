Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load



    End Sub

    Dim tablero(2, 2) As String
    Dim jugador As String = "x"
    Dim numJugada As Integer = 1
    Dim puntajeX As Integer = 0
    Dim puntajeO As Integer = 0
    Dim puntajeEmpate As Integer = 0
    Dim seReinicio As Boolean = False

    Private Sub EncontrarGanador(ByVal jugadorActual)
        Dim i As Integer = 0
        Dim actual As String = jugadorActual
        Dim gano As Boolean = False


        While i < 3

            If (tablero(i, 0) = actual And tablero(i, 1) = actual And tablero(i, 2) = actual) Then
                gano = True
            End If

            If (tablero(0, i) = actual And tablero(1, i) = actual And tablero(2, i) = actual) Then
                gano = True
            End If
            i = i + 1
        End While

        If tablero(0, 0) = actual And tablero(1, 1) = actual And tablero(2, 2) = actual Then
            gano = True

        End If
        If tablero(2, 0) = actual And tablero(1, 1) = actual And tablero(0, 2) = actual Then
            gano = True
        End If

        If gano = True Then
            MsgBox(actual.ToString.ToUpper + " ha ganado", MsgBoxStyle.Exclamation, "Tenemos ganador")
            ReiniciarPartida()
            seReinicio = True

            If actual = "x" Then
                puntajeX = puntajeX + 1
                lblX.Text = puntajeX.ToString
            Else
                puntajeO = puntajeO + 1
                lblO.Text = puntajeO.ToString
            End If
        End If

        If numJugada > 9 And gano = False Then
            MsgBox("Nadie ha ganado", MsgBoxStyle.Exclamation, "Empate")
            ReiniciarPartida()
            seReinicio = True
            puntajeEmpate = puntajeEmpate + 1
            lblEmpates.Text = puntajeEmpate.ToString
        End If


    End Sub

    Private Sub ReiniciarPartida()

        numJugada = 1
        seReinicio = False
        For i As Integer = 0 To 2
            For j As Integer = 0 To 2
                tablero(i, j) = " "
            Next
        Next


        btn1.Enabled = True
        btn2.Enabled = True
        btn3.Enabled = True
        btn4.Enabled = True
        btn5.Enabled = True
        btn6.Enabled = True
        btn7.Enabled = True
        btn8.Enabled = True
        btn9.Enabled = True


        btn1.Text = ""
        btn2.Text = ""
        btn3.Text = ""
        btn4.Text = ""
        btn5.Text = ""
        btn6.Text = ""
        btn7.Text = ""
        btn8.Text = ""
        btn9.Text = ""


    End Sub


    Private Sub btn1_Click(sender As Object, e As EventArgs) Handles btn1.Click
        tablero(0, 0) = jugador
        btn1.Text = jugador
        numJugada = numJugada + 1
        btn1.Enabled = False
        seReinicio = False
        If numJugada >= 5 Then
            EncontrarGanador(jugador)
        End If

        If jugador = "x" Then
            jugador = "o"
        Else
            jugador = "x"
        End If

        If seReinicio = True Then
            jugador = "x"
        End If
    End Sub

    Private Sub btn2_Click(sender As Object, e As EventArgs) Handles btn2.Click
        tablero(0, 1) = jugador
        btn2.Text = jugador
        numJugada = numJugada + 1
        btn2.Enabled = False
        seReinicio = False
        If numJugada >= 5 Then
            EncontrarGanador(jugador)
        End If

        If jugador = "x" Then
            jugador = "o"
        Else
            jugador = "x"
        End If

        If seReinicio = True Then
            jugador = "x"
        End If
    End Sub

    Private Sub btn3_Click(sender As Object, e As EventArgs) Handles btn3.Click
        tablero(0, 2) = jugador
        btn3.Text = jugador
        numJugada = numJugada + 1
        btn3.Enabled = False
        seReinicio = False
        If numJugada >= 5 Then
            EncontrarGanador(jugador)
        End If

        If jugador = "x" Then
            jugador = "o"
        Else
            jugador = "x"
        End If

        If seReinicio = True Then
            jugador = "x"
        End If
    End Sub

    Private Sub btn4_Click(sender As Object, e As EventArgs) Handles btn4.Click
        tablero(1, 0) = jugador
        btn4.Text = jugador
        numJugada = numJugada + 1
        btn4.Enabled = False
        seReinicio = False
        If numJugada >= 5 Then
            EncontrarGanador(jugador)
        End If

        If jugador = "x" Then
            jugador = "o"
        Else
            jugador = "x"
        End If

        If seReinicio = True Then
            jugador = "x"
        End If
    End Sub

    Private Sub btn5_Click(sender As Object, e As EventArgs) Handles btn5.Click
        tablero(1, 1) = jugador
        btn5.Text = jugador
        numJugada = numJugada + 1
        btn5.Enabled = False
        seReinicio = False
        If numJugada >= 5 Then
            EncontrarGanador(jugador)
        End If

        If jugador = "x" Then
            jugador = "o"
        Else
            jugador = "x"
        End If

        If seReinicio = True Then
            jugador = "x"
        End If
    End Sub

    Private Sub btn6_Click(sender As Object, e As EventArgs) Handles btn6.Click
        tablero(1, 2) = jugador
        btn6.Text = jugador
        numJugada = numJugada + 1
        btn6.Enabled = False
        seReinicio = False
        If numJugada >= 5 Then
            EncontrarGanador(jugador)
        End If

        If jugador = "x" Then
            jugador = "o"
        Else
            jugador = "x"
        End If

        If seReinicio = True Then
            jugador = "x"
        End If
    End Sub

    Private Sub btn7_Click(sender As Object, e As EventArgs) Handles btn7.Click
        tablero(2, 0) = jugador
        btn7.Text = jugador
        numJugada = numJugada + 1
        btn7.Enabled = False
        seReinicio = False
        If numJugada >= 5 Then
            EncontrarGanador(jugador)
        End If

        If jugador = "x" Then
            jugador = "o"
        Else
            jugador = "x"
        End If

        If seReinicio = True Then
            jugador = "x"
        End If
    End Sub

    Private Sub btn8_Click(sender As Object, e As EventArgs) Handles btn8.Click
        tablero(2, 1) = jugador
        btn8.Text = jugador
        numJugada = numJugada + 1
        btn8.Enabled = False
        seReinicio = False
        If numJugada >= 5 Then
            EncontrarGanador(jugador)
        End If

        If jugador = "x" Then
            jugador = "o"
        Else
            jugador = "x"
        End If

        If seReinicio = True Then
            jugador = "x"
        End If
    End Sub

    Private Sub btn9_Click(sender As Object, e As EventArgs) Handles btn9.Click
        tablero(2, 2) = jugador
        btn9.Text = jugador
        numJugada = numJugada + 1
        btn9.Enabled = False
        seReinicio = False
        If numJugada >= 5 Then
            EncontrarGanador(jugador)
        End If

        If jugador = "x" Then
            jugador = "o"
        Else
            jugador = "x"
        End If

        If seReinicio = True Then
            jugador = "x"
        End If
    End Sub

    Private Sub lblJuego_Click(sender As Object, e As EventArgs) Handles lblJuego.Click

    End Sub

    Private Sub btnReinicio_Click(sender As Object, e As EventArgs) Handles btnReinicio.Click
        ReiniciarPartida()
        jugador = "x"
    End Sub
End Class
