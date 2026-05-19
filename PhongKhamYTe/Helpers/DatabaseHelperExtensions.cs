using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;
using PhongKhamYTe.Controls;

namespace PhongKhamYTe.Helpers
{
    /// <summary>
    /// Extension methods for DatabaseHelper that provide loading indicator support
    /// </summary>
    public static class DatabaseHelperExtensions
    {
        /// <summary>
        /// Executes a stored procedure with loading indicator
        /// </summary>
        /// <param name="form">The form that contains the loading overlay</param>
        /// <param name="storedProcedureName">Name of the stored procedure</param>
        /// <param name="loadingMessage">Optional loading message</param>
        /// <param name="parameters">SQL parameters</param>
        /// <returns>DataTable containing the result set</returns>
        public static DataTable ExecuteSPWithLoading(
            this Form form,
            string storedProcedureName,
            string loadingMessage = null,
            params SqlParameter[] parameters)
        {
            LoadingOverlay overlay = FindOrCreateOverlay(form);
            DataTable result = null;
            Exception exception = null;

            try
            {
                // Show loading overlay
                overlay.Show(loadingMessage ?? "Đang xử lý...");
                Application.DoEvents(); // Allow UI to update

                // Execute the stored procedure
                result = DatabaseHelper.ExecuteSP(storedProcedureName, parameters);
            }
            catch (Exception ex)
            {
                exception = ex;
            }
            finally
            {
                // Hide loading overlay
                overlay.Hide();
            }

            // Throw exception after hiding overlay
            if (exception != null)
            {
                throw exception;
            }

            return result;
        }

        /// <summary>
        /// Executes a non-query stored procedure with loading indicator
        /// </summary>
        /// <param name="form">The form that contains the loading overlay</param>
        /// <param name="storedProcedureName">Name of the stored procedure</param>
        /// <param name="loadingMessage">Optional loading message</param>
        /// <param name="parameters">SQL parameters</param>
        /// <returns>Number of rows affected</returns>
        public static int ExecuteNonQueryWithLoading(
            this Form form,
            string storedProcedureName,
            string loadingMessage = null,
            params SqlParameter[] parameters)
        {
            LoadingOverlay overlay = FindOrCreateOverlay(form);
            int result = 0;
            Exception exception = null;

            try
            {
                // Show loading overlay
                overlay.Show(loadingMessage ?? "Đang xử lý...");
                Application.DoEvents(); // Allow UI to update

                // Execute the stored procedure
                result = DatabaseHelper.ExecuteNonQuery(storedProcedureName, parameters);
            }
            catch (Exception ex)
            {
                exception = ex;
            }
            finally
            {
                // Hide loading overlay
                overlay.Hide();
            }

            // Throw exception after hiding overlay
            if (exception != null)
            {
                throw exception;
            }

            return result;
        }

        /// <summary>
        /// Executes a scalar stored procedure with loading indicator
        /// </summary>
        /// <param name="form">The form that contains the loading overlay</param>
        /// <param name="storedProcedureName">Name of the stored procedure</param>
        /// <param name="loadingMessage">Optional loading message</param>
        /// <param name="parameters">SQL parameters</param>
        /// <returns>The first column of the first row in the result set</returns>
        public static object ExecuteScalarWithLoading(
            this Form form,
            string storedProcedureName,
            string loadingMessage = null,
            params SqlParameter[] parameters)
        {
            LoadingOverlay overlay = FindOrCreateOverlay(form);
            object result = null;
            Exception exception = null;

            try
            {
                // Show loading overlay
                overlay.Show(loadingMessage ?? "Đang xử lý...");
                Application.DoEvents(); // Allow UI to update

                // Execute the stored procedure
                result = DatabaseHelper.ExecuteScalar(storedProcedureName, parameters);
            }
            catch (Exception ex)
            {
                exception = ex;
            }
            finally
            {
                // Hide loading overlay
                overlay.Hide();
            }

            // Throw exception after hiding overlay
            if (exception != null)
            {
                throw exception;
            }

            return result;
        }

        /// <summary>
        /// Finds an existing LoadingOverlay in the form or creates a new one
        /// </summary>
        /// <param name="form">The form to search</param>
        /// <returns>LoadingOverlay instance</returns>
        private static LoadingOverlay FindOrCreateOverlay(Form form)
        {
            // Search for existing LoadingOverlay
            foreach (Control control in form.Controls)
            {
                if (control is LoadingOverlay overlay)
                {
                    return overlay;
                }
            }

            // Create new overlay if not found
            return LoadingOverlay.CreateForForm(form);
        }

        /// <summary>
        /// Executes an action with loading indicator and error handling
        /// </summary>
        /// <param name="form">The form that contains the loading overlay</param>
        /// <param name="action">The action to execute</param>
        /// <param name="loadingMessage">Optional loading message</param>
        /// <param name="errorMessage">Optional error message prefix</param>
        /// <returns>True if successful, false if error occurred</returns>
        public static bool ExecuteWithLoading(
            this Form form,
            Action action,
            string loadingMessage = null,
            string errorMessage = null)
        {
            LoadingOverlay overlay = FindOrCreateOverlay(form);

            try
            {
                // Show loading overlay
                overlay.Show(loadingMessage ?? "Đang xử lý...");
                Application.DoEvents(); // Allow UI to update

                // Execute the action
                action();

                return true;
            }
            catch (Exception ex)
            {
                // Show error message
                string message = errorMessage != null
                    ? $"{errorMessage}\n\nChi tiết lỗi: {ex.Message}"
                    : $"Đã xảy ra lỗi:\n\n{ex.Message}";

                MessageBox.Show(
                    message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }
            finally
            {
                // Hide loading overlay
                overlay.Hide();
            }
        }

        /// <summary>
        /// Executes a function with loading indicator and error handling
        /// </summary>
        /// <typeparam name="T">Return type</typeparam>
        /// <param name="form">The form that contains the loading overlay</param>
        /// <param name="func">The function to execute</param>
        /// <param name="loadingMessage">Optional loading message</param>
        /// <param name="errorMessage">Optional error message prefix</param>
        /// <returns>Result of the function, or default(T) if error occurred</returns>
        public static T ExecuteWithLoading<T>(
            this Form form,
            Func<T> func,
            string loadingMessage = null,
            string errorMessage = null)
        {
            LoadingOverlay overlay = FindOrCreateOverlay(form);

            try
            {
                // Show loading overlay
                overlay.Show(loadingMessage ?? "Đang xử lý...");
                Application.DoEvents(); // Allow UI to update

                // Execute the function
                return func();
            }
            catch (Exception ex)
            {
                // Show error message
                string message = errorMessage != null
                    ? $"{errorMessage}\n\nChi tiết lỗi: {ex.Message}"
                    : $"Đã xảy ra lỗi:\n\n{ex.Message}";

                MessageBox.Show(
                    message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return default(T);
            }
            finally
            {
                // Hide loading overlay
                overlay.Hide();
            }
        }
    }
}
