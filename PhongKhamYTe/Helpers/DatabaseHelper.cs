using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace PhongKhamYTe.Helpers
{
    /// <summary>
    /// Helper class for database operations
    /// Provides methods to execute stored procedures and handle SQL exceptions
    /// </summary>
    public static class DatabaseHelper
    {
        private static string _connectionString;

        /// <summary>
        /// Gets the connection string from App.config
        /// </summary>
        private static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                {
                    _connectionString = ConfigurationManager.ConnectionStrings["PhongKhamYTeConnection"]?.ConnectionString;
                    
                    if (string.IsNullOrEmpty(_connectionString))
                    {
                        throw new ConfigurationErrorsException(
                            "Không tìm thấy connection string 'PhongKhamYTeConnection' trong App.config. " +
                            "Vui lòng kiểm tra lại cấu hình.");
                    }
                }
                return _connectionString;
            }
        }

        /// <summary>
        /// Executes a stored procedure and returns a DataTable
        /// </summary>
        /// <param name="storedProcedureName">Name of the stored procedure</param>
        /// <param name="parameters">SQL parameters (optional)</param>
        /// <returns>DataTable containing the result set</returns>
        public static DataTable ExecuteSP(string storedProcedureName, params SqlParameter[] parameters)
        {
            DataTable dataTable = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(storedProcedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        
                        // Get timeout from config, default to 30 seconds
                        int timeout = GetConfigValue("Database_Timeout", 30);
                        command.CommandTimeout = timeout;

                        // Add parameters if provided
                        if (parameters != null && parameters.Length > 0)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            connection.Open();
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                throw TranslateSqlException(sqlEx, storedProcedureName);
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"Lỗi không xác định khi thực thi stored procedure '{storedProcedureName}': {ex.Message}", 
                    ex);
            }

            return dataTable;
        }

        /// <summary>
        /// Executes a stored procedure and returns a DataSet with multiple result sets
        /// </summary>
        /// <param name="storedProcedureName">Name of the stored procedure</param>
        /// <param name="parameters">SQL parameters (optional)</param>
        /// <returns>DataSet containing all result sets</returns>
        public static DataSet ExecuteSPMultipleResults(string storedProcedureName, params SqlParameter[] parameters)
        {
            DataSet dataSet = new DataSet();

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(storedProcedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        
                        // Get timeout from config, default to 30 seconds
                        int timeout = GetConfigValue("Database_Timeout", 30);
                        command.CommandTimeout = timeout;

                        // Add parameters if provided
                        if (parameters != null && parameters.Length > 0)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            connection.Open();
                            adapter.Fill(dataSet);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                throw TranslateSqlException(sqlEx, storedProcedureName);
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"Lỗi không xác định khi thực thi stored procedure '{storedProcedureName}': {ex.Message}", 
                    ex);
            }

            return dataSet;
        }

        /// <summary>
        /// Executes a stored procedure that doesn't return a result set (INSERT, UPDATE, DELETE)
        /// </summary>
        /// <param name="storedProcedureName">Name of the stored procedure</param>
        /// <param name="parameters">SQL parameters (optional)</param>
        /// <returns>Number of rows affected</returns>
        public static int ExecuteNonQuery(string storedProcedureName, params SqlParameter[] parameters)
        {
            int rowsAffected = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(storedProcedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        
                        // Get timeout from config, default to 30 seconds
                        int timeout = GetConfigValue("Database_Timeout", 30);
                        command.CommandTimeout = timeout;

                        // Add parameters if provided
                        if (parameters != null && parameters.Length > 0)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                throw TranslateSqlException(sqlEx, storedProcedureName);
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"Lỗi không xác định khi thực thi stored procedure '{storedProcedureName}': {ex.Message}", 
                    ex);
            }

            return rowsAffected;
        }

        /// <summary>
        /// Executes a stored procedure and returns a single value
        /// </summary>
        /// <param name="storedProcedureName">Name of the stored procedure</param>
        /// <param name="parameters">SQL parameters (optional)</param>
        /// <returns>The first column of the first row in the result set</returns>
        public static object ExecuteScalar(string storedProcedureName, params SqlParameter[] parameters)
        {
            object result = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand(storedProcedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        
                        // Get timeout from config, default to 30 seconds
                        int timeout = GetConfigValue("Database_Timeout", 30);
                        command.CommandTimeout = timeout;

                        // Add parameters if provided
                        if (parameters != null && parameters.Length > 0)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        connection.Open();
                        result = command.ExecuteScalar();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                throw TranslateSqlException(sqlEx, storedProcedureName);
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"Lỗi không xác định khi thực thi stored procedure '{storedProcedureName}': {ex.Message}", 
                    ex);
            }

            return result;
        }

        /// <summary>
        /// Tests the database connection
        /// </summary>
        /// <returns>True if connection is successful, false otherwise</returns>
        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Translates SQL exceptions to user-friendly Vietnamese messages
        /// </summary>
        /// <param name="sqlEx">The SQL exception</param>
        /// <param name="storedProcedureName">Name of the stored procedure that caused the exception</param>
        /// <returns>A new exception with a user-friendly message</returns>
        private static Exception TranslateSqlException(SqlException sqlEx, string storedProcedureName)
        {
            string message;

            switch (sqlEx.Number)
            {
                case -1: // Timeout
                    message = "Thao tác mất quá nhiều thời gian. Vui lòng thử lại sau.";
                    break;

                case -2: // Connection timeout
                    message = "Không thể kết nối đến cơ sở dữ liệu. Vui lòng kiểm tra kết nối mạng.";
                    break;

                case 2: // Network error
                    message = "Lỗi kết nối mạng. Vui lòng kiểm tra kết nối đến SQL Server.";
                    break;

                case 53: // Server not found
                    message = "Không tìm thấy SQL Server. Vui lòng kiểm tra tên server trong cấu hình.";
                    break;

                case 2627: // Unique constraint violation
                    message = "Dữ liệu đã tồn tại trong hệ thống. Vui lòng kiểm tra lại.";
                    break;

                case 547: // Foreign key constraint violation
                    message = "Không thể xóa dữ liệu này vì đang được sử dụng ở nơi khác trong hệ thống.";
                    break;

                case 2812: // Stored procedure not found
                    message = $"Không tìm thấy stored procedure '{storedProcedureName}'. " +
                             "Vui lòng liên hệ quản trị viên hệ thống.";
                    break;

                case 18456: // Login failed
                    message = "Đăng nhập cơ sở dữ liệu thất bại. Vui lòng kiểm tra thông tin đăng nhập.";
                    break;

                case 4060: // Cannot open database
                    message = "Không thể mở cơ sở dữ liệu. Vui lòng kiểm tra tên database trong cấu hình.";
                    break;

                case 50000: // Custom error from RAISERROR
                    // Use the custom error message from the stored procedure
                    message = sqlEx.Message;
                    break;

                default:
                    message = $"Lỗi cơ sở dữ liệu (Mã lỗi: {sqlEx.Number}): {sqlEx.Message}\n\n" +
                             $"Stored Procedure: {storedProcedureName}\n" +
                             "Vui lòng liên hệ quản trị viên hệ thống nếu lỗi tiếp tục xảy ra.";
                    break;
            }

            return new Exception(message, sqlEx);
        }

        /// <summary>
        /// Gets a configuration value from App.config
        /// </summary>
        /// <param name="key">Configuration key</param>
        /// <param name="defaultValue">Default value if key not found</param>
        /// <returns>Configuration value or default value</returns>
        private static int GetConfigValue(string key, int defaultValue)
        {
            string value = ConfigurationManager.AppSettings[key];
            if (int.TryParse(value, out int result))
            {
                return result;
            }
            return defaultValue;
        }

        /// <summary>
        /// Creates a SQL parameter
        /// </summary>
        /// <param name="parameterName">Parameter name (with @ prefix)</param>
        /// <param name="value">Parameter value</param>
        /// <returns>SqlParameter object</returns>
        public static SqlParameter CreateParameter(string parameterName, object value)
        {
            return new SqlParameter(parameterName, value ?? DBNull.Value);
        }

        /// <summary>
        /// Creates an output SQL parameter
        /// </summary>
        /// <param name="parameterName">Parameter name (with @ prefix)</param>
        /// <param name="sqlDbType">SQL data type</param>
        /// <param name="size">Size of the parameter (for varchar, nvarchar, etc.)</param>
        /// <returns>SqlParameter object configured as output</returns>
        public static SqlParameter CreateOutputParameter(string parameterName, SqlDbType sqlDbType, int size = 0)
        {
            SqlParameter parameter = new SqlParameter(parameterName, sqlDbType);
            parameter.Direction = ParameterDirection.Output;
            if (size > 0)
            {
                parameter.Size = size;
            }
            return parameter;
        }
    }
}
