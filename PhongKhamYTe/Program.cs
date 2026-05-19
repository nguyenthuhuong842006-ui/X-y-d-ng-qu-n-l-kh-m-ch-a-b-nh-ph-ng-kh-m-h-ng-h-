using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using PhongKhamYTe.Forms;
using PhongKhamYTe.Helpers;

namespace PhongKhamYTe
{
    internal static class Program
    {
        private static readonly string LogDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
        private const int LogRetentionDays = 30;

        /// <summary>
        /// The main entry point for the application.
        /// Vòng lặp: hiện frmDangNhap → đăng nhập thành công → mở Mainform → đăng xuất → quay lại frmDangNhap
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Thiết lập xử lý lỗi toàn cục
            SetupGlobalExceptionHandling();

            // Đảm bảo thư mục Logs tồn tại
            EnsureLogDirectoryExists();

            // Xóa log cũ (giữ lại 30 ngày gần nhất)
            CleanupOldLogs();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                // Hiện form đăng nhập
                frmDangNhap loginForm = new frmDangNhap();
                Application.Run(loginForm);

                // Nếu đăng nhập thành công (SessionManager đã được khởi tạo)
                if (SessionManager.IsLoggedIn)
                {
                    // Mở frmTrangChu (form chính)
                    frmTrangChu mainForm = new frmTrangChu();
                    Application.Run(mainForm);

                    // Sau khi Mainform đóng (đăng xuất), clear session
                    SessionManager.Clear();

                    // Vòng lặp tiếp tục → hiện lại frmDangNhap
                }
                else
                {
                    // Người dùng đóng form đăng nhập mà không đăng nhập → thoát app
                    break;
                }
            }
        }

        /// <summary>
        /// Thiết lập xử lý lỗi toàn cục cho ứng dụng
        /// </summary>
        private static void SetupGlobalExceptionHandling()
        {
            // Xử lý lỗi trên UI thread (Windows Forms)
            Application.ThreadException += Application_ThreadException;

            // Xử lý lỗi trên non-UI threads
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            // Đặt chế độ xử lý exception cho Application
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        }

        /// <summary>
        /// Xử lý lỗi trên UI thread (Windows Forms)
        /// Hiển thị MessageBox tiếng Việt cho người dùng
        /// </summary>
        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            try
            {
                Exception ex = e.Exception;

                // Log lỗi vào file
                LogException(ex, "UI Thread Exception");

                // Hiển thị thông báo lỗi thân thiện bằng tiếng Việt
                string errorMessage = BuildUserFriendlyErrorMessage(ex);
                string technicalDetails = BuildTechnicalDetails(ex);

                // Hiển thị dialog với tùy chọn xem chi tiết và sao chép
                ShowErrorDialog(errorMessage, technicalDetails);
            }
            catch (Exception logEx)
            {
                // Nếu việc log hoặc hiển thị lỗi cũng gặp vấn đề
                MessageBox.Show(
                    "Đã xảy ra lỗi nghiêm trọng trong hệ thống xử lý lỗi.\n\n" +
                    $"Lỗi gốc: {e.Exception.Message}\n" +
                    $"Lỗi xử lý: {logEx.Message}",
                    "Lỗi Hệ Thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        /// <summary>
        /// Xử lý lỗi trên non-UI threads
        /// Log lỗi và hiển thị thông báo trước khi ứng dụng đóng
        /// </summary>
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                Exception ex = e.ExceptionObject as Exception;

                if (ex != null)
                {
                    // Log lỗi vào file
                    LogException(ex, "Non-UI Thread Exception");

                    // Nếu ứng dụng sắp đóng
                    if (e.IsTerminating)
                    {
                        string errorMessage = "Đã xảy ra lỗi nghiêm trọng và ứng dụng cần phải đóng.\n\n" +
                                            "Vui lòng khởi động lại ứng dụng và liên hệ bộ phận hỗ trợ nếu lỗi tiếp tục xảy ra.\n\n" +
                                            $"Chi tiết lỗi đã được ghi vào file log.";

                        MessageBox.Show(
                            errorMessage,
                            "Lỗi Nghiêm Trọng",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
            catch
            {
                // Không thể làm gì thêm nếu xử lý lỗi cũng thất bại
            }
        }

        /// <summary>
        /// Ghi log exception vào file
        /// </summary>
        private static void LogException(Exception ex, string context)
        {
            try
            {
                string logFileName = $"Error_{DateTime.Now:yyyyMMdd}.log";
                string logFilePath = Path.Combine(LogDirectory, logFileName);

                StringBuilder logEntry = new StringBuilder();
                logEntry.AppendLine("═══════════════════════════════════════════════════════════════");
                logEntry.AppendLine($"Thời gian: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                logEntry.AppendLine($"Ngữ cảnh: {context}");
                logEntry.AppendLine($"Người dùng: {SessionManager.TenDangNhap ?? "Chưa đăng nhập"}");
                logEntry.AppendLine($"Vai trò: {SessionManager.VaiTro ?? "N/A"}");
                logEntry.AppendLine("───────────────────────────────────────────────────────────────");
                logEntry.AppendLine($"Loại lỗi: {ex.GetType().FullName}");
                logEntry.AppendLine($"Thông báo: {ex.Message}");
                logEntry.AppendLine("───────────────────────────────────────────────────────────────");
                logEntry.AppendLine("Stack Trace:");
                logEntry.AppendLine(ex.StackTrace ?? "Không có stack trace");

                // Log inner exceptions nếu có
                if (ex.InnerException != null)
                {
                    logEntry.AppendLine("───────────────────────────────────────────────────────────────");
                    logEntry.AppendLine("Inner Exception:");
                    logEntry.AppendLine($"Loại: {ex.InnerException.GetType().FullName}");
                    logEntry.AppendLine($"Thông báo: {ex.InnerException.Message}");
                    logEntry.AppendLine($"Stack Trace: {ex.InnerException.StackTrace ?? "Không có"}");
                }

                logEntry.AppendLine("═══════════════════════════════════════════════════════════════");
                logEntry.AppendLine();

                // Ghi vào file (append mode)
                File.AppendAllText(logFilePath, logEntry.ToString(), Encoding.UTF8);
            }
            catch
            {
                // Không thể log - bỏ qua để tránh lỗi lồng nhau
            }
        }

        /// <summary>
        /// Tạo thông báo lỗi thân thiện cho người dùng
        /// </summary>
        private static string BuildUserFriendlyErrorMessage(Exception ex)
        {
            // Phân loại lỗi và đưa ra thông báo phù hợp
            if (ex is System.Data.SqlClient.SqlException sqlEx)
            {
                return "Đã xảy ra lỗi khi kết nối với cơ sở dữ liệu.\n\n" +
                       "Vui lòng kiểm tra:\n" +
                       "• Kết nối mạng\n" +
                       "• Máy chủ cơ sở dữ liệu đang hoạt động\n" +
                       "• Liên hệ bộ phận IT nếu vấn đề tiếp tục";
            }
            else if (ex is UnauthorizedAccessException)
            {
                return "Ứng dụng không có quyền truy cập vào tài nguyên cần thiết.\n\n" +
                       "Vui lòng chạy ứng dụng với quyền Administrator hoặc liên hệ bộ phận IT.";
            }
            else if (ex is IOException)
            {
                return "Đã xảy ra lỗi khi đọc/ghi file.\n\n" +
                       "Vui lòng kiểm tra:\n" +
                       "• Dung lượng ổ đĩa\n" +
                       "• Quyền truy cập thư mục\n" +
                       "• File không bị khóa bởi chương trình khác";
            }
            else if (ex is InvalidOperationException)
            {
                return "Thao tác không hợp lệ trong trạng thái hiện tại.\n\n" +
                       "Vui lòng thử lại hoặc khởi động lại ứng dụng.";
            }
            else
            {
                return "Đã xảy ra lỗi không mong muốn trong ứng dụng.\n\n" +
                       "Vui lòng thử lại. Nếu lỗi tiếp tục xảy ra, hãy liên hệ bộ phận hỗ trợ.";
            }
        }

        /// <summary>
        /// Tạo chi tiết kỹ thuật của lỗi
        /// </summary>
        private static string BuildTechnicalDetails(Exception ex)
        {
            StringBuilder details = new StringBuilder();
            details.AppendLine($"Loại lỗi: {ex.GetType().Name}");
            details.AppendLine($"Thông báo: {ex.Message}");
            details.AppendLine();
            details.AppendLine("Stack Trace:");
            details.AppendLine(ex.StackTrace ?? "Không có stack trace");

            if (ex.InnerException != null)
            {
                details.AppendLine();
                details.AppendLine("Inner Exception:");
                details.AppendLine($"Loại: {ex.InnerException.GetType().Name}");
                details.AppendLine($"Thông báo: {ex.InnerException.Message}");
            }

            return details.ToString();
        }

        /// <summary>
        /// Hiển thị dialog lỗi với tùy chọn xem chi tiết và sao chép
        /// </summary>
        private static void ShowErrorDialog(string userMessage, string technicalDetails)
        {
            // Tạo form tùy chỉnh để hiển thị lỗi
            Form errorForm = new Form
            {
                Text = "Lỗi Ứng Dụng",
                Width = 500,
                Height = 200,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowIcon = false
            };

            Label lblMessage = new Label
            {
                Text = userMessage,
                Location = new System.Drawing.Point(20, 20),
                AutoSize = false,
                Width = 440,
                Height = 80
            };

            Button btnOK = new Button
            {
                Text = "Đóng",
                DialogResult = DialogResult.OK,
                Location = new System.Drawing.Point(280, 120),
                Width = 80
            };

            Button btnCopyDetails = new Button
            {
                Text = "Sao chép chi tiết",
                Location = new System.Drawing.Point(370, 120),
                Width = 100
            };

            btnCopyDetails.Click += (s, e) =>
            {
                try
                {
                    Clipboard.SetText($"{userMessage}\n\n--- Chi tiết kỹ thuật ---\n{technicalDetails}");
                    MessageBox.Show("Đã sao chép chi tiết lỗi vào clipboard.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch
                {
                    MessageBox.Show("Không thể sao chép vào clipboard.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            errorForm.Controls.Add(lblMessage);
            errorForm.Controls.Add(btnOK);
            errorForm.Controls.Add(btnCopyDetails);
            errorForm.AcceptButton = btnOK;

            errorForm.ShowDialog();
        }

        /// <summary>
        /// Đảm bảo thư mục Logs tồn tại
        /// </summary>
        private static void EnsureLogDirectoryExists()
        {
            try
            {
                if (!Directory.Exists(LogDirectory))
                {
                    Directory.CreateDirectory(LogDirectory);
                }
            }
            catch
            {
                // Không thể tạo thư mục log - bỏ qua
            }
        }

        /// <summary>
        /// Xóa các file log cũ hơn 30 ngày
        /// </summary>
        private static void CleanupOldLogs()
        {
            try
            {
                if (Directory.Exists(LogDirectory))
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(LogDirectory);
                    FileInfo[] logFiles = dirInfo.GetFiles("Error_*.log");

                    DateTime cutoffDate = DateTime.Now.AddDays(-LogRetentionDays);

                    foreach (FileInfo file in logFiles)
                    {
                        if (file.CreationTime < cutoffDate)
                        {
                            try
                            {
                                file.Delete();
                            }
                            catch
                            {
                                // Không thể xóa file - bỏ qua
                            }
                        }
                    }
                }
            }
            catch
            {
                // Lỗi khi dọn dẹp log - bỏ qua
            }
        }
    }
}