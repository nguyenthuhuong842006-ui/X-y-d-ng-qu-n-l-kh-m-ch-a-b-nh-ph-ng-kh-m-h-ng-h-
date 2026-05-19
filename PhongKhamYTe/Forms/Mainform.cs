using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PhongKhamYTe.Helpers;
using PhongKhamYTe.Dialogs;

namespace PhongKhamYTe.Forms
{
    public partial class Mainform : Form
    {
        private Form currentChildForm;
        private Button currentActiveButton;

        public Mainform()
        {
            InitializeComponent();
            ConfigureSidebarForRole();
            SetUserInfo();
        }

        private void Mainform_Load(object sender, EventArgs e)
        {
            // Load default form (Trang chủ)
            btnTrangChu.PerformClick();
        }

        #region User Info and Role Configuration

        private void SetUserInfo()
        {
            btnUser.Text = $"👤 {SessionManager.TenNhanVien} ▼";
        }

        private void ConfigureSidebarForRole()
        {
            // Create list of visible buttons to arrange dynamically
            List<Button> visibleButtons = new List<Button>();
            
            // Always add Trang chủ first
            visibleButtons.Add(btnTrangChu);

            string vaiTro = SessionManager.VaiTro;

            switch (vaiTro)
            {
                case "QuanLy":
                    // Quản lý: Nhân sự, Thuốc, Báo cáo (không có Đặt lịch và Phiếu khám)
                    visibleButtons.Add(btnNhanSu);
                    visibleButtons.Add(btnThuoc);
                    visibleButtons.Add(btnBaoCao);
                    break;

                case "LeTan":
                    // Lễ tân: Đặt lịch và Nhân sự (chỉ hiện tab Bệnh nhân)
                    visibleButtons.Add(btnDatLich);
                    visibleButtons.Add(btnNhanSu);
                    break;

                case "BacSi":
                    // Bác sĩ: Phiếu khám
                    visibleButtons.Add(btnPhieuKham);
                    break;

                default:
                    // Default: chỉ hiện Trang chủ
                    break;
            }

            // Hide all buttons first
            btnDatLich.Visible = false;
            btnPhieuKham.Visible = false;
            btnNhanSu.Visible = false;
            btnThuoc.Visible = false;
            btnBaoCao.Visible = false;

            // Arrange visible buttons dynamically
            ArrangeButtonsDynamically(visibleButtons);
        }

        private void ArrangeButtonsDynamically(List<Button> visibleButtons)
        {
            int startY = 120; // Starting Y position after header
            int buttonHeight = 50; // Height of each button
            int spacing = 5; // Space between buttons

            for (int i = 0; i < visibleButtons.Count; i++)
            {
                Button btn = visibleButtons[i];
                btn.Visible = true;
                
                // Calculate new position
                int newY = startY + (i * (buttonHeight + spacing));
                btn.Location = new Point(btn.Location.X, newY);
            }
        }

        #endregion

        #region Form Loading

        private void LoadForm(Form childForm)
        {
            // Dispose current form if exists
            if (currentChildForm != null)
            {
                currentChildForm.Close();
                currentChildForm.Dispose();
            }

            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContainer.Controls.Clear();
            pnlContainer.Controls.Add(childForm);
            pnlContainer.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        /// <summary>
        /// Load form without border and with proper padding for responsive layouts
        /// Used for forms like frmDatLichKham_v2 that need full space
        /// </summary>
        private void LoadFormWithoutBorder(Form childForm)
        {
            // Dispose current form if exists
            if (currentChildForm != null)
            {
                currentChildForm.Close();
                currentChildForm.Dispose();
            }

            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            
            // Clear container and add form
            pnlContainer.Controls.Clear();
            pnlContainer.Padding = new Padding(0); // Remove padding for full space
            pnlContainer.BackColor = Color.FromArgb(240, 242, 245); // #F0F2F5
            pnlContainer.Controls.Add(childForm);
            pnlContainer.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            
            // Force layout recalculation
            pnlContainer.PerformLayout();
            childForm.PerformLayout();
        }

        private void HighlightButton(Button button)
        {
            // Reset previous button
            if (currentActiveButton != null)
            {
                currentActiveButton.BackColor = Color.White;
                currentActiveButton.ForeColor = Color.Black;
            }

            // Highlight current button
            button.BackColor = Color.FromArgb(227, 242, 253); // Light blue
            button.ForeColor = Color.FromArgb(45, 156, 219); // Primary blue
            currentActiveButton = button;
        }

        #endregion

        #region Sidebar Navigation

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            HighlightButton(btnTrangChu);
            frmTrangChu trangChuForm = new frmTrangChu();
            
            // Subscribe to patient row click event
            trangChuForm.OnPatientRowClick += TrangChuForm_OnPatientRowClick;
            
            LoadForm(trangChuForm);
        }

        private void btnDatLich_Click(object sender, EventArgs e)
        {
            HighlightButton(btnDatLich);
            LoadForm(new frmDatLichKham_v2());
        }

