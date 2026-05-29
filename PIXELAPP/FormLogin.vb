Imports System.Net.Http
Imports System.Text
Imports Newtonsoft.Json

Public Class FormLogin

    'PASSWORD CHAR CONDITION
    Dim PassChar = True

    Private Async Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUsername.Text = "" Then
            MessageBox.Show("Username Tidak Boleh Kosong")
            txtUsername.Focus()
            Exit Sub
        End If

        If txtPassword.Text = "" Then
            MessageBox.Show("Password Tidak Boleh Kosong")
            txtPassword.Focus()
            Exit Sub
        End If

        Dim User As New With {
            .Username = txtUsername.Text,
            .Password = Hashing(txtPassword.Text)
        }
        PanelLOADING.BringToFront()
        PanelLOGIN.SendToBack()
        PanelLOGIN.Visible = False
        PanelLOADING.Visible = True

        Application.DoEvents()
        Await Task.Delay(50)

        Dim json = JsonConvert.SerializeObject(User)
        Dim content = New StringContent(json, Encoding.UTF8, "application/json")
        Dim client As New HttpClient()
        Try
            Dim respon = Await client.PostAsync("http://202.155.95.237:5000/api/Login", content)

            PanelLOADING.SendToBack()
            PanelLOGIN.BringToFront()
            PanelLOGIN.Visible = True
            PanelLOADING.Visible = False

            If respon.IsSuccessStatusCode Then
                Dim jsonstring As String = Await respon.Content.ReadAsStringAsync()
                Dim result = JsonConvert.DeserializeObject(Of LoginResponse)(jsonstring)
                Dim role As String = result.Role

                'SETELAH BERHASIL LOGIN BERSIHKAN TEXTBOX
                txtPassword.Clear()
                txtUsername.Clear()
                '========================================S

                Select Case role
                    Case "ADMIN"
                        MessageBox.Show("Selamat Datang Admin")
                        Form1.Show()
                        Me.Hide()
                    Case "FINANCE"
                        MessageBox.Show("Selamat Datang Finance")
                        FormTransaksi.Show()
                        Me.Hide()
                    Case "DELIVERY"
                        MessageBox.Show("Selamat Datang Delivery")
                        Delivery.Show()
                        Me.Hide()
                    Case "EDITOR"
                        MessageBox.Show("Selamat Datang Editor")
                End Select
            Else
                MessageBox.Show("Email Atau Password Salah")
            End If
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try

    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        If PassChar = True Then
            txtPassword.UseSystemPasswordChar = False
            PassChar = False
        Else
            txtPassword.UseSystemPasswordChar = True
            PassChar = True
        End If
    End Sub
End Class
