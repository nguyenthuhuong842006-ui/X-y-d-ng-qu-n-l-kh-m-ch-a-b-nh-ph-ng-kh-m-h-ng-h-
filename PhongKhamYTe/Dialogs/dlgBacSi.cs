using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.Dialogs
{
    /// <summary>
    /// Dialog for adding/editing doctor information
    /// Requirements: 9.4, 9.7, 9.8, 9.9, 9.10, 9.11
    /// </summary>
    public partial class dlgBacSi : Form
    {
        private string _maBS = null;
        private bool _isEditMode = false;

        /// <summary>
        /// Gets the doctor ID after successful save
        /// </summary>
        public string MaBS => _maBS;

     
        public dlgBacSi()
        {
            InitializeComponent();
            _isEditMode = false;
            lblTitle.Text = "Thêm Bác Sĩ Mới";
            this.Text = "Thêm Bác Sĩ Mới";
            
            // Set default values
            cbGioiTinh.SelectedIndex = 0;
            cbLoaiBacSi.SelectedIndex = 0;
            
            // Load ChuyenKhoa dropdown
            LoadChuyenKhoa();
        }

        /// <summary>
        /// Constructor for editing existing doctor
        /// </summary>
        public dlgBacSi(string maBS)
        {
            InitializeComponent();
            _isEditMode = true;
            _maBS = maBS;
            
            lblTitle.Text = "Sửa Thông Tin Bác Sĩ";
            this.Text = "Sửa Thông Tin Bác Sĩ";
            
            // Hide account fields in edit mode
            lblTenDangNhap.Visible = false;
            txtTenDangNhap.Visible = false;
            lblMatKhau.Visible = false;
            txtMatKhau.Visible = false;
            
            // Adjust layout
            lblTenBS.Top = lblTenDangNhap.Top;
            txtTenBS.Top = txtTenDangNhap.Top;
            lblChuyenKhoa.Top = lblMatKhau.Top;
            cbChuyenKhoa.Top = txtMatKhau.Top;
            lblLoaiBacSi.Top = lblMatKhau.Top;
            cbLoaiBacSi.Top = txtMatKhau.Top;
            
            // Load ChuyenKhoa dropdown
            LoadChuyenKhoa();
            
            // Load existing data
            LoadData();
        }

        private void LoadChuyenKhoa()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteSP("sp_GetAllChuyenKhoa");
                
                cbChuyenKhoa.DataSource = dt;
                cbChuyenKhoa.DisplayMember = "TenCK";
                cbChuyenKhoa.ValueMember = "MaCK";
                
                if (cbChuyenKhoa.Items.Count > 0)
                {
                    cbChuyenKhoa.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách chuyên khoa:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteSP("sp_GetAllBacSi");
                
                foreach (DataRow row in dt.Rows)
                {
                    if (row["MaBS"].ToString() == _maBS)
                    {
                        txtTenBS.Text = row["TenBS"].ToString();
                        cbChuyenKhoa.Text = row["ChuyenKhoa"].ToString();
                        cbLoaiBacSi.Text = row["LoaiBacSi"].ToString();
                        txtSoPhong.Text = row["SoPhong"].ToString();
                        cbGioiTinh.Text = row["GioiTinh"].ToString();
                        txtSoDT.Text = row["SoDienThoai"].ToString();
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải thông tin bác sĩ:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Clear previous error
            lblError.Text = string.Empty;

            // Validate fields
            if (!ValidateInput())
            {
                return;
            }

            try
            {
                if (_isEditMode)
                {
                    // Update existing doctor
                    UpdateBacSi();
                }
                else
                {
                    // Add new doctor
                    AddBacSi();
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
        }

        private bool ValidateInput()
        {
            // Validate TenBS using ValidationHelper
            // Requirements: 12.7, 12.8
            if (!ValidationHelper.ValidateName(txtTenBS.Text, "Họ tên bác sĩ", out string errorMsg))
            {
                ValidationHelper.ShowValidationError(errorMsg, txtTenBS);
                return false;
            }

            // Validate ChuyenKhoa
            if (!ValidationHelper.ValidateComboBoxRequired(cbChuyenKhoa, "chuyên khoa", out errorMsg))
            {
                ValidationHelper.ShowValidationError(errorMsg, cbChuyenKhoa);
                return false;
            }

            // Validate LoaiBacSi
            if (!ValidationHelper.ValidateComboBoxRequired(cbLoaiBacSi, "loại bác sĩ", out errorMsg))
            {
                ValidationHelper.ShowValidationError(errorMsg, cbLoaiBacSi);
                return false;
            }

            // Validate SoPhong
            if (!ValidationHelper.ValidateRequired(txtSoPhong.Text, "Số phòng", out errorMsg))
            {
                ValidationHelper.ShowValidationError(errorMsg, txtSoPhong);
                return false;
            }

            // Validate GioiTinh
            if (!ValidationHelper.ValidateComboBoxRequired(cbGioiTinh, "giới tính", out errorMsg))
            {
                ValidationHelper.ShowValidationError(errorMsg, cbGioiTinh);
                return false;
            }

            // Validate SoDT
            if (!ValidationHelper.ValidateSoDienThoai(txtSoDT.Text, out errorMsg))
            {
                ValidationHelper.ShowValidationError(errorMsg, txtSoDT);
                return false;
            }

            // Additional validation for Add mode
            if (!_isEditMode)
            {
                // Validate TenDangNhap
                if (!ValidationHelper.ValidateRequired(txtTenDangNhap.Text, "Tên đăng nhập", out errorMsg))
                {
                    ValidationHelper.ShowValidationError(errorMsg, txtTenDangNhap);
                    return false;
                }

                if (txtTenDangNhap.Text.Trim().Length < 3)
                {
                    ValidationHelper.ShowValidationError("Tên đăng nhập phải có ít nhất 3 ký tự", txtTenDangNhap);
                    return false;
                }

                // Validate MatKhau
                if (!ValidationHelper.ValidatePassword(txtMatKhau.Text, out errorMsg))
                {
                    ValidationHelper.ShowValidationError(errorMsg, txtMatKhau);
                    return false;
                }
            }

            return true;
        }

        private void AddBacSi()
        {
            // Hash password using SHA-256
            string hashedPassword = HashPassword(txtMatKhau.Text);

            DataTable result = DatabaseHelper.ExecuteSP("sp_ThemBacSi_Full",
                DatabaseHelper.CreateParameter("@TenDangNhap", txtTenDangNhap.Text.Trim()),
                DatabaseHelper.CreateParameter("@MatKhau", hashedPassword),
                DatabaseHelper.CreateParameter("@TenBS", txtTenBS.Text.Trim()),
                DatabaseHelper.CreateParameter("@MaCK", cbChuyenKhoa.SelectedValue),
                DatabaseHelper.CreateParameter("@LoaiBacSi", cbLoaiBacSi.SelectedItem.ToString()),
                DatabaseHelper.CreateParameter("@SoPhong", txtSoPhong.Text.Trim()),
                DatabaseHelper.CreateParameter("@GioiTinh", cbGioiTinh.SelectedItem.ToString()),
                DatabaseHelper.CreateParameter("@SoDT", txtSoDT.Text.Trim())
            );

            if (result.Rows.Count > 0)
            {
                int ketQua = Convert.ToInt32(result.Rows[0]["KetQua"]);
                
                if (ketQua == 1)
                {
                    _maBS = result.Rows[0]["MaBS"].ToString();
                    MessageBox.Show("Thêm bác sĩ thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string thongBao = result.Rows[0]["ThongBao"].ToString();
                    throw new Exception(thongBao);
                }
            }
        }

        private void UpdateBacSi()
        {
            DataTable result = DatabaseHelper.ExecuteSP("sp_SuaBacSi",
                DatabaseHelper.CreateParameter("@MaBS", _maBS),
                DatabaseHelper.CreateParameter("@TenBS", txtTenBS.Text.Trim()),
                DatabaseHelper.CreateParameter("@MaCK", cbChuyenKhoa.SelectedValue),
                DatabaseHelper.CreateParameter("@LoaiBacSi", cbLoaiBacSi.SelectedItem.ToString()),
                DatabaseHelper.CreateParameter("@SoPhong", txtSoPhong.Text.Trim()),
                DatabaseHelper.CreateParameter("@GioiTinh", cbGioiTinh.SelectedItem.ToString()),
                DatabaseHelper.CreateParameter("@SoDT", txtSoDT.Text.Trim())
            );

            if (result.Rows.Count > 0)
            {
                int ketQua = Convert.ToInt32(result.Rows[0]["KetQua"]);
                
                if (ketQua == 1)
                {
                    MessageBox.Show("Cập nhật thông tin bác sĩ thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string thongBao = result.Rows[0]["ThongBao"].ToString();
                    throw new Exception(thongBao);
                }
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