        private void btnPhieuKham_Click(object sender, EventArgs e)
        {
            HighlightButton(btnPhieuKham);
            LoadForm(new frmPhieuKham());
        }

        private void btnNhanSu_Click(object sender, EventArgs e)
        {
            HighlightButton(btnNhanSu);
            LoadForm(new frmQuanLyNhanSu());
        }

        private void btnThuoc_Click(object sender, EventArgs e)
        {
            HighlightButton(btnThuoc);
            LoadForm(new frmQuanLyThuoc());
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            HighlightButton(btnBaoCao);
            LoadForm(new frmBaoCao());
        }

        #endregion

        #region TopBar Actions

        private void btnUser_Click(object sender, EventArgs e)
        {
            // Show context menu with options
            ContextMenuStrip menu = new ContextMenuStrip();
            
            ToolStripMenuItem itemProfile = new ToolStripMenuItem("Xem profile");
            itemProfile.Click += (s, ev) => XemProfile();
            menu.Items.Add(itemProfile);

            ToolStripMenuItem itemDoiMatKhau = new ToolStripMenuItem("Đổi mật khẩu");
            itemDoiMatKhau.Click += (s, ev) => DoiMatKhau();
            menu.Items.Add(itemDoiMatKhau);

            menu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem itemDangXuat = new ToolStripMenuItem("Đăng xuất");
            itemDangXuat.Click += (s, ev) => DangXuat();
            menu.Items.Add(itemDangXuat);

            menu.Show(btnUser, new Point(0, btnUser.Height));
        }

        private void XemProfile()
        {
            // Mở dialog xem profile (readonly)
            using (dlgProfile dialog = new dlgProfile())
            {
                dialog.ShowDialog();
            }
        }

        private void DoiMatKhau()
        {
            using (dlgDoiMatKhau dialog = new dlgDoiMatKhau())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("Đổi mật khẩu thành công!", "Thành công", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void DangXuat()
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Clear session — Program.cs sẽ tự hiện lại frmDangNhap
                SessionManager.Clear();
                this.Close();
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DangXuat();
        }

        #endregion

        #region Patient Row Click Event Handler

        /// <summary>
        /// Handle patient row click event from frmTrangChu
        /// Navigate to appropriate form based on user role
        /// </summary>
        private void TrangChuForm_OnPatientRowClick(object sender, PatientRowClickEventArgs e)
        {
            try
            {
                if (SessionManager.IsLeTan)
                {
                    // Receptionist: Navigate to frmDatLichKham_v2
                    NavigateToAppointmentForm(e.MaBN, e.MaDot, e.MaLich);
                }
                else if (SessionManager.IsBacSi)
                {
                    // Doctor: Navigate to frmPhieuKham
                    NavigateToExaminationForm(e.MaLich);
                }
                else if (SessionManager.IsQuanLy)
                {
                    // Manager: Navigate to frmBaoCao
                    NavigateToBaoCaoForm(e.MaBN, e.MaDot);
                }
                else
                {
                    MessageBox.Show("Bạn không có quyền truy cập chức năng này.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi điều hướng:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Navigate to appointment booking form (for receptionists)
        /// </summary>
        private void NavigateToAppointmentForm(int maBN, string maDot, int maLich)
        {
            try
            {
                // Click the Đặt lịch button to navigate
                if (btnDatLich != null && btnDatLich.Visible)
                {
                    HighlightButton(btnDatLich);
                    
                    // Create form with patient data
                    frmDatLichKham_v2 form = new frmDatLichKham_v2(maBN, maDot, maLich);
                    LoadFormWithoutBorder(form);
                }
                else
                {
                    MessageBox.Show("Không thể truy cập tab Đặt lịch.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form Đặt lịch:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Navigate to examination form (for doctors)
        /// </summary>
        private void NavigateToExaminationForm(int maLich)
        {
            try
            {
                // Click the Phiếu khám button to navigate
                if (btnPhieuKham != null && btnPhieuKham.Visible)
                {
                    HighlightButton(btnPhieuKham);
                    
                    // Create form with appointment data
                    frmPhieuKham form = new frmPhieuKham(maLich);
                    LoadForm(form);
                }
                else
                {
                    MessageBox.Show("Không thể truy cập tab Phiếu khám.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form Phiếu khám:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Navigate to report form (for managers)
        /// </summary>
        private void NavigateToBaoCaoForm(int maBN, string maDot)
        {
            try
            {
                // Click the Báo cáo button to navigate
                if (btnBaoCao != null && btnBaoCao.Visible)
                {
                    HighlightButton(btnBaoCao);
                    
                    // Create form - frmBaoCao doesn't need specific patient data
                    // It's a general report form
                    frmBaoCao form = new frmBaoCao();
                    LoadForm(form);
                    
                    MessageBox.Show($"Đã chuyển đến tab Báo cáo.\nBạn có thể tìm kiếm thông tin bệnh nhân với mã đợt: {maDot}", 
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không thể truy cập tab Báo cáo.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form Báo cáo:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}
