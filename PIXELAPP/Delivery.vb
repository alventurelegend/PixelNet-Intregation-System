Imports System.Net.Http
Imports System.Text
Imports Newtonsoft.Json


Public Class Delivery

    Public IdTransaksi As String
    Private PriceProduct As Integer = 0
    Private Status As String

    Sub ClearCondition()
        txtBayar.Clear()
        txtClient.Clear()
        txtId.Clear()
        txtTelpon.Clear()
    End Sub


    Async Sub LoadTransaksi()
        dgvTransaksi.DataSource = Nothing
        Dim client As New HttpClient

        Try
            Dim respon = Await client.GetAsync("http://202.155.95.237:5000/api/Transaction/transaksi")
            If respon.IsSuccessStatusCode Then
                Dim json = Await respon.Content.ReadAsStringAsync
                Dim data = JsonConvert.DeserializeObject(Of List(Of DeliveryList))(json)
                dgvTransaksi.DataSource = data
                dgvTransaksi.Columns(0).HeaderText = "ID Transaksi"
                dgvTransaksi.Columns(1).HeaderText = "Client"
                dgvTransaksi.Columns(2).HeaderText = "Telepon"
                dgvTransaksi.Columns(3).HeaderText = "Harga"
                dgvTransaksi.Columns(4).HeaderText = "DP"
                dgvTransaksi.Columns(5).HeaderText = "Kurang"
                dgvTransaksi.Columns(6).HeaderText = "Status"
                dgvTransaksi.Columns(7).HeaderText = "Dipesan"
                dgvTransaksi.Columns(8).HeaderText = "Di Update"
            End If
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try
    End Sub

    Private Sub Delivery_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadTransaksi()
        ClearCondition()
    End Sub

    Private Sub dgvTransaksi_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTransaksi.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvTransaksi.Rows(e.RowIndex)
            Dim Price As Integer
            txtId.Text = row.Cells(0).Value
            IdTransaksi = row.Cells(0).Value
            txtClient.Text = row.Cells(1).Value
            txtTelpon.Text = row.Cells(2).Value
            Price = row.Cells(5).Value
            PriceProduct = row.Cells(3).Value
            Status = row.Cells(6).Value
            txtBayar.Text = Price.ToString("C0")
        End If
    End Sub

    Private Async Sub btnDetail_Click(sender As Object, e As EventArgs) Handles btnDetail.Click
        If txtId.Text = "" Then
            MessageBox.Show("Silakan Pilih transaksi terlebih dahulu", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        DetailTransaksi.ShowDialog()
    End Sub

    Private Async Sub btnSelesai_Click(sender As Object, e As EventArgs) Handles btnSelesai.Click
        If txtId.Text = "" Then
            MessageBox.Show("Silakan Pilih Transaksi terlebih dahulu", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Status = "SELESAI" Then
            MessageBox.Show("Pesanan Sudah di selesaikan", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        'DATA STATUS
        Dim data As New With {
        .Status = "SELESAI"
        }

        'DATA BALANCE
        Dim balance As New With {
            .Nominal = PriceProduct,
            .Action = "MASUK",
            .Description = "PEMBAYARAN " & txtId.Text & "-" & txtClient.Text
        }

        'DATA STATUS
        Dim json = JsonConvert.SerializeObject(data)
        Dim content = New StringContent(json, Encoding.UTF8, "application/json")

        'DATA BALANCE
        Dim json2 = JsonConvert.SerializeObject(balance)
        Dim profit = New StringContent(json2, Encoding.UTF8, "application/json")

        Dim client As New HttpClient
        Try

            '================================UBAH STATUS PENJUALAN=============================
            Dim respon = Await client.PutAsync($"http://202.155.95.237:5000/api/Transaction/delivery/{IdTransaksi}", content)
            If Not respon.IsSuccessStatusCode Then
                MessageBox.Show("Error saat Menyelesaikan Transaksi" & respon.StatusCode)
                Exit Sub
            End If

            '===========================MENAMBAHKAN SALDO KE BALANCE===========================
            Dim result = Await client.PostAsync("http://202.155.95.237:5000/api/balance", profit)
            If result.IsSuccessStatusCode Then
                MessageBox.Show("Berhasil Menyelesaikan Pesanan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadTransaksi()
                ClearCondition()
            Else
                MessageBox.Show(result.StatusCode)
            End If
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try
    End Sub

    Private Async Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        If txtId.Text = "" Then
            MessageBox.Show("Silakan Pilih Transaksi terlebih dahulu", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Status = "SELESAI" Then
            MessageBox.Show("Status Selesai tidak dapat di ubah lagi, Silakan hubungi admin untuk melakukan perubahan", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Status = "DIBATALKAN" Then
            MessageBox.Show("Pesanan Sudah dibatalkan!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim data As New With {
        .Status = "DIBATALKAN"
        }

        Dim json = JsonConvert.SerializeObject(data)
        Dim content = New StringContent(json, Encoding.UTF8, "application/json")
        Dim client As New HttpClient

        Try
            Dim respon = Await client.PutAsync($"http://202.155.95.237:5000/api/Transaction/delivery/{IdTransaksi}", content)
            If respon.IsSuccessStatusCode Then
                MessageBox.Show("Berhasil Membatalkan Pesanan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadTransaksi()
                ClearCondition()
            Else
                MessageBox.Show("Error" & respon.StatusCode)
            End If
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try

    End Sub

    Private Sub btnOut_Click(sender As Object, e As EventArgs) Handles btnOut.Click
        Dim dialog = MessageBox.Show("Apakah anda yakin akan keluar?", "Informasi", MessageBoxButtons.OKCancel, MessageBoxIcon.Information)
        If dialog = DialogResult.OK Then
            FormLogin.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub btnResfresh_Click(sender As Object, e As EventArgs) Handles btnResfresh.Click
        LoadTransaksi()
    End Sub
End Class