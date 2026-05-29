Imports System.Net.Http
Imports System.Text
Imports Newtonsoft.Json

Public Class FormTransaksi
    '=========================PUBLIC VARIABEL=================================
    Private HargaProduct As Decimal
    Private HargaTotal As Decimal
    Private Kekurangan As Decimal
    Private GrandTotal As Decimal
    Private KodeTrx As String
    Private KodeMutasi As Integer

    Sub GetProduct()
        Dim client As New HttpClient()
        Try
            Dim respon = client.GetAsync("http://202.155.95.237:5000//api/Transaction/Product").Result

            If respon.IsSuccessStatusCode Then
                Dim json = respon.Content.ReadAsStringAsync().Result
                Dim data = JsonConvert.DeserializeObject(Of List(Of TrxProduct))(json)
                cmbProduct.DataSource = data
                cmbProduct.DisplayMember = "ProductName"
                cmbProduct.ValueMember = "ProductID"
            End If

        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try
    End Sub
    '=========================PUBLIC VARIABEL=================================

    '==============================CLEAR CONDITION==========================
    Sub ClearText()
        cmbProduct.Text = ""
        txtJumlah.Clear()
        txtHarga.Clear()
        txtTotalBarang.Clear()
        txtDP.Clear()
    End Sub

    Sub ClearAll()
        cmbProduct.Text = ""
        txtJumlah.Clear()
        txtHarga.Clear()
        txtTotalBarang.Clear()
        txtDP.Clear()
        txtDP.Clear()
        txtFinal.Clear()
        txtTotalBayar.Clear()
        txtClient.Clear()
        txtPhone.Clear()
        dgvPesanan.Rows.Clear()
    End Sub
    '==============================CLEAR CONDITION==========================

    '=========================GENERATE TRANSAKSI============================
    Private Sub btnTrx_Click(sender As Object, e As EventArgs) Handles btnTrx.Click
        GetProduct()
        btnTrx.BackColor = Color.RoyalBlue
        btnBalance.BackColor = Color.MidnightBlue
        btnlog.BackColor = Color.MidnightBlue
        PanelNewTrx.BringToFront()
        PanelTransaksiMain.SendToBack()
        PanelUtama.SendToBack()
        LeftPanel.SendToBack()
        PanelLog.SendToBack()
    End Sub


    '=========================GENERATE TRANSAKSI============================

    '============================TRANSACTION================================

    'FUNCTION AMBIL HARGA
    Private Async Function UpdateHargaDanTotal(qty As Decimal) As Task

        Dim data = New With {
        .ProductID = cmbProduct.SelectedValue,
        .Quantity = qty
         }

        Dim json = JsonConvert.SerializeObject(data)
        Dim content = New StringContent(json, Encoding.UTF8, "application/json")

        Using client As New HttpClient()

            Dim respon = Await client.PostAsync("http://202.155.95.237:5000/api/Transaction/Harga", content)

            If respon.IsSuccessStatusCode Then

                Dim jsonstring = Await respon.Content.ReadAsStringAsync()
                Dim result = JsonConvert.DeserializeObject(Of Harga)(jsonstring)

                HargaProduct = result.Price
                HargaTotal = CDec(HargaProduct * qty)

                txtHarga.Text = HargaProduct.ToString("C0")
                txtTotalBarang.Text = HargaTotal.ToString("C0")

            Else
                txtHarga.Clear()
                txtTotalBarang.Clear()
            End If

        End Using

    End Function

    '===================================TRANSAKSI LOG MENU=========================================
    Async Sub LoadTransaksi()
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

    'TAMPILKAN HARGA DAN TOTAL HARGA
    Private Async Sub txtJumlah_TextChanged(sender As Object, e As EventArgs) Handles txtJumlah.TextChanged

        If cmbProduct.SelectedValue Is Nothing Then Exit Sub
        If txtJumlah.Text = "" Then
            txtHarga.Clear()
            txtTotalBarang.Clear()
            Exit Sub
        End If

        Dim input = txtJumlah.Text.Replace(",", ".")
        Dim qty As Decimal
        If Not Decimal.TryParse(
           input,
           Globalization.NumberStyles.Any,
           Globalization.CultureInfo.InvariantCulture, qty) Then

            MessageBox.Show("Masukan angka yang benar")
            Exit Sub
        End If

        Await UpdateHargaDanTotal(qty)

    End Sub

    Private Sub cmbProduct_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProduct.SelectedIndexChanged
        txtJumlah.Clear()
        txtHarga.Clear()
        txtTotalBarang.Clear()
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click

        Dim qty As Decimal = Decimal.Parse(txtJumlah.Text)
        Dim detailKode = "PXL" & DateTime.Now.ToString("HHss") & cmbProduct.SelectedValue

        If cmbProduct.Text = "" Or txtJumlah.Text = "" Or txtHarga.Text = "" Or txtTotalBarang.Text = "" Or txtPhone.Text = "" Or txtClient.Text = "" Then
            MessageBox.Show("Silakan masukan data pembelian terlebih dahulu", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        dgvPesanan.Rows.Add(detailKode, txtClient.Text, txtPhone.Text, cmbProduct.SelectedValue, cmbProduct.Text, qty, HargaTotal, "PROSES")

        GrandTotal = 0
        For Each row As DataGridViewRow In dgvPesanan.Rows
            If Not row.IsNewRow Then
                Dim Price As Decimal = Convert.ToDecimal(row.Cells(6).Value)
                GrandTotal += Price
                txtFinal.Text = GrandTotal.ToString("C0")
                ClearText()
            End If
        Next

        txtTotalBayar.Text = GrandTotal.ToString("C0")

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        dgvPesanan.Rows.Clear()
        txtTotalBayar.Clear()
        txtDP.Clear()
        txtFinal.Clear()
        txtClient.Clear()
        txtPhone.Clear()
    End Sub

    Private Sub txtDP_TextChanged(sender As Object, e As EventArgs) Handles txtDP.TextChanged
        If GrandTotal = 0 Then
            txtFinal.Clear()
            Exit Sub
        End If

        Dim DP As Decimal
        Dim FinalPay As Decimal
        If Decimal.TryParse(txtDP.Text, DP) Then
            FinalPay = GrandTotal - DP
            txtFinal.Text = FinalPay.ToString("C0")
            Kekurangan = FinalPay
        End If
    End Sub

    '================ INSERT DATA KE TBL TRANSAKSI ==================
    Private Async Sub btnPesan_Click(sender As Object, e As EventArgs) Handles btnPesan.Click

        If dgvPesanan.Rows.Count = 0 Or txtDP.Text = "" Then
            MessageBox.Show("Silakan Tambahkan Terlebih dahulu", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim TransaksiData As New With {
        .TransactionID = KodeTrx,
        .NamaPelanggan = txtClient.Text,
        .Telpon = txtPhone.Text,
        .Price = GrandTotal,
        .DP = CDec(txtDP.Text),
        .Kurang = Kekurangan
        }

        Dim json = JsonConvert.SerializeObject(TransaksiData)
        Dim content = New StringContent(json, Encoding.UTF8, "application/json")
        Dim client As New HttpClient
        Dim respon = Await client.PostAsync("http://202.155.95.237:5000/api/Transaction", content)
        Dim result = Await respon.Content.ReadAsStringAsync()
        Try
            If respon.IsSuccessStatusCode Then
                If Not respon.IsSuccessStatusCode Then
                    MessageBox.Show("INSERT TRANSAKSI GAGAL")
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try
        '================ INSERT DATA KE TBL TRANSAKSI ====================

        '=============== INSERT DATA KE DETAIL TRANSAKSI ==================
        For Each row As DataGridViewRow In dgvPesanan.Rows
            If Not row.IsNewRow Then

                Dim DetailData = New With {
                    .Transaction_detailID = row.Cells(0).Value,
                    .TransactionID = KodeTrx,
                    .ProductID = CInt(row.Cells(3).Value),
                    .Quantity = CDec(row.Cells(5).Value),
                    .Price = CDec(row.Cells(6).Value)
                }

                Dim jsonDetail = JsonConvert.SerializeObject(DetailData)
                Dim contentDetail = New StringContent(jsonDetail, Encoding.UTF8, "application/json")

                Dim responDetail = Await client.PostAsync("http://202.155.95.237:5000/api/Transaction/detail", contentDetail)
                Dim resultDetail = Await responDetail.Content.ReadAsStringAsync()

                If Not responDetail.IsSuccessStatusCode Then
                    MessageBox.Show("Status Code: " & responDetail.StatusCode.ToString() & vbCrLf & vbCrLf & "Detail Error:" & vbCrLf & resultDetail)
                    Exit Sub
                End If
            End If
        Next

        MessageBox.Show("Berhasil Menambahkan Pesanan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ClearAll()
        PanelNewTrx.BringToFront()
        PanelTransaksiMain.SendToBack()
    End Sub
    '================= INSERT DATA KE DETAIL TRANSAKSI =====================
    'GENERATE KODE TRX

    Private Sub NewTrx_Click_1(sender As Object, e As EventArgs) Handles NewTrx.Click
        KodeTrx = "TRX" & DateTime.Now.ToString("HHss") & dgvPesanan.Rows.Count
        PanelTransaksiMain.BringToFront()
        PanelNewTrx.SendToBack()
        PanelUtama.SendToBack()
        LeftPanel.SendToBack()
    End Sub

    Private Sub btnOut_Click(sender As Object, e As EventArgs) Handles btnOut.Click
        FormLogin.Show()
        Me.Hide()
    End Sub
    '============================TRANSACTION================================

    '======================= BALLANCE FORM MENU ============================


    Private SisaSaldo As Integer
    '=======================HITUNG SALDO OTOMATIS===========================
    Sub TotalSaldo()
        Dim Saldo As Integer = 0
        For Each row As DataGridViewRow In dgvBalance.Rows
            If Not row.IsNewRow Then
                Dim Action As String = row.Cells(2).Value.ToString()
                Dim money As Integer = CInt(row.Cells(1).Value)
                If Action = "MASUK" Then
                    Saldo += money
                ElseIf Action = "KELUAR" Then
                    Saldo -= money
                End If
                labelSaldo.Text = Saldo.ToString("C0")
                SisaSaldo = Saldo
            End If
        Next
    End Sub
    '=======================HITUNG SALDO OTOMATIS===========================


    'CLEAR TEXTBOX BALANCE
    Sub ClearTextBox()
        txtDescription.Clear()
        txtPrice.Clear()
        cmbAction.Text = ""
        KodeMutasi = 0
    End Sub

    Private Async Function LoadBalance() As Task
        Dim client As New HttpClient()
        Try
            Dim respon = Await client.GetAsync("http://202.155.95.237:5000/api/balance")
            If respon.IsSuccessStatusCode Then
                Dim json = Await respon.Content.ReadAsStringAsync()
                Dim data = JsonConvert.DeserializeObject(Of List(Of Balance))(json)
                dgvBalance.DataSource = data
                dgvBalance.Columns(0).HeaderText = "ID Mutasi"
                dgvBalance.Columns(1).HeaderText = "Nominal"
                dgvBalance.Columns(2).HeaderText = "Keterangan"
                dgvBalance.Columns(3).HeaderText = "Deskripsi"
                dgvBalance.Columns(4).HeaderText = "Diperbarui Pada"

                dgvBalance.Columns(1).DefaultCellStyle.Format = "C0"
                dgvBalance.Columns(1).DefaultCellStyle.FormatProvider = New System.Globalization.CultureInfo("id-ID")
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Function

    Private Async Sub btnBalance_Click(sehander As Object, e As EventArgs) Handles btnBalance.Click
        Await LoadBalance()
        TotalSaldo()
        ClearTextBox()
        btnTrx.BackColor = Color.MidnightBlue
        btnBalance.BackColor = Color.RoyalBlue
        btnlog.BackColor = Color.MidnightBlue
        PanelNewTrx.SendToBack()
        PanelTransaksiMain.SendToBack()
        PanelUtama.SendToBack()
        PanelBalance.BringToFront()
        PanelLog.SendToBack()
    End Sub

    Private Async Sub btnMutasi_Click(sender As Object, e As EventArgs) Handles btnMutasi.Click
        If txtDescription.Text = "" Or cmbAction.Text = "" Or txtPrice.Text = "" Then
            MessageBox.Show("Silakan isi semua field", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If cmbAction.Text = "KELUAR" And SisaSaldo < CInt(txtPrice.Text) Then
            MessageBox.Show("Saldo kurang silakan masukan nominal dibawah " & SisaSaldo.ToString("C0"), "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim dataBalance As New With {
        .Nominal = CInt(txtPrice.Text),
        .Action = cmbAction.Text,
        .Description = txtDescription.Text
        }

        Dim json = JsonConvert.SerializeObject(dataBalance)
        Dim content = New StringContent(json, Encoding.UTF8, "application/json")
        Dim client As New HttpClient()
        Try
            Dim respon = Await client.PostAsync("http://202.155.95.237:5000/api/balance", content)
            If respon.IsSuccessStatusCode Then
                Await LoadBalance()


                If cmbAction.Text = "MASUK" Then
                    MessageBox.Show("Berhasil Melakukan Mutasi", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ClearTextBox()
                Else
                    MessageBox.Show("Saldo Berhasil Ditarik", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
                TotalSaldo()
                ClearTextBox()
            Else
                MessageBox.Show("Gagal menambahkan saldo erorr code: " & respon.StatusCode)
            End If
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try
    End Sub

    '======================DATAGRIDVIEW SELECTED============================
    Private Sub dgvBalance_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBalance.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvBalance.Rows(e.RowIndex)
            KodeMutasi = row.Cells(0).Value
            txtPrice.Text = row.Cells(1).Value
            cmbAction.Text = row.Cells(2).Value
            txtDescription.Text = row.Cells(3).Value
        End If
    End Sub

    Private Async Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If KodeMutasi = 0 Then
            MessageBox.Show("Silakan Masukan data yang akan dihapus", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim dialog = MessageBox.Show("Apakah anda yakin akan menghapus data mutasi", "Informasi", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning)
        If dialog = DialogResult.Cancel Then
            Exit Sub
        End If

        Dim client As New HttpClient()
        Try
            Dim respon = Await client.DeleteAsync($"http://202.155.95.237:5000/api/balance/{KodeMutasi}")
            If respon.IsSuccessStatusCode Then
                Await LoadBalance()
                TotalSaldo()
                MessageBox.Show("Berhasil Menghapus data Mutasi", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearTextBox()
                Dim Saldo = 0
                If dgvBalance.RowCount <= 0 Then
                    Saldo = 0
                    labelSaldo.Text = Saldo.ToString("C0")
                End If
            Else
                MessageBox.Show("Gagal " & respon.StatusCode)
            End If
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try
    End Sub

    Private Sub btnlog_Click(sender As Object, e As EventArgs) Handles btnlog.Click
        LoadTransaksi()
        btnTrx.BackColor = Color.MidnightBlue
        btnBalance.BackColor = Color.MidnightBlue
        btnlog.BackColor = Color.RoyalBlue
        PanelNewTrx.SendToBack()
        PanelTransaksiMain.SendToBack()
        PanelUtama.SendToBack()
        LeftPanel.SendToBack()
        PanelLog.BringToFront()
    End Sub

    Private Sub dgvTransaksi_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTransaksi.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvTransaksi.Rows(e.RowIndex)
            txtId.Text = row.Cells(0).Value.ToString()
        End If
    End Sub

    '======================DATAGRIDVIEW SELECTED============================

    '======================= BALLANCE FORM MENU ============================
End Class