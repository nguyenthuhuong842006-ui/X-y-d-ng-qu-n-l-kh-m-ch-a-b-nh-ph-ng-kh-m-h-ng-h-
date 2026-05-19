namespace PhongKhamYTe.Forms
{
    partial class frmDonThuoc
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.lblTitle_Left = new System.Windows.Forms.Label();
            this.lblMaPK_Label = new System.Windows.Forms.Label();
            this.lblMaPK_Value = new System.Windows.Forms.Label();
            this.lblTenBN_Label = new System.Windows.Forms.Label();
            this.lblTenBN_Value = new System.Windows.Forms.Label();
            this.lblNgayKham_Label = new System.Windows.Forms.Label();
            this.lblNgayKham_Value = new System.Windows.Forms.Label();
            this.lblTenBS_Label = new System.Windows.Forms.Label();
            this.lblTenBS_Value = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lblTimThuoc = new System.Windows.Forms.Label();
            this.txtTimThuoc = new System.Windows.Forms.TextBox();
            this.dgvDanhMucThuoc = new System.Windows.Forms.DataGridView();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.numSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblLieuDung = new System.Windows.Forms.Label();
            this.txtLieuDung = new System.Windows.Forms.TextBox();
            this.btnThemVaoDon = new PhongKhamYTe.Controls.RoundedButton();
            this.pnlSeparator = new System.Windows.Forms.Panel();
            this.lblDonThuocTitle = new System.Windows.Forms.Label();
            this.dgvDonThuoc = new System.Windows.Forms.DataGridView();
            this.pnlBottomButtons = new System.Windows.Forms.Panel();
            this.btnLuuDon = new PhongKhamYTe.Controls.RoundedButton();
            this.btnInDon = new PhongKhamYTe.Controls.RoundedButton();
            this.btnDong = new PhongKhamYTe.Controls.RoundedButton();
            this.pnlLeft.SuspendLayout();
            this.pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhMucThuoc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonThuoc)).BeginInit();
            this.pnlBottomButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLeft.Controls.Add(this.lblTitle_Left);
            this.pnlLeft.Controls.Add(this.lblMaPK_Label);
            this.pnlLeft.Controls.Add(this.lblMaPK_Value);
            this.pnlLeft.Controls.Add(this.lblTenBN_Label);
            this.pnlLeft.Controls.Add(this.lblTenBN_Value);
            this.pnlLeft.Controls.Add(this.lblNgayKham_Label);
            this.pnlLeft.Controls.Add(this.lblNgayKham_Value);
            this.pnlLeft.Controls.Add(this.lblTenBS_Label);
            this.pnlLeft.Controls.Add(this.lblTenBS_Value);
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(300, 700);
            this.pnlLeft.TabIndex = 0;
            // 
            // lblTitle_Left
            // 
            this.lblTitle_Left.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.lblTitle_Left.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle_Left.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle_Left.ForeColor = System.Drawing.Color.White;
            this.lblTitle_Left.Location = new System.Drawing.Point(0, 0);
            this.lblTitle_Left.Name = "lblTitle_Left";
            this.lblTitle_Left.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblTitle_Left.Size = new System.Drawing.Size(298, 50);
            this.lblTitle_Left.TabIndex = 0;
            this.lblTitle_Left.Text = "THÔNG TIN BỆNH NHÂN";
            this.lblTitle_Left.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMaPK_Label
            // 
            this.lblMaPK_Label.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMaPK_Label.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblMaPK_Label.Location = new System.Drawing.Point(15, 70);
            this.lblMaPK_Label.Name = "lblMaPK_Label";
            this.lblMaPK_Label.Size = new System.Drawing.Size(270, 20);
            this.lblMaPK_Label.TabIndex = 1;
            this.lblMaPK_Label.Text = "Mã phiếu khám:";
            // 
            // lblMaPK_Value
            // 
            this.lblMaPK_Value.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMaPK_Value.Location = new System.Drawing.Point(15, 92);
            this.lblMaPK_Value.Name = "lblMaPK_Value";
            this.lblMaPK_Value.Size = new System.Drawing.Size(270, 22);
            this.lblMaPK_Value.TabIndex = 2;
            this.lblMaPK_Value.Text = "-";
            // 
            // lblTenBN_Label
            // 
            this.lblTenBN_Label.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTenBN_Label.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblTenBN_Label.Location = new System.Drawing.Point(15, 125);
            this.lblTenBN_Label.Name = "lblTenBN_Label";
            this.lblTenBN_Label.Size = new System.Drawing.Size(270, 20);
            this.lblTenBN_Label.TabIndex = 3;
            this.lblTenBN_Label.Text = "Tên bệnh nhân:";
            // 
            // lblTenBN_Value
            // 
            this.lblTenBN_Value.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTenBN_Value.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTenBN_Value.Location = new System.Drawing.Point(15, 147);
            this.lblTenBN_Value.Name = "lblTenBN_Value";
            this.lblTenBN_Value.Size = new System.Drawing.Size(270, 22);
            this.lblTenBN_Value.TabIndex = 4;
            this.lblTenBN_Value.Text = "-";
            // 
            // lblNgayKham_Label
            // 
            this.lblNgayKham_Label.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNgayKham_Label.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblNgayKham_Label.Location = new System.Drawing.Point(15, 180);
            this.lblNgayKham_Label.Name = "lblNgayKham_Label";
            this.lblNgayKham_Label.Size = new System.Drawing.Size(270, 20);
            this.lblNgayKham_Label.TabIndex = 5;
            this.lblNgayKham_Label.Text = "Ngày khám:";
            // 
            // lblNgayKham_Value
            // 
            this.lblNgayKham_Value.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNgayKham_Value.Location = new System.Drawing.Point(15, 202);
            this.lblNgayKham_Value.Name = "lblNgayKham_Value";
            this.lblNgayKham_Value.Size = new System.Drawing.Size(270, 22);
            this.lblNgayKham_Value.TabIndex = 6;
            this.lblNgayKham_Value.Text = "-";
            // 
            // lblTenBS_Label
            // 
            this.lblTenBS_Label.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTenBS_Label.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblTenBS_Label.Location = new System.Drawing.Point(15, 235);
            this.lblTenBS_Label.Name = "lblTenBS_Label";
            this.lblTenBS_Label.Size = new System.Drawing.Size(270, 20);
            this.lblTenBS_Label.TabIndex = 7;
            this.lblTenBS_Label.Text = "Bác sĩ:";
            // 
            // lblTenBS_Value
            // 
            this.lblTenBS_Value.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTenBS_Value.Location = new System.Drawing.Point(15, 257);
            this.lblTenBS_Value.Name = "lblTenBS_Value";
            this.lblTenBS_Value.Size = new System.Drawing.Size(270, 22);
            this.lblTenBS_Value.TabIndex = 8;
            this.lblTenBS_Value.Text = "-";
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.lblTimThuoc);
            this.pnlRight.Controls.Add(this.txtTimThuoc);
            this.pnlRight.Controls.Add(this.dgvDanhMucThuoc);
            this.pnlRight.Controls.Add(this.lblSoLuong);
            this.pnlRight.Controls.Add(this.numSoLuong);
            this.pnlRight.Controls.Add(this.lblLieuDung);
            this.pnlRight.Controls.Add(this.txtLieuDung);
            this.pnlRight.Controls.Add(this.btnThemVaoDon);
            this.pnlRight.Controls.Add(this.pnlSeparator);
            this.pnlRight.Controls.Add(this.lblDonThuocTitle);
            this.pnlRight.Controls.Add(this.dgvDonThuoc);
            this.pnlRight.Controls.Add(this.pnlBottomButtons);
            this.pnlRight.Location = new System.Drawing.Point(300, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(700, 700);
            this.pnlRight.TabIndex = 1;
            // 
            // lblTimThuoc
            // 
            this.lblTimThuoc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTimThuoc.Location = new System.Drawing.Point(10, 15);
            this.lblTimThuoc.Name = "lblTimThuoc";
            this.lblTimThuoc.Size = new System.Drawing.Size(80, 20);
            this.lblTimThuoc.TabIndex = 0;
            this.lblTimThuoc.Text = "Tìm thuốc:";
            // 
            // txtTimThuoc
            // 
            this.txtTimThuoc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimThuoc.Location = new System.Drawing.Point(95, 12);
            this.txtTimThuoc.Name = "txtTimThuoc";
            this.txtTimThuoc.Size = new System.Drawing.Size(590, 30);
            this.txtTimThuoc.TabIndex = 1;
            this.txtTimThuoc.TextChanged += new System.EventHandler(this.txtTimThuoc_TextChanged);
            // 
            // dgvDanhMucThuoc
            // 
            this.dgvDanhMucThuoc.AllowUserToAddRows = false;
            this.dgvDanhMucThuoc.AllowUserToDeleteRows = false;
            this.dgvDanhMucThuoc.BackgroundColor = System.Drawing.Color.White;
            this.dgvDanhMucThuoc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDanhMucThuoc.ColumnHeadersHeight = 29;
            this.dgvDanhMucThuoc.Location = new System.Drawing.Point(10, 45);
            this.dgvDanhMucThuoc.MultiSelect = false;
            this.dgvDanhMucThuoc.Name = "dgvDanhMucThuoc";
            this.dgvDanhMucThuoc.ReadOnly = true;
            this.dgvDanhMucThuoc.RowHeadersVisible = false;
            this.dgvDanhMucThuoc.RowHeadersWidth = 51;
            this.dgvDanhMucThuoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDanhMucThuoc.Size = new System.Drawing.Size(675, 200);
            this.dgvDanhMucThuoc.TabIndex = 2;
            // 
            // lblSoLuong
            // 
            this.lblSoLuong.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSoLuong.Location = new System.Drawing.Point(10, 258);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(80, 20);
            this.lblSoLuong.TabIndex = 3;
            this.lblSoLuong.Text = "Số lượng:";
            // 
            // numSoLuong
            // 
            this.numSoLuong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numSoLuong.Location = new System.Drawing.Point(90, 258);
            this.numSoLuong.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.numSoLuong.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numSoLuong.Name = "numSoLuong";
            this.numSoLuong.Size = new System.Drawing.Size(100, 30);
            this.numSoLuong.TabIndex = 4;
            this.numSoLuong.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblLieuDung
            // 
            this.lblLieuDung.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLieuDung.Location = new System.Drawing.Point(210, 258);
            this.lblLieuDung.Name = "lblLieuDung";
            this.lblLieuDung.Size = new System.Drawing.Size(70, 20);
            this.lblLieuDung.TabIndex = 5;
            this.lblLieuDung.Text = "Liều dùng:";
            // 
            // txtLieuDung
            // 
            this.txtLieuDung.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLieuDung.Location = new System.Drawing.Point(285, 255);
            this.txtLieuDung.Name = "txtLieuDung";
            this.txtLieuDung.Size = new System.Drawing.Size(250, 30);
            this.txtLieuDung.TabIndex = 6;
            // 
            // btnThemVaoDon
            // 
            this.btnThemVaoDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.btnThemVaoDon.BorderColor = System.Drawing.Color.Transparent;
            this.btnThemVaoDon.BorderRadius = 6;
            this.btnThemVaoDon.BorderSize = 0;
            this.btnThemVaoDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemVaoDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemVaoDon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnThemVaoDon.ForeColor = System.Drawing.Color.White;
            this.btnThemVaoDon.Location = new System.Drawing.Point(545, 252);
            this.btnThemVaoDon.Name = "btnThemVaoDon";
            this.btnThemVaoDon.Size = new System.Drawing.Size(140, 36);
            this.btnThemVaoDon.TabIndex = 7;
            this.btnThemVaoDon.Text = "➕ Thêm vào đơn";
            this.btnThemVaoDon.UseVisualStyleBackColor = false;
            this.btnThemVaoDon.Click += new System.EventHandler(this.btnThemVaoDon_Click);
            // 
            // pnlSeparator
            // 
            this.pnlSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.pnlSeparator.Location = new System.Drawing.Point(10, 300);
            this.pnlSeparator.Name = "pnlSeparator";
            this.pnlSeparator.Size = new System.Drawing.Size(675, 1);
            this.pnlSeparator.TabIndex = 8;
            // 
            // lblDonThuocTitle
            // 
            this.lblDonThuocTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDonThuocTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.lblDonThuocTitle.Location = new System.Drawing.Point(10, 310);
            this.lblDonThuocTitle.Name = "lblDonThuocTitle";
            this.lblDonThuocTitle.Size = new System.Drawing.Size(200, 25);
            this.lblDonThuocTitle.TabIndex = 9;
            this.lblDonThuocTitle.Text = "ĐƠN THUỐC";
            // 
            // dgvDonThuoc
            // 
            this.dgvDonThuoc.AllowUserToAddRows = false;
            this.dgvDonThuoc.AllowUserToDeleteRows = false;
            this.dgvDonThuoc.BackgroundColor = System.Drawing.Color.White;
            this.dgvDonThuoc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDonThuoc.ColumnHeadersHeight = 29;
            this.dgvDonThuoc.Location = new System.Drawing.Point(10, 340);
            this.dgvDonThuoc.MultiSelect = false;
            this.dgvDonThuoc.Name = "dgvDonThuoc";
            this.dgvDonThuoc.RowHeadersVisible = false;
            this.dgvDonThuoc.RowHeadersWidth = 51;
            this.dgvDonThuoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDonThuoc.Size = new System.Drawing.Size(675, 290);
            this.dgvDonThuoc.TabIndex = 10;
            this.dgvDonThuoc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDonThuoc_CellClick);
            // 
            // pnlBottomButtons
            // 
            this.pnlBottomButtons.BackColor = System.Drawing.Color.White;
            this.pnlBottomButtons.Controls.Add(this.btnLuuDon);
            this.pnlBottomButtons.Controls.Add(this.btnInDon);
            this.pnlBottomButtons.Controls.Add(this.btnDong);
            this.pnlBottomButtons.Location = new System.Drawing.Point(10, 638);
            this.pnlBottomButtons.Name = "pnlBottomButtons";
            this.pnlBottomButtons.Size = new System.Drawing.Size(675, 50);
            this.pnlBottomButtons.TabIndex = 11;
            // 
            // btnLuuDon
            // 
            this.btnLuuDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.btnLuuDon.BorderColor = System.Drawing.Color.Transparent;
            this.btnLuuDon.BorderRadius = 6;
            this.btnLuuDon.BorderSize = 0;
            this.btnLuuDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuuDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuDon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLuuDon.ForeColor = System.Drawing.Color.White;
            this.btnLuuDon.Location = new System.Drawing.Point(0, 7);
            this.btnLuuDon.Name = "btnLuuDon";
            this.btnLuuDon.Size = new System.Drawing.Size(180, 36);
            this.btnLuuDon.TabIndex = 0;
            this.btnLuuDon.Text = "💾 Lưu đơn thuốc";
            this.btnLuuDon.UseVisualStyleBackColor = false;
            this.btnLuuDon.Click += new System.EventHandler(this.btnLuuDon_Click);
            // 
            // btnInDon
            // 
            this.btnInDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.btnInDon.BorderColor = System.Drawing.Color.Transparent;
            this.btnInDon.BorderRadius = 6;
            this.btnInDon.BorderSize = 0;
            this.btnInDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInDon.Enabled = false;
            this.btnInDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInDon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnInDon.ForeColor = System.Drawing.Color.White;
            this.btnInDon.Location = new System.Drawing.Point(190, 7);
            this.btnInDon.Name = "btnInDon";
            this.btnInDon.Size = new System.Drawing.Size(150, 36);
            this.btnInDon.TabIndex = 1;
            this.btnInDon.Text = "🖨️ In đơn thuốc";
            this.btnInDon.UseVisualStyleBackColor = false;
            this.btnInDon.Click += new System.EventHandler(this.btnInDon_Click);
            // 
            // btnDong
            // 
            this.btnDong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.btnDong.BorderColor = System.Drawing.Color.Transparent;
            this.btnDong.BorderRadius = 6;
            this.btnDong.BorderSize = 0;
            this.btnDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDong.ForeColor = System.Drawing.Color.White;
            this.btnDong.Location = new System.Drawing.Point(350, 7);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(120, 36);
            this.btnDong.TabIndex = 2;
            this.btnDong.Text = "✖ Đóng";
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // frmDonThuoc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlRight);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDonThuoc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "💊 Kê Đơn Thuốc";
            this.Load += new System.EventHandler(this.frmDonThuoc_Load);
            this.pnlLeft.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhMucThuoc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonThuoc)).EndInit();
            this.pnlBottomButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        // Left panel
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblTitle_Left;
        private System.Windows.Forms.Label lblMaPK_Label;
        private System.Windows.Forms.Label lblMaPK_Value;
        private System.Windows.Forms.Label lblTenBN_Label;
        private System.Windows.Forms.Label lblTenBN_Value;
        private System.Windows.Forms.Label lblNgayKham_Label;
        private System.Windows.Forms.Label lblNgayKham_Value;
        private System.Windows.Forms.Label lblTenBS_Label;
        private System.Windows.Forms.Label lblTenBS_Value;

        // Right panel
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblTimThuoc;
        private System.Windows.Forms.TextBox txtTimThuoc;
        private System.Windows.Forms.DataGridView dgvDanhMucThuoc;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.Label lblLieuDung;
        private System.Windows.Forms.TextBox txtLieuDung;
        private PhongKhamYTe.Controls.RoundedButton btnThemVaoDon;
        private System.Windows.Forms.Panel pnlSeparator;
        private System.Windows.Forms.Label lblDonThuocTitle;
        private System.Windows.Forms.DataGridView dgvDonThuoc;
        private System.Windows.Forms.Panel pnlBottomButtons;
        private PhongKhamYTe.Controls.RoundedButton btnLuuDon;
        private PhongKhamYTe.Controls.RoundedButton btnInDon;
        private PhongKhamYTe.Controls.RoundedButton btnDong;
    }
}
