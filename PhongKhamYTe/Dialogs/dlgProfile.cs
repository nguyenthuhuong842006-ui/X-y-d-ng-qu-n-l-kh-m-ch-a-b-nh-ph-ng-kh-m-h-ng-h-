using System;
using System.Data;
using System.Windows.Forms;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe.Dialogs
{
    public partial class dlgProfile : Form
    {
        public dlgProfile()
        {
            InitializeComponent();
        }

        private void dlgProfile_Load(object sender, EventArgs e)
        {
            LoadProfileData();
        }

        private void LoadProfileData()
        {
            try
            {
                // Gọi sp_GetProfile để lấy thông tin profile
                DataTable dt = DatabaseHelper.ExecuteSP("sp_GetProfile", 
                    new System.Data.SqlClient.SqlParameter("@MaTK", SessionManager.MaTK));

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    // Điền thông tin vào các TextBox (readonly)
                    txtMaTK.Text = row["MaTK"]?.ToString() ?? "";
                    txtTenDangNhap.Text = row["TenDangNhap"]?.ToString() ?? "";
                    txtTenNhanVien.Text = row["TenNhanVien"]?.ToString() ?? "";
                    txtVaiTro.Text = row["VaiTro"]?.ToString() ?? "";
                    txtMaNhanVien.Text = row["MaNhanVien"]?.ToString() ?? "";
                    txtSoDienThoai.Text = row["SoDienThoai"]?.ToString() ?? "";
                    txtChuyenKhoa.Text = row["ChuyenKhoa"]?.ToString() ?? "";
                    txtLoaiBacSi.Text = row["LoaiBacSi"]?.ToString() ?? "";
                    txtSoPhong.Text = row["SoPhong"]?.ToString() ?? "";
                }
                else
                {
                    MessageBox.Show("Không thể tải thông tin profile.", "Lỗi", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải profile: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
