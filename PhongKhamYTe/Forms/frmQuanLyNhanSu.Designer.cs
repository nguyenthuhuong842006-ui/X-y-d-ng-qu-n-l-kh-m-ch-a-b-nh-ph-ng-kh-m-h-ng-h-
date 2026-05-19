namespace PhongKhamYTe.Forms
{
    partial class frmQuanLyNhanSu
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
            this.tabBenhNhan = new System.Windows.Forms.TabPage();
            this.pnlBenhNhan = new System.Windows.Forms.Panel();
            this.dgvBenhNhan = new System.Windows.Forms.DataGridView();
            this.pnlBenhNhanTop = new System.Windows.Forms.Panel();
            this.btnThemBenhNhan = new PhongKhamYTe.Controls.RoundedButton();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBenhNhanFilter = new System.Windows.Forms.Panel();
            this.btnResetFilter = new PhongKhamYTe.Controls.RoundedButton();
            this.dtpNgaySinhDen = new System.Windows.Forms.DateTimePicker();
            this.dtpNgaySinhTu = new System.Windows.Forms.DateTimePicker();
            this.cbTrangThai = new System.Windows.Forms.ComboBox();
            this.cbGioiTinh = new System.Windows.Forms.ComboBox();
            this.lblNgaySinhDen = new System.Windows.Forms.Label();
            this.lblNgaySinhTu = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.tabBacSi = new System.Windows.Forms.TabPage();
            this.pnlBacSi = new System.Windows.Forms.Panel();
            this.dgvBacSi = new System.Windows.Forms.DataGridView();
            this.pnlBacSiTop = new System.Windows.Forms.Panel();
            this.btnThemBacSi = new PhongKhamYTe.Controls.RoundedButton();
            this.txtTimBacSi = new System.Windows.Forms.TextBox();
            this.lblTitleBacSi = new System.Windows.Forms.Label();
            this.pnlBacSiFilter = new System.Windows.Forms.Panel();
            this.btnResetFilterBacSi = new PhongKhamYTe.Controls.RoundedButton();
            this.cbFilterTrangThaiBacSi = new System.Windows.Forms.ComboBox();
            this.cbFilterGioiTinhBacSi = new System.Windows.Forms.ComboBox();
            this.cbFilterLoaiBacSi = new System.Windows.Forms.ComboBox();
            this.cbFilterChuyenKhoa = new System.Windows.Forms.ComboBox();
            this.lblFilterTrangThaiBacSi = new System.Windows.Forms.Label();
            this.lblFilterGioiTinhBacSi = new System.Windows.Forms.Label();
            this.lblFilterLoaiBacSi = new System.Windows.Forms.Label();
            this.lblFilterChuyenKhoa = new System.Windows.Forms.Label();
            this.tabLeTan = new System.Windows.Forms.TabPage();
            this.pnlLeTan = new System.Windows.Forms.Panel();
            this.dgvLeTan = new System.Windows.Forms.DataGridView();
            this.pnlLeTanTop = new System.Windows.Forms.Panel();
            this.btnThemLeTan = new PhongKhamYTe.Controls.RoundedButton();
            this.txtTimLeTan = new System.Windows.Forms.TextBox();
            this.lblTitleLeTan = new System.Windows.Forms.Label();
            this.pnlLeTanFilter = new System.Windows.Forms.Panel();
            this.btnResetFilterLeTan = new PhongKhamYTe.Controls.RoundedButton();
            this.cbFilterTrangThaiLeTan = new System.Windows.Forms.ComboBox();
            this.lblFilterTrangThaiLeTan = new System.Windows.Forms.Label();
            this.tabQuanLy = new System.Windows.Forms.TabPage();
            this.pnlQuanLy = new System.Windows.Forms.Panel();
            this.dgvQuanLy = new System.Windows.Forms.DataGridView();
            this.pnlQuanLyTop = new System.Windows.Forms.Panel();
            this.btnThemQuanLy = new PhongKhamYTe.Controls.RoundedButton();
            this.txtTimQuanLy = new System.Windows.Forms.TextBox();
            this.lblTitleQuanLy = new System.Windows.Forms.Label();
            this.pnlQuanLyFilter = new System.Windows.Forms.Panel();
            this.btnResetFilterQuanLy = new PhongKhamYTe.Controls.RoundedButton();
            this.cbFilterTrangThaiQuanLy = new System.Windows.Forms.ComboBox();
            this.lblFilterTrangThaiQuanLy = new System.Windows.Forms.Label();
            this.tabControl.SuspendLayout();
            this.tabBenhNhan.SuspendLayout();
            this.pnlBenhNhan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBenhNhan)).BeginInit();
            this.pnlBenhNhanTop.SuspendLayout();
            this.pnlBenhNhanFilter.SuspendLayout();
            this.tabBacSi.SuspendLayout();
            this.pnlBacSi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBacSi)).BeginInit();
            this.pnlBacSiTop.SuspendLayout();
            this.pnlBacSiFilter.SuspendLayout();
            this.tabLeTan.SuspendLayout();
            this.pnlLeTan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeTan)).BeginInit();
            this.pnlLeTanTop.SuspendLayout();
            this.pnlLeTanFilter.SuspendLayout();
            this.tabQuanLy.SuspendLayout();
            this.pnlQuanLy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuanLy)).BeginInit();
            this.pnlQuanLyTop.SuspendLayout();
            this.pnlQuanLyFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabBenhNhan);
            this.tabControl.Controls.Add(this.tabBacSi);
            this.tabControl.Controls.Add(this.tabLeTan);
            this.tabControl.Controls.Add(this.tabQuanLy);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1200, 700);
            this.tabControl.TabIndex = 0;
            // 
            // tabBenhNhan
            // 
            this.tabBenhNhan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.tabBenhNhan.Controls.Add(this.pnlBenhNhan);
            this.tabBenhNhan.Location = new System.Drawing.Point(4, 26);
            this.tabBenhNhan.Name = "tabBenhNhan";
            this.tabBenhNhan.Padding = new System.Windows.Forms.Padding(3);
            this.tabBenhNhan.Size = new System.Drawing.Size(1192, 670);
            this.tabBenhNhan.TabIndex = 0;
            this.tabBenhNhan.Text = "👤 Bệnh nhân";
            // 
            // pnlBenhNhan
            // 
            this.pnlBenhNhan.BackColor = System.Drawing.Color.White;
            this.pnlBenhNhan.Controls.Add(this.dgvBenhNhan);
            this.pnlBenhNhan.Controls.Add(this.pnlBenhNhanFilter);
            this.pnlBenhNhan.Controls.Add(this.pnlBenhNhanTop);
            this.pnlBenhNhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBenhNhan.Location = new System.Drawing.Point(3, 3);
            this.pnlBenhNhan.Name = "pnlBenhNhan";
            this.pnlBenhNhan.Padding = new System.Windows.Forms.Padding(20);
            this.pnlBenhNhan.Size = new System.Drawing.Size(1186, 664);
            this.pnlBenhNhan.TabIndex = 0;
            // 
            // dgvBenhNhan
            // 
            this.dgvBenhNhan.AllowUserToAddRows = false;
            this.dgvBenhNhan.AllowUserToDeleteRows = false;
            this.dgvBenhNhan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBenhNhan.BackgroundColor = System.Drawing.Color.White;
            this.dgvBenhNhan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBenhNhan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBenhNhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBenhNhan.Location = new System.Drawing.Point(20, 180);
            this.dgvBenhNhan.Name = "dgvBenhNhan";
            this.dgvBenhNhan.ReadOnly = true;
            this.dgvBenhNhan.RowHeadersVisible = false;
            this.dgvBenhNhan.RowTemplate.Height = 44;
            this.dgvBenhNhan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBenhNhan.Size = new System.Drawing.Size(1146, 464);
            this.dgvBenhNhan.TabIndex = 2;
            this.dgvBenhNhan.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBenhNhan_CellContentClick);
            // 
            // pnlBenhNhanTop
            // 
            this.pnlBenhNhanTop.Controls.Add(this.btnThemBenhNhan);
            this.pnlBenhNhanTop.Controls.Add(this.txtTimKiem);
            this.pnlBenhNhanTop.Controls.Add(this.lblTitle);
            this.pnlBenhNhanTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBenhNhanTop.Location = new System.Drawing.Point(20, 20);
            this.pnlBenhNhanTop.Name = "pnlBenhNhanTop";
            this.pnlBenhNhanTop.Size = new System.Drawing.Size(1146, 60);
            this.pnlBenhNhanTop.TabIndex = 0;
            // 
            // btnThemBenhNhan
            // 
            this.btnThemBenhNhan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThemBenhNhan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.btnThemBenhNhan.BorderColor = System.Drawing.Color.Transparent;
            this.btnThemBenhNhan.BorderRadius = 6;
            this.btnThemBenhNhan.BorderSize = 0;
            this.btnThemBenhNhan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemBenhNhan.FlatAppearance.BorderSize = 0;
            this.btnThemBenhNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemBenhNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemBenhNhan.ForeColor = System.Drawing.Color.White;
            this.btnThemBenhNhan.Location = new System.Drawing.Point(996, 12);
            this.btnThemBenhNhan.Name = "btnThemBenhNhan";
            this.btnThemBenhNhan.Size = new System.Drawing.Size(150, 36);
            this.btnThemBenhNhan.TabIndex = 2;
            this.btnThemBenhNhan.Text = "➕ Thêm mới";
            this.btnThemBenhNhan.UseVisualStyleBackColor = false;
            this.btnThemBenhNhan.Click += new System.EventHandler(this.btnThemBenhNhan_Click);
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimKiem.ForeColor = System.Drawing.Color.Gray;
            this.txtTimKiem.Location = new System.Drawing.Point(400, 15);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(580, 25);
            this.txtTimKiem.TabIndex = 1;
            this.txtTimKiem.Text = "🔍 Tìm theo tên, CCCD hoặc SĐT...";
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            this.txtTimKiem.Enter += new System.EventHandler(this.txtTimKiem_Enter);
            this.txtTimKiem.Leave += new System.EventHandler(this.txtTimKiem_Leave);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(250, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Quản Lý Bệnh Nhân";
            // 
            // pnlBenhNhanFilter
            // 
            this.pnlBenhNhanFilter.Controls.Add(this.btnResetFilter);
            this.pnlBenhNhanFilter.Controls.Add(this.dtpNgaySinhDen);
            this.pnlBenhNhanFilter.Controls.Add(this.dtpNgaySinhTu);
            this.pnlBenhNhanFilter.Controls.Add(this.cbTrangThai);
            this.pnlBenhNhanFilter.Controls.Add(this.cbGioiTinh);
            this.pnlBenhNhanFilter.Controls.Add(this.lblNgaySinhDen);
            this.pnlBenhNhanFilter.Controls.Add(this.lblNgaySinhTu);
            this.pnlBenhNhanFilter.Controls.Add(this.lblTrangThai);
            this.pnlBenhNhanFilter.Controls.Add(this.lblGioiTinh);
            this.pnlBenhNhanFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBenhNhanFilter.Location = new System.Drawing.Point(20, 80);
            this.pnlBenhNhanFilter.Name = "pnlBenhNhanFilter";
            this.pnlBenhNhanFilter.Size = new System.Drawing.Size(1146, 100);
            this.pnlBenhNhanFilter.TabIndex = 1;
            // 
            // btnResetFilter
            // 
            this.btnResetFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnResetFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.btnResetFilter.BorderColor = System.Drawing.Color.Transparent;
            this.btnResetFilter.BorderRadius = 6;
            this.btnResetFilter.BorderSize = 0;
            this.btnResetFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetFilter.FlatAppearance.BorderSize = 0;
            this.btnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetFilter.ForeColor = System.Drawing.Color.White;
            this.btnResetFilter.Location = new System.Drawing.Point(996, 32);
            this.btnResetFilter.Name = "btnResetFilter";
            this.btnResetFilter.Size = new System.Drawing.Size(150, 36);
            this.btnResetFilter.TabIndex = 8;
            this.btnResetFilter.Text = "↺ Reset bộ lọc";
            this.btnResetFilter.UseVisualStyleBackColor = false;
            this.btnResetFilter.Click += new System.EventHandler(this.btnResetFilter_Click);
            // 
            // dtpNgaySinhDen
            // 
            this.dtpNgaySinhDen.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinhDen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpNgaySinhDen.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinhDen.Location = new System.Drawing.Point(700, 60);
            this.dtpNgaySinhDen.Name = "dtpNgaySinhDen";
            this.dtpNgaySinhDen.Size = new System.Drawing.Size(200, 25);
            this.dtpNgaySinhDen.TabIndex = 7;
            this.dtpNgaySinhDen.ValueChanged += new System.EventHandler(this.ApplyFilter);
            // 
            // dtpNgaySinhTu
            // 
            this.dtpNgaySinhTu.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinhTu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpNgaySinhTu.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinhTu.Location = new System.Drawing.Point(400, 60);
            this.dtpNgaySinhTu.Name = "dtpNgaySinhTu";
            this.dtpNgaySinhTu.Size = new System.Drawing.Size(200, 25);
            this.dtpNgaySinhTu.TabIndex = 6;
            this.dtpNgaySinhTu.ValueChanged += new System.EventHandler(this.ApplyFilter);
            // 
            // cbTrangThai
            // 
            this.cbTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbTrangThai.FormattingEnabled = true;
            this.cbTrangThai.Items.AddRange(new object[] {
            "Tất cả",
            "Hoạt động",
            "Ngừng hoạt động"});
            this.cbTrangThai.Location = new System.Drawing.Point(700, 15);
            this.cbTrangThai.Name = "cbTrangThai";
            this.cbTrangThai.Size = new System.Drawing.Size(200, 25);
            this.cbTrangThai.TabIndex = 5;
            this.cbTrangThai.SelectedIndexChanged += new System.EventHandler(this.ApplyFilter);
            // 
            // cbGioiTinh
            // 
            this.cbGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbGioiTinh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbGioiTinh.FormattingEnabled = true;
            this.cbGioiTinh.Items.AddRange(new object[] {
            "Tất cả",
            "Nam",
            "Nữ"});
            this.cbGioiTinh.Location = new System.Drawing.Point(400, 15);
            this.cbGioiTinh.Name = "cbGioiTinh";
            this.cbGioiTinh.Size = new System.Drawing.Size(200, 25);
            this.cbGioiTinh.TabIndex = 4;
            this.cbGioiTinh.SelectedIndexChanged += new System.EventHandler(this.ApplyFilter);
            // 
            // lblNgaySinhDen
            // 
            this.lblNgaySinhDen.AutoSize = true;
            this.lblNgaySinhDen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNgaySinhDen.Location = new System.Drawing.Point(620, 63);
            this.lblNgaySinhDen.Name = "lblNgaySinhDen";
            this.lblNgaySinhDen.Size = new System.Drawing.Size(74, 19);
            this.lblNgaySinhDen.TabIndex = 3;
            this.lblNgaySinhDen.Text = "Đến ngày:";
            // 
            // lblNgaySinhTu
            // 
            this.lblNgaySinhTu.AutoSize = true;
            this.lblNgaySinhTu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNgaySinhTu.Location = new System.Drawing.Point(300, 63);
            this.lblNgaySinhTu.Name = "lblNgaySinhTu";
            this.lblNgaySinhTu.Size = new System.Drawing.Size(94, 19);
            this.lblNgaySinhTu.TabIndex = 2;
            this.lblNgaySinhTu.Text = "Ngày sinh từ:";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTrangThai.Location = new System.Drawing.Point(620, 18);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(79, 19);
            this.lblTrangThai.TabIndex = 1;
            this.lblTrangThai.Text = "Trạng thái:";
            // 
            // lblGioiTinh
            // 
            this.lblGioiTinh.AutoSize = true;
            this.lblGioiTinh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGioiTinh.Location = new System.Drawing.Point(320, 18);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Size = new System.Drawing.Size(74, 19);
            this.lblGioiTinh.TabIndex = 0;
            this.lblGioiTinh.Text = "Giới tính:";
            // 
            // tabBacSi
            // 
            this.tabBacSi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.tabBacSi.Controls.Add(this.pnlBacSi);
            this.tabBacSi.Location = new System.Drawing.Point(4, 26);
            this.tabBacSi.Name = "tabBacSi";
            this.tabBacSi.Padding = new System.Windows.Forms.Padding(3);
            this.tabBacSi.Size = new System.Drawing.Size(1192, 670);
            this.tabBacSi.TabIndex = 1;
            this.tabBacSi.Text = "👨‍⚕️ Bác sĩ";
            // 
            // pnlBacSi
            // 
            this.pnlBacSi.BackColor = System.Drawing.Color.White;
            this.pnlBacSi.Controls.Add(this.dgvBacSi);
            this.pnlBacSi.Controls.Add(this.pnlBacSiFilter);
            this.pnlBacSi.Controls.Add(this.pnlBacSiTop);
            this.pnlBacSi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBacSi.Location = new System.Drawing.Point(3, 3);
            this.pnlBacSi.Name = "pnlBacSi";
            this.pnlBacSi.Padding = new System.Windows.Forms.Padding(20);
            this.pnlBacSi.Size = new System.Drawing.Size(1186, 664);
            this.pnlBacSi.TabIndex = 0;
            // 
            // dgvBacSi
            // 
            this.dgvBacSi.AllowUserToAddRows = false;
            this.dgvBacSi.AllowUserToDeleteRows = false;
            this.dgvBacSi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBacSi.BackgroundColor = System.Drawing.Color.White;
            this.dgvBacSi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBacSi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBacSi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBacSi.Location = new System.Drawing.Point(20, 180);
            this.dgvBacSi.Name = "dgvBacSi";
            this.dgvBacSi.ReadOnly = true;
            this.dgvBacSi.RowHeadersVisible = false;
            this.dgvBacSi.RowTemplate.Height = 44;
            this.dgvBacSi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBacSi.Size = new System.Drawing.Size(1146, 464);
            this.dgvBacSi.TabIndex = 2;
            // 
            // pnlBacSiTop
            // 
            this.pnlBacSiTop.Controls.Add(this.btnThemBacSi);
            this.pnlBacSiTop.Controls.Add(this.txtTimBacSi);
            this.pnlBacSiTop.Controls.Add(this.lblTitleBacSi);
            this.pnlBacSiTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBacSiTop.Location = new System.Drawing.Point(20, 20);
            this.pnlBacSiTop.Name = "pnlBacSiTop";
            this.pnlBacSiTop.Size = new System.Drawing.Size(1146, 60);
            this.pnlBacSiTop.TabIndex = 0;
            // 
            // btnThemBacSi
            // 
            this.btnThemBacSi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThemBacSi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.btnThemBacSi.BorderColor = System.Drawing.Color.Transparent;
            this.btnThemBacSi.BorderRadius = 6;
            this.btnThemBacSi.BorderSize = 0;
            this.btnThemBacSi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemBacSi.FlatAppearance.BorderSize = 0;
            this.btnThemBacSi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemBacSi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemBacSi.ForeColor = System.Drawing.Color.White;
            this.btnThemBacSi.Location = new System.Drawing.Point(996, 12);
            this.btnThemBacSi.Name = "btnThemBacSi";
            this.btnThemBacSi.Size = new System.Drawing.Size(150, 36);
            this.btnThemBacSi.TabIndex = 2;
            this.btnThemBacSi.Text = "➕ Thêm mới";
            this.btnThemBacSi.UseVisualStyleBackColor = false;
            // 
            // txtTimBacSi
            // 
            this.txtTimBacSi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimBacSi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimBacSi.ForeColor = System.Drawing.Color.Gray;
            this.txtTimBacSi.Location = new System.Drawing.Point(350, 15);
            this.txtTimBacSi.Name = "txtTimBacSi";
            this.txtTimBacSi.Size = new System.Drawing.Size(630, 25);
            this.txtTimBacSi.TabIndex = 1;
            this.txtTimBacSi.Text = "🔍 Tìm theo tên, SĐT...";
            // 
            // lblTitleBacSi
            // 
            this.lblTitleBacSi.AutoSize = true;
            this.lblTitleBacSi.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitleBacSi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTitleBacSi.Location = new System.Drawing.Point(0, 12);
            this.lblTitleBacSi.Name = "lblTitleBacSi";
            this.lblTitleBacSi.Size = new System.Drawing.Size(200, 30);
            this.lblTitleBacSi.TabIndex = 0;
            this.lblTitleBacSi.Text = "Quản Lý Bác Sĩ";
            // 
            // pnlBacSiFilter
            // 
            this.pnlBacSiFilter.Controls.Add(this.btnResetFilterBacSi);
            this.pnlBacSiFilter.Controls.Add(this.cbFilterTrangThaiBacSi);
            this.pnlBacSiFilter.Controls.Add(this.cbFilterGioiTinhBacSi);
            this.pnlBacSiFilter.Controls.Add(this.cbFilterLoaiBacSi);
            this.pnlBacSiFilter.Controls.Add(this.cbFilterChuyenKhoa);
            this.pnlBacSiFilter.Controls.Add(this.lblFilterTrangThaiBacSi);
            this.pnlBacSiFilter.Controls.Add(this.lblFilterGioiTinhBacSi);
            this.pnlBacSiFilter.Controls.Add(this.lblFilterLoaiBacSi);
            this.pnlBacSiFilter.Controls.Add(this.lblFilterChuyenKhoa);
            this.pnlBacSiFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBacSiFilter.Location = new System.Drawing.Point(20, 80);
            this.pnlBacSiFilter.Name = "pnlBacSiFilter";
            this.pnlBacSiFilter.Size = new System.Drawing.Size(1146, 100);
            this.pnlBacSiFilter.TabIndex = 1;
            // 
            // btnResetFilterBacSi
            // 
            this.btnResetFilterBacSi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnResetFilterBacSi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.btnResetFilterBacSi.BorderColor = System.Drawing.Color.Transparent;
            this.btnResetFilterBacSi.BorderRadius = 6;
            this.btnResetFilterBacSi.BorderSize = 0;
            this.btnResetFilterBacSi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetFilterBacSi.FlatAppearance.BorderSize = 0;
            this.btnResetFilterBacSi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilterBacSi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetFilterBacSi.ForeColor = System.Drawing.Color.White;
            this.btnResetFilterBacSi.Location = new System.Drawing.Point(996, 32);
            this.btnResetFilterBacSi.Name = "btnResetFilterBacSi";
            this.btnResetFilterBacSi.Size = new System.Drawing.Size(150, 36);
            this.btnResetFilterBacSi.TabIndex = 8;
            this.btnResetFilterBacSi.Text = "↺ Reset bộ lọc";
            this.btnResetFilterBacSi.UseVisualStyleBackColor = false;
            // 
            // cbFilterTrangThaiBacSi
            // 
            this.cbFilterTrangThaiBacSi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterTrangThaiBacSi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbFilterTrangThaiBacSi.FormattingEnabled = true;
            this.cbFilterTrangThaiBacSi.Items.AddRange(new object[] {
            "Tất cả",
            "Hoạt động",
            "Ngừng hoạt động"});
            this.cbFilterTrangThaiBacSi.Location = new System.Drawing.Point(700, 60);
            this.cbFilterTrangThaiBacSi.Name = "cbFilterTrangThaiBacSi";
            this.cbFilterTrangThaiBacSi.Size = new System.Drawing.Size(200, 25);
            this.cbFilterTrangThaiBacSi.TabIndex = 7;
            // 
            // cbFilterGioiTinhBacSi
            // 
            this.cbFilterGioiTinhBacSi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterGioiTinhBacSi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbFilterGioiTinhBacSi.FormattingEnabled = true;
            this.cbFilterGioiTinhBacSi.Items.AddRange(new object[] {
            "Tất cả",
            "Nam",
            "Nữ"});
            this.cbFilterGioiTinhBacSi.Location = new System.Drawing.Point(400, 60);
            this.cbFilterGioiTinhBacSi.Name = "cbFilterGioiTinhBacSi";
            this.cbFilterGioiTinhBacSi.Size = new System.Drawing.Size(200, 25);
            this.cbFilterGioiTinhBacSi.TabIndex = 6;
            // 
            // cbFilterLoaiBacSi
            // 
            this.cbFilterLoaiBacSi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterLoaiBacSi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbFilterLoaiBacSi.FormattingEnabled = true;
            this.cbFilterLoaiBacSi.Items.AddRange(new object[] {
            "Tất cả",
            "Chuẩn đoán",
            "Chuyên khoa"});
            this.cbFilterLoaiBacSi.Location = new System.Drawing.Point(700, 15);
            this.cbFilterLoaiBacSi.Name = "cbFilterLoaiBacSi";
            this.cbFilterLoaiBacSi.Size = new System.Drawing.Size(200, 25);
            this.cbFilterLoaiBacSi.TabIndex = 5;
            // 
            // cbFilterChuyenKhoa
            // 
            this.cbFilterChuyenKhoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterChuyenKhoa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbFilterChuyenKhoa.FormattingEnabled = true;
            this.cbFilterChuyenKhoa.Location = new System.Drawing.Point(400, 15);
            this.cbFilterChuyenKhoa.Name = "cbFilterChuyenKhoa";
            this.cbFilterChuyenKhoa.Size = new System.Drawing.Size(200, 25);
            this.cbFilterChuyenKhoa.TabIndex = 4;
            // 
            // lblFilterTrangThaiBacSi
            // 
            this.lblFilterTrangThaiBacSi.AutoSize = true;
            this.lblFilterTrangThaiBacSi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFilterTrangThaiBacSi.Location = new System.Drawing.Point(620, 63);
            this.lblFilterTrangThaiBacSi.Name = "lblFilterTrangThaiBacSi";
            this.lblFilterTrangThaiBacSi.Size = new System.Drawing.Size(79, 19);
            this.lblFilterTrangThaiBacSi.TabIndex = 3;
            this.lblFilterTrangThaiBacSi.Text = "Trạng thái:";
            // 
            // lblFilterGioiTinhBacSi
            // 
            this.lblFilterGioiTinhBacSi.AutoSize = true;
            this.lblFilterGioiTinhBacSi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFilterGioiTinhBacSi.Location = new System.Drawing.Point(320, 63);
            this.lblFilterGioiTinhBacSi.Name = "lblFilterGioiTinhBacSi";
            this.lblFilterGioiTinhBacSi.Size = new System.Drawing.Size(74, 19);
            this.lblFilterGioiTinhBacSi.TabIndex = 2;
            this.lblFilterGioiTinhBacSi.Text = "Giới tính:";
            // 
            // lblFilterLoaiBacSi
            // 
            this.lblFilterLoaiBacSi.AutoSize = true;
            this.lblFilterLoaiBacSi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFilterLoaiBacSi.Location = new System.Drawing.Point(620, 18);
            this.lblFilterLoaiBacSi.Name = "lblFilterLoaiBacSi";
            this.lblFilterLoaiBacSi.Size = new System.Drawing.Size(75, 19);
            this.lblFilterLoaiBacSi.TabIndex = 1;
            this.lblFilterLoaiBacSi.Text = "Loại bác sĩ:";
            // 
            // lblFilterChuyenKhoa
            // 
            this.lblFilterChuyenKhoa.AutoSize = true;
            this.lblFilterChuyenKhoa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFilterChuyenKhoa.Location = new System.Drawing.Point(290, 18);
            this.lblFilterChuyenKhoa.Name = "lblFilterChuyenKhoa";
            this.lblFilterChuyenKhoa.Size = new System.Drawing.Size(104, 19);
            this.lblFilterChuyenKhoa.TabIndex = 0;
            this.lblFilterChuyenKhoa.Text = "Chuyên khoa:";
            // 
            // tabLeTan
            // 
            this.tabLeTan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.tabLeTan.Controls.Add(this.pnlLeTan);
            this.tabLeTan.Location = new System.Drawing.Point(4, 26);
            this.tabLeTan.Name = "tabLeTan";
            this.tabLeTan.Size = new System.Drawing.Size(1192, 670);
            this.tabLeTan.TabIndex = 2;
            this.tabLeTan.Text = "🧑‍💼 Lễ tân";
            // 
            // pnlLeTan
            // 
            this.pnlLeTan.BackColor = System.Drawing.Color.White;
            this.pnlLeTan.Controls.Add(this.dgvLeTan);
            this.pnlLeTan.Controls.Add(this.pnlLeTanFilter);
            this.pnlLeTan.Controls.Add(this.pnlLeTanTop);
            this.pnlLeTan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeTan.Location = new System.Drawing.Point(3, 3);
            this.pnlLeTan.Name = "pnlLeTan";
            this.pnlLeTan.Padding = new System.Windows.Forms.Padding(20);
            this.pnlLeTan.Size = new System.Drawing.Size(1186, 664);
            this.pnlLeTan.TabIndex = 0;
            // 
            // dgvLeTan
            // 
            this.dgvLeTan.AllowUserToAddRows = false;
            this.dgvLeTan.AllowUserToDeleteRows = false;
            this.dgvLeTan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLeTan.BackgroundColor = System.Drawing.Color.White;
            this.dgvLeTan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLeTan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLeTan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLeTan.Location = new System.Drawing.Point(20, 130);
            this.dgvLeTan.Name = "dgvLeTan";
            this.dgvLeTan.ReadOnly = true;
            this.dgvLeTan.RowHeadersVisible = false;
            this.dgvLeTan.RowTemplate.Height = 44;
            this.dgvLeTan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLeTan.Size = new System.Drawing.Size(1146, 514);
            this.dgvLeTan.TabIndex = 2;
            // 
            // pnlLeTanTop
            // 
            this.pnlLeTanTop.Controls.Add(this.btnThemLeTan);
            this.pnlLeTanTop.Controls.Add(this.txtTimLeTan);
            this.pnlLeTanTop.Controls.Add(this.lblTitleLeTan);
            this.pnlLeTanTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLeTanTop.Location = new System.Drawing.Point(20, 20);
            this.pnlLeTanTop.Name = "pnlLeTanTop";
            this.pnlLeTanTop.Size = new System.Drawing.Size(1146, 60);
            this.pnlLeTanTop.TabIndex = 0;
            // 
            // btnThemLeTan
            // 
            this.btnThemLeTan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThemLeTan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.btnThemLeTan.BorderColor = System.Drawing.Color.Transparent;
            this.btnThemLeTan.BorderRadius = 6;
            this.btnThemLeTan.BorderSize = 0;
            this.btnThemLeTan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemLeTan.FlatAppearance.BorderSize = 0;
            this.btnThemLeTan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemLeTan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemLeTan.ForeColor = System.Drawing.Color.White;
            this.btnThemLeTan.Location = new System.Drawing.Point(996, 12);
            this.btnThemLeTan.Name = "btnThemLeTan";
            this.btnThemLeTan.Size = new System.Drawing.Size(150, 36);
            this.btnThemLeTan.TabIndex = 2;
            this.btnThemLeTan.Text = "➕ Thêm mới";
            this.btnThemLeTan.UseVisualStyleBackColor = false;
            // 
            // txtTimLeTan
            // 
            this.txtTimLeTan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimLeTan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimLeTan.ForeColor = System.Drawing.Color.Gray;
            this.txtTimLeTan.Location = new System.Drawing.Point(350, 15);
            this.txtTimLeTan.Name = "txtTimLeTan";
            this.txtTimLeTan.Size = new System.Drawing.Size(630, 25);
            this.txtTimLeTan.TabIndex = 1;
            this.txtTimLeTan.Text = "🔍 Tìm theo tên, SĐT...";
            // 
            // lblTitleLeTan
            // 
            this.lblTitleLeTan.AutoSize = true;
            this.lblTitleLeTan.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitleLeTan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTitleLeTan.Location = new System.Drawing.Point(0, 12);
            this.lblTitleLeTan.Name = "lblTitleLeTan";
            this.lblTitleLeTan.Size = new System.Drawing.Size(200, 30);
            this.lblTitleLeTan.TabIndex = 0;
            this.lblTitleLeTan.Text = "Quản Lý Lễ Tân";
            // 
            // pnlLeTanFilter
            // 
            this.pnlLeTanFilter.Controls.Add(this.btnResetFilterLeTan);
            this.pnlLeTanFilter.Controls.Add(this.cbFilterTrangThaiLeTan);
            this.pnlLeTanFilter.Controls.Add(this.lblFilterTrangThaiLeTan);
            this.pnlLeTanFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLeTanFilter.Location = new System.Drawing.Point(20, 80);
            this.pnlLeTanFilter.Name = "pnlLeTanFilter";
            this.pnlLeTanFilter.Size = new System.Drawing.Size(1146, 50);
            this.pnlLeTanFilter.TabIndex = 1;
            // 
            // btnResetFilterLeTan
            // 
            this.btnResetFilterLeTan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnResetFilterLeTan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.btnResetFilterLeTan.BorderColor = System.Drawing.Color.Transparent;
            this.btnResetFilterLeTan.BorderRadius = 6;
            this.btnResetFilterLeTan.BorderSize = 0;
            this.btnResetFilterLeTan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetFilterLeTan.FlatAppearance.BorderSize = 0;
            this.btnResetFilterLeTan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilterLeTan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetFilterLeTan.ForeColor = System.Drawing.Color.White;
            this.btnResetFilterLeTan.Location = new System.Drawing.Point(996, 7);
            this.btnResetFilterLeTan.Name = "btnResetFilterLeTan";
            this.btnResetFilterLeTan.Size = new System.Drawing.Size(150, 36);
            this.btnResetFilterLeTan.TabIndex = 8;
            this.btnResetFilterLeTan.Text = "↺ Reset bộ lọc";
            this.btnResetFilterLeTan.UseVisualStyleBackColor = false;
            // 
            // cbFilterTrangThaiLeTan
            // 
            this.cbFilterTrangThaiLeTan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterTrangThaiLeTan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbFilterTrangThaiLeTan.FormattingEnabled = true;
            this.cbFilterTrangThaiLeTan.Items.AddRange(new object[] {
            "Tất cả",
            "Hoạt động",
            "Ngừng hoạt động"});
            this.cbFilterTrangThaiLeTan.Location = new System.Drawing.Point(400, 12);
            this.cbFilterTrangThaiLeTan.Name = "cbFilterTrangThaiLeTan";
            this.cbFilterTrangThaiLeTan.Size = new System.Drawing.Size(200, 25);
            this.cbFilterTrangThaiLeTan.TabIndex = 5;
            // 
            // lblFilterTrangThaiLeTan
            // 
            this.lblFilterTrangThaiLeTan.AutoSize = true;
            this.lblFilterTrangThaiLeTan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFilterTrangThaiLeTan.Location = new System.Drawing.Point(320, 15);
            this.lblFilterTrangThaiLeTan.Name = "lblFilterTrangThaiLeTan";
            this.lblFilterTrangThaiLeTan.Size = new System.Drawing.Size(79, 19);
            this.lblFilterTrangThaiLeTan.TabIndex = 1;
            this.lblFilterTrangThaiLeTan.Text = "Trạng thái:";
            // 
            // tabQuanLy
            // 
            this.tabQuanLy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.tabQuanLy.Controls.Add(this.pnlQuanLy);
            this.tabQuanLy.Location = new System.Drawing.Point(4, 26);
            this.tabQuanLy.Name = "tabQuanLy";
            this.tabQuanLy.Size = new System.Drawing.Size(1192, 670);
            this.tabQuanLy.TabIndex = 3;
            this.tabQuanLy.Text = "⚙️ Quản lý";
            // 
            // pnlQuanLy
            // 
            this.pnlQuanLy.BackColor = System.Drawing.Color.White;
            this.pnlQuanLy.Controls.Add(this.dgvQuanLy);
            this.pnlQuanLy.Controls.Add(this.pnlQuanLyFilter);
            this.pnlQuanLy.Controls.Add(this.pnlQuanLyTop);
            this.pnlQuanLy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlQuanLy.Location = new System.Drawing.Point(3, 3);
            this.pnlQuanLy.Name = "pnlQuanLy";
            this.pnlQuanLy.Padding = new System.Windows.Forms.Padding(20);
            this.pnlQuanLy.Size = new System.Drawing.Size(1186, 664);
            this.pnlQuanLy.TabIndex = 0;
            // 
            // dgvQuanLy
            // 
            this.dgvQuanLy.AllowUserToAddRows = false;
            this.dgvQuanLy.AllowUserToDeleteRows = false;
            this.dgvQuanLy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuanLy.BackgroundColor = System.Drawing.Color.White;
            this.dgvQuanLy.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvQuanLy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQuanLy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvQuanLy.Location = new System.Drawing.Point(20, 130);
            this.dgvQuanLy.Name = "dgvQuanLy";
            this.dgvQuanLy.ReadOnly = true;
            this.dgvQuanLy.RowHeadersVisible = false;
            this.dgvQuanLy.RowTemplate.Height = 44;
            this.dgvQuanLy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuanLy.Size = new System.Drawing.Size(1146, 514);
            this.dgvQuanLy.TabIndex = 2;
            // 
            // pnlQuanLyTop
            // 
            this.pnlQuanLyTop.Controls.Add(this.btnThemQuanLy);
            this.pnlQuanLyTop.Controls.Add(this.txtTimQuanLy);
            this.pnlQuanLyTop.Controls.Add(this.lblTitleQuanLy);
            this.pnlQuanLyTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlQuanLyTop.Location = new System.Drawing.Point(20, 20);
            this.pnlQuanLyTop.Name = "pnlQuanLyTop";
            this.pnlQuanLyTop.Size = new System.Drawing.Size(1146, 60);
            this.pnlQuanLyTop.TabIndex = 0;
            // 
            // btnThemQuanLy
            // 
            this.btnThemQuanLy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThemQuanLy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.btnThemQuanLy.BorderColor = System.Drawing.Color.Transparent;
            this.btnThemQuanLy.BorderRadius = 6;
            this.btnThemQuanLy.BorderSize = 0;
            this.btnThemQuanLy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemQuanLy.FlatAppearance.BorderSize = 0;
            this.btnThemQuanLy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemQuanLy.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemQuanLy.ForeColor = System.Drawing.Color.White;
            this.btnThemQuanLy.Location = new System.Drawing.Point(996, 12);
            this.btnThemQuanLy.Name = "btnThemQuanLy";
            this.btnThemQuanLy.Size = new System.Drawing.Size(150, 36);
            this.btnThemQuanLy.TabIndex = 2;
            this.btnThemQuanLy.Text = "➕ Thêm mới";
            this.btnThemQuanLy.UseVisualStyleBackColor = false;
            // 
            // txtTimQuanLy
            // 
            this.txtTimQuanLy.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimQuanLy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimQuanLy.ForeColor = System.Drawing.Color.Gray;
            this.txtTimQuanLy.Location = new System.Drawing.Point(350, 15);
            this.txtTimQuanLy.Name = "txtTimQuanLy";
            this.txtTimQuanLy.Size = new System.Drawing.Size(630, 25);
            this.txtTimQuanLy.TabIndex = 1;
            this.txtTimQuanLy.Text = "🔍 Tìm theo tên, SĐT...";
            // 
            // lblTitleQuanLy
            // 
            this.lblTitleQuanLy.AutoSize = true;
            this.lblTitleQuanLy.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitleQuanLy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTitleQuanLy.Location = new System.Drawing.Point(0, 12);
            this.lblTitleQuanLy.Name = "lblTitleQuanLy";
            this.lblTitleQuanLy.Size = new System.Drawing.Size(200, 30);
            this.lblTitleQuanLy.TabIndex = 0;
            this.lblTitleQuanLy.Text = "Quản Lý Hệ Thống";
            // 
            // pnlQuanLyFilter
            // 
            this.pnlQuanLyFilter.Controls.Add(this.btnResetFilterQuanLy);
            this.pnlQuanLyFilter.Controls.Add(this.cbFilterTrangThaiQuanLy);
            this.pnlQuanLyFilter.Controls.Add(this.lblFilterTrangThaiQuanLy);
            this.pnlQuanLyFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlQuanLyFilter.Location = new System.Drawing.Point(20, 80);
            this.pnlQuanLyFilter.Name = "pnlQuanLyFilter";
            this.pnlQuanLyFilter.Size = new System.Drawing.Size(1146, 50);
            this.pnlQuanLyFilter.TabIndex = 1;
            // 
            // btnResetFilterQuanLy
            // 
            this.btnResetFilterQuanLy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnResetFilterQuanLy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.btnResetFilterQuanLy.BorderColor = System.Drawing.Color.Transparent;
            this.btnResetFilterQuanLy.BorderRadius = 6;
            this.btnResetFilterQuanLy.BorderSize = 0;
            this.btnResetFilterQuanLy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetFilterQuanLy.FlatAppearance.BorderSize = 0;
            this.btnResetFilterQuanLy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilterQuanLy.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetFilterQuanLy.ForeColor = System.Drawing.Color.White;
            this.btnResetFilterQuanLy.Location = new System.Drawing.Point(996, 7);
            this.btnResetFilterQuanLy.Name = "btnResetFilterQuanLy";
            this.btnResetFilterQuanLy.Size = new System.Drawing.Size(150, 36);
            this.btnResetFilterQuanLy.TabIndex = 8;
            this.btnResetFilterQuanLy.Text = "↺ Reset bộ lọc";
            this.btnResetFilterQuanLy.UseVisualStyleBackColor = false;
            // 
            // cbFilterTrangThaiQuanLy
            // 
            this.cbFilterTrangThaiQuanLy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterTrangThaiQuanLy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbFilterTrangThaiQuanLy.FormattingEnabled = true;
            this.cbFilterTrangThaiQuanLy.Items.AddRange(new object[] {
            "Tất cả",
            "Hoạt động",
            "Ngừng hoạt động"});
            this.cbFilterTrangThaiQuanLy.Location = new System.Drawing.Point(400, 12);
            this.cbFilterTrangThaiQuanLy.Name = "cbFilterTrangThaiQuanLy";
            this.cbFilterTrangThaiQuanLy.Size = new System.Drawing.Size(200, 25);
            this.cbFilterTrangThaiQuanLy.TabIndex = 5;
            // 
            // lblFilterTrangThaiQuanLy
            // 
            this.lblFilterTrangThaiQuanLy.AutoSize = true;
            this.lblFilterTrangThaiQuanLy.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFilterTrangThaiQuanLy.Location = new System.Drawing.Point(320, 15);
            this.lblFilterTrangThaiQuanLy.Name = "lblFilterTrangThaiQuanLy";
            this.lblFilterTrangThaiQuanLy.Size = new System.Drawing.Size(79, 19);
            this.lblFilterTrangThaiQuanLy.TabIndex = 1;
            this.lblFilterTrangThaiQuanLy.Text = "Trạng thái:";
            // 
            // frmQuanLyNhanSu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.tabControl);
            this.Name = "frmQuanLyNhanSu";
            this.Text = "Quản Lý Nhân Sự";
            this.Load += new System.EventHandler(this.frmQuanLyNhanSu_Load);
            this.tabControl.ResumeLayout(false);
            this.tabBenhNhan.ResumeLayout(false);
            this.pnlBenhNhan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBenhNhan)).EndInit();
            this.pnlBenhNhanTop.ResumeLayout(false);
            this.pnlBenhNhanTop.PerformLayout();
            this.pnlBenhNhanFilter.ResumeLayout(false);
            this.pnlBenhNhanFilter.PerformLayout();
            this.tabBacSi.ResumeLayout(false);
            this.pnlBacSi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBacSi)).EndInit();
            this.pnlBacSiTop.ResumeLayout(false);
            this.pnlBacSiTop.PerformLayout();
            this.pnlBacSiFilter.ResumeLayout(false);
            this.pnlBacSiFilter.PerformLayout();
            this.tabLeTan.ResumeLayout(false);
            this.pnlLeTan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeTan)).EndInit();
            this.pnlLeTanTop.ResumeLayout(false);
            this.pnlLeTanTop.PerformLayout();
            this.pnlLeTanFilter.ResumeLayout(false);
            this.pnlLeTanFilter.PerformLayout();
            this.tabQuanLy.ResumeLayout(false);
            this.pnlQuanLy.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuanLy)).EndInit();
            this.pnlQuanLyTop.ResumeLayout(false);
            this.pnlQuanLyTop.PerformLayout();
            this.pnlQuanLyFilter.ResumeLayout(false);
            this.pnlQuanLyFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabBenhNhan;
        private System.Windows.Forms.TabPage tabBacSi;
        private System.Windows.Forms.TabPage tabLeTan;
        private System.Windows.Forms.TabPage tabQuanLy;
        
        // Tab Bệnh nhân
        private System.Windows.Forms.Panel pnlBenhNhan;
        private System.Windows.Forms.Panel pnlBenhNhanTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTimKiem;
        private Controls.RoundedButton btnThemBenhNhan;
        private System.Windows.Forms.Panel pnlBenhNhanFilter;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblNgaySinhTu;
        private System.Windows.Forms.Label lblNgaySinhDen;
        private System.Windows.Forms.ComboBox cbGioiTinh;
        private System.Windows.Forms.ComboBox cbTrangThai;
        private System.Windows.Forms.DateTimePicker dtpNgaySinhTu;
        private System.Windows.Forms.DateTimePicker dtpNgaySinhDen;
        private Controls.RoundedButton btnResetFilter;
        private System.Windows.Forms.DataGridView dgvBenhNhan;
        
        // Tab Bác sĩ
        private System.Windows.Forms.Panel pnlBacSi;
        private System.Windows.Forms.Panel pnlBacSiTop;
        private System.Windows.Forms.Label lblTitleBacSi;
        private System.Windows.Forms.TextBox txtTimBacSi;
        private Controls.RoundedButton btnThemBacSi;
        private System.Windows.Forms.Panel pnlBacSiFilter;
        private System.Windows.Forms.Label lblFilterChuyenKhoa;
        private System.Windows.Forms.Label lblFilterLoaiBacSi;
        private System.Windows.Forms.Label lblFilterGioiTinhBacSi;
        private System.Windows.Forms.Label lblFilterTrangThaiBacSi;
        private System.Windows.Forms.ComboBox cbFilterChuyenKhoa;
        private System.Windows.Forms.ComboBox cbFilterLoaiBacSi;
        private System.Windows.Forms.ComboBox cbFilterGioiTinhBacSi;
        private System.Windows.Forms.ComboBox cbFilterTrangThaiBacSi;
        private Controls.RoundedButton btnResetFilterBacSi;
        private System.Windows.Forms.DataGridView dgvBacSi;
        
        // Tab Lễ tân
        private System.Windows.Forms.Panel pnlLeTan;
        private System.Windows.Forms.Panel pnlLeTanTop;
        private System.Windows.Forms.Label lblTitleLeTan;
        private System.Windows.Forms.TextBox txtTimLeTan;
        private Controls.RoundedButton btnThemLeTan;
        private System.Windows.Forms.Panel pnlLeTanFilter;
        private System.Windows.Forms.Label lblFilterTrangThaiLeTan;
        private System.Windows.Forms.ComboBox cbFilterTrangThaiLeTan;
        private Controls.RoundedButton btnResetFilterLeTan;
        private System.Windows.Forms.DataGridView dgvLeTan;
        
        // Tab Quản lý
        private System.Windows.Forms.Panel pnlQuanLy;
        private System.Windows.Forms.Panel pnlQuanLyTop;
        private System.Windows.Forms.Label lblTitleQuanLy;
        private System.Windows.Forms.TextBox txtTimQuanLy;
        private Controls.RoundedButton btnThemQuanLy;
        private System.Windows.Forms.Panel pnlQuanLyFilter;
        private System.Windows.Forms.Label lblFilterTrangThaiQuanLy;
        private System.Windows.Forms.ComboBox cbFilterTrangThaiQuanLy;
        private Controls.RoundedButton btnResetFilterQuanLy;
        private System.Windows.Forms.DataGridView dgvQuanLy;
    }
}
