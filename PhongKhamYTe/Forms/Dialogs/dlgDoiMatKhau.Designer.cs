namespace PhongKhamYTe.Forms.Dialogs
{
    partial class dlgDoiMatKhau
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
            this.pnlMain = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMatKhauCu = new System.Windows.Forms.Label();
            this.txtMatKhauCu = new System.Windows.Forms.TextBox();
            this.btnToggleOld = new System.Windows.Forms.Button();
            this.lblMatKhauMoi = new System.Windows.Forms.Label();
            this.txtMatKhauMoi = new System.Windows.Forms.TextBox();
            this.btnToggleNew = new System.Windows.Forms.Button();
            this.lblXacNhanMatKhau = new System.Windows.Forms.Label();
            this.txtXacNhanMatKhau = new System.Windows.Forms.TextBox();
            this.btnToggleConfirm = new System.Windows.Forms.Button();
            this.pnlStrength = new System.Windows.Forms.Panel();
            this.lblStrength = new System.Windows.Forms.Label();
            this.progressStrength = new System.Windows.Forms.ProgressBar();
            this.lblCheck1 = new System.Windows.Forms.Label();
            this.lblCheck2 = new System.Windows.Forms.Label();
            this.lblCheck3 = new System.Windows.Forms.Label();
            this.lblCheck4 = new System.Windows.Forms.Label();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.pnlMain.SuspendLayout();
            this.pnlStrength.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.pnlMain.Controls.Add(this.btnHuy);
            this.pnlMain.Controls.Add(this.btnXacNhan);
            this.pnlMain.Controls.Add(this.lblCheck4);
            this.pnlMain.Controls.Add(this.lblCheck3);
            this.pnlMain.Controls.Add(this.lblCheck2);
            this.pnlMain.Controls.Add(this.lblCheck1);
            this.pnlMain.Controls.Add(this.pnlStrength);
            this.pnlMain.Controls.Add(this.btnToggleConfirm);
            this.pnlMain.Controls.Add(this.txtXacNhanMatKhau);
            this.pnlMain.Controls.Add(this.lblXacNhanMatKhau);
            this.pnlMain.Controls.Add(this.btnToggleNew);
            this.pnlMain.Controls.Add(this.txtMatKhauMoi);
            this.pnlMain.Controls.Add(this.lblMatKhauMoi);
            this.pnlMain.Controls.Add(this.btnToggleOld);
            this.pnlMain.Controls.Add(this.txtMatKhauCu);
            this.pnlMain.Controls.Add(this.lblMatKhauCu);
            this.pnlMain.Controls.Add(this.lblTitle);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(420, 520);
            this.pnlMain.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(380, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Đổi Mật Khẩu";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMatKhauCu
            // 
            this.lblMatKhauCu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMatKhauCu.Location = new System.Drawing.Point(20, 80);
            this.lblMatKhauCu.Name = "lblMatKhauCu";
            this.lblMatKhauCu.Size = new System.Drawing.Size(380, 20);
            this.lblMatKhauCu.TabIndex = 1;
            this.lblMatKhauCu.Text = "Mật khẩu cũ:";
            // 
            // txtMatKhauCu
            // 
            this.txtMatKhauCu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMatKhauCu.Location = new System.Drawing.Point(20, 105);
            this.txtMatKhauCu.Name = "txtMatKhauCu";
            this.txtMatKhauCu.Size = new System.Drawing.Size(340, 25);
            this.txtMatKhauCu.TabIndex = 2;
            this.txtMatKhauCu.UseSystemPasswordChar = true;
            // 
            // btnToggleOld
            // 
            this.btnToggleOld.BackColor = System.Drawing.Color.White;
            this.btnToggleOld.FlatAppearance.BorderSize = 0;
            this.btnToggleOld.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleOld.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnToggleOld.Location = new System.Drawing.Point(365, 105);
            this.btnToggleOld.Name = "btnToggleOld";
            this.btnToggleOld.Size = new System.Drawing.Size(35, 25);
            this.btnToggleOld.TabIndex = 3;
            this.btnToggleOld.Text = "👁";
            this.btnToggleOld.UseVisualStyleBackColor = false;
            this.btnToggleOld.Click += new System.EventHandler(this.btnToggleOld_Click);
            // 
            // lblMatKhauMoi
            // 
            this.lblMatKhauMoi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMatKhauMoi.Location = new System.Drawing.Point(20, 145);
            this.lblMatKhauMoi.Name = "lblMatKhauMoi";
            this.lblMatKhauMoi.Size = new System.Drawing.Size(380, 20);
            this.lblMatKhauMoi.TabIndex = 4;
            this.lblMatKhauMoi.Text = "Mật khẩu mới:";
            // 
            // txtMatKhauMoi
            // 
            this.txtMatKhauMoi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMatKhauMoi.Location = new System.Drawing.Point(20, 170);
            this.txtMatKhauMoi.Name = "txtMatKhauMoi";
            this.txtMatKhauMoi.Size = new System.Drawing.Size(340, 25);
            this.txtMatKhauMoi.TabIndex = 5;
            this.txtMatKhauMoi.UseSystemPasswordChar = true;
            this.txtMatKhauMoi.TextChanged += new System.EventHandler(this.txtMatKhauMoi_TextChanged);
            // 
            // btnToggleNew
            // 
            this.btnToggleNew.BackColor = System.Drawing.Color.White;
            this.btnToggleNew.FlatAppearance.BorderSize = 0;
            this.btnToggleNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleNew.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnToggleNew.Location = new System.Drawing.Point(365, 170);
            this.btnToggleNew.Name = "btnToggleNew";
            this.btnToggleNew.Size = new System.Drawing.Size(35, 25);
            this.btnToggleNew.TabIndex = 6;
            this.btnToggleNew.Text = "👁";
            this.btnToggleNew.UseVisualStyleBackColor = false;
            this.btnToggleNew.Click += new System.EventHandler(this.btnToggleNew_Click);
            // 
            // lblXacNhanMatKhau
            // 
            this.lblXacNhanMatKhau.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblXacNhanMatKhau.Location = new System.Drawing.Point(20, 210);
            this.lblXacNhanMatKhau.Name = "lblXacNhanMatKhau";
            this.lblXacNhanMatKhau.Size = new System.Drawing.Size(380, 20);
            this.lblXacNhanMatKhau.TabIndex = 7;
            this.lblXacNhanMatKhau.Text = "Xác nhận mật khẩu mới:";
            // 
            // txtXacNhanMatKhau
            // 
            this.txtXacNhanMatKhau.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtXacNhanMatKhau.Location = new System.Drawing.Point(20, 235);
            this.txtXacNhanMatKhau.Name = "txtXacNhanMatKhau";
            this.txtXacNhanMatKhau.Size = new System.Drawing.Size(340, 25);
            this.txtXacNhanMatKhau.TabIndex = 8;
            this.txtXacNhanMatKhau.UseSystemPasswordChar = true;
            this.txtXacNhanMatKhau.TextChanged += new System.EventHandler(this.txtXacNhanMatKhau_TextChanged);
            // 
            // btnToggleConfirm
            // 
            this.btnToggleConfirm.BackColor = System.Drawing.Color.White;
            this.btnToggleConfirm.FlatAppearance.BorderSize = 0;
            this.btnToggleConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleConfirm.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnToggleConfirm.Location = new System.Drawing.Point(365, 235);
            this.btnToggleConfirm.Name = "btnToggleConfirm";
            this.btnToggleConfirm.Size = new System.Drawing.Size(35, 25);
            this.btnToggleConfirm.TabIndex = 9;
            this.btnToggleConfirm.Text = "👁";
            this.btnToggleConfirm.UseVisualStyleBackColor = false;
            this.btnToggleConfirm.Click += new System.EventHandler(this.btnToggleConfirm_Click);
            // 
            // pnlStrength
            // 
            this.pnlStrength.Controls.Add(this.progressStrength);
            this.pnlStrength.Controls.Add(this.lblStrength);
            this.pnlStrength.Location = new System.Drawing.Point(20, 275);
            this.pnlStrength.Name = "pnlStrength";
            this.pnlStrength.Size = new System.Drawing.Size(380, 50);
            this.pnlStrength.TabIndex = 10;
            // 
            // lblStrength
            // 
            this.lblStrength.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStrength.Location = new System.Drawing.Point(0, 0);
            this.lblStrength.Name = "lblStrength";
            this.lblStrength.Size = new System.Drawing.Size(380, 20);
            this.lblStrength.TabIndex = 0;
            this.lblStrength.Text = "Độ mạnh mật khẩu:";
            // 
            // progressStrength
            // 
            this.progressStrength.Location = new System.Drawing.Point(0, 25);
            this.progressStrength.Maximum = 4;
            this.progressStrength.Name = "progressStrength";
            this.progressStrength.Size = new System.Drawing.Size(380, 20);
            this.progressStrength.TabIndex = 1;
            // 
            // lblCheck1
            // 
            this.lblCheck1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCheck1.ForeColor = System.Drawing.Color.Gray;
            this.lblCheck1.Location = new System.Drawing.Point(20, 335);
            this.lblCheck1.Name = "lblCheck1";
            this.lblCheck1.Size = new System.Drawing.Size(380, 20);
            this.lblCheck1.TabIndex = 11;
            this.lblCheck1.Text = "❌ Tối thiểu 8 ký tự";
            // 
            // lblCheck2
            // 
            this.lblCheck2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCheck2.ForeColor = System.Drawing.Color.Gray;
            this.lblCheck2.Location = new System.Drawing.Point(20, 360);
            this.lblCheck2.Name = "lblCheck2";
            this.lblCheck2.Size = new System.Drawing.Size(380, 20);
            this.lblCheck2.TabIndex = 12;
            this.lblCheck2.Text = "❌ Có ít nhất 1 chữ hoa";
            // 
            // lblCheck3
            // 
            this.lblCheck3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCheck3.ForeColor = System.Drawing.Color.Gray;
            this.lblCheck3.Location = new System.Drawing.Point(20, 385);
            this.lblCheck3.Name = "lblCheck3";
            this.lblCheck3.Size = new System.Drawing.Size(380, 20);
            this.lblCheck3.TabIndex = 13;
            this.lblCheck3.Text = "❌ Có ít nhất 1 chữ số";
            // 
            // lblCheck4
            // 
            this.lblCheck4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCheck4.ForeColor = System.Drawing.Color.Gray;
            this.lblCheck4.Location = new System.Drawing.Point(20, 410);
            this.lblCheck4.Name = "lblCheck4";
            this.lblCheck4.Size = new System.Drawing.Size(380, 20);
            this.lblCheck4.TabIndex = 14;
            this.lblCheck4.Text = "❌ Khác mật khẩu cũ";
            // 
            // btnXacNhan
            // 
            this.btnXacNhan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(156)))), ((int)(((byte)(219)))));
            this.btnXacNhan.Enabled = false;
            this.btnXacNhan.FlatAppearance.BorderSize = 0;
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.Location = new System.Drawing.Point(20, 450);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(185, 40);
            this.btnXacNhan.TabIndex = 15;
            this.btnXacNhan.Text = "Xác Nhận";
            this.btnXacNhan.UseVisualStyleBackColor = false;
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.btnHuy.FlatAppearance.BorderSize = 0;
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(103)))), ((int)(((byte)(107)))));
            this.btnHuy.Location = new System.Drawing.Point(215, 450);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(185, 40);
            this.btnHuy.TabIndex = 16;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // dlgDoiMatKhau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 520);
            this.Controls.Add(this.pnlMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "dlgDoiMatKhau";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Đổi Mật Khẩu";
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlStrength.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMatKhauCu;
        private System.Windows.Forms.TextBox txtMatKhauCu;
        private System.Windows.Forms.Button btnToggleOld;
        private System.Windows.Forms.Label lblMatKhauMoi;
        private System.Windows.Forms.TextBox txtMatKhauMoi;
        private System.Windows.Forms.Button btnToggleNew;
        private System.Windows.Forms.Label lblXacNhanMatKhau;
        private System.Windows.Forms.TextBox txtXacNhanMatKhau;
        private System.Windows.Forms.Button btnToggleConfirm;
        private System.Windows.Forms.Panel pnlStrength;
        private System.Windows.Forms.ProgressBar progressStrength;
        private System.Windows.Forms.Label lblStrength;
        private System.Windows.Forms.Label lblCheck1;
        private System.Windows.Forms.Label lblCheck2;
        private System.Windows.Forms.Label lblCheck3;
        private System.Windows.Forms.Label lblCheck4;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.Button btnHuy;
    }
}
