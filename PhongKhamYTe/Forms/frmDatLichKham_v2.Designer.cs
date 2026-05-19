namespace PhongKhamYTe.Forms
{
    partial class frmDatLichKham_v2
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
            this.pnlMain = new System.Windows.Forms.Panel();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlNgayKham = new System.Windows.Forms.Panel();
            this.dtpNgayKham = new System.Windows.Forms.DateTimePicker();
            this.lblNgayKhamTitle = new System.Windows.Forms.Label();
            this.pnlChonQuyTrinh = new System.Windows.Forms.Panel();
            this.pnlQT2Card = new System.Windows.Forms.Panel();
            this.lblQT2Desc = new System.Windows.Forms.Label();
            this.lblQT2Title = new System.Windows.Forms.Label();
            this.rdoQT2 = new System.Windows.Forms.RadioButton();
            this.pnlQT1Card = new System.Windows.Forms.Panel();
            this.lblQT1Desc = new System.Windows.Forms.Label();
            this.lblQT1Title = new System.Windows.Forms.Label();
            this.rdoQT1 = new System.Windows.Forms.RadioButton();
            this.lblChonQuyTrinhTitle = new System.Windows.Forms.Label();
            this.pnlTimBenhNhan = new System.Windows.Forms.Panel();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.pnlCanhBaoDotCu = new System.Windows.Forms.Panel();
            this.lblCanhBao = new System.Windows.Forms.Label();
            this.pnlBenhNhanCard = new System.Windows.Forms.Panel();
            this.lblBNDiaChi = new System.Windows.Forms.Label();
            this.lblBNCCCD = new System.Windows.Forms.Label();
            this.lblBNSDT = new System.Windows.Forms.Label();
            this.lblBNGioiTinh = new System.Windows.Forms.Label();
            this.lblBNNgaySinh = new System.Windows.Forms.Label();
            this.lblBNTen = new System.Windows.Forms.Label();
            this.lblTimBenhNhanTitle = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlDanhSachBacSi = new System.Windows.Forms.Panel();
            this.dgvBacSi = new System.Windows.Forms.DataGridView();
            this.lblSelectedCount = new System.Windows.Forms.Label();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.cbFilterTrangThai = new System.Windows.Forms.ComboBox();
            this.cbFilterChuyenKhoa = new System.Windows.Forms.ComboBox();
            this.txtFilterTen = new System.Windows.Forms.TextBox();
            this.lblDanhSachBacSiTitle = new System.Windows.Forms.Label();
            this.pnlActionBar = new System.Windows.Forms.Panel();
            this.btnLuuLichKham = new System.Windows.Forms.Button();
            this.btnInPhieuHen = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnThemBNMoi = new System.Windows.Forms.Button();
            this.btnSuaBN = new System.Windows.Forms.Button();
            this.btnTaoDotMoi = new System.Windows.Forms.Button();
            this.btnThemVaoDotCu = new System.Windows.Forms.Button();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlNgayKham.SuspendLayout();
            this.pnlChonQuyTrinh.SuspendLayout();
            this.pnlQT2Card.SuspendLayout();
            this.pnlQT1Card.SuspendLayout();
            this.pnlTimBenhNhan.SuspendLayout();
            this.pnlCanhBaoDotCu.SuspendLayout();
            this.pnlBenhNhanCard.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlDanhSachBacSi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBacSi)).BeginInit();
            this.pnlFilters.SuspendLayout();
            this.pnlActionBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlMain.Controls.Add(this.splitContainer);
            this.pnlMain.Controls.Add(this.pnlActionBar);
            this.pnlMain.Controls.Add(this.lblTitle);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1400, 900);
            this.pnlMain.TabIndex = 0;
            // 
            // splitContainer
            // 
            this.splitContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(0, 60);
            this.splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.Controls.Add(this.pnlLeft);
            this.splitContainer.Panel1.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.splitContainer.Panel1MinSize = 350;
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.Controls.Add(this.pnlRight);
            this.splitContainer.Panel2.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.splitContainer.Panel2MinSize = 600;
            this.splitContainer.Size = new System.Drawing.Size(1400, 768);
            this.splitContainer.SplitterDistance = 560;
            this.splitContainer.TabIndex = 1;
            // 
            // pnlLeft
            // 
            this.pnlLeft.AutoScroll = true;
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlLeft.Controls.Add(this.pnlNgayKham);
            this.pnlLeft.Controls.Add(this.pnlChonQuyTrinh);
            this.pnlLeft.Controls.Add(this.pnlTimBenhNhan);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlLeft.Size = new System.Drawing.Size(552, 768);
            this.pnlLeft.TabIndex = 0;
            // 
            // pnlNgayKham
            // 
            this.pnlNgayKham.BackColor = System.Drawing.Color.White;
            this.pnlNgayKham.Controls.Add(this.dtpNgayKham);
            this.pnlNgayKham.Controls.Add(this.lblNgayKhamTitle);
            this.pnlNgayKham.Location = new System.Drawing.Point(16, 498);
            this.pnlNgayKham.Name = "pnlNgayKham";
            this.pnlNgayKham.Padding = new System.Windows.Forms.Padding(16);
            this.pnlNgayKham.Size = new System.Drawing.Size(535, 106);
            this.pnlNgayKham.TabIndex = 2;
            // 
            // dtpNgayKham
            // 
            this.dtpNgayKham.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpNgayKham.CalendarFont = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpNgayKham.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpNgayKham.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayKham.Location = new System.Drawing.Point(16, 50);
            this.dtpNgayKham.Name = "dtpNgayKham";
            this.dtpNgayKham.Size = new System.Drawing.Size(439, 32);
            this.dtpNgayKham.TabIndex = 1;
            // 
            // lblNgayKhamTitle
            // 
            this.lblNgayKhamTitle.AutoSize = true;
            this.lblNgayKhamTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblNgayKhamTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblNgayKhamTitle.Location = new System.Drawing.Point(16, 16);
            this.lblNgayKhamTitle.Name = "lblNgayKhamTitle";
            this.lblNgayKhamTitle.Size = new System.Drawing.Size(133, 30);
            this.lblNgayKhamTitle.TabIndex = 0;
            this.lblNgayKhamTitle.Text = "Ngày Khám";
            // 
            // pnlChonQuyTrinh
            // 
            this.pnlChonQuyTrinh.BackColor = System.Drawing.Color.White;
            this.pnlChonQuyTrinh.Controls.Add(this.pnlQT2Card);
            this.pnlChonQuyTrinh.Controls.Add(this.pnlQT1Card);
            this.pnlChonQuyTrinh.Controls.Add(this.lblChonQuyTrinhTitle);
            this.pnlChonQuyTrinh.Location = new System.Drawing.Point(16, 284);
            this.pnlChonQuyTrinh.Name = "pnlChonQuyTrinh";
            this.pnlChonQuyTrinh.Padding = new System.Windows.Forms.Padding(16);
            this.pnlChonQuyTrinh.Size = new System.Drawing.Size(536, 208);
            this.pnlChonQuyTrinh.TabIndex = 1;
            // 
            // pnlQT2Card
            // 
            this.pnlQT2Card.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlQT2Card.BackColor = System.Drawing.Color.White;
            this.pnlQT2Card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlQT2Card.Controls.Add(this.lblQT2Desc);
            this.pnlQT2Card.Controls.Add(this.lblQT2Title);
            this.pnlQT2Card.Controls.Add(this.rdoQT2);
            this.pnlQT2Card.Location = new System.Drawing.Point(16, 130);
            this.pnlQT2Card.Name = "pnlQT2Card";
            this.pnlQT2Card.Padding = new System.Windows.Forms.Padding(12);
            this.pnlQT2Card.Size = new System.Drawing.Size(494, 58);
            this.pnlQT2Card.TabIndex = 2;
            // 
            // lblQT2Desc
            // 
            this.lblQT2Desc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblQT2Desc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblQT2Desc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblQT2Desc.Location = new System.Drawing.Point(32, 35);
            this.lblQT2Desc.Name = "lblQT2Desc";
            this.lblQT2Desc.Size = new System.Drawing.Size(445, 21);
            this.lblQT2Desc.TabIndex = 2;
            this.lblQT2Desc.Text = "Bệnh nhân tự chọn các bác sĩ chuyên khoa để khám (có thể chọn nhiều bác sĩ)";
            // 
            // lblQT2Title
            // 
            this.lblQT2Title.AutoSize = true;
            this.lblQT2Title.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblQT2Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblQT2Title.Location = new System.Drawing.Point(32, 10);
            this.lblQT2Title.Name = "lblQT2Title";
            this.lblQT2Title.Size = new System.Drawing.Size(235, 23);
            this.lblQT2Title.TabIndex = 1;
            this.lblQT2Title.Text = "QT2 - Tự Chọn Chuyên Khoa";
            // 
            // rdoQT2
            // 
            this.rdoQT2.AutoSize = true;
            this.rdoQT2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdoQT2.Location = new System.Drawing.Point(12, 12);
            this.rdoQT2.Name = "rdoQT2";
            this.rdoQT2.Size = new System.Drawing.Size(17, 16);
            this.rdoQT2.TabIndex = 0;
            this.rdoQT2.TabStop = true;
            this.rdoQT2.UseVisualStyleBackColor = true;
            // 
            // pnlQT1Card
            // 
            this.pnlQT1Card.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlQT1Card.BackColor = System.Drawing.Color.White;
            this.pnlQT1Card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlQT1Card.Controls.Add(this.lblQT1Desc);
            this.pnlQT1Card.Controls.Add(this.lblQT1Title);
            this.pnlQT1Card.Controls.Add(this.rdoQT1);
            this.pnlQT1Card.Location = new System.Drawing.Point(16, 50);
            this.pnlQT1Card.Name = "pnlQT1Card";
            this.pnlQT1Card.Padding = new System.Windows.Forms.Padding(12);
            this.pnlQT1Card.Size = new System.Drawing.Size(494, 58);
            this.pnlQT1Card.TabIndex = 1;
            // 
            // lblQT1Desc
            // 
            this.lblQT1Desc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblQT1Desc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblQT1Desc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblQT1Desc.Location = new System.Drawing.Point(32, 35);
            this.lblQT1Desc.Name = "lblQT1Desc";
            this.lblQT1Desc.Size = new System.Drawing.Size(445, 21);
            this.lblQT1Desc.TabIndex = 2;
            this.lblQT1Desc.Text = "Bệnh nhân khám với bác sĩ chuẩn đoán, sau đó bác sĩ sẽ chỉ định chuyên khoa";
            // 
            // lblQT1Title
            // 
            this.lblQT1Title.AutoSize = true;
            this.lblQT1Title.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblQT1Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblQT1Title.Location = new System.Drawing.Point(32, 10);
            this.lblQT1Title.Name = "lblQT1Title";
            this.lblQT1Title.Size = new System.Drawing.Size(207, 23);
            this.lblQT1Title.TabIndex = 1;
            this.lblQT1Title.Text = "QT1 - Khám Chuẩn Đoán";
            // 
            // rdoQT1
            // 
            this.rdoQT1.AutoSize = true;
            this.rdoQT1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdoQT1.Location = new System.Drawing.Point(12, 12);
            this.rdoQT1.Name = "rdoQT1";
            this.rdoQT1.Size = new System.Drawing.Size(17, 16);
            this.rdoQT1.TabIndex = 0;
            this.rdoQT1.TabStop = true;
            this.rdoQT1.UseVisualStyleBackColor = true;
            // 
            // lblChonQuyTrinhTitle
            // 
            this.lblChonQuyTrinhTitle.AutoSize = true;
            this.lblChonQuyTrinhTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblChonQuyTrinhTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblChonQuyTrinhTitle.Location = new System.Drawing.Point(16, 16);
            this.lblChonQuyTrinhTitle.Name = "lblChonQuyTrinhTitle";
            this.lblChonQuyTrinhTitle.Size = new System.Drawing.Size(172, 30);
            this.lblChonQuyTrinhTitle.TabIndex = 0;
            this.lblChonQuyTrinhTitle.Text = "Chọn Quy Trình";
            // 
            // pnlTimBenhNhan
            // 
            this.pnlTimBenhNhan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTimBenhNhan.BackColor = System.Drawing.Color.White;
            this.pnlTimBenhNhan.Controls.Add(this.btnTaoDotMoi);
            this.pnlTimBenhNhan.Controls.Add(this.btnThemVaoDotCu);
            this.pnlTimBenhNhan.Controls.Add(this.txtTimKiem);
            this.pnlTimBenhNhan.Controls.Add(this.pnlCanhBaoDotCu);
            this.pnlTimBenhNhan.Controls.Add(this.pnlBenhNhanCard);
            this.pnlTimBenhNhan.Controls.Add(this.lblTimBenhNhanTitle);
            this.pnlTimBenhNhan.Location = new System.Drawing.Point(16, 0);
            this.pnlTimBenhNhan.Name = "pnlTimBenhNhan";
            this.pnlTimBenhNhan.Padding = new System.Windows.Forms.Padding(16);
            this.pnlTimBenhNhan.Size = new System.Drawing.Size(536, 278);
            this.pnlTimBenhNhan.TabIndex = 0;
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimKiem.Location = new System.Drawing.Point(16, 16);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(504, 30);
            this.txtTimKiem.TabIndex = 3;
            // 
            // pnlCanhBaoDotCu
            // 
            this.pnlCanhBaoDotCu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlCanhBaoDotCu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(243)))), ((int)(((byte)(224)))));
            this.pnlCanhBaoDotCu.Controls.Add(this.lblCanhBao);
            this.pnlCanhBaoDotCu.Location = new System.Drawing.Point(16, 231);
            this.pnlCanhBaoDotCu.Name = "pnlCanhBaoDotCu";
            this.pnlCanhBaoDotCu.Padding = new System.Windows.Forms.Padding(12);
            this.pnlCanhBaoDotCu.Size = new System.Drawing.Size(504, 41);
            this.pnlCanhBaoDotCu.TabIndex = 4;
            this.pnlCanhBaoDotCu.Visible = false;
            // 
            // lblCanhBao
            // 
            this.lblCanhBao.AutoSize = true;
            this.lblCanhBao.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCanhBao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(81)))), ((int)(((byte)(0)))));
            this.lblCanhBao.Location = new System.Drawing.Point(12, 12);
            this.lblCanhBao.Name = "lblCanhBao";
            this.lblCanhBao.Size = new System.Drawing.Size(234, 20);
            this.lblCanhBao.TabIndex = 0;
            this.lblCanhBao.Text = "Bệnh nhân đang có đợt khám cũ";
            // 
            // pnlBenhNhanCard
            // 
            this.pnlBenhNhanCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBenhNhanCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.pnlBenhNhanCard.Controls.Add(this.btnSuaBN);
            this.pnlBenhNhanCard.Controls.Add(this.btnThemBNMoi);
            this.pnlBenhNhanCard.Controls.Add(this.lblBNDiaChi);
            this.pnlBenhNhanCard.Controls.Add(this.lblBNCCCD);
            this.pnlBenhNhanCard.Controls.Add(this.lblBNSDT);
            this.pnlBenhNhanCard.Controls.Add(this.lblBNGioiTinh);
            this.pnlBenhNhanCard.Controls.Add(this.lblBNNgaySinh);
            this.pnlBenhNhanCard.Controls.Add(this.lblBNTen);
            this.pnlBenhNhanCard.Location = new System.Drawing.Point(17, 56);
            this.pnlBenhNhanCard.Name = "pnlBenhNhanCard";
            this.pnlBenhNhanCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlBenhNhanCard.Size = new System.Drawing.Size(500, 133);
            this.pnlBenhNhanCard.TabIndex = 3;
            this.pnlBenhNhanCard.Visible = false;
            // 
            // lblBNDiaChi
            // 
            this.lblBNDiaChi.AutoSize = true;
            this.lblBNDiaChi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBNDiaChi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblBNDiaChi.Location = new System.Drawing.Point(5, 109);
            this.lblBNDiaChi.Name = "lblBNDiaChi";
            this.lblBNDiaChi.Size = new System.Drawing.Size(118, 20);
            this.lblBNDiaChi.TabIndex = 5;
            this.lblBNDiaChi.Text = "Địa chỉ: [Địa chỉ]";
            // 
            // lblBNCCCD
            // 
            this.lblBNCCCD.AutoSize = true;
            this.lblBNCCCD.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBNCCCD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblBNCCCD.Location = new System.Drawing.Point(5, 89);
            this.lblBNCCCD.Name = "lblBNCCCD";
            this.lblBNCCCD.Size = new System.Drawing.Size(102, 20);
            this.lblBNCCCD.TabIndex = 4;
            this.lblBNCCCD.Text = "CCCD: [CCCD]";
            // 
            // lblBNSDT
            // 
            this.lblBNSDT.AutoSize = true;
            this.lblBNSDT.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBNSDT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblBNSDT.Location = new System.Drawing.Point(5, 69);
            this.lblBNSDT.Name = "lblBNSDT";
            this.lblBNSDT.Size = new System.Drawing.Size(80, 20);
            this.lblBNSDT.TabIndex = 3;
            this.lblBNSDT.Text = "SĐT: [SĐT]";
            // 
            // lblBNGioiTinh
            // 
            this.lblBNGioiTinh.AutoSize = true;
            this.lblBNGioiTinh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBNGioiTinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblBNGioiTinh.Location = new System.Drawing.Point(5, 49);
            this.lblBNGioiTinh.Name = "lblBNGioiTinh";
            this.lblBNGioiTinh.Size = new System.Drawing.Size(100, 20);
            this.lblBNGioiTinh.TabIndex = 2;
            this.lblBNGioiTinh.Text = "GT: [Giới tính]";
            // 
            // lblBNNgaySinh
            // 
            this.lblBNNgaySinh.AutoSize = true;
            this.lblBNNgaySinh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBNNgaySinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblBNNgaySinh.Location = new System.Drawing.Point(5, 29);
            this.lblBNNgaySinh.Name = "lblBNNgaySinh";
            this.lblBNNgaySinh.Size = new System.Drawing.Size(110, 20);
            this.lblBNNgaySinh.TabIndex = 1;
            this.lblBNNgaySinh.Text = "NS: [Ngày sinh]";
            // 
            // lblBNTen
            // 
            this.lblBNTen.AutoSize = true;
            this.lblBNTen.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBNTen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblBNTen.Location = new System.Drawing.Point(5, 3);
            this.lblBNTen.Name = "lblBNTen";
            this.lblBNTen.Size = new System.Drawing.Size(89, 25);
            this.lblBNTen.TabIndex = 0;
            this.lblBNTen.Text = "[Tên BN]";
            // 
            // lblTimBenhNhanTitle
            // 
            this.lblTimBenhNhanTitle.AutoSize = true;
            this.lblTimBenhNhanTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTimBenhNhanTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTimBenhNhanTitle.Location = new System.Drawing.Point(16, 16);
            this.lblTimBenhNhanTitle.Name = "lblTimBenhNhanTitle";
            this.lblTimBenhNhanTitle.Size = new System.Drawing.Size(171, 30);
            this.lblTimBenhNhanTitle.TabIndex = 0;
            this.lblTimBenhNhanTitle.Text = "Tìm Bệnh Nhân";
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlRight.Controls.Add(this.pnlDanhSachBacSi);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(8, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(828, 768);
            this.pnlRight.TabIndex = 0;
            // 
            // pnlDanhSachBacSi
            // 
            this.pnlDanhSachBacSi.BackColor = System.Drawing.Color.White;
            this.pnlDanhSachBacSi.Controls.Add(this.dgvBacSi);
            this.pnlDanhSachBacSi.Controls.Add(this.lblSelectedCount);
            this.pnlDanhSachBacSi.Controls.Add(this.pnlFilters);
            this.pnlDanhSachBacSi.Controls.Add(this.lblDanhSachBacSiTitle);
            this.pnlDanhSachBacSi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDanhSachBacSi.Location = new System.Drawing.Point(0, 0);
            this.pnlDanhSachBacSi.Name = "pnlDanhSachBacSi";
            this.pnlDanhSachBacSi.Padding = new System.Windows.Forms.Padding(16);
            this.pnlDanhSachBacSi.Size = new System.Drawing.Size(828, 768);
            this.pnlDanhSachBacSi.TabIndex = 0;
            // 
            // dgvBacSi
            // 
            this.dgvBacSi.AllowUserToAddRows = false;
            this.dgvBacSi.AllowUserToDeleteRows = false;
            this.dgvBacSi.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBacSi.BackgroundColor = System.Drawing.Color.White;
            this.dgvBacSi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBacSi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBacSi.Location = new System.Drawing.Point(16, 145);
            this.dgvBacSi.Name = "dgvBacSi";
            this.dgvBacSi.RowHeadersVisible = false;
            this.dgvBacSi.RowHeadersWidth = 51;
            this.dgvBacSi.Size = new System.Drawing.Size(800, 604);
            this.dgvBacSi.TabIndex = 3;
            // 
            // lblSelectedCount
            // 
            this.lblSelectedCount.AutoSize = true;
            this.lblSelectedCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblSelectedCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSelectedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.lblSelectedCount.Location = new System.Drawing.Point(16, 111);
            this.lblSelectedCount.Name = "lblSelectedCount";
            this.lblSelectedCount.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblSelectedCount.Size = new System.Drawing.Size(142, 28);
            this.lblSelectedCount.TabIndex = 2;
            this.lblSelectedCount.Text = "Đã chọn: 0 bác sĩ";
            // 
            // pnlFilters
            // 
            this.pnlFilters.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.pnlFilters.Controls.Add(this.cbFilterTrangThai);
            this.pnlFilters.Controls.Add(this.cbFilterChuyenKhoa);
            this.pnlFilters.Controls.Add(this.txtFilterTen);
            this.pnlFilters.Location = new System.Drawing.Point(16, 50);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Padding = new System.Windows.Forms.Padding(12);
            this.pnlFilters.Size = new System.Drawing.Size(800, 50);
            this.pnlFilters.TabIndex = 1;
            // 
            // cbFilterTrangThai
            // 
            this.cbFilterTrangThai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbFilterTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbFilterTrangThai.FormattingEnabled = true;
            this.cbFilterTrangThai.Location = new System.Drawing.Point(522, 8);
            this.cbFilterTrangThai.Name = "cbFilterTrangThai";
            this.cbFilterTrangThai.Size = new System.Drawing.Size(260, 31);
            this.cbFilterTrangThai.TabIndex = 2;
            // 
            // cbFilterChuyenKhoa
            // 
            this.cbFilterChuyenKhoa.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cbFilterChuyenKhoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterChuyenKhoa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbFilterChuyenKhoa.FormattingEnabled = true;
            this.cbFilterChuyenKhoa.Location = new System.Drawing.Point(269, 8);
            this.cbFilterChuyenKhoa.Name = "cbFilterChuyenKhoa";
            this.cbFilterChuyenKhoa.Size = new System.Drawing.Size(240, 31);
            this.cbFilterChuyenKhoa.TabIndex = 1;
            // 
            // txtFilterTen
            // 
            this.txtFilterTen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFilterTen.Location = new System.Drawing.Point(16, 10);
            this.txtFilterTen.Name = "txtFilterTen";
            this.txtFilterTen.Size = new System.Drawing.Size(240, 30);
            this.txtFilterTen.TabIndex = 0;
            // 
            // lblDanhSachBacSiTitle
            // 
            this.lblDanhSachBacSiTitle.AutoSize = true;
            this.lblDanhSachBacSiTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblDanhSachBacSiTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblDanhSachBacSiTitle.Location = new System.Drawing.Point(16, 16);
            this.lblDanhSachBacSiTitle.Name = "lblDanhSachBacSiTitle";
            this.lblDanhSachBacSiTitle.Size = new System.Drawing.Size(188, 30);
            this.lblDanhSachBacSiTitle.TabIndex = 0;
            this.lblDanhSachBacSiTitle.Text = "Danh Sách Bác Sĩ";
            // 
            // pnlActionBar
            // 
            this.pnlActionBar.BackColor = System.Drawing.Color.White;
            this.pnlActionBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlActionBar.Controls.Add(this.btnLuuLichKham);
            this.pnlActionBar.Controls.Add(this.btnInPhieuHen);
            this.pnlActionBar.Controls.Add(this.btnLamMoi);
            this.pnlActionBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlActionBar.Location = new System.Drawing.Point(0, 828);
            this.pnlActionBar.Name = "pnlActionBar";
            this.pnlActionBar.Padding = new System.Windows.Forms.Padding(16);
            this.pnlActionBar.Size = new System.Drawing.Size(1400, 72);
            this.pnlActionBar.TabIndex = 2;
            // 
            // btnLuuLichKham
            // 
            this.btnLuuLichKham.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(183)))), ((int)(((byte)(42)))));
            this.btnLuuLichKham.FlatAppearance.BorderSize = 0;
            this.btnLuuLichKham.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuLichKham.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLuuLichKham.ForeColor = System.Drawing.Color.White;
            this.btnLuuLichKham.Location = new System.Drawing.Point(1009, 13);
            this.btnLuuLichKham.Name = "btnLuuLichKham";
            this.btnLuuLichKham.Size = new System.Drawing.Size(130, 38);
            this.btnLuuLichKham.TabIndex = 2;
            this.btnLuuLichKham.Text = "Lưu lịch khám";
            this.btnLuuLichKham.UseVisualStyleBackColor = false;
            // 
            // btnInPhieuHen
            // 
            this.btnInPhieuHen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.btnInPhieuHen.Enabled = false;
            this.btnInPhieuHen.FlatAppearance.BorderSize = 0;
            this.btnInPhieuHen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInPhieuHen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInPhieuHen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.btnInPhieuHen.Location = new System.Drawing.Point(1176, 13);
            this.btnInPhieuHen.Name = "btnInPhieuHen";
            this.btnInPhieuHen.Size = new System.Drawing.Size(130, 38);
            this.btnInPhieuHen.TabIndex = 1;
            this.btnInPhieuHen.Text = "In phiếu hẹn";
            this.btnInPhieuHen.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.White;
            this.btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(208)))), ((int)(((byte)(212)))));
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnLamMoi.Location = new System.Drawing.Point(16, 16);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(120, 38);
            this.btnLamMoi.TabIndex = 0;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Padding = new System.Windows.Forms.Padding(20, 12, 20, 12);
            this.lblTitle.Size = new System.Drawing.Size(1400, 60);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Đặt Lịch Khám";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnThemBNMoi
            // 
            this.btnThemBNMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.btnThemBNMoi.FlatAppearance.BorderSize = 0;
            this.btnThemBNMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemBNMoi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnThemBNMoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.btnThemBNMoi.Location = new System.Drawing.Point(358, 8);
            this.btnThemBNMoi.Name = "btnThemBNMoi";
            this.btnThemBNMoi.Size = new System.Drawing.Size(64, 26);
            this.btnThemBNMoi.TabIndex = 9;
            this.btnThemBNMoi.Text = "Thêm BN";
            this.btnThemBNMoi.UseVisualStyleBackColor = false;
            // 
            // btnSuaBN
            // 
            this.btnSuaBN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.btnSuaBN.FlatAppearance.BorderSize = 0;
            this.btnSuaBN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuaBN.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSuaBN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.btnSuaBN.Location = new System.Drawing.Point(428, 8);
            this.btnSuaBN.Name = "btnSuaBN";
            this.btnSuaBN.Size = new System.Drawing.Size(65, 26);
            this.btnSuaBN.TabIndex = 10;
            this.btnSuaBN.Text = "Sửa";
            this.btnSuaBN.UseVisualStyleBackColor = false;
            // 
            // btnTaoDotMoi
            // 
            this.btnTaoDotMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(183)))), ((int)(((byte)(42)))));
            this.btnTaoDotMoi.FlatAppearance.BorderSize = 0;
            this.btnTaoDotMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaoDotMoi.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnTaoDotMoi.ForeColor = System.Drawing.Color.White;
            this.btnTaoDotMoi.Location = new System.Drawing.Point(325, 195);
            this.btnTaoDotMoi.Name = "btnTaoDotMoi";
            this.btnTaoDotMoi.Size = new System.Drawing.Size(92, 26);
            this.btnTaoDotMoi.TabIndex = 12;
            this.btnTaoDotMoi.Text = "Tạo đợt mới";
            this.btnTaoDotMoi.UseVisualStyleBackColor = false;
            // 
            // btnThemVaoDotCu
            // 
            this.btnThemVaoDotCu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.btnThemVaoDotCu.FlatAppearance.BorderSize = 0;
            this.btnThemVaoDotCu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemVaoDotCu.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnThemVaoDotCu.ForeColor = System.Drawing.Color.White;
            this.btnThemVaoDotCu.Location = new System.Drawing.Point(425, 195);
            this.btnThemVaoDotCu.Name = "btnThemVaoDotCu";
            this.btnThemVaoDotCu.Size = new System.Drawing.Size(94, 26);
            this.btnThemVaoDotCu.TabIndex = 11;
            this.btnThemVaoDotCu.Text = "Thêm vào đợt cũ";
            this.btnThemVaoDotCu.UseVisualStyleBackColor = false;
            // 
            // frmDatLichKham_v2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 900);
            this.Controls.Add(this.pnlMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmDatLichKham_v2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đặt Lịch Khám (v2)";
            this.pnlMain.ResumeLayout(false);
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            this.pnlNgayKham.ResumeLayout(false);
            this.pnlNgayKham.PerformLayout();
            this.pnlChonQuyTrinh.ResumeLayout(false);
            this.pnlChonQuyTrinh.PerformLayout();
            this.pnlQT2Card.ResumeLayout(false);
            this.pnlQT2Card.PerformLayout();
            this.pnlQT1Card.ResumeLayout(false);
            this.pnlQT1Card.PerformLayout();
            this.pnlTimBenhNhan.ResumeLayout(false);
            this.pnlTimBenhNhan.PerformLayout();
            this.pnlCanhBaoDotCu.ResumeLayout(false);
            this.pnlCanhBaoDotCu.PerformLayout();
            this.pnlBenhNhanCard.ResumeLayout(false);
            this.pnlBenhNhanCard.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.pnlDanhSachBacSi.ResumeLayout(false);
            this.pnlDanhSachBacSi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBacSi)).EndInit();
            this.pnlFilters.ResumeLayout(false);
            this.pnlFilters.PerformLayout();
            this.pnlActionBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        // Main containers
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlActionBar;
        
        // Left column - Card 1: Tìm Bệnh Nhân
        private System.Windows.Forms.Panel pnlTimBenhNhan;
        private System.Windows.Forms.Label lblTimBenhNhanTitle;
        private System.Windows.Forms.Panel pnlBenhNhanCard;
        private System.Windows.Forms.Label lblBNTen;
        private System.Windows.Forms.Label lblBNNgaySinh;
        private System.Windows.Forms.Label lblBNGioiTinh;
        private System.Windows.Forms.Label lblBNSDT;
        private System.Windows.Forms.Label lblBNCCCD;
        private System.Windows.Forms.Label lblBNDiaChi;
        private System.Windows.Forms.Panel pnlCanhBaoDotCu;
        private System.Windows.Forms.Label lblCanhBao;
        
        // Left column - Card 2: Chọn Quy Trình
        private System.Windows.Forms.Panel pnlChonQuyTrinh;
        private System.Windows.Forms.Label lblChonQuyTrinhTitle;
        private System.Windows.Forms.Panel pnlQT1Card;
        private System.Windows.Forms.RadioButton rdoQT1;
        private System.Windows.Forms.Label lblQT1Title;
        private System.Windows.Forms.Label lblQT1Desc;
        private System.Windows.Forms.Panel pnlQT2Card;
        private System.Windows.Forms.RadioButton rdoQT2;
        private System.Windows.Forms.Label lblQT2Title;
        private System.Windows.Forms.Label lblQT2Desc;
        
        // Left column - Card 3: Ngày Khám
        private System.Windows.Forms.Panel pnlNgayKham;
        private System.Windows.Forms.Label lblNgayKhamTitle;
        private System.Windows.Forms.DateTimePicker dtpNgayKham;
        
        // Right column - Card: Danh Sách Bác Sĩ
        private System.Windows.Forms.Panel pnlDanhSachBacSi;
        private System.Windows.Forms.Label lblDanhSachBacSiTitle;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.TextBox txtFilterTen;
        private System.Windows.Forms.ComboBox cbFilterChuyenKhoa;
        private System.Windows.Forms.ComboBox cbFilterTrangThai;
        private System.Windows.Forms.Label lblSelectedCount;
        private System.Windows.Forms.DataGridView dgvBacSi;
        
        // Action Bar
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnInPhieuHen;
        private System.Windows.Forms.Button btnLuuLichKham;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnSuaBN;
        private System.Windows.Forms.Button btnThemBNMoi;
        private System.Windows.Forms.Button btnTaoDotMoi;
        private System.Windows.Forms.Button btnThemVaoDotCu;
    }
}
