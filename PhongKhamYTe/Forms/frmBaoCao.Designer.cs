using System.Drawing;
using System.Windows.Forms;
using PhongKhamYTe.Controls;

namespace PhongKhamYTe.Forms
{
    partial class frmBaoCao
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.btnInBaoCao = new PhongKhamYTe.Controls.RoundedButton();
            this.btnTimKiem = new PhongKhamYTe.Controls.RoundedButton();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.txtTimPhieuKham = new System.Windows.Forms.TextBox();
            this.lblTimPhieuKham = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlHieuSuat = new System.Windows.Forms.Panel();
            this.dgvHieuSuatBacSi = new System.Windows.Forms.DataGridView();
            this.lblHieuSuatTitle = new System.Windows.Forms.Label();
            this.pnlPhieuKham = new System.Windows.Forms.Panel();
            this.dgvPhieuKham = new System.Windows.Forms.DataGridView();
            this.lblPhieuKhamTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlHieuSuat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHieuSuatBacSi)).BeginInit();
            this.pnlPhieuKham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuKham)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.pnlHeader.Size = new System.Drawing.Size(1200, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTitle.Location = new System.Drawing.Point(18, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(186, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "📊 Báo Cáo - Thống Kê";
            // 
            // pnlSearch
            // 
            this.pnlSearch.BackColor = System.Drawing.Color.White;
            this.pnlSearch.Controls.Add(this.btnInBaoCao);
            this.pnlSearch.Controls.Add(this.btnTimKiem);
            this.pnlSearch.Controls.Add(this.dtpDenNgay);
            this.pnlSearch.Controls.Add(this.lblDenNgay);
            this.pnlSearch.Controls.Add(this.dtpTuNgay);
            this.pnlSearch.Controls.Add(this.lblTuNgay);
            this.pnlSearch.Controls.Add(this.txtTimPhieuKham);
            this.pnlSearch.Controls.Add(this.lblTimPhieuKham);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Location = new System.Drawing.Point(0, 60);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.pnlSearch.Size = new System.Drawing.Size(1200, 120);
            this.pnlSearch.TabIndex = 1;
            // 
            // btnInBaoCao
            // 
            this.btnInBaoCao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnInBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnInBaoCao.BorderColor = System.Drawing.Color.Transparent;
            this.btnInBaoCao.BorderRadius = 6;
            this.btnInBaoCao.BorderSize = 0;
            this.btnInBaoCao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInBaoCao.FlatAppearance.BorderSize = 0;
            this.btnInBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInBaoCao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInBaoCao.ForeColor = System.Drawing.Color.White;
            this.btnInBaoCao.Location = new System.Drawing.Point(1020, 68);
            this.btnInBaoCao.Name = "btnInBaoCao";
            this.btnInBaoCao.Size = new System.Drawing.Size(160, 36);
            this.btnInBaoCao.TabIndex = 7;
            this.btnInBaoCao.Text = "🖨️ In báo cáo";
            this.btnInBaoCao.UseVisualStyleBackColor = false;
            this.btnInBaoCao.Click += new System.EventHandler(this.btnInBaoCao_Click);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.btnTimKiem.BorderColor = System.Drawing.Color.Transparent;
            this.btnTimKiem.BorderRadius = 6;
            this.btnTimKiem.BorderSize = 0;
            this.btnTimKiem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimKiem.FlatAppearance.BorderSize = 0;
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(840, 68);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(160, 36);
            this.btnTimKiem.TabIndex = 6;
            this.btnTimKiem.Text = "🔍 Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CalendarFont = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(540, 73);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(200, 25);
            this.dtpDenNgay.TabIndex = 5;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDenNgay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblDenNgay.Location = new System.Drawing.Point(450, 76);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(70, 19);
            this.lblDenNgay.TabIndex = 4;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CalendarFont = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(110, 73);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(200, 25);
            this.dtpTuNgay.TabIndex = 3;
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTuNgay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTuNgay.Location = new System.Drawing.Point(20, 76);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(61, 19);
            this.lblTuNgay.TabIndex = 2;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // txtTimPhieuKham
            // 
            this.txtTimPhieuKham.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimPhieuKham.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimPhieuKham.Location = new System.Drawing.Point(20, 35);
            this.txtTimPhieuKham.Name = "txtTimPhieuKham";
            this.txtTimPhieuKham.Size = new System.Drawing.Size(1160, 25);
            this.txtTimPhieuKham.TabIndex = 1;
            // 
            // lblTimPhieuKham
            // 
            this.lblTimPhieuKham.AutoSize = true;
            this.lblTimPhieuKham.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimPhieuKham.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTimPhieuKham.Location = new System.Drawing.Point(20, 13);
            this.lblTimPhieuKham.Name = "lblTimPhieuKham";
            this.lblTimPhieuKham.Size = new System.Drawing.Size(310, 19);
            this.lblTimPhieuKham.TabIndex = 0;
            this.lblTimPhieuKham.Text = "Tìm kiếm phiếu khám (Tên BN, Mã đợt, Ngày):";
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlContent.Controls.Add(this.pnlHieuSuat);
            this.pnlContent.Controls.Add(this.pnlPhieuKham);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 180);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnlContent.Size = new System.Drawing.Size(1200, 520);
            this.pnlContent.TabIndex = 2;
            // 
            // pnlHieuSuat
            // 
            this.pnlHieuSuat.BackColor = System.Drawing.Color.White;
            this.pnlHieuSuat.Controls.Add(this.dgvHieuSuatBacSi);
            this.pnlHieuSuat.Controls.Add(this.lblHieuSuatTitle);
            this.pnlHieuSuat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHieuSuat.Location = new System.Drawing.Point(20, 310);
            this.pnlHieuSuat.Name = "pnlHieuSuat";
            this.pnlHieuSuat.Padding = new System.Windows.Forms.Padding(15);
            this.pnlHieuSuat.Size = new System.Drawing.Size(1160, 190);
            this.pnlHieuSuat.TabIndex = 1;
            // 
            // dgvHieuSuatBacSi
            // 
            this.dgvHieuSuatBacSi.AllowUserToAddRows = false;
            this.dgvHieuSuatBacSi.AllowUserToDeleteRows = false;
            this.dgvHieuSuatBacSi.AllowUserToResizeRows = false;
            this.dgvHieuSuatBacSi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHieuSuatBacSi.BackgroundColor = System.Drawing.Color.White;
            this.dgvHieuSuatBacSi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHieuSuatBacSi.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvHieuSuatBacSi.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvHieuSuatBacSi.ColumnHeadersHeight = 44;
            this.dgvHieuSuatBacSi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvHieuSuatBacSi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHieuSuatBacSi.EnableHeadersVisualStyles = false;
            this.dgvHieuSuatBacSi.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.dgvHieuSuatBacSi.Location = new System.Drawing.Point(15, 45);
            this.dgvHieuSuatBacSi.MultiSelect = false;
            this.dgvHieuSuatBacSi.Name = "dgvHieuSuatBacSi";
            this.dgvHieuSuatBacSi.ReadOnly = true;
            this.dgvHieuSuatBacSi.RowHeadersVisible = false;
            this.dgvHieuSuatBacSi.RowTemplate.Height = 44;
            this.dgvHieuSuatBacSi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHieuSuatBacSi.Size = new System.Drawing.Size(1130, 130);
            this.dgvHieuSuatBacSi.TabIndex = 1;
            // 
            // lblHieuSuatTitle
            // 
            this.lblHieuSuatTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHieuSuatTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHieuSuatTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblHieuSuatTitle.Location = new System.Drawing.Point(15, 15);
            this.lblHieuSuatTitle.Name = "lblHieuSuatTitle";
            this.lblHieuSuatTitle.Size = new System.Drawing.Size(1130, 30);
            this.lblHieuSuatTitle.TabIndex = 0;
            this.lblHieuSuatTitle.Text = "HIỆU SUẤT BÁC SĨ";
            // 
            // pnlPhieuKham
            // 
            this.pnlPhieuKham.BackColor = System.Drawing.Color.White;
            this.pnlPhieuKham.Controls.Add(this.dgvPhieuKham);
            this.pnlPhieuKham.Controls.Add(this.lblPhieuKhamTitle);
            this.pnlPhieuKham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPhieuKham.Location = new System.Drawing.Point(20, 10);
            this.pnlPhieuKham.Name = "pnlPhieuKham";
            this.pnlPhieuKham.Padding = new System.Windows.Forms.Padding(15);
            this.pnlPhieuKham.Size = new System.Drawing.Size(1160, 490);
            this.pnlPhieuKham.TabIndex = 0;
            // 
            // dgvPhieuKham
            // 
            this.dgvPhieuKham.AllowUserToAddRows = false;
            this.dgvPhieuKham.AllowUserToDeleteRows = false;
            this.dgvPhieuKham.AllowUserToResizeRows = false;
            this.dgvPhieuKham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhieuKham.BackgroundColor = System.Drawing.Color.White;
            this.dgvPhieuKham.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPhieuKham.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPhieuKham.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvPhieuKham.ColumnHeadersHeight = 44;
            this.dgvPhieuKham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPhieuKham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPhieuKham.EnableHeadersVisualStyles = false;
            this.dgvPhieuKham.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.dgvPhieuKham.Location = new System.Drawing.Point(15, 45);
            this.dgvPhieuKham.MultiSelect = false;
            this.dgvPhieuKham.Name = "dgvPhieuKham";
            this.dgvPhieuKham.ReadOnly = true;
            this.dgvPhieuKham.RowHeadersVisible = false;
            this.dgvPhieuKham.RowTemplate.Height = 44;
            this.dgvPhieuKham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhieuKham.Size = new System.Drawing.Size(1130, 430);
            this.dgvPhieuKham.TabIndex = 1;
            // 
            // lblPhieuKhamTitle
            // 
            this.lblPhieuKhamTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPhieuKhamTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhieuKhamTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblPhieuKhamTitle.Location = new System.Drawing.Point(15, 15);
            this.lblPhieuKhamTitle.Name = "lblPhieuKhamTitle";
            this.lblPhieuKhamTitle.Size = new System.Drawing.Size(1130, 30);
            this.lblPhieuKhamTitle.TabIndex = 0;
            this.lblPhieuKhamTitle.Text = "KẾT QUẢ TÌM KIẾM PHIẾU KHÁM";
            // 
            // frmBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmBaoCao";
            this.Text = "Báo cáo - Thống kê";
            this.Load += new System.EventHandler(this.frmBaoCao_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlHieuSuat.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHieuSuatBacSi)).EndInit();
            this.pnlPhieuKham.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuKham)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblTimPhieuKham;
        private System.Windows.Forms.TextBox txtTimPhieuKham;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private RoundedButton btnTimKiem;
        private RoundedButton btnInBaoCao;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlPhieuKham;
        private System.Windows.Forms.DataGridView dgvPhieuKham;
        private System.Windows.Forms.Label lblPhieuKhamTitle;
        private System.Windows.Forms.Panel pnlHieuSuat;
        private System.Windows.Forms.DataGridView dgvHieuSuatBacSi;
        private System.Windows.Forms.Label lblHieuSuatTitle;
    }
}
