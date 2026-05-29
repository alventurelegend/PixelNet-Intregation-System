<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series1 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnTransaksi = New System.Windows.Forms.Button()
        Me.btnBalance = New System.Windows.Forms.Button()
        Me.btnTierProducts = New System.Windows.Forms.Button()
        Me.btnProducts = New System.Windows.Forms.Button()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnLogOut = New System.Windows.Forms.Button()
        Me.btnUser = New System.Windows.Forms.Button()
        Me.UserPanel = New System.Windows.Forms.Panel()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtRoleU = New System.Windows.Forms.ComboBox()
        Me.dgvUser = New System.Windows.Forms.DataGridView()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnTambah = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtAlamatU = New System.Windows.Forms.TextBox()
        Me.txtPasswordP = New System.Windows.Forms.TextBox()
        Me.txtUsernameU = New System.Windows.Forms.TextBox()
        Me.txtNameU = New System.Windows.Forms.TextBox()
        Me.ProductPanel = New System.Windows.Forms.Panel()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtKategoriProduk = New System.Windows.Forms.ComboBox()
        Me.dgvProduct = New System.Windows.Forms.DataGridView()
        Me.deleteProduk = New System.Windows.Forms.Button()
        Me.updateProduk = New System.Windows.Forms.Button()
        Me.insertProduk = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtVendor = New System.Windows.Forms.TextBox()
        Me.txtNameProduk = New System.Windows.Forms.TextBox()
        Me.TierPanel = New System.Windows.Forms.Panel()
        Me.btnNormal = New System.Windows.Forms.Button()
        Me.btnTier = New System.Windows.Forms.Button()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtMaxTier = New System.Windows.Forms.TextBox()
        Me.txtMinTier = New System.Windows.Forms.TextBox()
        Me.txtModalTier = New System.Windows.Forms.TextBox()
        Me.cmbProdukTier = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.dgvTier = New System.Windows.Forms.DataGridView()
        Me.btnDeleteTier = New System.Windows.Forms.Button()
        Me.btnUpdateTier = New System.Windows.Forms.Button()
        Me.btnInsertTier = New System.Windows.Forms.Button()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtPriceTier = New System.Windows.Forms.TextBox()
        Me.BalancePanel = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.labelSaldo = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.ChartSaldo = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.dgvBalance = New System.Windows.Forms.DataGridView()
        Me.PanelTransaksi = New System.Windows.Forms.Panel()
        Me.txtId = New System.Windows.Forms.TextBox()
        Me.btnDeleteTransaksi = New System.Windows.Forms.Button()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.dgvTransaksi = New System.Windows.Forms.DataGridView()
        Me.MainPanel = New System.Windows.Forms.Panel()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UserPanel.SuspendLayout()
        CType(Me.dgvUser, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ProductPanel.SuspendLayout()
        CType(Me.dgvProduct, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TierPanel.SuspendLayout()
        CType(Me.dgvTier, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BalancePanel.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.ChartSaldo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvBalance, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTransaksi.SuspendLayout()
        CType(Me.dgvTransaksi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MainPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Navy
        Me.Panel1.Controls.Add(Me.btnTransaksi)
        Me.Panel1.Controls.Add(Me.btnBalance)
        Me.Panel1.Controls.Add(Me.btnTierProducts)
        Me.Panel1.Controls.Add(Me.btnProducts)
        Me.Panel1.Controls.Add(Me.Label17)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Controls.Add(Me.btnLogOut)
        Me.Panel1.Controls.Add(Me.btnUser)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(235, 753)
        Me.Panel1.TabIndex = 0
        '
        'btnTransaksi
        '
        Me.btnTransaksi.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnTransaksi.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnTransaksi.ForeColor = System.Drawing.Color.White
        Me.btnTransaksi.Location = New System.Drawing.Point(12, 480)
        Me.btnTransaksi.Name = "btnTransaksi"
        Me.btnTransaksi.Size = New System.Drawing.Size(208, 46)
        Me.btnTransaksi.TabIndex = 30
        Me.btnTransaksi.Text = "Transaction Log"
        Me.btnTransaksi.UseVisualStyleBackColor = False
        '
        'btnBalance
        '
        Me.btnBalance.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnBalance.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnBalance.ForeColor = System.Drawing.Color.White
        Me.btnBalance.Location = New System.Drawing.Point(12, 420)
        Me.btnBalance.Name = "btnBalance"
        Me.btnBalance.Size = New System.Drawing.Size(208, 46)
        Me.btnBalance.TabIndex = 29
        Me.btnBalance.Text = "Finance Log"
        Me.btnBalance.UseVisualStyleBackColor = False
        '
        'btnTierProducts
        '
        Me.btnTierProducts.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnTierProducts.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnTierProducts.ForeColor = System.Drawing.Color.White
        Me.btnTierProducts.Location = New System.Drawing.Point(12, 361)
        Me.btnTierProducts.Name = "btnTierProducts"
        Me.btnTierProducts.Size = New System.Drawing.Size(208, 46)
        Me.btnTierProducts.TabIndex = 28
        Me.btnTierProducts.Text = "Tier Product"
        Me.btnTierProducts.UseVisualStyleBackColor = False
        '
        'btnProducts
        '
        Me.btnProducts.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnProducts.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnProducts.ForeColor = System.Drawing.Color.White
        Me.btnProducts.Location = New System.Drawing.Point(12, 300)
        Me.btnProducts.Name = "btnProducts"
        Me.btnProducts.Size = New System.Drawing.Size(208, 46)
        Me.btnProducts.TabIndex = 27
        Me.btnProducts.Text = "Product"
        Me.btnProducts.UseVisualStyleBackColor = False
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.White
        Me.Label17.Location = New System.Drawing.Point(62, 144)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(102, 25)
        Me.Label17.TabIndex = 26
        Me.Label17.Text = "PixelAPP"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(54, 40)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(115, 102)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 25
        Me.PictureBox1.TabStop = False
        '
        'btnLogOut
        '
        Me.btnLogOut.BackColor = System.Drawing.Color.Red
        Me.btnLogOut.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnLogOut.Font = New System.Drawing.Font("Arial", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogOut.ForeColor = System.Drawing.Color.White
        Me.btnLogOut.Location = New System.Drawing.Point(0, 703)
        Me.btnLogOut.Name = "btnLogOut"
        Me.btnLogOut.Size = New System.Drawing.Size(235, 50)
        Me.btnLogOut.TabIndex = 3
        Me.btnLogOut.Text = "Log Out"
        Me.btnLogOut.UseVisualStyleBackColor = False
        '
        'btnUser
        '
        Me.btnUser.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnUser.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnUser.ForeColor = System.Drawing.Color.White
        Me.btnUser.Location = New System.Drawing.Point(12, 241)
        Me.btnUser.Name = "btnUser"
        Me.btnUser.Size = New System.Drawing.Size(208, 46)
        Me.btnUser.TabIndex = 0
        Me.btnUser.Text = "User Control"
        Me.btnUser.UseVisualStyleBackColor = False
        '
        'UserPanel
        '
        Me.UserPanel.BackColor = System.Drawing.Color.White
        Me.UserPanel.Controls.Add(Me.Label11)
        Me.UserPanel.Controls.Add(Me.txtRoleU)
        Me.UserPanel.Controls.Add(Me.dgvUser)
        Me.UserPanel.Controls.Add(Me.btnDelete)
        Me.UserPanel.Controls.Add(Me.btnUpdate)
        Me.UserPanel.Controls.Add(Me.btnTambah)
        Me.UserPanel.Controls.Add(Me.Label5)
        Me.UserPanel.Controls.Add(Me.Label4)
        Me.UserPanel.Controls.Add(Me.Label3)
        Me.UserPanel.Controls.Add(Me.Label2)
        Me.UserPanel.Controls.Add(Me.Label1)
        Me.UserPanel.Controls.Add(Me.txtAlamatU)
        Me.UserPanel.Controls.Add(Me.txtPasswordP)
        Me.UserPanel.Controls.Add(Me.txtUsernameU)
        Me.UserPanel.Controls.Add(Me.txtNameU)
        Me.UserPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UserPanel.Location = New System.Drawing.Point(235, 0)
        Me.UserPanel.Name = "UserPanel"
        Me.UserPanel.Size = New System.Drawing.Size(947, 753)
        Me.UserPanel.TabIndex = 1
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(79, 18)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(107, 20)
        Me.Label11.TabIndex = 15
        Me.Label11.Text = "Admin/User"
        '
        'txtRoleU
        '
        Me.txtRoleU.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRoleU.FormattingEnabled = True
        Me.txtRoleU.Items.AddRange(New Object() {"ADMIN", "EDITOR", "FINANCE", "DELIVERY"})
        Me.txtRoleU.Location = New System.Drawing.Point(83, 145)
        Me.txtRoleU.Name = "txtRoleU"
        Me.txtRoleU.Size = New System.Drawing.Size(244, 33)
        Me.txtRoleU.TabIndex = 14
        '
        'dgvUser
        '
        Me.dgvUser.AllowUserToAddRows = False
        Me.dgvUser.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvUser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvUser.Location = New System.Drawing.Point(83, 290)
        Me.dgvUser.Name = "dgvUser"
        Me.dgvUser.ReadOnly = True
        Me.dgvUser.RowHeadersVisible = False
        Me.dgvUser.RowHeadersWidth = 51
        Me.dgvUser.Size = New System.Drawing.Size(789, 415)
        Me.dgvUser.TabIndex = 13
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.Red
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(676, 209)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(196, 38)
        Me.btnDelete.TabIndex = 12
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.Color.Yellow
        Me.btnUpdate.Location = New System.Drawing.Point(676, 145)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(196, 38)
        Me.btnUpdate.TabIndex = 11
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'btnTambah
        '
        Me.btnTambah.BackColor = System.Drawing.Color.DodgerBlue
        Me.btnTambah.ForeColor = System.Drawing.Color.White
        Me.btnTambah.Location = New System.Drawing.Point(676, 81)
        Me.btnTambah.Name = "btnTambah"
        Me.btnTambah.Size = New System.Drawing.Size(196, 38)
        Me.btnTambah.TabIndex = 10
        Me.btnTambah.Text = "Tambah"
        Me.btnTambah.UseVisualStyleBackColor = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(351, 122)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(61, 20)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Alamat"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(351, 58)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(83, 20)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Password"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(79, 186)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(86, 20)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Username"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(79, 122)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(43, 20)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Role"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(79, 58)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(94, 20)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Nama User"
        '
        'txtAlamatU
        '
        Me.txtAlamatU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAlamatU.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAlamatU.Location = New System.Drawing.Point(355, 145)
        Me.txtAlamatU.Multiline = True
        Me.txtAlamatU.Name = "txtAlamatU"
        Me.txtAlamatU.Size = New System.Drawing.Size(244, 38)
        Me.txtAlamatU.TabIndex = 4
        '
        'txtPasswordP
        '
        Me.txtPasswordP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPasswordP.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPasswordP.Location = New System.Drawing.Point(355, 81)
        Me.txtPasswordP.Multiline = True
        Me.txtPasswordP.Name = "txtPasswordP"
        Me.txtPasswordP.Size = New System.Drawing.Size(244, 38)
        Me.txtPasswordP.TabIndex = 3
        '
        'txtUsernameU
        '
        Me.txtUsernameU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUsernameU.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUsernameU.Location = New System.Drawing.Point(83, 209)
        Me.txtUsernameU.Multiline = True
        Me.txtUsernameU.Name = "txtUsernameU"
        Me.txtUsernameU.Size = New System.Drawing.Size(244, 38)
        Me.txtUsernameU.TabIndex = 2
        '
        'txtNameU
        '
        Me.txtNameU.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNameU.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNameU.Location = New System.Drawing.Point(83, 81)
        Me.txtNameU.Multiline = True
        Me.txtNameU.Name = "txtNameU"
        Me.txtNameU.Size = New System.Drawing.Size(244, 38)
        Me.txtNameU.TabIndex = 0
        '
        'ProductPanel
        '
        Me.ProductPanel.Controls.Add(Me.Label12)
        Me.ProductPanel.Controls.Add(Me.txtKategoriProduk)
        Me.ProductPanel.Controls.Add(Me.dgvProduct)
        Me.ProductPanel.Controls.Add(Me.deleteProduk)
        Me.ProductPanel.Controls.Add(Me.updateProduk)
        Me.ProductPanel.Controls.Add(Me.insertProduk)
        Me.ProductPanel.Controls.Add(Me.Label6)
        Me.ProductPanel.Controls.Add(Me.Label8)
        Me.ProductPanel.Controls.Add(Me.Label9)
        Me.ProductPanel.Controls.Add(Me.txtVendor)
        Me.ProductPanel.Controls.Add(Me.txtNameProduk)
        Me.ProductPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ProductPanel.Location = New System.Drawing.Point(235, 0)
        Me.ProductPanel.Name = "ProductPanel"
        Me.ProductPanel.Size = New System.Drawing.Size(947, 753)
        Me.ProductPanel.TabIndex = 15
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(79, 18)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(132, 20)
        Me.Label12.TabIndex = 16
        Me.Label12.Text = "Admin/Product"
        '
        'txtKategoriProduk
        '
        Me.txtKategoriProduk.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtKategoriProduk.FormattingEnabled = True
        Me.txtKategoriProduk.Items.AddRange(New Object() {"ADMIN", "EDITOR", "FINANCE", "DELIVERY"})
        Me.txtKategoriProduk.Location = New System.Drawing.Point(83, 154)
        Me.txtKategoriProduk.Name = "txtKategoriProduk"
        Me.txtKategoriProduk.Size = New System.Drawing.Size(244, 33)
        Me.txtKategoriProduk.TabIndex = 14
        '
        'dgvProduct
        '
        Me.dgvProduct.AllowUserToAddRows = False
        Me.dgvProduct.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvProduct.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvProduct.Location = New System.Drawing.Point(83, 290)
        Me.dgvProduct.Name = "dgvProduct"
        Me.dgvProduct.ReadOnly = True
        Me.dgvProduct.RowHeadersVisible = False
        Me.dgvProduct.RowHeadersWidth = 51
        Me.dgvProduct.Size = New System.Drawing.Size(789, 415)
        Me.dgvProduct.TabIndex = 13
        '
        'deleteProduk
        '
        Me.deleteProduk.BackColor = System.Drawing.Color.Red
        Me.deleteProduk.ForeColor = System.Drawing.Color.White
        Me.deleteProduk.Location = New System.Drawing.Point(366, 216)
        Me.deleteProduk.Name = "deleteProduk"
        Me.deleteProduk.Size = New System.Drawing.Size(196, 38)
        Me.deleteProduk.TabIndex = 12
        Me.deleteProduk.Text = "Delete"
        Me.deleteProduk.UseVisualStyleBackColor = False
        '
        'updateProduk
        '
        Me.updateProduk.BackColor = System.Drawing.Color.Yellow
        Me.updateProduk.Location = New System.Drawing.Point(366, 154)
        Me.updateProduk.Name = "updateProduk"
        Me.updateProduk.Size = New System.Drawing.Size(196, 38)
        Me.updateProduk.TabIndex = 11
        Me.updateProduk.Text = "Update"
        Me.updateProduk.UseVisualStyleBackColor = False
        '
        'insertProduk
        '
        Me.insertProduk.BackColor = System.Drawing.Color.Turquoise
        Me.insertProduk.Location = New System.Drawing.Point(366, 85)
        Me.insertProduk.Name = "insertProduk"
        Me.insertProduk.Size = New System.Drawing.Size(196, 38)
        Me.insertProduk.TabIndex = 10
        Me.insertProduk.Text = "Tambah"
        Me.insertProduk.UseVisualStyleBackColor = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(79, 191)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(62, 20)
        Me.Label6.TabIndex = 9
        Me.Label6.Text = "Vendor"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(79, 127)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(71, 20)
        Me.Label8.TabIndex = 7
        Me.Label8.Text = "Kategori"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(79, 60)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(110, 20)
        Me.Label9.TabIndex = 6
        Me.Label9.Text = "Nama Produk"
        '
        'txtVendor
        '
        Me.txtVendor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVendor.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtVendor.Location = New System.Drawing.Point(83, 216)
        Me.txtVendor.Multiline = True
        Me.txtVendor.Name = "txtVendor"
        Me.txtVendor.Size = New System.Drawing.Size(244, 38)
        Me.txtVendor.TabIndex = 4
        '
        'txtNameProduk
        '
        Me.txtNameProduk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNameProduk.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNameProduk.Location = New System.Drawing.Point(83, 83)
        Me.txtNameProduk.Multiline = True
        Me.txtNameProduk.Name = "txtNameProduk"
        Me.txtNameProduk.Size = New System.Drawing.Size(244, 38)
        Me.txtNameProduk.TabIndex = 2
        '
        'TierPanel
        '
        Me.TierPanel.Controls.Add(Me.btnNormal)
        Me.TierPanel.Controls.Add(Me.btnTier)
        Me.TierPanel.Controls.Add(Me.Label16)
        Me.TierPanel.Controls.Add(Me.Label15)
        Me.TierPanel.Controls.Add(Me.txtMaxTier)
        Me.TierPanel.Controls.Add(Me.txtMinTier)
        Me.TierPanel.Controls.Add(Me.txtModalTier)
        Me.TierPanel.Controls.Add(Me.cmbProdukTier)
        Me.TierPanel.Controls.Add(Me.Label7)
        Me.TierPanel.Controls.Add(Me.dgvTier)
        Me.TierPanel.Controls.Add(Me.btnDeleteTier)
        Me.TierPanel.Controls.Add(Me.btnUpdateTier)
        Me.TierPanel.Controls.Add(Me.btnInsertTier)
        Me.TierPanel.Controls.Add(Me.Label10)
        Me.TierPanel.Controls.Add(Me.Label13)
        Me.TierPanel.Controls.Add(Me.Label14)
        Me.TierPanel.Controls.Add(Me.txtPriceTier)
        Me.TierPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TierPanel.Location = New System.Drawing.Point(235, 0)
        Me.TierPanel.Name = "TierPanel"
        Me.TierPanel.Size = New System.Drawing.Size(947, 753)
        Me.TierPanel.TabIndex = 17
        '
        'btnNormal
        '
        Me.btnNormal.Location = New System.Drawing.Point(355, 200)
        Me.btnNormal.Name = "btnNormal"
        Me.btnNormal.Size = New System.Drawing.Size(244, 38)
        Me.btnNormal.TabIndex = 24
        Me.btnNormal.Text = "NORMAL PRODUCT"
        Me.btnNormal.UseVisualStyleBackColor = True
        '
        'btnTier
        '
        Me.btnTier.BackColor = System.Drawing.Color.White
        Me.btnTier.Location = New System.Drawing.Point(355, 131)
        Me.btnTier.Name = "btnTier"
        Me.btnTier.Size = New System.Drawing.Size(244, 38)
        Me.btnTier.TabIndex = 23
        Me.btnTier.Text = "TIER PRODUCT"
        Me.btnTier.UseVisualStyleBackColor = False
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(474, 244)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(40, 20)
        Me.Label16.TabIndex = 22
        Me.Label16.Text = "Max"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(351, 244)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(36, 20)
        Me.Label15.TabIndex = 21
        Me.Label15.Text = "Min"
        '
        'txtMaxTier
        '
        Me.txtMaxTier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMaxTier.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMaxTier.Location = New System.Drawing.Point(478, 268)
        Me.txtMaxTier.Multiline = True
        Me.txtMaxTier.Name = "txtMaxTier"
        Me.txtMaxTier.Size = New System.Drawing.Size(121, 38)
        Me.txtMaxTier.TabIndex = 20
        '
        'txtMinTier
        '
        Me.txtMinTier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMinTier.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMinTier.Location = New System.Drawing.Point(355, 268)
        Me.txtMinTier.Multiline = True
        Me.txtMinTier.Name = "txtMinTier"
        Me.txtMinTier.Size = New System.Drawing.Size(117, 38)
        Me.txtMinTier.TabIndex = 19
        '
        'txtModalTier
        '
        Me.txtModalTier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtModalTier.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtModalTier.Location = New System.Drawing.Point(83, 200)
        Me.txtModalTier.Multiline = True
        Me.txtModalTier.Name = "txtModalTier"
        Me.txtModalTier.Size = New System.Drawing.Size(244, 38)
        Me.txtModalTier.TabIndex = 18
        '
        'cmbProdukTier
        '
        Me.cmbProdukTier.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbProdukTier.FormattingEnabled = True
        Me.cmbProdukTier.Items.AddRange(New Object() {"ADMIN", "EDITOR", "FINANCE", "DELIVERY"})
        Me.cmbProdukTier.Location = New System.Drawing.Point(83, 133)
        Me.cmbProdukTier.Name = "cmbProdukTier"
        Me.cmbProdukTier.Size = New System.Drawing.Size(244, 33)
        Me.cmbProdukTier.TabIndex = 17
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(79, 18)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(171, 20)
        Me.Label7.TabIndex = 16
        Me.Label7.Text = "Admin/Tier Product"
        '
        'dgvTier
        '
        Me.dgvTier.AllowUserToAddRows = False
        Me.dgvTier.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvTier.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTier.Location = New System.Drawing.Point(83, 331)
        Me.dgvTier.Name = "dgvTier"
        Me.dgvTier.ReadOnly = True
        Me.dgvTier.RowHeadersVisible = False
        Me.dgvTier.RowHeadersWidth = 51
        Me.dgvTier.Size = New System.Drawing.Size(789, 374)
        Me.dgvTier.TabIndex = 13
        '
        'btnDeleteTier
        '
        Me.btnDeleteTier.Location = New System.Drawing.Point(676, 262)
        Me.btnDeleteTier.Name = "btnDeleteTier"
        Me.btnDeleteTier.Size = New System.Drawing.Size(196, 38)
        Me.btnDeleteTier.TabIndex = 12
        Me.btnDeleteTier.Text = "Delete"
        Me.btnDeleteTier.UseVisualStyleBackColor = True
        '
        'btnUpdateTier
        '
        Me.btnUpdateTier.Location = New System.Drawing.Point(676, 200)
        Me.btnUpdateTier.Name = "btnUpdateTier"
        Me.btnUpdateTier.Size = New System.Drawing.Size(196, 38)
        Me.btnUpdateTier.TabIndex = 11
        Me.btnUpdateTier.Text = "Update"
        Me.btnUpdateTier.UseVisualStyleBackColor = True
        '
        'btnInsertTier
        '
        Me.btnInsertTier.Location = New System.Drawing.Point(676, 131)
        Me.btnInsertTier.Name = "btnInsertTier"
        Me.btnInsertTier.Size = New System.Drawing.Size(196, 38)
        Me.btnInsertTier.TabIndex = 10
        Me.btnInsertTier.Text = "Tambah"
        Me.btnInsertTier.UseVisualStyleBackColor = True
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(79, 241)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(91, 20)
        Me.Label10.TabIndex = 9
        Me.Label10.Text = "Harga Jual"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(79, 177)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(105, 20)
        Me.Label13.TabIndex = 7
        Me.Label13.Text = "Harga Modal"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(79, 110)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(110, 20)
        Me.Label14.TabIndex = 6
        Me.Label14.Text = "Nama Produk"
        '
        'txtPriceTier
        '
        Me.txtPriceTier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPriceTier.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPriceTier.Location = New System.Drawing.Point(83, 266)
        Me.txtPriceTier.Multiline = True
        Me.txtPriceTier.Name = "txtPriceTier"
        Me.txtPriceTier.Size = New System.Drawing.Size(244, 38)
        Me.txtPriceTier.TabIndex = 4
        '
        'BalancePanel
        '
        Me.BalancePanel.BackColor = System.Drawing.Color.White
        Me.BalancePanel.Controls.Add(Me.Panel2)
        Me.BalancePanel.Controls.Add(Me.Label19)
        Me.BalancePanel.Controls.Add(Me.ChartSaldo)
        Me.BalancePanel.Controls.Add(Me.Label18)
        Me.BalancePanel.Controls.Add(Me.dgvBalance)
        Me.BalancePanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.BalancePanel.Location = New System.Drawing.Point(235, 0)
        Me.BalancePanel.Name = "BalancePanel"
        Me.BalancePanel.Size = New System.Drawing.Size(947, 753)
        Me.BalancePanel.TabIndex = 25
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Transparent
        Me.Panel2.BackgroundImage = CType(resources.GetObject("Panel2.BackgroundImage"), System.Drawing.Image)
        Me.Panel2.Controls.Add(Me.labelSaldo)
        Me.Panel2.Controls.Add(Me.Label20)
        Me.Panel2.Location = New System.Drawing.Point(622, 110)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(275, 120)
        Me.Panel2.TabIndex = 9
        '
        'labelSaldo
        '
        Me.labelSaldo.AutoSize = True
        Me.labelSaldo.Font = New System.Drawing.Font("Microsoft Sans Serif", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.labelSaldo.ForeColor = System.Drawing.Color.White
        Me.labelSaldo.Location = New System.Drawing.Point(13, 44)
        Me.labelSaldo.Name = "labelSaldo"
        Me.labelSaldo.Size = New System.Drawing.Size(90, 38)
        Me.labelSaldo.TabIndex = 1
        Me.labelSaldo.Text = "Rp 0"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.ForeColor = System.Drawing.Color.White
        Me.Label20.Location = New System.Drawing.Point(16, 15)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(56, 20)
        Me.Label20.TabIndex = 0
        Me.Label20.Text = "Saldo"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.BackColor = System.Drawing.Color.White
        Me.Label19.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.ForeColor = System.Drawing.SystemColors.AppWorkspace
        Me.Label19.Location = New System.Drawing.Point(46, 65)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(152, 25)
        Me.Label19.TabIndex = 3
        Me.Label19.Text = "Diagram Batang"
        '
        'ChartSaldo
        '
        Me.ChartSaldo.BorderlineColor = System.Drawing.Color.Black
        Me.ChartSaldo.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid
        ChartArea1.Name = "ChartArea1"
        Me.ChartSaldo.ChartAreas.Add(ChartArea1)
        Legend1.Name = "Legend1"
        Me.ChartSaldo.Legends.Add(Legend1)
        Me.ChartSaldo.Location = New System.Drawing.Point(49, 98)
        Me.ChartSaldo.Name = "ChartSaldo"
        Series1.ChartArea = "ChartArea1"
        Series1.Legend = "Legend1"
        Series1.Name = "Series1"
        Me.ChartSaldo.Series.Add(Series1)
        Me.ChartSaldo.Size = New System.Drawing.Size(338, 248)
        Me.ChartSaldo.TabIndex = 2
        Me.ChartSaldo.Text = "Chart1"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.SystemColors.AppWorkspace
        Me.Label18.Location = New System.Drawing.Point(46, 374)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(149, 25)
        Me.Label18.TabIndex = 1
        Me.Label18.Text = "Data Keuangan"
        '
        'dgvBalance
        '
        Me.dgvBalance.AllowUserToAddRows = False
        Me.dgvBalance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvBalance.BackgroundColor = System.Drawing.Color.White
        Me.dgvBalance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvBalance.Location = New System.Drawing.Point(51, 408)
        Me.dgvBalance.Name = "dgvBalance"
        Me.dgvBalance.RowHeadersVisible = False
        Me.dgvBalance.RowHeadersWidth = 51
        Me.dgvBalance.RowTemplate.Height = 24
        Me.dgvBalance.Size = New System.Drawing.Size(846, 297)
        Me.dgvBalance.TabIndex = 0
        '
        'PanelTransaksi
        '
        Me.PanelTransaksi.BackColor = System.Drawing.Color.White
        Me.PanelTransaksi.Controls.Add(Me.txtId)
        Me.PanelTransaksi.Controls.Add(Me.btnDeleteTransaksi)
        Me.PanelTransaksi.Controls.Add(Me.Label21)
        Me.PanelTransaksi.Controls.Add(Me.dgvTransaksi)
        Me.PanelTransaksi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelTransaksi.Location = New System.Drawing.Point(235, 0)
        Me.PanelTransaksi.Name = "PanelTransaksi"
        Me.PanelTransaksi.Size = New System.Drawing.Size(947, 753)
        Me.PanelTransaksi.TabIndex = 10
        '
        'txtId
        '
        Me.txtId.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtId.Location = New System.Drawing.Point(51, 220)
        Me.txtId.Name = "txtId"
        Me.txtId.ReadOnly = True
        Me.txtId.Size = New System.Drawing.Size(189, 34)
        Me.txtId.TabIndex = 3
        '
        'btnDeleteTransaksi
        '
        Me.btnDeleteTransaksi.BackColor = System.Drawing.Color.Red
        Me.btnDeleteTransaksi.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDeleteTransaksi.ForeColor = System.Drawing.Color.White
        Me.btnDeleteTransaksi.Location = New System.Drawing.Point(761, 209)
        Me.btnDeleteTransaksi.Name = "btnDeleteTransaksi"
        Me.btnDeleteTransaksi.Size = New System.Drawing.Size(133, 39)
        Me.btnDeleteTransaksi.TabIndex = 2
        Me.btnDeleteTransaksi.Text = "Hapus"
        Me.btnDeleteTransaksi.UseVisualStyleBackColor = False
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.Location = New System.Drawing.Point(48, 38)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(120, 24)
        Me.Label21.TabIndex = 1
        Me.Label21.Text = "Transaksi Log"
        '
        'dgvTransaksi
        '
        Me.dgvTransaksi.AllowUserToAddRows = False
        Me.dgvTransaksi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvTransaksi.BackgroundColor = System.Drawing.Color.White
        Me.dgvTransaksi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTransaksi.Location = New System.Drawing.Point(51, 264)
        Me.dgvTransaksi.Name = "dgvTransaksi"
        Me.dgvTransaksi.RowHeadersVisible = False
        Me.dgvTransaksi.RowHeadersWidth = 51
        Me.dgvTransaksi.RowTemplate.Height = 24
        Me.dgvTransaksi.Size = New System.Drawing.Size(843, 441)
        Me.dgvTransaksi.TabIndex = 0
        '
        'MainPanel
        '
        Me.MainPanel.BackColor = System.Drawing.Color.White
        Me.MainPanel.Controls.Add(Me.Label22)
        Me.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MainPanel.Location = New System.Drawing.Point(235, 0)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.Size = New System.Drawing.Size(947, 753)
        Me.MainPanel.TabIndex = 2
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Microsoft Sans Serif", 22.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(370, 331)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(229, 42)
        Me.Label22.TabIndex = 0
        Me.Label22.Text = "Admin Form"
        '
        'Form1
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(1182, 753)
        Me.Controls.Add(Me.PanelTransaksi)
        Me.Controls.Add(Me.MainPanel)
        Me.Controls.Add(Me.UserPanel)
        Me.Controls.Add(Me.ProductPanel)
        Me.Controls.Add(Me.BalancePanel)
        Me.Controls.Add(Me.TierPanel)
        Me.Controls.Add(Me.Panel1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pixelnet Studio"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UserPanel.ResumeLayout(False)
        Me.UserPanel.PerformLayout()
        CType(Me.dgvUser, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ProductPanel.ResumeLayout(False)
        Me.ProductPanel.PerformLayout()
        CType(Me.dgvProduct, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TierPanel.ResumeLayout(False)
        Me.TierPanel.PerformLayout()
        CType(Me.dgvTier, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BalancePanel.ResumeLayout(False)
        Me.BalancePanel.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.ChartSaldo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvBalance, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTransaksi.ResumeLayout(False)
        Me.PanelTransaksi.PerformLayout()
        CType(Me.dgvTransaksi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MainPanel.ResumeLayout(False)
        Me.MainPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnUser As Button
    Friend WithEvents UserPanel As Panel
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnTambah As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtAlamatU As TextBox
    Friend WithEvents txtPasswordP As TextBox
    Friend WithEvents txtUsernameU As TextBox
    Friend WithEvents txtNameU As TextBox
    Friend WithEvents dgvUser As DataGridView
    Friend WithEvents txtRoleU As ComboBox
    Friend WithEvents ProductPanel As Panel
    Friend WithEvents txtKategoriProduk As ComboBox
    Friend WithEvents dgvProduct As DataGridView
    Friend WithEvents deleteProduk As Button
    Friend WithEvents updateProduk As Button
    Friend WithEvents insertProduk As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtVendor As TextBox
    Friend WithEvents txtNameProduk As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents TierPanel As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents dgvTier As DataGridView
    Friend WithEvents btnDeleteTier As Button
    Friend WithEvents btnUpdateTier As Button
    Friend WithEvents btnInsertTier As Button
    Friend WithEvents Label10 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents txtPriceTier As TextBox
    Friend WithEvents txtModalTier As TextBox
    Friend WithEvents cmbProdukTier As ComboBox
    Friend WithEvents Label16 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents txtMaxTier As TextBox
    Friend WithEvents txtMinTier As TextBox
    Friend WithEvents btnNormal As Button
    Friend WithEvents btnTier As Button
    Friend WithEvents btnLogOut As Button
    Friend WithEvents Label17 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnProducts As Button
    Friend WithEvents BalancePanel As Panel
    Friend WithEvents ChartSaldo As DataVisualization.Charting.Chart
    Friend WithEvents Label18 As Label
    Friend WithEvents dgvBalance As DataGridView
    Friend WithEvents Label19 As Label
    Friend WithEvents btnBalance As Button
    Friend WithEvents btnTierProducts As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents labelSaldo As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents btnTransaksi As Button
    Friend WithEvents PanelTransaksi As Panel
    Friend WithEvents dgvTransaksi As DataGridView
    Friend WithEvents Label21 As Label
    Friend WithEvents MainPanel As Panel
    Friend WithEvents Label22 As Label
    Friend WithEvents btnDeleteTransaksi As Button
    Friend WithEvents txtId As TextBox
End Class
