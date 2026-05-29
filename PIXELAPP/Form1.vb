Imports System.Net.Http
Imports System.Text
Imports Newtonsoft.Json
Public Class Form1






    '===========================VARIABEL GLOBAL==============================
    Dim idUser As Integer = 0
    Dim idProduct As Integer = 0
    Dim tierStat = False
    Dim idTier As Integer = 0
    '===========================VARIABEL GLOBAL==============================



    '========================================USER MENU=======================

    '==========================PENGHAPUS TEXTBOX=============================
    Sub ClearTextBox()
        idUser = 0
        idProduct = 0
        txtNameU.Clear()
        txtRoleU.Text = ""
        txtAlamatU.Clear()
        txtUsernameU.Clear()
        txtPasswordP.Clear()
        txtNameProduk.Clear()
        txtKategoriProduk.Text = ""
        txtVendor.Clear()
        tierStat = False
        txtMinTier.ReadOnly = True
        txtMaxTier.ReadOnly = True
    End Sub
    '==========================PENGHAPUS TEXTBOX=============================


    'TAMPILKAN DATA USER DI DATAGRIDVIEW
    Async Sub LoadData()
        Dim client As New HttpClient()

        Try
            Dim respon = Await client.GetAsync("http://202.155.95.237:5000/api/user")
            If respon.IsSuccessStatusCode Then
                Dim json = Await respon.Content.ReadAsStringAsync()
                Dim data = JsonConvert.DeserializeObject(Of List(Of User))(json)
                dgvUser.DataSource = data
                dgvUser.Columns(0).HeaderText = "Id User"
                dgvUser.Columns(1).HeaderText = "Nama User"
                dgvUser.Columns(2).HeaderText = "Role"
                dgvUser.Columns(3).HeaderText = "Alamat"
                dgvUser.Columns(4).HeaderText = "Username"
                dgvUser.Columns(5).HeaderText = "Ditambahkan"
                dgvUser.Columns(6).HeaderText = "Diperbarui"

            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    'SHOW DATA DARI DATAGRIDVIEW KE TEXTBOX
    Private Sub dgvUser_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUser.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvUser.Rows(e.RowIndex)
            txtNameU.Text = row.Cells("Name").Value.ToString()
            txtRoleU.Text = row.Cells("Role").Value.ToString()
            txtAlamatU.Text = row.Cells("Alamat").Value.ToString()
            txtUsernameU.Text = row.Cells("Username").Value.ToString()
            idUser = CInt(row.Cells("UserID").Value)
        End If
    End Sub


    'TAMBAH USER
    Private Async Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If txtUsernameU.Text = "" Or txtPasswordP.Text = "" Or txtAlamatU.Text = "" Or txtNameU.Text = "" Or txtRoleU.Text = "" Then
            MessageBox.Show("Data User Tidak Boleh kosong")
            Exit Sub
        End If

        Dim user = New With {
        .Name = txtNameU.Text,
        .Role = txtRoleU.Text,
        .Alamat = txtAlamatU.Text,
        .Username = txtUsernameU.Text,
        .Password = txtPasswordP.Text
        }

        'AKAN MENGCONVERT OBJECT USER MENJADI JSON STRING
        Dim json = JsonConvert.SerializeObject(user)
        Dim content = New StringContent(json, Encoding.UTF8, "application/json")
        Dim client As New HttpClient()

        Try
            Dim respon = Await client.PostAsync("http://202.155.95.237:5000/api/user", content)
            Dim result = Await respon.Content.ReadAsStringAsync()


            If respon.IsSuccessStatusCode Then
                MessageBox.Show("Berhasil menambahkan User", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearTextBox()
                LoadData()
            Else
                MessageBox.Show("Username sudah terpakai silakan gunakan username yang lain!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    'DELETE USER
    Private Async Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If txtNameU.Text = "" Or txtAlamatU.Text = "" Or txtUsernameU.Text = "" Or txtRoleU.Text = "" Then
            MessageBox.Show("Pilih user yang ingin dihapus.")
            Exit Sub
        End If



        Try
            Dim confirmResult = MessageBox.Show("Apakah Anda yakin ingin menghapus user ini?", "Peringatan", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If confirmResult = DialogResult.No Then
                Exit Sub
            End If

            Dim client As New [HttpClient]
            Dim respon = Await client.DeleteAsync($"http://202.155.95.237:5000/api/User/{idUser}")

            If respon.IsSuccessStatusCode Then
                MessageBox.Show("Berhasil menghapus User", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearTextBox()
                LoadData()
            Else
                MessageBox.Show("Status Code: " & respon.StatusCode)
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    'UPDATE USER
    Private Async Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If txtNameU.Text = "" Or txtUsernameU.Text = "" Then
            MessageBox.Show("Pilih user yang ingin update.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim user = New With {
        .Name = txtNameU.Text,
        .Role = txtRoleU.Text,
        .Alamat = txtAlamatU.Text,
        .Username = txtUsernameU.Text,
        .Password = txtPasswordP.Text
        }

        Dim json = JsonConvert.SerializeObject(user)
        Dim content = New StringContent(json, Encoding.UTF8, "application/json")
        Dim client As New HttpClient()

        Try
            Dim respon = Await client.PutAsync($"http://202.155.95.237:5000/api/user/{idUser}", content)
            Dim result = Await respon.Content.ReadAsStringAsync()


            If respon.IsSuccessStatusCode Then
                MessageBox.Show("Berhasil Update data User", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearTextBox()
                LoadData()
            Else
                MessageBox.Show("Username ini sudah dipakai", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception

        End Try
    End Sub
    '========================================USER MENU=========================




    '========================================PRODUCT MENU======================
    Async Sub loadDataProduct()
        Dim client As New HttpClient()

        Try
            Dim respon = Await client.GetAsync("http://202.155.95.237:5000/api/Product")
            If respon.IsSuccessStatusCode Then
                Dim json = Await respon.Content.ReadAsStringAsync()
                Dim data = JsonConvert.DeserializeObject(Of List(Of Product))(json)
                dgvProduct.DataSource = data
                dgvProduct.Columns(0).HeaderText = "ID Product"
                dgvProduct.Columns(1).HeaderText = "Name Product"
                dgvProduct.Columns(2).HeaderText = "Kategori Name"
                dgvProduct.Columns(3).HeaderText = "Vendor"
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    'SHOW DATA KE DATAGRIDVIEW
    Private Sub dgvProduct_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProduct.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvProduct.Rows(e.RowIndex)
            txtNameProduk.Text = row.Cells("Name").Value.ToString()
            txtKategoriProduk.Text = row.Cells("KategoriName").Value.ToString()
            txtVendor.Text = row.Cells("Vendor").Value.ToString()
            idProduct = CInt(row.Cells("ProductID").Value)
        End If
    End Sub

    'TAMPILKAN KATEGORI DI COMBOBOX
    Sub LoadKategori()
        Dim client As New HttpClient()
        Try
            Dim respon = client.GetAsync("http://202.155.95.237:5000/api/Kategori").Result
            If respon.IsSuccessStatusCode Then
                Dim json = respon.Content.ReadAsStringAsync().Result
                Dim data = JsonConvert.DeserializeObject(Of List(Of Kategori))(json)
                txtKategoriProduk.DataSource = data
                txtKategoriProduk.DisplayMember = "Name"
                txtKategoriProduk.ValueMember = "KategoriID"
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    'TAMBAH PRODUCT 
    Private Async Sub insertProduk_Click(sender As Object, e As EventArgs) Handles insertProduk.Click
        If txtNameProduk.Text = "" Or txtKategoriProduk.Text = "" Or txtVendor.Text = "" Then
            MessageBox.Show("Data Produk Tidak Boleh kosong", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Dim produk = New With {
            .Name = txtNameProduk.Text.Trim(),
            .KategoriID = CInt(txtKategoriProduk.SelectedValue),
            .Vendor = txtVendor.Text.Trim()
        }

        Dim json = JsonConvert.SerializeObject(produk)
        Dim content = New StringContent(json, Encoding.UTF8, "application/json")
        Dim client As New HttpClient()

        Try
            Dim result = Await client.PostAsync("http://202.155.95.237:5000/api/Product/", content)
            Dim respon = Await result.Content.ReadAsStringAsync()

            If result.IsSuccessStatusCode Then
                MessageBox.Show("Berhasil Menambahkan Product", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearTextBox()
                loadDataProduct()
            Else
                MessageBox.Show("Gagal Menambahkan data Product silakan coba lagi!" & result.StatusCode)
            End If
        Catch ex As Exception
            MessageBox.Show("Error " & ex.Message)
        End Try
    End Sub



    'DELETE PRODUCT
    Private Async Sub deleteProduk_Click(sender As Object, e As EventArgs) Handles deleteProduk.Click
        If txtNameProduk.Text = "" Or txtKategoriProduk.Text = "" Or txtVendor.Text = "" Then
            MessageBox.Show("Pilih produk yang ingin dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Try
            Dim confirmResult = MessageBox.Show("Apakah Anda yakin ingin menghapus produk ini?", "Peringatan", MessageBoxButtons.YesNo)
            If confirmResult = DialogResult.No Then
                Exit Sub
            End If
            Dim client As New [HttpClient]
            Dim respon = Await client.DeleteAsync($"http://202.155.95.237:5000/api/Product/{idProduct}")
            If respon.IsSuccessStatusCode Then
                MessageBox.Show("Berhasil menghapus Product", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearTextBox()
                loadDataProduct()
            Else
                MessageBox.Show("Status Code: " & respon.StatusCode)
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    'UPDATE PRODUCT
    Private Async Sub updateProduk_Click(sender As Object, e As EventArgs) Handles updateProduk.Click
        If txtNameProduk.Text = "" Or txtKategoriProduk.Text = "" Or txtVendor.Text = "" Then
            MessageBox.Show("Pilih produk yang ingin diupdate.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Dim product As New With {
            .Name = txtNameProduk.Text.Trim(),
            .KategoriID = CInt(txtKategoriProduk.SelectedValue),
            .Vendor = txtVendor.Text.Trim()
        }

        Dim json = JsonConvert.SerializeObject(product)
        Dim content = New StringContent(json, Encoding.UTF8, "application/json")
        Dim client As New HttpClient()
        Dim respon = Await client.PutAsync($"http://202.155.95.237:5000/api/Product/{idProduct}", content)

        If respon.IsSuccessStatusCode Then
            MessageBox.Show("Berhasil Update data Product", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearTextBox()
            loadDataProduct()
        Else
            MessageBox.Show("Gagal Update data Product silakan coba lagi!" & respon.StatusCode)
        End If

    End Sub

    '====================================END OF PRODUCT MENU=======================================

    '======================================TIER PRODUCT MENU=======================================
    'CLEAR CONDITION
    Sub ClearText()
        idTier = 0
        cmbProdukTier.Text = ""
        txtModalTier.Clear()
        txtMinTier.Clear()
        txtMaxTier.Clear()
        txtPriceTier.Clear()
        btnTier.BackColor = Color.White
        btnNormal.BackColor = Color.White
        Label15.Visible = False
        Label16.Visible = False
        txtMinTier.Visible = False
        txtMaxTier.Visible = False
    End Sub

    Sub LoadProductData()
        Dim client As New HttpClient
        Try
            Dim respon = client.GetAsync("http://202.155.95.237:5000/api/Product").Result

            If respon.IsSuccessStatusCode Then
                Dim json = respon.Content.ReadAsStringAsync().Result
                Dim data = JsonConvert.DeserializeObject(Of List(Of Tier))(json)
                cmbProdukTier.DataSource = data
                cmbProdukTier.DisplayMember = "Name"
                cmbProdukTier.ValueMember = "ProductID"
            End If
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try
    End Sub

    Private Sub btnTier_Click(sender As Object, e As EventArgs) Handles btnTier.Click
        tierStat = True
        btnTier.BackColor = Color.DeepSkyBlue
        btnNormal.BackColor = Color.White
        txtMinTier.Visible = True
        txtMaxTier.Visible = True
        txtMinTier.ReadOnly = False
        txtMaxTier.ReadOnly = False
        Label15.Visible = True
        Label16.Visible = True
    End Sub

    Private Sub btnNormal_Click(sender As Object, e As EventArgs) Handles btnNormal.Click
        tierStat = False
        btnTier.BackColor = Color.White
        btnNormal.BackColor = Color.DeepSkyBlue
        Label15.Visible = False
        Label16.Visible = False
        txtMinTier.Visible = False
        txtMaxTier.Visible = False
    End Sub



    'GET ALL TIER
    Async Sub LoadDataTier()
        Dim client As New HttpClient()
        Dim result = Await client.GetAsync("http://202.155.95.237:5000/api/Tier")
        If result.IsSuccessStatusCode Then
            Dim json = Await result.Content.ReadAsStringAsync()
            Dim data = JsonConvert.DeserializeObject(Of List(Of TierModelGet))(json)
            dgvTier.DataSource = data

            'CONVERT KE INDONESIA CURRENCY
            dgvTier.Columns(5).DefaultCellStyle.Format = "C0"
            dgvTier.Columns(5).DefaultCellStyle.FormatProvider = New System.Globalization.CultureInfo("id-ID")

            dgvTier.Columns(6).DefaultCellStyle.Format = "C0"
            dgvTier.Columns(6).DefaultCellStyle.FormatProvider = New System.Globalization.CultureInfo("id-ID")
        End If
    End Sub

    'POST
    Private Async Sub btnInsertTier_Click(sender As Object, e As EventArgs) Handles btnInsertTier.Click
        If cmbProdukTier.Text = "" Or txtModalTier.Text = "" Or txtPriceTier.Text = "" Then
            MessageBox.Show("Silakan lengkapi semua field terlebih dahulu", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Select Case tierStat
            Case True
                Dim productTier = New With {
                .ProductID = cmbProdukTier.SelectedValue,
                .minQty = CInt(txtMinTier.Text),
                .maxQty = CInt(txtMaxTier.Text),
                .Modal = CInt(txtModalTier.Text),
                .Price = CInt(txtPriceTier.Text)
                }
                Dim json = JsonConvert.SerializeObject(productTier)
                Dim content = New StringContent(json, Encoding.UTF8, "application/json")
                Dim client As New HttpClient()

                Dim respon = Await client.PostAsync("http://202.155.95.237:5000/api/tier", content)
                If respon.IsSuccessStatusCode Then
                    MessageBox.Show("Berhasil menambahkan Product Tier", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ClearText()
                    LoadDataTier()
                Else
                    MessageBox.Show("Peringatan", "Gagal menambahkan Product Tier, silakan ulangi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

            Case False
                Dim productTier = New With {
               .ProductID = cmbProdukTier.SelectedValue,
               .minQty = CInt(1),
               .maxQty = CInt(19999),
               .Modal = CInt(txtModalTier.Text),
               .Price = CInt(txtPriceTier.Text)
               }
                Dim json = JsonConvert.SerializeObject(productTier)
                Dim content = New StringContent(json, Encoding.UTF8, "application/json")
                Dim client As New HttpClient()

                Dim respon = Await client.PostAsync("http://202.155.95.237:5000/api/tier", content)
                If respon.IsSuccessStatusCode Then
                    MessageBox.Show("Berhasil menambahkan Product Tier", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ClearText()
                    LoadDataTier()
                Else
                    MessageBox.Show("Peringatan", "Gagal menambahkan Product Tier, silakan ulangi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
        End Select
    End Sub

    'SHOW DGV
    Private Sub dgvTier_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTier.CellContentClick
        If e.RowIndex >= 0 Then
            txtMinTier.Visible = True
            txtMaxTier.Visible = True
            Label15.Visible = True
            Label16.Visible = True
            Dim row As DataGridViewRow = dgvTier.Rows(e.RowIndex)
            idTier = CInt(row.Cells(0).Value)
            cmbProdukTier.Text = row.Cells(1).Value
            txtMinTier.Text = row.Cells(3).Value
            txtMaxTier.Text = row.Cells(4).Value
            txtModalTier.Text = row.Cells(5).Value
            txtPriceTier.Text = row.Cells(6).Value
        End If
    End Sub

    'DELETE TIER
    Private Async Sub btnDeleteTier_Click(sender As Object, e As EventArgs) Handles btnDeleteTier.Click
        If cmbProdukTier.Text = "" Then
            MessageBox.Show("Silakan pilih Tier Product Terlebih dahulu", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim dlg = MessageBox.Show("Apakah anda yakin akan menghapus tier", "Peringatan", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning)
        If dlg = DialogResult.Cancel Then
            Exit Sub
        End If

        Dim client As New HttpClient
        Try
            Dim result = Await client.DeleteAsync($"http://202.155.95.237:5000/api/tier/{idTier}")
            If result.IsSuccessStatusCode Then
                MessageBox.Show("Berhasil Menghapus ProductTier", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadDataTier()
                ClearText()
            Else
                MessageBox.Show(result.StatusCode)
            End If
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try
    End Sub

    'UPDATE TIER
    Private Async Sub btnUpdateTier_Click(sender As Object, e As EventArgs) Handles btnUpdateTier.Click
        If cmbProdukTier.Text = "" Or txtModalTier.Text = "" Or txtPriceTier.Text = "" Then
            MessageBox.Show("Silakan Pilih Tier yang akan di update", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim tierData As New With {
        .ProductID = cmbProdukTier.SelectedValue,
        .minQty = txtMinTier.Text,
        .maxQty = txtMaxTier.Text,
        .Modal = txtModalTier.Text,
        .Price = txtPriceTier.Text
        }

        Dim json = JsonConvert.SerializeObject(tierData)
        Dim content = New StringContent(json, Encoding.UTF8, "application/json")
        Dim client As New HttpClient

        Dim respon = Await client.PutAsync($"http://202.155.95.237:5000/api/tier/{idTier}", content)
        Try
            If respon.IsSuccessStatusCode Then
                MessageBox.Show("Berhasil Update Tier Product", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearText()
                LoadDataTier()
            Else
                MessageBox.Show("Gagal Update tier Product", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try

    End Sub



    '======================================TIER PRODUCT MENU=======================================


    '==========================BUTTON PERPINDAHAN MENU APLIKASI====================================
    Private Sub btnUser_Click(sender As Object, e As EventArgs) Handles btnUser.Click
        ClearTextBox()
        LoadData()

        'ATUR POSISI PANEL
        ProductPanel.SendToBack()
        TierPanel.SendToBack()
        BalancePanel.SendToBack()
        UserPanel.BringToFront()
        PanelTransaksi.SendToBack()

        'SEMBUNYIKAN PANEL
        BalancePanel.Visible = False
        ProductPanel.Visible = False
        TierPanel.Visible = False
        UserPanel.Visible = True
        PanelTransaksi.Visible = False

        'WARNA BUTTON
        btnUser.BackColor = Color.DodgerBlue
        btnProducts.BackColor = Color.MidnightBlue
        btnTierProducts.BackColor = Color.MidnightBlue
        btnBalance.BackColor = Color.MidnightBlue
        btnTransaksi.BackColor = Color.MidnightBlue

        Application.DoEvents()
        Task.Delay(50)
    End Sub

    Private Sub btnProducts_Click(sender As Object, e As EventArgs) Handles btnProducts.Click
        ClearTextBox()
        loadDataProduct()
        LoadKategori()

        'ATUR POSISI PANEL
        ProductPanel.BringToFront()
        UserPanel.SendToBack()
        BalancePanel.SendToBack()
        TierPanel.SendToBack()
        PanelTransaksi.SendToBack()

        'SEMBUNYIKAN PANEL
        ProductPanel.Visible = True
        TierPanel.Visible = False
        UserPanel.Visible = False
        BalancePanel.Visible = False
        PanelTransaksi.Visible = False

        'WARNA BUTTON
        btnUser.BackColor = Color.MidnightBlue
        btnProducts.BackColor = Color.DodgerBlue
        btnTierProducts.BackColor = Color.MidnightBlue
        btnBalance.BackColor = Color.MidnightBlue
        btnTransaksi.BackColor = Color.MidnightBlue

        Application.DoEvents()
        Task.Delay(50)
    End Sub

    Private Sub btnTierProducts_Click(sender As Object, e As EventArgs) Handles btnTierProducts.Click
        LoadProductData()
        LoadDataTier()
        ClearText()

        'ATUR POSISI PANEL
        ProductPanel.SendToBack()
        UserPanel.SendToBack()
        BalancePanel.SendToBack()
        TierPanel.BringToFront()
        PanelTransaksi.SendToBack()

        'SEMBUNYIKAN PANEL
        ProductPanel.Visible = False
        TierPanel.Visible = True
        UserPanel.Visible = False
        BalancePanel.Visible = False
        PanelTransaksi.Visible = False

        'WARNA BUTTON
        btnUser.BackColor = Color.MidnightBlue
        btnProducts.BackColor = Color.MidnightBlue
        btnTierProducts.BackColor = Color.DodgerBlue
        btnBalance.BackColor = Color.MidnightBlue
        btnTransaksi.BackColor = Color.MidnightBlue


        Application.DoEvents()
        Task.Delay(50)
    End Sub

    Private Async Sub btnBalance_Click(sender As Object, e As EventArgs) Handles btnBalance.Click
        Await LoadBalance()
        LoadChart()

        'ATUR POSISI PANEL
        ProductPanel.SendToBack()
        UserPanel.SendToBack()
        TierPanel.SendToBack()
        BalancePanel.BringToFront()
        PanelTransaksi.SendToBack()

        'SEMBUNYIKAN PANEL
        ProductPanel.Visible = False
        TierPanel.Visible = False
        UserPanel.Visible = False
        BalancePanel.Visible = True
        PanelTransaksi.Visible = False

        'WARNA BUTTON
        btnUser.BackColor = Color.MidnightBlue
        btnProducts.BackColor = Color.MidnightBlue
        btnTierProducts.BackColor = Color.MidnightBlue
        btnBalance.BackColor = Color.DodgerBlue
        btnTransaksi.BackColor = Color.MidnightBlue
    End Sub

    Private Sub btnTransaksi_Click(sender As Object, e As EventArgs) Handles btnTransaksi.Click
        LoadTransaksi()

        'ATUR POSISI PANEL
        ProductPanel.SendToBack()
        UserPanel.SendToBack()
        TierPanel.SendToBack()
        BalancePanel.SendToBack()
        PanelTransaksi.BringToFront()

        'SEMBUNYIKAN PANEL
        ProductPanel.Visible = False
        TierPanel.Visible = False
        UserPanel.Visible = False
        BalancePanel.Visible = False
        PanelTransaksi.Visible = True

        'WARNA BUTTON
        btnUser.BackColor = Color.MidnightBlue
        btnProducts.BackColor = Color.MidnightBlue
        btnTierProducts.BackColor = Color.MidnightBlue
        btnBalance.BackColor = Color.MidnightBlue
        btnTransaksi.BackColor = Color.DodgerBlue
    End Sub

    Private Sub btnLogOut_Click(sender As Object, e As EventArgs) Handles btnLogOut.Click
        Dim dlg = MessageBox.Show("Apakah anda yakin akan log out?", "Informasi", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
        If dlg = DialogResult.OK Then
            FormLogin.Show()
            Me.Hide()
        End If
    End Sub
    '==========================BUTTON PERPINDAHAN MENU APLIKASI====================================

    '======================================BALANCE MENU============================================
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

    Sub LoadChart()
        Dim totalmasuk As Integer = 0
        Dim totalkeluar As Integer = 0
        Dim Saldo As Integer = 0

        For Each row As DataGridViewRow In dgvBalance.Rows
            Dim Action As String = row.Cells("Action").Value
            Dim Nominal As Integer = CInt(row.Cells("Nominal").Value)

            If Action = "MASUK" Then
                totalmasuk += Nominal
            ElseIf Action = "KELUAR" Then
                totalkeluar += Nominal
            End If

        Next

        ChartSaldo.Series.Clear()
        ChartSaldo.ChartAreas.Clear()

        ChartSaldo.ChartAreas.Add("Area1")
        ChartSaldo.Series.Add("Data Mutasi")
        ChartSaldo.Series("Data Mutasi").ChartType = DataVisualization.Charting.SeriesChartType.Column

        ChartSaldo.ChartAreas(0).AxisY.LabelStyle.Format = "C0"
        ChartSaldo.Series("Data Mutasi").Points.AddXY("MASUK", totalmasuk)
        ChartSaldo.Series("Data Mutasi").Points.AddXY("KELUAR", totalkeluar)

        Saldo = totalmasuk - totalkeluar
        labelSaldo.Text = Saldo.ToString("C0")
    End Sub
    '======================================BALANCE MENU============================================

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

    Private Sub dgvTransaksi_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTransaksi.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvTransaksi.Rows(e.RowIndex)
            txtId.Text = row.Cells(0).Value.ToString()
        End If
    End Sub


    'HAPUS TRANSAKSI
    Private Sub btnDeleteTransaksi_Click(sender As Object, e As EventArgs) Handles btnDeleteTransaksi.Click
        If txtId.Text = "" Then
            MessageBox.Show("Pilih transaksi yang ingin dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim idTransaksi As String = txtId.Text

        Try
            Using client As New HttpClient()
                ' Ganti URL sesuai IP VPS + endpoint DELETE
                Dim response = client.DeleteAsync($"http://202.155.95.237:5000/api/Transaction/transaksi/{idTransaksi}").Result

                If response.IsSuccessStatusCode Then
                    MessageBox.Show("Transaksi berhasil dihapus!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    LoadTransaksi()
                Else
                    MessageBox.Show("Gagal menghapus transaksi: " & response.ReasonPhrase, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        txtId.Clear()
    End Sub


    '===================================TRANSAKSI LOG MENU=========================================

End Class
