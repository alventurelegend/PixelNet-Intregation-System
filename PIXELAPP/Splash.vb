Public Class Splash

    Private Sub Splash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TimerSplash.Interval = 2000 ' 2 detik
        TimerSplash.Start()
    End Sub

    Private Sub TimerSplash_Tick(sender As Object, e As EventArgs) Handles TimerSplash.Tick
        TimerSplash.Stop()

        ' Contoh kondisi IF
        If True Then
            Me.Hide()
            Dim login As New FormLogin()
            login.Show()
        Else
            MessageBox.Show("Kondisi tidak terpenuhi")
        End If

    End Sub

End Class