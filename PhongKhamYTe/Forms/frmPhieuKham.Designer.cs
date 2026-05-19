namespace PhongKhamYTe.Forms
{
    partial class frmPhieuKham
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabLichHomNay = new System.Windows.Forms.TabPage();
            this.pnlLichHomNay = new System.Windows.Forms.Panel();
            this.dgvLichKham = new System.Windows.Forms.DataGridView();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblThongKe = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblLoading = new System.Windows.Forms.Label();
            this.btnRefresh = new PhongKhamYTe.Controls.RoundedButton();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblNgayKham = new System.Windows.Forms.Label();
            this.tabKhamBenh = new System.Windows.Forms.TabPage();
            this.pnlKhamBenh = new System.Windows.Forms.Panel();
            this.pnlExamination = new System.Windows.Forms.Panel();
            this.lblTrieuChung = new System.Windows.Forms.Label();
            this.txtTrieuChung = new System.Windows.Forms.TextBox();
            this.lblChanDoan = new System.Windows.Forms.Label();
            this.txtChanDoan = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnLuu = new PhongKhamYTe.Controls.RoundedButton();
            this.btnInPhieuCK = new PhongKhamYTe.Controls.RoundedButton();
            this.btnKeDon = new PhongKhamYTe.Controls.RoundedButton();
            this.btnTieuSu = new PhongKhamYTe.Controls.RoundedButton();
            this.btnChuyenPhong = new PhongKhamYTe.Controls.RoundedButton();
            this.btnHuyDot = new PhongKhamYTe.Controls.RoundedButton();
            this.pnlPatientInfo = new System.Windows.Forms.Panel();
            this.lblTenBN = new System.Windows.Forms.Label();
            this.lblTenBN_Value = new System.Windows.Forms.Label();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.lblNgaySinh_Value = new System.Windows.Forms.Label();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.lblGioiTinh_Value = new System.Windows.Forms.Label();
            this.lblSoDT = new System.Windows.Forms.Label();
            this.lblSoDT_Value = new System.Windows.Forms.Label();
            this.lblMaDot = new System.Windows.Forms.Label();
            this.lblMaDot_Value = new System.Windows.Forms.Label();
            this.lblLoaiDot = new System.Windows.Forms.Label();
            this.lblLoaiDot_Value = new System.Windows.Forms.Label();
            this.tabControl.SuspendLayout();
            this.tabLichHomNay.SuspendLayout();
            this.pnlLichHomNay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichKham)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.tabKhamBenh.SuspendLayout();
            this.pnlKhamBenh.SuspendLayout();
            this.pnlExamination.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.pnlPatientInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabLichHomNay);
            this.tabControl.Controls.Add(this.tabKhamBenh);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1547, 587);
            this.tabControl.TabIndex = 0;
            // 
            // tabLichHomNay
            // 
            this.tabLichHomNay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.tabLichHomNay.Controls.Add(this.pnlLichHomNay);
            this.tabLichHomNay.Location = new System.Drawing.Point(4, 32);
            this.tabLichHomNay.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabLichHomNay.Name = "tabLichHomNay";
            this.tabLichHomNay.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabLichHomNay.Size = new System.Drawing.Size(1592, 826);
            this.tabLichHomNay.TabIndex = 0;
            this.tabLichHomNay.Text = "📅 Lịch Hôm Nay";
            // 
            // pnlLichHomNay
            // 
            this.pnlLichHomNay.BackColor = System.Drawing.Color.White;
            this.pnlLichHomNay.Controls.Add(this.dgvLichKham);
            this.pnlLichHomNay.Controls.Add(this.pnlBottom);
            this.pnlLichHomNay.Controls.Add(this.pnlTop);
            this.pnlLichHomNay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLichHomNay.Location = new System.Drawing.Point(4, 4);
            this.pnlLichHomNay.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlLichHomNay.Name = "pnlLichHomNay";
            this.pnlLichHomNay.Padding = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.pnlLichHomNay.Size = new System.Drawing.Size(1584, 818);
            this.pnlLichHomNay.TabIndex = 0;
            // 
            // dgvLichKham
            // 
            this.dgvLichKham.AllowUserToAddRows = false;
            this.dgvLichKham.AllowUserToDeleteRows = false;
            this.dgvLichKham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichKham.BackgroundColor = System.Drawing.Color.White;
            this.dgvLichKham.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLichKham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLichKham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLichKham.Location = new System.Drawing.Point(27, 123);
            this.dgvLichKham.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvLichKham.Name = "dgvLichKham";
            this.dgvLichKham.ReadOnly = true;
            this.dgvLichKham.RowHeadersVisible = false;
            this.dgvLichKham.RowHeadersWidth = 51;
            this.dgvLichKham.RowTemplate.Height = 44;
            this.dgvLichKham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLichKham.Size = new System.Drawing.Size(1530, 608);
            this.dgvLichKham.TabIndex = 2;
            this.dgvLichKham.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLichKham_CellDoubleClick);
            this.dgvLichKham.SelectionChanged += new System.EventHandler(this.dgvLichKham_SelectionChanged);
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlBottom.Controls.Add(this.lblThongKe);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(27, 731);
            this.pnlBottom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Padding = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.pnlBottom.Size = new System.Drawing.Size(1530, 62);
            this.pnlBottom.TabIndex = 1;
            // 
            // lblThongKe
            // 
            this.lblThongKe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblThongKe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblThongKe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblThongKe.Location = new System.Drawing.Point(13, 12);
            this.lblThongKe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblThongKe.Name = "lblThongKe";
            this.lblThongKe.Size = new System.Drawing.Size(1504, 38);
            this.lblThongKe.TabIndex = 0;
            this.lblThongKe.Text = "Tổng: 0 lịch | Chờ khám: 0 | Đã khám: 0";
            this.lblThongKe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.lblLoading);
            this.pnlTop.Controls.Add(this.btnRefresh);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblNgayKham);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(27, 25);
            this.pnlTop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1530, 98);
            this.pnlTop.TabIndex = 0;
            // 
            // lblLoading
            // 
            this.lblLoading.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLoading.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblLoading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblLoading.Location = new System.Drawing.Point(997, 55);
            this.lblLoading.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLoading.Name = "lblLoading";
            this.lblLoading.Size = new System.Drawing.Size(333, 28);
            this.lblLoading.TabIndex = 3;
            this.lblLoading.Text = "Đang tải...";
            this.lblLoading.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblLoading.Visible = false;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.btnRefresh.BorderColor = System.Drawing.Color.Transparent;
            this.btnRefresh.BorderRadius = 6;
            this.btnRefresh.BorderSize = 0;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1338, 15);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(192, 44);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "🔄 Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 15);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(277, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Lịch Khám Hôm Nay";
            // 
            // lblNgayKham
            // 
            this.lblNgayKham.AutoSize = true;
            this.lblNgayKham.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblNgayKham.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblNgayKham.Location = new System.Drawing.Point(3, 58);
            this.lblNgayKham.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNgayKham.Name = "lblNgayKham";
            this.lblNgayKham.Size = new System.Drawing.Size(159, 25);
            this.lblNgayKham.TabIndex = 1;
            this.lblNgayKham.Text = "Ngày: 15/05/2026";
            // 
            // tabKhamBenh
            // 
            this.tabKhamBenh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.tabKhamBenh.Controls.Add(this.pnlKhamBenh);
            this.tabKhamBenh.Location = new System.Drawing.Point(4, 32);
            this.tabKhamBenh.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabKhamBenh.Name = "tabKhamBenh";
            this.tabKhamBenh.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabKhamBenh.Size = new System.Drawing.Size(1539, 551);
            this.tabKhamBenh.TabIndex = 1;
            this.tabKhamBenh.Text = "🩺 Khám Bệnh";
            // 
            // pnlKhamBenh
            // 
            this.pnlKhamBenh.BackColor = System.Drawing.Color.White;
            this.pnlKhamBenh.Controls.Add(this.pnlExamination);
            this.pnlKhamBenh.Controls.Add(this.pnlButtons);
            this.pnlKhamBenh.Controls.Add(this.pnlPatientInfo);
            this.pnlKhamBenh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKhamBenh.Location = new System.Drawing.Point(4, 4);
            this.pnlKhamBenh.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlKhamBenh.Name = "pnlKhamBenh";
            this.pnlKhamBenh.Padding = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.pnlKhamBenh.Size = new System.Drawing.Size(1531, 543);
            this.pnlKhamBenh.TabIndex = 0;
            // 
            // pnlExamination
            // 
            this.pnlExamination.Controls.Add(this.lblTrieuChung);
            this.pnlExamination.Controls.Add(this.txtTrieuChung);
            this.pnlExamination.Controls.Add(this.lblChanDoan);
            this.pnlExamination.Controls.Add(this.txtChanDoan);
            this.pnlExamination.Controls.Add(this.lblGhiChu);
            this.pnlExamination.Controls.Add(this.txtGhiChu);
            this.pnlExamination.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlExamination.Location = new System.Drawing.Point(493, 25);
            this.pnlExamination.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlExamination.Name = "pnlExamination";
            this.pnlExamination.Padding = new System.Windows.Forms.Padding(20, 18, 20, 18);
            this.pnlExamination.Size = new System.Drawing.Size(1011, 431);
            this.pnlExamination.TabIndex = 1;
            // 
            // lblTrieuChung
            // 
            this.lblTrieuChung.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTrieuChung.Location = new System.Drawing.Point(20, 25);
            this.lblTrieuChung.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTrieuChung.Name = "lblTrieuChung";
            this.lblTrieuChung.Size = new System.Drawing.Size(133, 28);
            this.lblTrieuChung.TabIndex = 0;
            this.lblTrieuChung.Text = "Triệu chứng:";
            // 
            // txtTrieuChung
            // 
            this.txtTrieuChung.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTrieuChung.Location = new System.Drawing.Point(20, 55);
            this.txtTrieuChung.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTrieuChung.Multiline = true;
            this.txtTrieuChung.Name = "txtTrieuChung";
            this.txtTrieuChung.Size = new System.Drawing.Size(999, 122);
            this.txtTrieuChung.TabIndex = 1;
            // 
            // lblChanDoan
            // 
            this.lblChanDoan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblChanDoan.Location = new System.Drawing.Point(20, 197);
            this.lblChanDoan.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChanDoan.Name = "lblChanDoan";
            this.lblChanDoan.Size = new System.Drawing.Size(133, 28);
            this.lblChanDoan.TabIndex = 2;
            this.lblChanDoan.Text = "Chẩn đoán:";
            // 
            // txtChanDoan
            // 
            this.txtChanDoan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtChanDoan.Location = new System.Drawing.Point(20, 228);
            this.txtChanDoan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtChanDoan.Multiline = true;
            this.txtChanDoan.Name = "txtChanDoan";
            this.txtChanDoan.Size = new System.Drawing.Size(999, 122);
            this.txtChanDoan.TabIndex = 3;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGhiChu.Location = new System.Drawing.Point(20, 369);
            this.lblGhiChu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(133, 28);
            this.lblGhiChu.TabIndex = 4;
            this.lblGhiChu.Text = "Ghi chú:";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtGhiChu.Location = new System.Drawing.Point(20, 400);
            this.txtGhiChu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtGhiChu.Multiline = true;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(999, 98);
            this.txtGhiChu.TabIndex = 5;
            // 
            // pnlButtons
            // 
            this.pnlButtons.Controls.Add(this.btnLuu);
            this.pnlButtons.Controls.Add(this.btnInPhieuCK);
            this.pnlButtons.Controls.Add(this.btnKeDon);
            this.pnlButtons.Controls.Add(this.btnTieuSu);
            this.pnlButtons.Controls.Add(this.btnChuyenPhong);
            this.pnlButtons.Controls.Add(this.btnHuyDot);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Location = new System.Drawing.Point(493, 456);
            this.pnlButtons.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(1011, 62);
            this.pnlButtons.TabIndex = 2;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.btnLuu.BorderColor = System.Drawing.Color.Transparent;
            this.btnLuu.BorderRadius = 6;
            this.btnLuu.BorderSize = 0;
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(250, 12);
            this.btnLuu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(160, 44);
            this.btnLuu.TabIndex = 0;
            this.btnLuu.Text = "💾 Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnInPhieuCK
            // 
            this.btnInPhieuCK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.btnInPhieuCK.BorderColor = System.Drawing.Color.Transparent;
            this.btnInPhieuCK.BorderRadius = 6;
            this.btnInPhieuCK.BorderSize = 0;
            this.btnInPhieuCK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInPhieuCK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInPhieuCK.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnInPhieuCK.ForeColor = System.Drawing.Color.White;
            this.btnInPhieuCK.Location = new System.Drawing.Point(432, 12);
            this.btnInPhieuCK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnInPhieuCK.Name = "btnInPhieuCK";
            this.btnInPhieuCK.Size = new System.Drawing.Size(160, 44);
            this.btnInPhieuCK.TabIndex = 1;
            this.btnInPhieuCK.Text = "🖨️ In phiếu";
            this.btnInPhieuCK.UseVisualStyleBackColor = false;
            this.btnInPhieuCK.Click += new System.EventHandler(this.btnInPhieuCK_Click);
            // 
            // btnKeDon
            // 
            this.btnKeDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnKeDon.BorderColor = System.Drawing.Color.Transparent;
            this.btnKeDon.BorderRadius = 6;
            this.btnKeDon.BorderSize = 0;
            this.btnKeDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKeDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKeDon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnKeDon.ForeColor = System.Drawing.Color.White;
            this.btnKeDon.Location = new System.Drawing.Point(616, 12);
            this.btnKeDon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnKeDon.Name = "btnKeDon";
            this.btnKeDon.Size = new System.Drawing.Size(160, 44);
            this.btnKeDon.TabIndex = 2;
            this.btnKeDon.Text = "💊 Kê đơn";
            this.btnKeDon.UseVisualStyleBackColor = false;
            this.btnKeDon.Visible = false;
            this.btnKeDon.Click += new System.EventHandler(this.btnKeDon_Click);
            // 
            // btnTieuSu
            // 
            this.btnTieuSu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.btnTieuSu.BorderColor = System.Drawing.Color.Transparent;
            this.btnTieuSu.BorderRadius = 6;
            this.btnTieuSu.BorderSize = 0;
            this.btnTieuSu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTieuSu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTieuSu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTieuSu.ForeColor = System.Drawing.Color.White;
            this.btnTieuSu.Location = new System.Drawing.Point(20, 12);
            this.btnTieuSu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTieuSu.Name = "btnTieuSu";
            this.btnTieuSu.Size = new System.Drawing.Size(200, 44);
            this.btnTieuSu.TabIndex = 3;
            this.btnTieuSu.Text = "📋 Tiểu sử bệnh án";
            this.btnTieuSu.UseVisualStyleBackColor = false;
            this.btnTieuSu.Click += new System.EventHandler(this.btnTieuSu_Click);
            // 
            // btnChuyenPhong
            // 
            this.btnChuyenPhong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.btnChuyenPhong.BorderColor = System.Drawing.Color.Transparent;
            this.btnChuyenPhong.BorderRadius = 6;
            this.btnChuyenPhong.BorderSize = 0;
            this.btnChuyenPhong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChuyenPhong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChuyenPhong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnChuyenPhong.ForeColor = System.Drawing.Color.White;
            this.btnChuyenPhong.Location = new System.Drawing.Point(801, 8);
            this.btnChuyenPhong.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnChuyenPhong.Name = "btnChuyenPhong";
            this.btnChuyenPhong.Size = new System.Drawing.Size(200, 44);
            this.btnChuyenPhong.TabIndex = 4;
            this.btnChuyenPhong.Text = "🔄 Chuyển phòng";
            this.btnChuyenPhong.UseVisualStyleBackColor = false;
            this.btnChuyenPhong.Click += new System.EventHandler(this.btnChuyenPhong_Click);
            // 
            // btnHuyDot
            // 
            this.btnHuyDot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnHuyDot.BorderColor = System.Drawing.Color.Transparent;
            this.btnHuyDot.BorderRadius = 6;
            this.btnHuyDot.BorderSize = 0;
            this.btnHuyDot.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuyDot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyDot.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnHuyDot.ForeColor = System.Drawing.Color.White;
            this.btnHuyDot.Location = new System.Drawing.Point(1400, 12);
            this.btnHuyDot.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnHuyDot.Name = "btnHuyDot";
            this.btnHuyDot.Size = new System.Drawing.Size(160, 44);
            this.btnHuyDot.TabIndex = 5;
            this.btnHuyDot.Text = "❌ Hủy đợt";
            this.btnHuyDot.UseVisualStyleBackColor = false;
            this.btnHuyDot.Click += new System.EventHandler(this.btnHuyDot_Click);
            // 
            // pnlPatientInfo
            // 
            this.pnlPatientInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.pnlPatientInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPatientInfo.Controls.Add(this.lblTenBN);
            this.pnlPatientInfo.Controls.Add(this.lblTenBN_Value);
            this.pnlPatientInfo.Controls.Add(this.lblNgaySinh);
            this.pnlPatientInfo.Controls.Add(this.lblNgaySinh_Value);
            this.pnlPatientInfo.Controls.Add(this.lblGioiTinh);
            this.pnlPatientInfo.Controls.Add(this.lblGioiTinh_Value);
            this.pnlPatientInfo.Controls.Add(this.lblSoDT);
            this.pnlPatientInfo.Controls.Add(this.lblSoDT_Value);
            this.pnlPatientInfo.Controls.Add(this.lblMaDot);
            this.pnlPatientInfo.Controls.Add(this.lblMaDot_Value);
            this.pnlPatientInfo.Controls.Add(this.lblLoaiDot);
            this.pnlPatientInfo.Controls.Add(this.lblLoaiDot_Value);
            this.pnlPatientInfo.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlPatientInfo.Location = new System.Drawing.Point(27, 25);
            this.pnlPatientInfo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlPatientInfo.Name = "pnlPatientInfo";
            this.pnlPatientInfo.Padding = new System.Windows.Forms.Padding(20, 18, 20, 18);
            this.pnlPatientInfo.Size = new System.Drawing.Size(466, 493);
            this.pnlPatientInfo.TabIndex = 0;
            // 
            // lblTenBN
            // 
            this.lblTenBN.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTenBN.Location = new System.Drawing.Point(20, 25);
            this.lblTenBN.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTenBN.Name = "lblTenBN";
            this.lblTenBN.Size = new System.Drawing.Size(133, 28);
            this.lblTenBN.TabIndex = 0;
            this.lblTenBN.Text = "Tên bệnh nhân:";
            // 
            // lblTenBN_Value
            // 
            this.lblTenBN_Value.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTenBN_Value.Location = new System.Drawing.Point(20, 55);
            this.lblTenBN_Value.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTenBN_Value.Name = "lblTenBN_Value";
            this.lblTenBN_Value.Size = new System.Drawing.Size(400, 31);
            this.lblTenBN_Value.TabIndex = 1;
            this.lblTenBN_Value.Text = "-";
            // 
            // lblNgaySinh
            // 
            this.lblNgaySinh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNgaySinh.Location = new System.Drawing.Point(20, 98);
            this.lblNgaySinh.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Size = new System.Drawing.Size(133, 28);
            this.lblNgaySinh.TabIndex = 2;
            this.lblNgaySinh.Text = "Ngày sinh:";
            // 
            // lblNgaySinh_Value
            // 
            this.lblNgaySinh_Value.Location = new System.Drawing.Point(20, 129);
            this.lblNgaySinh_Value.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNgaySinh_Value.Name = "lblNgaySinh_Value";
            this.lblNgaySinh_Value.Size = new System.Drawing.Size(133, 28);
            this.lblNgaySinh_Value.TabIndex = 3;
            this.lblNgaySinh_Value.Text = "-";
            // 
            // lblGioiTinh
            // 
            this.lblGioiTinh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGioiTinh.Location = new System.Drawing.Point(20, 172);
            this.lblGioiTinh.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Size = new System.Drawing.Size(133, 28);
            this.lblGioiTinh.TabIndex = 4;
            this.lblGioiTinh.Text = "Giới tính:";
            // 
            // lblGioiTinh_Value
            // 
            this.lblGioiTinh_Value.Location = new System.Drawing.Point(20, 203);
            this.lblGioiTinh_Value.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGioiTinh_Value.Name = "lblGioiTinh_Value";
            this.lblGioiTinh_Value.Size = new System.Drawing.Size(133, 28);
            this.lblGioiTinh_Value.TabIndex = 5;
            this.lblGioiTinh_Value.Text = "-";
            // 
            // lblSoDT
            // 
            this.lblSoDT.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSoDT.Location = new System.Drawing.Point(20, 246);
            this.lblSoDT.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSoDT.Name = "lblSoDT";
            this.lblSoDT.Size = new System.Drawing.Size(133, 28);
            this.lblSoDT.TabIndex = 6;
            this.lblSoDT.Text = "Số điện thoại:";
            // 
            // lblSoDT_Value
            // 
            this.lblSoDT_Value.Location = new System.Drawing.Point(20, 277);
            this.lblSoDT_Value.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSoDT_Value.Name = "lblSoDT_Value";
            this.lblSoDT_Value.Size = new System.Drawing.Size(133, 28);
            this.lblSoDT_Value.TabIndex = 7;
            this.lblSoDT_Value.Text = "-";
            // 
            // lblMaDot
            // 
            this.lblMaDot.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMaDot.Location = new System.Drawing.Point(20, 320);
            this.lblMaDot.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMaDot.Name = "lblMaDot";
            this.lblMaDot.Size = new System.Drawing.Size(133, 28);
            this.lblMaDot.TabIndex = 8;
            this.lblMaDot.Text = "Mã đợt:";
            // 
            // lblMaDot_Value
            // 
            this.lblMaDot_Value.Location = new System.Drawing.Point(20, 351);
            this.lblMaDot_Value.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMaDot_Value.Name = "lblMaDot_Value";
            this.lblMaDot_Value.Size = new System.Drawing.Size(133, 28);
            this.lblMaDot_Value.TabIndex = 9;
            this.lblMaDot_Value.Text = "-";
            // 
            // lblLoaiDot
            // 
            this.lblLoaiDot.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLoaiDot.Location = new System.Drawing.Point(20, 394);
            this.lblLoaiDot.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLoaiDot.Name = "lblLoaiDot";
            this.lblLoaiDot.Size = new System.Drawing.Size(133, 28);
            this.lblLoaiDot.TabIndex = 10;
            this.lblLoaiDot.Text = "Loại đợt:";
            // 
            // lblLoaiDot_Value
            // 
            this.lblLoaiDot_Value.Location = new System.Drawing.Point(20, 425);
            this.lblLoaiDot_Value.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLoaiDot_Value.Name = "lblLoaiDot_Value";
            this.lblLoaiDot_Value.Size = new System.Drawing.Size(133, 28);
            this.lblLoaiDot_Value.TabIndex = 11;
            this.lblLoaiDot_Value.Text = "-";
            // 
            // frmPhieuKham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1547, 587);
            this.Controls.Add(this.tabControl);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmPhieuKham";
            this.Text = "Phiếu Khám Bệnh";
            this.Load += new System.EventHandler(this.frmPhieuKham_Load);
            this.tabControl.ResumeLayout(false);
            this.tabLichHomNay.ResumeLayout(false);
            this.pnlLichHomNay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichKham)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.tabKhamBenh.ResumeLayout(false);
            this.pnlKhamBenh.ResumeLayout(false);
            this.pnlExamination.ResumeLayout(false);
            this.pnlExamination.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            this.pnlPatientInfo.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabLichHomNay;
        private System.Windows.Forms.TabPage tabKhamBenh;
        private System.Windows.Forms.Panel pnlLichHomNay;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblNgayKham;
        private Controls.RoundedButton btnRefresh;
        private System.Windows.Forms.DataGridView dgvLichKham;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblThongKe;
        private System.Windows.Forms.Label lblLoading;
        // Tab 2 controls
        private System.Windows.Forms.Panel pnlKhamBenh;
        private System.Windows.Forms.Panel pnlPatientInfo;
        private System.Windows.Forms.Label lblTenBN;
        private System.Windows.Forms.Label lblTenBN_Value;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.Label lblNgaySinh_Value;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.Label lblGioiTinh_Value;
        private System.Windows.Forms.Label lblSoDT;
        private System.Windows.Forms.Label lblSoDT_Value;
        private System.Windows.Forms.Label lblMaDot;
        private System.Windows.Forms.Label lblMaDot_Value;
        private System.Windows.Forms.Label lblLoaiDot;
        private System.Windows.Forms.Label lblLoaiDot_Value;
        private System.Windows.Forms.Panel pnlExamination;
        private System.Windows.Forms.Label lblTrieuChung;
        private System.Windows.Forms.TextBox txtTrieuChung;
        private System.Windows.Forms.Label lblChanDoan;
        private System.Windows.Forms.TextBox txtChanDoan;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Panel pnlButtons;
        private Controls.RoundedButton btnLuu;
        private Controls.RoundedButton btnInPhieuCK;
        private Controls.RoundedButton btnKeDon;
        private Controls.RoundedButton btnTieuSu;
        private Controls.RoundedButton btnChuyenPhong;
        private Controls.RoundedButton btnHuyDot;
    }
}
