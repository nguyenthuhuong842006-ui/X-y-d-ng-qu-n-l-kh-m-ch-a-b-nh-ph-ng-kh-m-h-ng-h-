namespace PhongKhamYTe.Forms
{
    partial class Mainform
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
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.btnUser = new System.Windows.Forms.Button();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnTrangChu = new System.Windows.Forms.Button();
            this.btnDatLich = new System.Windows.Forms.Button();
            this.btnPhieuKham = new System.Windows.Forms.Button();
            this.btnNhanSu = new System.Windows.Forms.Button();
            this.btnThuoc = new System.Windows.Forms.Button();
            this.btnBaoCao = new System.Windows.Forms.Button();
            this.pnlSidebarBottom = new System.Windows.Forms.Panel();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.pnlContainer = new System.Windows.Forms.Panel();
            this.pnlTopBar.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlSidebarBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.White;
            this.pnlTopBar.Controls.Add(this.btnUser);
            this.pnlTopBar.Controls.Add(this.lblLogo);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1280, 56);
            this.pnlTopBar.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.lblLogo.Location = new System.Drawing.Point(20, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(300, 56);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "🏥 Phòng Khám Hưng Hà";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnUser
            // 
            this.btnUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUser.BackColor = System.Drawing.Color.White;
            this.btnUser.FlatAppearance.BorderSize = 0;
            this.btnUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnUser.Location = new System.Drawing.Point(1100, 10);
            this.btnUser.Name = "btnUser";
            this.btnUser.Size = new System.Drawing.Size(160, 36);
            this.btnUser.TabIndex = 2;
            this.btnUser.Text = "👤 Tên User ▼";
            this.btnUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUser.UseVisualStyleBackColor = false;
            this.btnUser.Click += new System.EventHandler(this.btnUser_Click);
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.White;
            this.pnlSidebar.Controls.Add(this.pnlSidebarBottom);
            this.pnlSidebar.Controls.Add(this.btnBaoCao);
            this.pnlSidebar.Controls.Add(this.btnThuoc);
            this.pnlSidebar.Controls.Add(this.btnNhanSu);
            this.pnlSidebar.Controls.Add(this.btnPhieuKham);
            this.pnlSidebar.Controls.Add(this.btnDatLich);
            this.pnlSidebar.Controls.Add(this.btnTrangChu);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 56);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(180, 664);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnTrangChu
            // 
            this.btnTrangChu.BackColor = System.Drawing.Color.White;
            this.btnTrangChu.FlatAppearance.BorderSize = 0;
            this.btnTrangChu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrangChu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTrangChu.Location = new System.Drawing.Point(0, 20);
            this.btnTrangChu.Name = "btnTrangChu";
            this.btnTrangChu.Size = new System.Drawing.Size(180, 44);
            this.btnTrangChu.TabIndex = 0;
            this.btnTrangChu.Text = "🏠 Trang chủ";
            this.btnTrangChu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTrangChu.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnTrangChu.UseVisualStyleBackColor = false;
            this.btnTrangChu.Click += new System.EventHandler(this.btnTrangChu_Click);
            // 
            // btnDatLich
            // 
            this.btnDatLich.BackColor = System.Drawing.Color.White;
            this.btnDatLich.FlatAppearance.BorderSize = 0;
            this.btnDatLich.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDatLich.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDatLich.Location = new System.Drawing.Point(0, 70);
            this.btnDatLich.Name = "btnDatLich";
            this.btnDatLich.Size = new System.Drawing.Size(180, 44);
            this.btnDatLich.TabIndex = 1;
            this.btnDatLich.Text = "📅 Đặt lịch";
            this.btnDatLich.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDatLich.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnDatLich.UseVisualStyleBackColor = false;
            this.btnDatLich.Click += new System.EventHandler(this.btnDatLich_Click);
            // 
            // btnPhieuKham
            // 
            this.btnPhieuKham.BackColor = System.Drawing.Color.White;
            this.btnPhieuKham.FlatAppearance.BorderSize = 0;
            this.btnPhieuKham.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPhieuKham.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPhieuKham.Location = new System.Drawing.Point(0, 120);
            this.btnPhieuKham.Name = "btnPhieuKham";
            this.btnPhieuKham.Size = new System.Drawing.Size(180, 44);
            this.btnPhieuKham.TabIndex = 2;
            this.btnPhieuKham.Text = "📋 Phiếu khám";
            this.btnPhieuKham.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPhieuKham.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnPhieuKham.UseVisualStyleBackColor = false;
            this.btnPhieuKham.Click += new System.EventHandler(this.btnPhieuKham_Click);
            // 
            // btnNhanSu
            // 
            this.btnNhanSu.BackColor = System.Drawing.Color.White;
            this.btnNhanSu.FlatAppearance.BorderSize = 0;
            this.btnNhanSu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhanSu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNhanSu.Location = new System.Drawing.Point(0, 170);
            this.btnNhanSu.Name = "btnNhanSu";
            this.btnNhanSu.Size = new System.Drawing.Size(180, 44);
            this.btnNhanSu.TabIndex = 3;
            this.btnNhanSu.Text = "👥 Nhân sự";
            this.btnNhanSu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNhanSu.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNhanSu.UseVisualStyleBackColor = false;
            this.btnNhanSu.Click += new System.EventHandler(this.btnNhanSu_Click);
            // 
            // btnThuoc
            // 
            this.btnThuoc.BackColor = System.Drawing.Color.White;
            this.btnThuoc.FlatAppearance.BorderSize = 0;
            this.btnThuoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThuoc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnThuoc.Location = new System.Drawing.Point(0, 220);
            this.btnThuoc.Name = "btnThuoc";
            this.btnThuoc.Size = new System.Drawing.Size(180, 44);
            this.btnThuoc.TabIndex = 4;
            this.btnThuoc.Text = "💊 Thuốc";
            this.btnThuoc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThuoc.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnThuoc.UseVisualStyleBackColor = false;
            this.btnThuoc.Click += new System.EventHandler(this.btnThuoc_Click);
            // 
            // btnBaoCao
            // 
            this.btnBaoCao.BackColor = System.Drawing.Color.White;
            this.btnBaoCao.FlatAppearance.BorderSize = 0;
            this.btnBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaoCao.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnBaoCao.Location = new System.Drawing.Point(0, 270);
            this.btnBaoCao.Name = "btnBaoCao";
            this.btnBaoCao.Size = new System.Drawing.Size(180, 44);
            this.btnBaoCao.TabIndex = 5;
            this.btnBaoCao.Text = "📊 Báo cáo";
            this.btnBaoCao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBaoCao.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnBaoCao.UseVisualStyleBackColor = false;
            this.btnBaoCao.Click += new System.EventHandler(this.btnBaoCao_Click);
            // 
            // pnlSidebarBottom
            // 
            this.pnlSidebarBottom.Controls.Add(this.btnDangXuat);
            this.pnlSidebarBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSidebarBottom.Location = new System.Drawing.Point(0, 604);
            this.pnlSidebarBottom.Name = "pnlSidebarBottom";
            this.pnlSidebarBottom.Size = new System.Drawing.Size(180, 60);
            this.pnlSidebarBottom.TabIndex = 6;
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.BackColor = System.Drawing.Color.White;
            this.btnDangXuat.FlatAppearance.BorderSize = 0;
            this.btnDangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDangXuat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(64)))), ((int)(((byte)(95)))));
            this.btnDangXuat.Location = new System.Drawing.Point(0, 10);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(180, 44);
            this.btnDangXuat.TabIndex = 0;
            this.btnDangXuat.Text = "🚪 Đăng xuất";
            this.btnDangXuat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDangXuat.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnDangXuat.UseVisualStyleBackColor = false;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // pnlContainer
            // 
            this.pnlContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContainer.Location = new System.Drawing.Point(180, 56);
            this.pnlContainer.Name = "pnlContainer";
            this.pnlContainer.Size = new System.Drawing.Size(1100, 664);
            this.pnlContainer.TabIndex = 2;
            // 
            // Mainform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlContainer);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlTopBar);
            this.MinimumSize = new System.Drawing.Size(1280, 720);
            this.Name = "Mainform";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Phòng Khám Hưng Hà - Hệ Thống Quản Lý";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Mainform_Load);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebarBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnUser;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnTrangChu;
        private System.Windows.Forms.Button btnDatLich;
        private System.Windows.Forms.Button btnPhieuKham;
        private System.Windows.Forms.Button btnNhanSu;
        private System.Windows.Forms.Button btnThuoc;
        private System.Windows.Forms.Button btnBaoCao;
        private System.Windows.Forms.Panel pnlSidebarBottom;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Panel pnlContainer;
    }
}
