using System;

namespace PhongKhamYTe.Helpers
{
    /// <summary>
    /// Manages user session information after successful login
    /// Static class to maintain session state across the application
    /// </summary>
    public static class SessionManager
    {
        #region Properties

        /// <summary>
        /// Gets or sets the account ID (MaTK)
        /// </summary>
        public static int MaTK { get; set; }

        /// <summary>
        /// Gets or sets the username (TenDangNhap)
        /// </summary>
        public static string TenDangNhap { get; set; }

        /// <summary>
        /// Gets or sets the user role (VaiTro)
        /// Possible values: "QuanLy", "LeTan", "BacSi"
        /// </summary>
        public static string VaiTro { get; set; }

        /// <summary>
        /// Gets or sets the doctor type (LoaiBacSi)
        /// Only applicable for BacSi role
        /// Possible values: "ChuanDoan", "ChuyenKhoa", null (for non-doctor roles)
        /// </summary>
        public static string LoaiBacSi { get; set; }

        /// <summary>
        /// Gets or sets the employee name (TenNhanVien)
        /// Full name of the logged-in user
        /// </summary>
        public static string TenNhanVien { get; set; }

        /// <summary>
        /// Gets or sets the employee ID (MaNhanVien)
        /// Can be MaQL, MaLT, or MaBS depending on role
        /// </summary>
        public static string MaNhanVien { get; set; }

        /// <summary>
        /// Gets or sets the login time
        /// </summary>
        public static DateTime LoginTime { get; private set; }

        /// <summary>
        /// Gets or sets the last activity time
        /// Used for session timeout tracking
        /// </summary>
        public static DateTime LastActivityTime { get; set; }

        /// <summary>
        /// Gets whether a user is currently logged in
        /// </summary>
        public static bool IsLoggedIn
        {
            get { return MaTK > 0 && !string.IsNullOrEmpty(TenDangNhap); }
        }

        /// <summary>
        /// Gets whether the current user is a manager (Quản lý)
        /// </summary>
        public static bool IsQuanLy
        {
            get { return VaiTro == "QuanLy"; }
        }

        /// <summary>
        /// Gets whether the current user is a receptionist (Lễ tân)
        /// </summary>
        public static bool IsLeTan
        {
            get { return VaiTro == "LeTan"; }
        }

        /// <summary>
        /// Gets whether the current user is a doctor (Bác sĩ)
        /// </summary>
        public static bool IsBacSi
        {
            get { return VaiTro == "BacSi"; }
        }

        /// <summary>
        /// Gets whether the current user is a diagnostic doctor (Bác sĩ chuẩn đoán)
        /// </summary>
        public static bool IsBacSiChuanDoan
        {
            get { return IsBacSi && LoaiBacSi == "ChuanDoan"; }
        }

