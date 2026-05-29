<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormTransaksi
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormTransaksi))
        Me.dgvPesanan = New System.Windows.Forms.DataGridView()
        Me.IdTransaksi = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Pelanggan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Telpon = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.productID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Product = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Qty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Price = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Status = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txtHarga = New System.Windows.Forms.TextBox()
        Me.cmbProduct = New System.Windows.Forms.ComboBox()
        Me.txtJumlah = New System.Windows.Forms.TextBox()
        Me.txtTotalBayar = New System.Windows.Forms.TextBox()
        Me.btnPesan = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtDP = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.txtClient = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtPhone = New System.Windows.Forms.TextBox()
        Me.btnTambah = New System.Windows.Forms.Button()
        Me.txtTotalBarang = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtFinal = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.PanelTransaksiMain = New System.Windows.Forms.Panel()
        Me.btnTrx = New System.Windows.Forms.Button()
        Me.LeftPanel = New System.Windows.Forms.Panel()
        Me.btnlog = New System.Windows.Forms.Button()
        Me.btnBalance = New System.Windows.Forms.Button()
        Me.btnOut = New System.Windows.Forms.Button()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.PanelNewTrx = New System.Windows.Forms.Panel()
        Me.NewTrx = New System.Windows.Forms.Button()
        Me.PanelUtama = New System.Windows.Forms.Panel()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.PanelBalance = New System.Windows.Forms.Panel()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.cmbAction = New System.Windows.Forms.ComboBox()
        Me.btnMutasi = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.labelSaldo = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.dgvBalance = New System.Windows.Forms.DataGridView()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.PanelLog = New System.Windows.Forms.Panel()
        Me.txtId = New System.Windows.Forms.TextBox()
        Me.btnDeleteTransaksi = New System.Windows.Forms.Button()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.dgvTransaksi = New System.Windows.Forms.DataGridView()
        CType(Me.dgvPesanan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTransaksiMain.SuspendLayout()
        Me.LeftPanel.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelNewTrx.SuspendLayout()
        Me.PanelUtama.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelBalance.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.dgvBalance, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelLog.SuspendLayout()
        CType(Me.dgvTransaksi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvPesanan
        '
        Me.dgvPesanan.AllowUserToAddRows = False
        Me.dgvPesanan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPesanan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPesanan.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.IdTransaksi, Me.Pelanggan, Me.Telpon, Me.productID, Me.Product, Me.Qty, Me.Price, Me.Status})
        Me.dgvPesanan.Location = New System.Drawing.Point(19, 297)
        Me.dgvPesanan.Name = "dgvPesanan"
        Me.dgvPesanan.RowHeadersVisible = False
        Me.dgvPesanan.RowHeadersWidth = 51
        Me.dgvPesanan.RowTemplate.Height = 24
        Me.dgvPesanan.Size = New System.Drawing.Size(897, 199)
        Me.dgvPesanan.TabIndex = 1
        '
        'IdTransaksi
        '
        Me.IdTransaksi.HeaderText = "Transaction ID"
        Me.IdTransaksi.MinimumWidth = 6
        Me.IdTransaksi.Name = "IdTransaksi"
        '
        'Pelanggan
        '
        Me.Pelanggan.HeaderText = "Pelanggan"
        Me.Pelanggan.MinimumWidth = 6
        Me.Pelanggan.Name = "Pelanggan"
        '
        'Telpon
        '
        Me.Telpon.HeaderText = "Telepon"
        Me.Telpon.MinimumWidth = 6
        Me.Telpon.Name = "Telpon"
        '
        'productID
        '
        Me.productID.HeaderText = "Product ID"
        Me.productID.MinimumWidth = 6
        Me.productID.Name = "productID"
        '
        'Product
        '
        Me.Product.HeaderText = "Product"
        Me.Product.MinimumWidth = 6
        Me.Product.Name = "Product"
        '
        'Qty
        '
        Me.Qty.HeaderText = "Qty"
        Me.Qty.MinimumWidth = 6
        Me.Qty.Name = "Qty"
        '
        'Price
        '
        Me.Price.HeaderText = "Price"
        Me.Price.MinimumWidth = 6
        Me.Price.Name = "Price"
        '
        'Status
        '
        Me.Status.HeaderText = "Status"
        Me.Status.MinimumWidth = 6
        Me.Status.Name = "Status"
        '
        'txtHarga
        '
        Me.txtHarga.Location = New System.Drawing.Point(19, 240)
        Me.txtHarga.Multiline = True
        Me.txtHarga.Name = "txtHarga"
        Me.txtHarga.Size = New System.Drawing.Size(110, 32)
        Me.txtHarga.TabIndex = 2
        '
        'cmbProduct
        '
        Me.cmbProduct.FormattingEnabled = True
        Me.cmbProduct.Location = New System.Drawing.Point(19, 109)
        Me.cmbProduct.Name = "cmbProduct"
        Me.cmbProduct.Size = New System.Drawing.Size(226, 24)
        Me.cmbProduct.TabIndex = 3
        '
        'txtJumlah
        '
        Me.txtJumlah.Location = New System.Drawing.Point(19, 163)
        Me.txtJumlah.Multiline = True
        Me.txtJumlah.Name = "txtJumlah"
        Me.txtJumlah.Size = New System.Drawing.Size(226, 32)
        Me.txtJumlah.TabIndex = 4
        '
        'txtTotalBayar
        '
        Me.txtTotalBayar.Location = New System.Drawing.Point(710, 530)
        Me.txtTotalBayar.Multiline = True
        Me.txtTotalBayar.Name = "txtTotalBayar"
        Me.txtTotalBayar.Size = New System.Drawing.Size(206, 32)
        Me.txtTotalBayar.TabIndex = 8
        '
        'btnPesan
        '
        Me.btnPesan.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnPesan.Font = New System.Drawing.Font("Arial Rounded MT Bold", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPesan.ForeColor = System.Drawing.Color.White
        Me.btnPesan.Location = New System.Drawing.Point(19, 642)
        Me.btnPesan.Name = "btnPesan"
        Me.btnPesan.Size = New System.Drawing.Size(110, 50)
        Me.btnPesan.TabIndex = 9
        Me.btnPesan.Text = "Pesan"
        Me.btnPesan.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(19, 87)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(93, 16)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "Product Name"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(19, 221)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(45, 16)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "Harga"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(19, 144)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(50, 16)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "Jumlah"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(49, 228)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(0, 16)
        Me.Label4.TabIndex = 13
        '
        'txtDP
        '
        Me.txtDP.Location = New System.Drawing.Point(710, 593)
        Me.txtDP.Multiline = True
        Me.txtDP.Name = "txtDP"
        Me.txtDP.Size = New System.Drawing.Size(206, 32)
        Me.txtDP.TabIndex = 14
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(707, 571)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(26, 16)
        Me.Label5.TabIndex = 15
        Me.Label5.Text = "DP"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(707, 510)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(77, 16)
        Me.Label6.TabIndex = 16
        Me.Label6.Text = "Total Bayar"
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.Yellow
        Me.btnClear.Font = New System.Drawing.Font("Arial Rounded MT Bold", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.Black
        Me.btnClear.Location = New System.Drawing.Point(135, 642)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(110, 51)
        Me.btnClear.TabIndex = 17
        Me.btnClear.Text = "Clear Order"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'txtClient
        '
        Me.txtClient.Location = New System.Drawing.Point(19, 530)
        Me.txtClient.Multiline = True
        Me.txtClient.Name = "txtClient"
        Me.txtClient.Size = New System.Drawing.Size(226, 32)
        Me.txtClient.TabIndex = 18
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(16, 508)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(113, 16)
        Me.Label7.TabIndex = 19
        Me.Label7.Text = "Nama Pelanggan"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(16, 577)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(79, 16)
        Me.Label8.TabIndex = 21
        Me.Label8.Text = "No Telepon"
        '
        'txtPhone
        '
        Me.txtPhone.Location = New System.Drawing.Point(19, 596)
        Me.txtPhone.Multiline = True
        Me.txtPhone.Name = "txtPhone"
        Me.txtPhone.Size = New System.Drawing.Size(226, 32)
        Me.txtPhone.TabIndex = 20
        '
        'btnTambah
        '
        Me.btnTambah.BackColor = System.Drawing.Color.Green
        Me.btnTambah.Font = New System.Drawing.Font("Arial Rounded MT Bold", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTambah.ForeColor = System.Drawing.Color.White
        Me.btnTambah.Location = New System.Drawing.Point(857, 240)
        Me.btnTambah.Name = "btnTambah"
        Me.btnTambah.Size = New System.Drawing.Size(59, 51)
        Me.btnTambah.TabIndex = 22
        Me.btnTambah.Text = "+"
        Me.btnTambah.UseVisualStyleBackColor = False
        '
        'txtTotalBarang
        '
        Me.txtTotalBarang.Location = New System.Drawing.Point(135, 240)
        Me.txtTotalBarang.Multiline = True
        Me.txtTotalBarang.Name = "txtTotalBarang"
        Me.txtTotalBarang.Size = New System.Drawing.Size(110, 32)
        Me.txtTotalBarang.TabIndex = 24
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(132, 221)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(79, 16)
        Me.Label9.TabIndex = 25
        Me.Label9.Text = "Total Harga"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(707, 636)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(70, 16)
        Me.Label10.TabIndex = 27
        Me.Label10.Text = "Total Final"
        '
        'txtFinal
        '
        Me.txtFinal.Location = New System.Drawing.Point(710, 656)
        Me.txtFinal.Multiline = True
        Me.txtFinal.Name = "txtFinal"
        Me.txtFinal.Size = New System.Drawing.Size(206, 32)
        Me.txtFinal.TabIndex = 26
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(18, 21)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(85, 24)
        Me.Label11.TabIndex = 28
        Me.Label11.Text = "Transaksi"
        '
        'PanelTransaksiMain
        '
        Me.PanelTransaksiMain.BackColor = System.Drawing.Color.White
        Me.PanelTransaksiMain.Controls.Add(Me.Label10)
        Me.PanelTransaksiMain.Controls.Add(Me.Label11)
        Me.PanelTransaksiMain.Controls.Add(Me.txtFinal)
        Me.PanelTransaksiMain.Controls.Add(Me.Label9)
        Me.PanelTransaksiMain.Controls.Add(Me.txtTotalBarang)
        Me.PanelTransaksiMain.Controls.Add(Me.Label8)
        Me.PanelTransaksiMain.Controls.Add(Me.btnTambah)
        Me.PanelTransaksiMain.Controls.Add(Me.txtPhone)
        Me.PanelTransaksiMain.Controls.Add(Me.Label7)
        Me.PanelTransaksiMain.Controls.Add(Me.txtClient)
        Me.PanelTransaksiMain.Controls.Add(Me.btnClear)
        Me.PanelTransaksiMain.Controls.Add(Me.Label6)
        Me.PanelTransaksiMain.Controls.Add(Me.Label5)
        Me.PanelTransaksiMain.Controls.Add(Me.txtDP)
        Me.PanelTransaksiMain.Controls.Add(Me.Label4)
        Me.PanelTransaksiMain.Controls.Add(Me.Label3)
        Me.PanelTransaksiMain.Controls.Add(Me.Label2)
        Me.PanelTransaksiMain.Controls.Add(Me.Label1)
        Me.PanelTransaksiMain.Controls.Add(Me.btnPesan)
        Me.PanelTransaksiMain.Controls.Add(Me.txtTotalBayar)
        Me.PanelTransaksiMain.Controls.Add(Me.txtJumlah)
        Me.PanelTransaksiMain.Controls.Add(Me.cmbProduct)
        Me.PanelTransaksiMain.Controls.Add(Me.txtHarga)
        Me.PanelTransaksiMain.Controls.Add(Me.dgvPesanan)
        Me.PanelTransaksiMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelTransaksiMain.Location = New System.Drawing.Point(241, 0)
        Me.PanelTransaksiMain.Name = "PanelTransaksiMain"
        Me.PanelTransaksiMain.Size = New System.Drawing.Size(941, 753)
        Me.PanelTransaksiMain.TabIndex = 29
        '
        'btnTrx
        '
        Me.btnTrx.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnTrx.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnTrx.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTrx.ForeColor = System.Drawing.Color.White
        Me.btnTrx.Location = New System.Drawing.Point(12, 322)
        Me.btnTrx.Name = "btnTrx"
        Me.btnTrx.Size = New System.Drawing.Size(219, 48)
        Me.btnTrx.TabIndex = 22
        Me.btnTrx.Text = "Transaksi"
        Me.btnTrx.UseVisualStyleBackColor = False
        '
        'LeftPanel
        '
        Me.LeftPanel.BackColor = System.Drawing.Color.Navy
        Me.LeftPanel.Controls.Add(Me.btnlog)
        Me.LeftPanel.Controls.Add(Me.btnBalance)
        Me.LeftPanel.Controls.Add(Me.btnOut)
        Me.LeftPanel.Controls.Add(Me.Label12)
        Me.LeftPanel.Controls.Add(Me.PictureBox1)
        Me.LeftPanel.Controls.Add(Me.btnTrx)
        Me.LeftPanel.Dock = System.Windows.Forms.DockStyle.Left
        Me.LeftPanel.Location = New System.Drawing.Point(0, 0)
        Me.LeftPanel.Name = "LeftPanel"
        Me.LeftPanel.Size = New System.Drawing.Size(241, 753)
        Me.LeftPanel.TabIndex = 0
        '
        'btnlog
        '
        Me.btnlog.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnlog.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnlog.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnlog.ForeColor = System.Drawing.Color.White
        Me.btnlog.Location = New System.Drawing.Point(12, 430)
        Me.btnlog.Name = "btnlog"
        Me.btnlog.Size = New System.Drawing.Size(219, 48)
        Me.btnlog.TabIndex = 27
        Me.btnlog.Text = "Log Transaksi"
        Me.btnlog.UseVisualStyleBackColor = False
        '
        'btnBalance
        '
        Me.btnBalance.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnBalance.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnBalance.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBalance.ForeColor = System.Drawing.Color.White
        Me.btnBalance.Location = New System.Drawing.Point(12, 376)
        Me.btnBalance.Name = "btnBalance"
        Me.btnBalance.Size = New System.Drawing.Size(219, 48)
        Me.btnBalance.TabIndex = 26
        Me.btnBalance.Text = "Balance"
        Me.btnBalance.UseVisualStyleBackColor = False
        '
        'btnOut
        '
        Me.btnOut.BackColor = System.Drawing.Color.Red
        Me.btnOut.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnOut.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOut.ForeColor = System.Drawing.Color.White
        Me.btnOut.Location = New System.Drawing.Point(0, 705)
        Me.btnOut.Name = "btnOut"
        Me.btnOut.Size = New System.Drawing.Size(241, 48)
        Me.btnOut.TabIndex = 25
        Me.btnOut.Text = "Log Out"
        Me.btnOut.UseVisualStyleBackColor = False
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.White
        Me.Label12.Location = New System.Drawing.Point(66, 135)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(102, 25)
        Me.Label12.TabIndex = 24
        Me.Label12.Text = "PixelAPP"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(58, 31)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(115, 102)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 23
        Me.PictureBox1.TabStop = False
        '
        'PanelNewTrx
        '
        Me.PanelNewTrx.BackColor = System.Drawing.Color.White
        Me.PanelNewTrx.Controls.Add(Me.NewTrx)
        Me.PanelNewTrx.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelNewTrx.Location = New System.Drawing.Point(241, 0)
        Me.PanelNewTrx.Name = "PanelNewTrx"
        Me.PanelNewTrx.Size = New System.Drawing.Size(941, 753)
        Me.PanelNewTrx.TabIndex = 29
        '
        'NewTrx
        '
        Me.NewTrx.BackColor = System.Drawing.Color.DarkTurquoise
        Me.NewTrx.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NewTrx.ForeColor = System.Drawing.Color.White
        Me.NewTrx.Location = New System.Drawing.Point(365, 322)
        Me.NewTrx.Name = "NewTrx"
        Me.NewTrx.Size = New System.Drawing.Size(219, 67)
        Me.NewTrx.TabIndex = 23
        Me.NewTrx.Text = "New Trx"
        Me.NewTrx.UseVisualStyleBackColor = False
        '
        'PanelUtama
        '
        Me.PanelUtama.BackColor = System.Drawing.Color.White
        Me.PanelUtama.Controls.Add(Me.PictureBox2)
        Me.PanelUtama.Controls.Add(Me.Label13)
        Me.PanelUtama.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelUtama.Location = New System.Drawing.Point(241, 0)
        Me.PanelUtama.Name = "PanelUtama"
        Me.PanelUtama.Size = New System.Drawing.Size(941, 753)
        Me.PanelUtama.TabIndex = 30
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(434, 242)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(100, 100)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 1
        Me.PictureBox2.TabStop = False
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(273, 375)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(431, 38)
        Me.Label13.TabIndex = 0
        Me.Label13.Text = "Finance Menu | PIXELAPP"
        '
        'PanelBalance
        '
        Me.PanelBalance.BackColor = System.Drawing.Color.White
        Me.PanelBalance.Controls.Add(Me.btnDelete)
        Me.PanelBalance.Controls.Add(Me.cmbAction)
        Me.PanelBalance.Controls.Add(Me.btnMutasi)
        Me.PanelBalance.Controls.Add(Me.Panel1)
        Me.PanelBalance.Controls.Add(Me.Label18)
        Me.PanelBalance.Controls.Add(Me.Label17)
        Me.PanelBalance.Controls.Add(Me.Label16)
        Me.PanelBalance.Controls.Add(Me.txtPrice)
        Me.PanelBalance.Controls.Add(Me.txtDescription)
        Me.PanelBalance.Controls.Add(Me.dgvBalance)
        Me.PanelBalance.Controls.Add(Me.Label15)
        Me.PanelBalance.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelBalance.Location = New System.Drawing.Point(241, 0)
        Me.PanelBalance.Name = "PanelBalance"
        Me.PanelBalance.Size = New System.Drawing.Size(941, 753)
        Me.PanelBalance.TabIndex = 3
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.Red
        Me.btnDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(720, 279)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(171, 37)
        Me.btnDelete.TabIndex = 13
        Me.btnDelete.Text = "Hapus Transaksi"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'cmbAction
        '
        Me.cmbAction.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbAction.FormattingEnabled = True
        Me.cmbAction.Items.AddRange(New Object() {"MASUK", "KELUAR"})
        Me.cmbAction.Location = New System.Drawing.Point(53, 173)
        Me.cmbAction.Name = "cmbAction"
        Me.cmbAction.Size = New System.Drawing.Size(219, 37)
        Me.cmbAction.TabIndex = 12
        '
        'btnMutasi
        '
        Me.btnMutasi.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnMutasi.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMutasi.ForeColor = System.Drawing.Color.White
        Me.btnMutasi.Location = New System.Drawing.Point(720, 235)
        Me.btnMutasi.Name = "btnMutasi"
        Me.btnMutasi.Size = New System.Drawing.Size(171, 37)
        Me.btnMutasi.TabIndex = 9
        Me.btnMutasi.Text = "Mutasi"
        Me.btnMutasi.UseVisualStyleBackColor = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Panel1.BackgroundImage = CType(resources.GetObject("Panel1.BackgroundImage"), System.Drawing.Image)
        Me.Panel1.Controls.Add(Me.labelSaldo)
        Me.Panel1.Controls.Add(Me.Label19)
        Me.Panel1.Location = New System.Drawing.Point(349, 109)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(275, 120)
        Me.Panel1.TabIndex = 8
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
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.ForeColor = System.Drawing.Color.White
        Me.Label19.Location = New System.Drawing.Point(16, 15)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(56, 20)
        Me.Label19.TabIndex = 0
        Me.Label19.Text = "Saldo"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(49, 218)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(48, 20)
        Me.Label18.TabIndex = 7
        Me.Label18.Text = "Price"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(49, 150)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(56, 20)
        Me.Label17.TabIndex = 6
        Me.Label17.Text = "Action"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(49, 86)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(95, 20)
        Me.Label16.TabIndex = 5
        Me.Label16.Text = "Description"
        '
        'txtPrice
        '
        Me.txtPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrice.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPrice.Location = New System.Drawing.Point(52, 238)
        Me.txtPrice.Multiline = True
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(220, 34)
        Me.txtPrice.TabIndex = 4
        '
        'txtDescription
        '
        Me.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDescription.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDescription.Location = New System.Drawing.Point(52, 107)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(220, 34)
        Me.txtDescription.TabIndex = 2
        '
        'dgvBalance
        '
        Me.dgvBalance.AllowUserToAddRows = False
        Me.dgvBalance.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvBalance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvBalance.BackgroundColor = System.Drawing.Color.White
        Me.dgvBalance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvBalance.Location = New System.Drawing.Point(52, 322)
        Me.dgvBalance.Name = "dgvBalance"
        Me.dgvBalance.RowHeadersVisible = False
        Me.dgvBalance.RowHeadersWidth = 51
        Me.dgvBalance.RowTemplate.Height = 24
        Me.dgvBalance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvBalance.Size = New System.Drawing.Size(839, 387)
        Me.dgvBalance.TabIndex = 1
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(26, 22)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(107, 29)
        Me.Label15.TabIndex = 0
        Me.Label15.Text = "Balance"
        '
        'PanelLog
        '
        Me.PanelLog.BackColor = System.Drawing.Color.White
        Me.PanelLog.Controls.Add(Me.txtId)
        Me.PanelLog.Controls.Add(Me.btnDeleteTransaksi)
        Me.PanelLog.Controls.Add(Me.Label21)
        Me.PanelLog.Controls.Add(Me.dgvTransaksi)
        Me.PanelLog.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelLog.Location = New System.Drawing.Point(241, 0)
        Me.PanelLog.Name = "PanelLog"
        Me.PanelLog.Size = New System.Drawing.Size(941, 753)
        Me.PanelLog.TabIndex = 14
        '
        'txtId
        '
        Me.txtId.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtId.Location = New System.Drawing.Point(50, 225)
        Me.txtId.Name = "txtId"
        Me.txtId.ReadOnly = True
        Me.txtId.Size = New System.Drawing.Size(189, 34)
        Me.txtId.TabIndex = 7
        '
        'btnDeleteTransaksi
        '
        Me.btnDeleteTransaksi.BackColor = System.Drawing.Color.Red
        Me.btnDeleteTransaksi.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDeleteTransaksi.ForeColor = System.Drawing.Color.White
        Me.btnDeleteTransaksi.Location = New System.Drawing.Point(760, 214)
        Me.btnDeleteTransaksi.Name = "btnDeleteTransaksi"
        Me.btnDeleteTransaksi.Size = New System.Drawing.Size(133, 39)
        Me.btnDeleteTransaksi.TabIndex = 6
        Me.btnDeleteTransaksi.Text = "Hapus"
        Me.btnDeleteTransaksi.UseVisualStyleBackColor = False
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.Location = New System.Drawing.Point(47, 43)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(120, 24)
        Me.Label21.TabIndex = 5
        Me.Label21.Text = "Transaksi Log"
        '
        'dgvTransaksi
        '
        Me.dgvTransaksi.AllowUserToAddRows = False
        Me.dgvTransaksi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvTransaksi.BackgroundColor = System.Drawing.Color.White
        Me.dgvTransaksi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTransaksi.Location = New System.Drawing.Point(50, 269)
        Me.dgvTransaksi.Name = "dgvTransaksi"
        Me.dgvTransaksi.RowHeadersVisible = False
        Me.dgvTransaksi.RowHeadersWidth = 51
        Me.dgvTransaksi.RowTemplate.Height = 24
        Me.dgvTransaksi.Size = New System.Drawing.Size(843, 441)
        Me.dgvTransaksi.TabIndex = 4
        '
        'FormTransaksi
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit
        Me.ClientSize = New System.Drawing.Size(1182, 753)
        Me.Controls.Add(Me.PanelUtama)
        Me.Controls.Add(Me.PanelLog)
        Me.Controls.Add(Me.PanelBalance)
        Me.Controls.Add(Me.PanelTransaksiMain)
        Me.Controls.Add(Me.PanelNewTrx)
        Me.Controls.Add(Me.LeftPanel)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "FormTransaksi"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form Transaksi"
        CType(Me.dgvPesanan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTransaksiMain.ResumeLayout(False)
        Me.PanelTransaksiMain.PerformLayout()
        Me.LeftPanel.ResumeLayout(False)
        Me.LeftPanel.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelNewTrx.ResumeLayout(False)
        Me.PanelUtama.ResumeLayout(False)
        Me.PanelUtama.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelBalance.ResumeLayout(False)
        Me.PanelBalance.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.dgvBalance, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelLog.ResumeLayout(False)
        Me.PanelLog.PerformLayout()
        CType(Me.dgvTransaksi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents dgvPesanan As DataGridView
    Friend WithEvents txtHarga As TextBox
    Friend WithEvents cmbProduct As ComboBox
    Friend WithEvents txtJumlah As TextBox
    Friend WithEvents txtTotalBayar As TextBox
    Friend WithEvents btnPesan As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtDP As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents btnClear As Button
    Friend WithEvents txtClient As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents txtTotalBarang As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents txtFinal As TextBox
    Friend WithEvents IdTransaksi As DataGridViewTextBoxColumn
    Friend WithEvents Pelanggan As DataGridViewTextBoxColumn
    Friend WithEvents Telpon As DataGridViewTextBoxColumn
    Friend WithEvents productID As DataGridViewTextBoxColumn
    Friend WithEvents Product As DataGridViewTextBoxColumn
    Friend WithEvents Qty As DataGridViewTextBoxColumn
    Friend WithEvents Price As DataGridViewTextBoxColumn
    Friend WithEvents Status As DataGridViewTextBoxColumn
    Friend WithEvents Label11 As Label
    Friend WithEvents PanelTransaksiMain As Panel
    Friend WithEvents btnTrx As Button
    Friend WithEvents LeftPanel As Panel
    Friend WithEvents PanelNewTrx As Panel
    Friend WithEvents NewTrx As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label12 As Label
    Friend WithEvents btnOut As Button
    Friend WithEvents PanelUtama As Panel
    Friend WithEvents btnBalance As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label13 As Label
    Friend WithEvents PanelBalance As Panel
    Friend WithEvents Label15 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents dgvBalance As DataGridView
    Friend WithEvents btnMutasi As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label18 As Label
    Friend WithEvents labelSaldo As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents cmbAction As ComboBox
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnlog As Button
    Friend WithEvents PanelLog As Panel
    Friend WithEvents txtId As TextBox
    Friend WithEvents btnDeleteTransaksi As Button
    Friend WithEvents Label21 As Label
    Friend WithEvents dgvTransaksi As DataGridView
End Class
