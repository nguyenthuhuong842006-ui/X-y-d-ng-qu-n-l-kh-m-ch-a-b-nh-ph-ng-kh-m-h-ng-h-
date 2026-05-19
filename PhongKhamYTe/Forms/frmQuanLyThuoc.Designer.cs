namespace PhongKhamYTe.Forms
{
    partial class frmQuanLyThuoc
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnResetFilter = new PhongKhamYTe.Controls.RoundedButton();
            this.cbNhaSX = new System.Windows.Forms.ComboBox();
            this.lblNhaSX = new System.Windows.Forms.Label();
            this.txtTimThuoc = new System.Windows.Forms.TextBox();
            this.btnThemThuoc = new PhongKhamYTe.Controls.RoundedButton();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlInlineForm = new System.Windows.Forms.Panel();
            this.btnHuyInline = new PhongKhamYTe.Controls.RoundedButton();
            this.btnLuuThuoc = new PhongKhamYTe.Controls.RoundedButton();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.txtNhaSX = new System.Windows.Forms.TextBox();
            this.lblNhaSXForm = new System.Windows.Forms.Label();
            this.txtDonVi = new System.Windows.Forms.TextBox();
            this.lblDonVi = new System.Windows.Forms.Label();
            this.txtTenThuoc = new System.Windows.Forms.TextBox();
            this.lblTenThuoc = new System.Windows.Forms.Label();
            this.lblInlineTitle = new System.Windows.Forms.Label();
            this.dgvThuoc = new System.Windows.Forms.DataGridView();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblFooter = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlInlineForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThuoc)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.btnResetFilter);
            this.pnlTop.Controls.Add(this.cbNhaSX);
            this.pnlTop.Controls.Add(this.lblNhaSX);
            this.pnlTop.Controls.Add(this.txtTimThuoc);
            this.pnlTop.Controls.Add(this.btnThemThuoc);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Padding = new System.Windows.Forms.Padding(20, 15, 20, 10);
            this.pnlTop.Size = new System.Drawing.Size(1100, 70);
            this.pnlTop.TabIndex = 0;
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(5, 5, 5);
            this.lblTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "💊 Quản Lý Thuốc";
            // btnThemThuoc
            this.btnThemThuoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThemThuoc.BackColor = System.Drawing.Color.FromArgb(45, 156, 219);
            this.btnThemThuoc.BorderColor = System.Drawing.Color.Transparent;
            this.btnThemThuoc.BorderRadius = 6;
            this.btnThemThuoc.BorderSize = 0;
            this.btnThemThuoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemThuoc.FlatAppearance.BorderSize = 0;
            this.btnThemThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemThuoc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnThemThuoc.ForeColor = System.Drawing.Color.White;
            this.btnThemThuoc.Location = new System.Drawing.Point(930, 17);
            this.btnThemThuoc.Name = "btnThemThuoc";
            this.btnThemThuoc.Size = new System.Drawing.Size(150, 36);
            this.btnThemThuoc.TabIndex = 1;
            this.btnThemThuoc.Text = "➕ Thêm thuốc mới";
            this.btnThemThuoc.UseVisualStyleBackColor = false;
            this.btnThemThuoc.Click += new System.EventHandler(this.btnThemThuoc_Click);
            // txtTimThuoc
            this.txtTimThuoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimThuoc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimThuoc.ForeColor = System.Drawing.Color.Gray;
            this.txtTimThuoc.Location = new System.Drawing.Point(260, 20);
            this.txtTimThuoc.Name = "txtTimThuoc";
            this.txtTimThuoc.Size = new System.Drawing.Size(280, 25);
            this.txtTimThuoc.TabIndex = 2;
            this.txtTimThuoc.Text = "🔍 Tìm theo tên thuốc...";
            this.txtTimThuoc.TextChanged += new System.EventHandler(this.txtTimThuoc_TextChanged);
            this.txtTimThuoc.Enter += new System.EventHandler(this.txtTimThuoc_Enter);
            this.txtTimThuoc.Leave += new System.EventHandler(this.txtTimThuoc_Leave);
            // lblNhaSX
            this.lblNhaSX.AutoSize = true;
            this.lblNhaSX.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNhaSX.Location = new System.Drawing.Point(555, 23);
            this.lblNhaSX.Name = "lblNhaSX";
            this.lblNhaSX.TabIndex = 3;
            this.lblNhaSX.Text = "Nhà SX:";
            // cbNhaSX
            this.cbNhaSX.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbNhaSX.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbNhaSX.Items.AddRange(new object[] { "Tất cả nhà SX" });
            this.cbNhaSX.Location = new System.Drawing.Point(640, 20);
            this.cbNhaSX.Name = "cbNhaSX";
            this.cbNhaSX.Size = new System.Drawing.Size(200, 25);
            this.cbNhaSX.TabIndex = 4;
            this.cbNhaSX.SelectedIndexChanged += new System.EventHandler(this.cbNhaSX_SelectedIndexChanged);
            // btnResetFilter
            this.btnResetFilter.BackColor = System.Drawing.Color.FromArgb(101, 103, 107);
            this.btnResetFilter.BorderColor = System.Drawing.Color.Transparent;
            this.btnResetFilter.BorderRadius = 6;
            this.btnResetFilter.BorderSize = 0;
            this.btnResetFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetFilter.FlatAppearance.BorderSize = 0;
            this.btnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnResetFilter.ForeColor = System.Drawing.Color.White;
            this.btnResetFilter.Location = new System.Drawing.Point(855, 17);
            this.btnResetFilter.Name = "btnResetFilter";
            this.btnResetFilter.Size = new System.Drawing.Size(70, 36);
            this.btnResetFilter.TabIndex = 5;
            this.btnResetFilter.Text = "↺ Reset";
            this.btnResetFilter.UseVisualStyleBackColor = false;
            this.btnResetFilter.Click += new System.EventHandler(this.btnResetFilter_Click);
            // pnlInlineForm
            this.pnlInlineForm.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.pnlInlineForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInlineForm.Controls.Add(this.lblInlineTitle);
            this.pnlInlineForm.Controls.Add(this.lblTenThuoc);
            this.pnlInlineForm.Controls.Add(this.txtTenThuoc);
            this.pnlInlineForm.Controls.Add(this.lblDonVi);
            this.pnlInlineForm.Controls.Add(this.txtDonVi);
            this.pnlInlineForm.Controls.Add(this.lblNhaSXForm);
            this.pnlInlineForm.Controls.Add(this.txtNhaSX);
            this.pnlInlineForm.Controls.Add(this.lblMoTa);
            this.pnlInlineForm.Controls.Add(this.txtMoTa);
            this.pnlInlineForm.Controls.Add(this.btnLuuThuoc);
            this.pnlInlineForm.Controls.Add(this.btnHuyInline);
            this.pnlInlineForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInlineForm.Location = new System.Drawing.Point(0, 70);
            this.pnlInlineForm.Name = "pnlInlineForm";
            this.pnlInlineForm.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.pnlInlineForm.Size = new System.Drawing.Size(1100, 110);
            this.pnlInlineForm.TabIndex = 1;
            this.pnlInlineForm.Visible = false;
            // lblInlineTitle
            this.lblInlineTitle.AutoSize = true;
            this.lblInlineTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblInlineTitle.ForeColor = System.Drawing.Color.FromArgb(45, 156, 219);
            this.lblInlineTitle.Location = new System.Drawing.Point(20, 12);
            this.lblInlineTitle.Name = "lblInlineTitle";
            this.lblInlineTitle.TabIndex = 0;
            this.lblInlineTitle.Text = "➕ Thêm thuốc";
            // lblTenThuoc
            this.lblTenThuoc.AutoSize = true;
            this.lblTenThuoc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTenThuoc.Location = new System.Drawing.Point(20, 42);
            this.lblTenThuoc.Name = "lblTenThuoc";
            this.lblTenThuoc.TabIndex = 1;
            this.lblTenThuoc.Text = "Tên thuốc *:";
            // txtTenThuoc
            this.txtTenThuoc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTenThuoc.Location = new System.Drawing.Point(20, 60);
            this.txtTenThuoc.Name = "txtTenThuoc";
            this.txtTenThuoc.Size = new System.Drawing.Size(220, 25);
            this.txtTenThuoc.TabIndex = 2;
            // lblDonVi
            this.lblDonVi.AutoSize = true;
            this.lblDonVi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDonVi.Location = new System.Drawing.Point(255, 42);
            this.lblDonVi.Name = "lblDonVi";
            this.lblDonVi.TabIndex = 3;
            this.lblDonVi.Text = "Đơn vị *:";
            // txtDonVi
            this.txtDonVi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDonVi.Location = new System.Drawing.Point(255, 60);
            this.txtDonVi.Name = "txtDonVi";
            this.txtDonVi.Size = new System.Drawing.Size(150, 25);
            this.txtDonVi.TabIndex = 4;
            // lblNhaSXForm
            this.lblNhaSXForm.AutoSize = true;
            this.lblNhaSXForm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNhaSXForm.Location = new System.Drawing.Point(420, 42);
            this.lblNhaSXForm.Name = "lblNhaSXForm";
            this.lblNhaSXForm.TabIndex = 5;
            this.lblNhaSXForm.Text = "Nhà sản xuất:";
            // txtNhaSX
            this.txtNhaSX.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNhaSX.Location = new System.Drawing.Point(420, 60);
            this.txtNhaSX.Name = "txtNhaSX";
            this.txtNhaSX.Size = new System.Drawing.Size(220, 25);
            this.txtNhaSX.TabIndex = 6;
            // lblMoTa
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMoTa.Location = new System.Drawing.Point(655, 42);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.TabIndex = 7;
            this.lblMoTa.Text = "Mô tả/Công dụng:";
            // txtMoTa
            this.txtMoTa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMoTa.Location = new System.Drawing.Point(655, 60);
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(220, 25);
            this.txtMoTa.TabIndex = 8;
            // btnLuuThuoc
            this.btnLuuThuoc.BackColor = System.Drawing.Color.FromArgb(45, 156, 219);
            this.btnLuuThuoc.BorderColor = System.Drawing.Color.Transparent;
            this.btnLuuThuoc.BorderRadius = 6;
            this.btnLuuThuoc.BorderSize = 0;
            this.btnLuuThuoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuuThuoc.FlatAppearance.BorderSize = 0;
            this.btnLuuThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuThuoc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLuuThuoc.ForeColor = System.Drawing.Color.White;
            this.btnLuuThuoc.Location = new System.Drawing.Point(890, 55);
            this.btnLuuThuoc.Name = "btnLuuThuoc";
            this.btnLuuThuoc.Size = new System.Drawing.Size(90, 36);
            this.btnLuuThuoc.TabIndex = 9;
            this.btnLuuThuoc.Text = "💾 Lưu";
            this.btnLuuThuoc.UseVisualStyleBackColor = false;
            this.btnLuuThuoc.Click += new System.EventHandler(this.btnLuuThuoc_Click);
            // btnHuyInline
            this.btnHuyInline.BackColor = System.Drawing.Color.FromArgb(101, 103, 107);
            this.btnHuyInline.BorderColor = System.Drawing.Color.Transparent;
            this.btnHuyInline.BorderRadius = 6;
            this.btnHuyInline.BorderSize = 0;
            this.btnHuyInline.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuyInline.FlatAppearance.BorderSize = 0;
            this.btnHuyInline.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyInline.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnHuyInline.ForeColor = System.Drawing.Color.White;
            this.btnHuyInline.Location = new System.Drawing.Point(990, 55);
            this.btnHuyInline.Name = "btnHuyInline";
            this.btnHuyInline.Size = new System.Drawing.Size(80, 36);
            this.btnHuyInline.TabIndex = 10;
            this.btnHuyInline.Text = "✖ Hủy";
            this.btnHuyInline.UseVisualStyleBackColor = false;
            this.btnHuyInline.Click += new System.EventHandler(this.btnHuyInline_Click);
            // dgvThuoc
            this.dgvThuoc.AllowUserToAddRows = false;
            this.dgvThuoc.AllowUserToDeleteRows = false;
            this.dgvThuoc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThuoc.BackgroundColor = System.Drawing.Color.White;
            this.dgvThuoc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvThuoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvThuoc.Location = new System.Drawing.Point(0, 70);
            this.dgvThuoc.Name = "dgvThuoc";
            this.dgvThuoc.ReadOnly = true;
            this.dgvThuoc.RowHeadersVisible = false;
            this.dgvThuoc.RowTemplate.Height = 44;
            this.dgvThuoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvThuoc.Size = new System.Drawing.Size(1100, 590);
            this.dgvThuoc.TabIndex = 2;
            this.dgvThuoc.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvThuoc_CellContentClick);
            // pnlBottom
            this.pnlBottom.BackColor = System.Drawing.Color.White;
            this.pnlBottom.Controls.Add(this.lblFooter);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 660);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Padding = new System.Windows.Forms.Padding(20, 8, 20, 8);
            this.pnlBottom.Size = new System.Drawing.Size(1100, 40);
            this.pnlBottom.TabIndex = 3;
            // lblFooter
            this.lblFooter.AutoSize = true;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(101, 103, 107);
            this.lblFooter.Location = new System.Drawing.Point(20, 10);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.TabIndex = 0;
            this.lblFooter.Text = "Tổng: 0 thuốc";
            // frmQuanLyThuoc
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.dgvThuoc);
            this.Controls.Add(this.pnlInlineForm);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlBottom);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmQuanLyThuoc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản Lý Thuốc";
            this.Load += new System.EventHandler(this.frmQuanLyThuoc_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlInlineForm.ResumeLayout(false);
            this.pnlInlineForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThuoc)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private PhongKhamYTe.Controls.RoundedButton btnThemThuoc;
        private System.Windows.Forms.TextBox txtTimThuoc;
        private System.Windows.Forms.Label lblNhaSX;
        private System.Windows.Forms.ComboBox cbNhaSX;
        private PhongKhamYTe.Controls.RoundedButton btnResetFilter;
        private System.Windows.Forms.Panel pnlInlineForm;
        private System.Windows.Forms.Label lblInlineTitle;
        private System.Windows.Forms.Label lblTenThuoc;
        private System.Windows.Forms.TextBox txtTenThuoc;
        private System.Windows.Forms.Label lblDonVi;
        private System.Windows.Forms.TextBox txtDonVi;
        private System.Windows.Forms.Label lblNhaSXForm;
        private System.Windows.Forms.TextBox txtNhaSX;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.TextBox txtMoTa;
        private PhongKhamYTe.Controls.RoundedButton btnLuuThuoc;
        private PhongKhamYTe.Controls.RoundedButton btnHuyInline;
        private System.Windows.Forms.DataGridView dgvThuoc;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblFooter;
    }
}