        /// <summary>
        /// Gets whether the current user is a specialist doctor (Bác sĩ chuyên khoa)
        /// </summary>
        public static bool IsBacSiChuyenKhoa
        {
            get { return IsBacSi && LoaiBacSi == "ChuyenKhoa"; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Initializes the session with user information after successful login
        /// </summary>
        /// <param name="maTK">Account ID</param>
        /// <param name="tenDangNhap">Username</param>
        /// <param name="vaiTro">User role</param>
        /// <param name="tenNhanVien">Employee name</param>
        /// <param name="maNhanVien">Employee ID</param>
        /// <param name="loaiBacSi">Doctor type (optional, only for doctors)</param>
        public static void Initialize(
            int maTK,
            string tenDangNhap,
            string vaiTro,
            string tenNhanVien,
            string maNhanVien,
            string loaiBacSi = null)
        {
            MaTK = maTK;
            TenDangNhap = tenDangNhap;
            VaiTro = vaiTro;
            TenNhanVien = tenNhanVien;
            MaNhanVien = maNhanVien;
            LoaiBacSi = loaiBacSi;
            LoginTime = DateTime.Now;
            LastActivityTime = DateTime.Now;
        }

        /// <summary>
        /// Clears all session data (used when logging out)
        /// </summary>
        public static void Clear()
        {
            MaTK = 0;
            TenDangNhap = null;
            VaiTro = null;
            LoaiBacSi = null;
            TenNhanVien = null;
            MaNhanVien = null;
            LoginTime = DateTime.MinValue;
            LastActivityTime = DateTime.MinValue;
        }

        /// <summary>
        /// Updates the last activity time to current time
        /// Call this method on user interactions to track session activity
        /// </summary>
        public static void UpdateActivity()
        {
            LastActivityTime = DateTime.Now;
        }

        /// <summary>
        /// Checks if the session has timed out based on configured timeout value
        /// </summary>
        /// <param name="timeoutMinutes">Timeout duration in minutes (default: 30)</param>
        /// <returns>True if session has timed out, false otherwise</returns>
        public static bool IsSessionTimedOut(int timeoutMinutes = 30)
        {
            if (!IsLoggedIn)
            {
                return true;
            }

            TimeSpan inactiveTime = DateTime.Now - LastActivityTime;
            return inactiveTime.TotalMinutes >= timeoutMinutes;
        }

        /// <summary>
        /// Gets the session duration in minutes
        /// </summary>
        /// <returns>Number of minutes since login</returns>
        public static double GetSessionDuration()
        {
            if (!IsLoggedIn)
            {
                return 0;
            }

            TimeSpan duration = DateTime.Now - LoginTime;
            return duration.TotalMinutes;
        }

        /// <summary>
        /// Gets a display-friendly string of the current user's role
        /// </summary>
        /// <returns>Role name in Vietnamese</returns>
        public static string GetRoleDisplayName()
        {
            switch (VaiTro)
            {
                case "QuanLy":
                    return "Quản lý";
                case "LeTan":
                    return "Lễ tân";
                case "BacSi":
                    if (LoaiBacSi == "ChuanDoan")
                        return "Bác sĩ chuẩn đoán";
                    else if (LoaiBacSi == "ChuyenKhoa")
                        return "Bác sĩ chuyên khoa";
                    else
                        return "Bác sĩ";
                default:
                    return "Không xác định";
            }
        }

        /// <summary>
        /// Validates if the current user has permission for a specific action
        /// </summary>
        /// <param name="requiredRole">Required role for the action</param>
        /// <returns>True if user has permission, false otherwise</returns>
        public static bool HasPermission(string requiredRole)
        {
            if (!IsLoggedIn)
            {
                return false;
            }

            // Admin (QuanLy) has all permissions
            if (IsQuanLy)
            {
                return true;
            }

            // Check specific role
            return VaiTro == requiredRole;
        }

        /// <summary>
        /// Validates if the current user has permission for doctor-specific actions
        /// </summary>
        /// <param name="requiredDoctorType">Required doctor type ("ChuanDoan" or "ChuyenKhoa")</param>
        /// <returns>True if user has permission, false otherwise</returns>
        public static bool HasDoctorPermission(string requiredDoctorType)
        {
            if (!IsBacSi)
            {
                return false;
            }

            return LoaiBacSi == requiredDoctorType;
        }

        /// <summary>
        /// Gets session information as a formatted string (for debugging/logging)
        /// </summary>
        /// <returns>Formatted session information</returns>
        public static string GetSessionInfo()
        {
            if (!IsLoggedIn)
            {
                return "No active session";
            }

            return $"User: {TenNhanVien} ({TenDangNhap})\n" +
                   $"Role: {GetRoleDisplayName()}\n" +
                   $"Employee ID: {MaNhanVien}\n" +
                   $"Login Time: {LoginTime:yyyy-MM-dd HH:mm:ss}\n" +
                   $"Session Duration: {GetSessionDuration():F1} minutes";
        }

        #endregion
    }
}
