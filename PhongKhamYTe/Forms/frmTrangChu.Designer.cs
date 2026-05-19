using System.Drawing;
using System.Windows.Forms;
using PhongKhamYTe.Controls;

namespace PhongKhamYTe.Forms
{
    partial class frmTrangChu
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
            this.btnLamMoi = new PhongKhamYTe.Controls.RoundedButton();
            this.lblNgayHomNay = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlStatistics = new System.Windows.Forms.Panel();
            this.cardHuyVang = new PhongKhamYTe.Controls.CardPanel();
            this.lblHuyVangValue = new System.Windows.Forms.Label();
            this.lblHuyVangLabel = new System.Windows.Forms.Label();
            this.cardDaKham = new PhongKhamYTe.Controls.CardPanel();
            this.lblDaKhamValue = new System.Windows.Forms.Label();
            this.lblDaKhamLabel = new System.Windows.Forms.Label();
            this.cardChoKham = new PhongKhamYTe.Controls.CardPanel();
            this.lblChoKhamValue = new System.Windows.Forms.Label();
            this.lblChoKhamLabel = new System.Windows.Forms.Label();
            this.cardTongLich = new PhongKhamYTe.Controls.CardPanel();
            this.lblTongLichValue = new System.Windows.Forms.Label();
            this.lblTongLichLabel = new System.Windows.Forms.Label();
            this.pnlDataGrid = new System.Windows.Forms.Panel();
            this.dgvLichKham = new System.Windows.Forms.DataGridView();
            this.lblDanhSachTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlStatistics.SuspendLayout();
            this.cardHuyVang.SuspendLayout();
            this.cardDaKham.SuspendLayout();
            this.cardChoKham.SuspendLayout();
            this.cardTongLich.SuspendLayout();
            this.pnlDataGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichKham)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.btnLamMoi);
            this.pnlHeader.Controls.Add(this.lblNgayHomNay);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.pnlHeader.Size = new System.Drawing.Size(1200, 70);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.btnLamMoi.BorderColor = System.Drawing.Color.Transparent;
            this.btnLamMoi.BorderRadius = 6;
            this.btnLamMoi.BorderSize = 0;
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(1040, 17);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(140, 36);
            this.btnLamMoi.TabIndex = 2;
            this.btnLamMoi.Text = "🔄 Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // lblNgayHomNay
            // 
            this.lblNgayHomNay.AutoSize = true;
            this.lblNgayHomNay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayHomNay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblNgayHomNay.Location = new System.Drawing.Point(20, 40);
            this.lblNgayHomNay.Name = "lblNgayHomNay";
            this.lblNgayHomNay.Size = new System.Drawing.Size(200, 19);
            this.lblNgayHomNay.TabIndex = 1;
            this.lblNgayHomNay.Text = "Thứ Hai, 28 tháng 4 năm 2026";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTitle.Location = new System.Drawing.Point(18, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(117, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🏠 Trang chủ";
            // 
            // pnlStatistics
            // 
            this.pnlStatistics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlStatistics.Controls.Add(this.cardHuyVang);
            this.pnlStatistics.Controls.Add(this.cardDaKham);
            this.pnlStatistics.Controls.Add(this.cardChoKham);
            this.pnlStatistics.Controls.Add(this.cardTongLich);
            this.pnlStatistics.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStatistics.Location = new System.Drawing.Point(0, 70);
            this.pnlStatistics.Name = "pnlStatistics";
            this.pnlStatistics.Padding = new System.Windows.Forms.Padding(20, 20, 20, 10);
            this.pnlStatistics.Size = new System.Drawing.Size(1200, 140);
            this.pnlStatistics.TabIndex = 1;
            // 
            // cardHuyVang
            // 
            this.cardHuyVang.BackColor = System.Drawing.Color.White;
            this.cardHuyVang.BorderRadius = 8;
            this.cardHuyVang.Controls.Add(this.lblHuyVangValue);
            this.cardHuyVang.Controls.Add(this.lblHuyVangLabel);
            this.cardHuyVang.Location = new System.Drawing.Point(905, 20);
            this.cardHuyVang.Name = "cardHuyVang";
            this.cardHuyVang.Padding = new System.Windows.Forms.Padding(20);
            this.cardHuyVang.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cardHuyVang.ShadowOffsetX = 0;
            this.cardHuyVang.ShadowOffsetY = 2;
            this.cardHuyVang.ShadowSize = 5;
            this.cardHuyVang.Size = new System.Drawing.Size(275, 100);
            this.cardHuyVang.TabIndex = 3;
            // 
            // lblHuyVangValue
            // 
            this.lblHuyVangValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHuyVangValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblHuyVangValue.Location = new System.Drawing.Point(20, 35);
            this.lblHuyVangValue.Name = "lblHuyVangValue";
            this.lblHuyVangValue.Size = new System.Drawing.Size(235, 50);
            this.lblHuyVangValue.TabIndex = 1;
            this.lblHuyVangValue.Text = "0";
            this.lblHuyVangValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHuyVangLabel
            // 
            this.lblHuyVangLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHuyVangLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblHuyVangLabel.Location = new System.Drawing.Point(20, 10);
            this.lblHuyVangLabel.Name = "lblHuyVangLabel";
            this.lblHuyVangLabel.Size = new System.Drawing.Size(235, 25);
            this.lblHuyVangLabel.TabIndex = 0;
            this.lblHuyVangLabel.Text = "Hủy / Vắng mặt";
            this.lblHuyVangLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardDaKham
            // 
            this.cardDaKham.BackColor = System.Drawing.Color.White;
            this.cardDaKham.BorderRadius = 8;
            this.cardDaKham.Controls.Add(this.lblDaKhamValue);
            this.cardDaKham.Controls.Add(this.lblDaKhamLabel);
            this.cardDaKham.Location = new System.Drawing.Point(610, 20);
            this.cardDaKham.Name = "cardDaKham";
            this.cardDaKham.Padding = new System.Windows.Forms.Padding(20);
            this.cardDaKham.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cardDaKham.ShadowOffsetX = 0;
            this.cardDaKham.ShadowOffsetY = 2;
            this.cardDaKham.ShadowSize = 5;
            this.cardDaKham.Size = new System.Drawing.Size(275, 100);
            this.cardDaKham.TabIndex = 2;
            // 
            // lblDaKhamValue
            // 
            this.lblDaKhamValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDaKhamValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblDaKhamValue.Location = new System.Drawing.Point(20, 35);
            this.lblDaKhamValue.Name = "lblDaKhamValue";
            this.lblDaKhamValue.Size = new System.Drawing.Size(235, 50);
            this.lblDaKhamValue.TabIndex = 1;
            this.lblDaKhamValue.Text = "0";
            this.lblDaKhamValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDaKhamLabel
            // 
            this.lblDaKhamLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDaKhamLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblDaKhamLabel.Location = new System.Drawing.Point(20, 10);
            this.lblDaKhamLabel.Name = "lblDaKhamLabel";
            this.lblDaKhamLabel.Size = new System.Drawing.Size(235, 25);
            this.lblDaKhamLabel.TabIndex = 0;
            this.lblDaKhamLabel.Text = "Đã khám";
            this.lblDaKhamLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardChoKham
            // 
            this.cardChoKham.BackColor = System.Drawing.Color.White;
            this.cardChoKham.BorderRadius = 8;
            this.cardChoKham.Controls.Add(this.lblChoKhamValue);
            this.cardChoKham.Controls.Add(this.lblChoKhamLabel);
            this.cardChoKham.Location = new System.Drawing.Point(315, 20);
            this.cardChoKham.Name = "cardChoKham";
            this.cardChoKham.Padding = new System.Windows.Forms.Padding(20);
            this.cardChoKham.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cardChoKham.ShadowOffsetX = 0;
            this.cardChoKham.ShadowOffsetY = 2;
            this.cardChoKham.ShadowSize = 5;
            this.cardChoKham.Size = new System.Drawing.Size(275, 100);
            this.cardChoKham.TabIndex = 1;
            // 
            // lblChoKhamValue
            // 
            this.lblChoKhamValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChoKhamValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(113)))), ((int)(((byte)(0)))));
            this.lblChoKhamValue.Location = new System.Drawing.Point(20, 35);
            this.lblChoKhamValue.Name = "lblChoKhamValue";
            this.lblChoKhamValue.Size = new System.Drawing.Size(235, 50);
            this.lblChoKhamValue.TabIndex = 1;
            this.lblChoKhamValue.Text = "0";
            this.lblChoKhamValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblChoKhamLabel
            // 
            this.lblChoKhamLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChoKhamLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblChoKhamLabel.Location = new System.Drawing.Point(20, 10);
            this.lblChoKhamLabel.Name = "lblChoKhamLabel";
            this.lblChoKhamLabel.Size = new System.Drawing.Size(235, 25);
            this.lblChoKhamLabel.TabIndex = 0;
            this.lblChoKhamLabel.Text = "Chờ khám";
            this.lblChoKhamLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardTongLich
            // 
            this.cardTongLich.BackColor = System.Drawing.Color.White;
            this.cardTongLich.BorderRadius = 8;
            this.cardTongLich.Controls.Add(this.lblTongLichValue);
            this.cardTongLich.Controls.Add(this.lblTongLichLabel);
            this.cardTongLich.Location = new System.Drawing.Point(20, 20);
            this.cardTongLich.Name = "cardTongLich";
            this.cardTongLich.Padding = new System.Windows.Forms.Padding(20);
            this.cardTongLich.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cardTongLich.ShadowOffsetX = 0;
            this.cardTongLich.ShadowOffsetY = 2;
            this.cardTongLich.ShadowSize = 5;
            this.cardTongLich.Size = new System.Drawing.Size(275, 100);
            this.cardTongLich.TabIndex = 0;
            // 
            // lblTongLichValue
            // 
            this.lblTongLichValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongLichValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.lblTongLichValue.Location = new System.Drawing.Point(20, 35);
            this.lblTongLichValue.Name = "lblTongLichValue";
            this.lblTongLichValue.Size = new System.Drawing.Size(235, 50);
            this.lblTongLichValue.TabIndex = 1;
            this.lblTongLichValue.Text = "0";
            this.lblTongLichValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTongLichLabel
            // 
            this.lblTongLichLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongLichLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.lblTongLichLabel.Location = new System.Drawing.Point(20, 10);
            this.lblTongLichLabel.Name = "lblTongLichLabel";
            this.lblTongLichLabel.Size = new System.Drawing.Size(235, 25);
            this.lblTongLichLabel.TabIndex = 0;
            this.lblTongLichLabel.Text = "Tổng lịch";
            this.lblTongLichLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDataGrid
            // 
            this.pnlDataGrid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlDataGrid.Controls.Add(this.dgvLichKham);
            this.pnlDataGrid.Controls.Add(this.lblDanhSachTitle);
            this.pnlDataGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDataGrid.Location = new System.Drawing.Point(0, 210);
            this.pnlDataGrid.Name = "pnlDataGrid";
            this.pnlDataGrid.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnlDataGrid.Size = new System.Drawing.Size(1200, 490);
            this.pnlDataGrid.TabIndex = 2;
            // 
            // dgvLichKham
            // 
            this.dgvLichKham.AllowUserToAddRows = false;
            this.dgvLichKham.AllowUserToDeleteRows = false;
            this.dgvLichKham.AllowUserToResizeRows = false;
            this.dgvLichKham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichKham.BackgroundColor = System.Drawing.Color.White;
            this.dgvLichKham.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLichKham.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvLichKham.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvLichKham.ColumnHeadersHeight = 44;
            this.dgvLichKham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLichKham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLichKham.EnableHeadersVisualStyles = false;
            this.dgvLichKham.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.dgvLichKham.Location = new System.Drawing.Point(20, 40);
            this.dgvLichKham.MultiSelect = false;
            this.dgvLichKham.Name = "dgvLichKham";
            this.dgvLichKham.ReadOnly = true;
            this.dgvLichKham.RowHeadersVisible = false;
            this.dgvLichKham.RowTemplate.Height = 44;
            this.dgvLichKham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLichKham.Size = new System.Drawing.Size(1160, 430);
            this.dgvLichKham.TabIndex = 1;
            // 
            // lblDanhSachTitle
            // 
            this.lblDanhSachTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDanhSachTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDanhSachTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblDanhSachTitle.Location = new System.Drawing.Point(20, 10);
            this.lblDanhSachTitle.Name = "lblDanhSachTitle";
            this.lblDanhSachTitle.Size = new System.Drawing.Size(1160, 30);
            this.lblDanhSachTitle.TabIndex = 0;
            this.lblDanhSachTitle.Text = "DANH SÁCH LỊCH KHÁM HÔM NAY";
            // 
            // frmTrangChu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.pnlDataGrid);
            this.Controls.Add(this.pnlStatistics);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmTrangChu";
            this.Text = "Trang chủ";
            this.Load += new System.EventHandler(this.frmTrangChu_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlStatistics.ResumeLayout(false);
            this.cardHuyVang.ResumeLayout(false);
            this.cardDaKham.ResumeLayout(false);
            this.cardChoKham.ResumeLayout(false);
            this.cardTongLich.ResumeLayout(false);
            this.pnlDataGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichKham)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblNgayHomNay;
        private RoundedButton btnLamMoi;
        private System.Windows.Forms.Panel pnlStatistics;
        private CardPanel cardTongLich;
        private System.Windows.Forms.Label lblTongLichLabel;
        private System.Windows.Forms.Label lblTongLichValue;
        private CardPanel cardChoKham;
        private System.Windows.Forms.Label lblChoKhamValue;
        private System.Windows.Forms.Label lblChoKhamLabel;
        private CardPanel cardDaKham;
        private System.Windows.Forms.Label lblDaKhamValue;
        private System.Windows.Forms.Label lblDaKhamLabel;
        private CardPanel cardHuyVang;
        private System.Windows.Forms.Label lblHuyVangValue;
        private System.Windows.Forms.Label lblHuyVangLabel;
        private System.Windows.Forms.Panel pnlDataGrid;
        private System.Windows.Forms.DataGridView dgvLichKham;
        private System.Windows.Forms.Label lblDanhSachTitle;
    }
}
