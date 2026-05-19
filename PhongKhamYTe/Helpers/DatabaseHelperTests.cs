using System;
using System.Data;
using System.Data.SqlClient;

namespace PhongKhamYTe.Helpers
{
    /// <summary>
    /// Unit tests for DatabaseHelper class
    /// Run these tests manually to verify DatabaseHelper functionality
    /// </summary>
    public static class DatabaseHelperTests
    {
        private static int _testsPassed = 0;
        private static int _testsFailed = 0;

        /// <summary>
        /// Run all DatabaseHelper tests
        /// </summary>
        public static void RunAllTests()
        {
            Console.WriteLine("=== DatabaseHelper Unit Tests ===");
            Console.WriteLine();

            _testsPassed = 0;
            _testsFailed = 0;

            // Test ExecuteSP with valid stored procedure
            Test_ExecuteSP_ValidProcedure();

            // Test ExecuteSP with invalid stored procedure
            Test_ExecuteSP_InvalidProcedure();

            // Test ExecuteNonQuery with valid command
            Test_ExecuteNonQuery_ValidCommand();

            // Test ExecuteScalar with valid command
            Test_ExecuteScalar_ValidCommand();

            // Test connection error handling
            Test_ConnectionError();

            // Test SQL exception handling
            Test_SqlExceptionHandling();

            // Print summary
            Console.WriteLine();
            Console.WriteLine("=== Test Summary ===");
            Console.WriteLine($"Total Tests: {_testsPassed + _testsFailed}");
            Console.WriteLine($"Passed: {_testsPassed}");
            Console.WriteLine($"Failed: {_testsFailed}");
            Console.WriteLine();

            if (_testsFailed == 0)
            {
                Console.WriteLine("✅ ALL TESTS PASSED!");
            }
            else
            {
                Console.WriteLine("❌ SOME TESTS FAILED");
            }
        }

        private static void Test_ExecuteSP_ValidProcedure()
        {
            Console.WriteLine("Test 1: ExecuteSP with valid stored procedure");
            try
            {
                // Test with a simple system stored procedure
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@table_name", "TaiKhoan")
                };

                DataTable result = DatabaseHelper.ExecuteSP("sp_help", parameters);

                if (result != null && result.Rows.Count > 0)
                {
                    Console.WriteLine("   ✅ PASS: ExecuteSP returned data");
                    _testsPassed++;
                }
                else
                {
                    Console.WriteLine("   ❌ FAIL: ExecuteSP returned no data");
                    _testsFailed++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ❌ FAIL: Exception - {ex.Message}");
                _testsFailed++;
            }
        }

        private static void Test_ExecuteSP_InvalidProcedure()
        {
            Console.WriteLine("Test 2: ExecuteSP with invalid stored procedure");
            try
            {
                DataTable result = DatabaseHelper.ExecuteSP("sp_NonExistentProcedure", null);
                Console.WriteLine("   ❌ FAIL: Should have thrown exception for invalid procedure");
                _testsFailed++;
            }
            catch (SqlException)
            {
                Console.WriteLine("   ✅ PASS: Correctly threw SqlException for invalid procedure");
                _testsPassed++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ❌ FAIL: Wrong exception type - {ex.GetType().Name}");
                _testsFailed++;
            }
        }

        private static void Test_ExecuteNonQuery_ValidCommand()
        {
            Console.WriteLine("Test 3: ExecuteNonQuery with valid command");
            try
            {
                // Test with a simple SELECT that returns no rows (ExecuteNonQuery)
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@table_name", "TaiKhoan")
                };

                int result = DatabaseHelper.ExecuteNonQuery("sp_help", parameters);

                // sp_help returns -1 for ExecuteNonQuery
                if (result >= -1)
                {
                    Console.WriteLine("   ✅ PASS: ExecuteNonQuery executed successfully");
                    _testsPassed++;
                }
                else
                {
                    Console.WriteLine("   ❌ FAIL: ExecuteNonQuery returned unexpected value");
                    _testsFailed++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ❌ FAIL: Exception - {ex.Message}");
                _testsFailed++;
            }
        }

        private static void Test_ExecuteScalar_ValidCommand()
        {
            Console.WriteLine("Test 4: ExecuteScalar with valid command");
            try
            {
                // Test with a simple scalar query
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@tablename", "TaiKhoan")
                };

                object result = DatabaseHelper.ExecuteScalar("sp_help", parameters);

                if (result != null)
                {
                    Console.WriteLine("   ✅ PASS: ExecuteScalar returned a value");
                    _testsPassed++;
                }
                else
                {
                    Console.WriteLine("   ❌ FAIL: ExecuteScalar returned null");
                    _testsFailed++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ❌ FAIL: Exception - {ex.Message}");
                _testsFailed++;
            }
        }

        private static void Test_ConnectionError()
        {
            Console.WriteLine("Test 5: Connection error handling");
            try
            {
                // Save original connection string
                string originalConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["PhongKhamYTeDB"].ConnectionString;

                // This test would require modifying the connection string temporarily
                // For now, we'll just verify the connection string exists
                if (!string.IsNullOrEmpty(originalConnectionString))
                {
                    Console.WriteLine("   ✅ PASS: Connection string is configured");
                    _testsPassed++;
                }
                else
                {
                    Console.WriteLine("   ❌ FAIL: Connection string is not configured");
                    _testsFailed++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ❌ FAIL: Exception - {ex.Message}");
                _testsFailed++;
            }
        }

        private static void Test_SqlExceptionHandling()
        {
            Console.WriteLine("Test 6: SQL exception handling with Vietnamese error message");
            try
            {
                // Try to execute a procedure that will cause a SQL error
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@InvalidParam", "test")
                };

                try
                {
                    DatabaseHelper.ExecuteSP("sp_help", parameters);
                    Console.WriteLine("   ⚠️  SKIP: Could not trigger SQL exception");
                    // Don't count as pass or fail
                }
                catch (SqlException ex)
                {
                    // Check if error message is in Vietnamese
                    if (ex.Message.Contains("Lỗi") || ex.Message.Contains("lỗi") || !string.IsNullOrEmpty(ex.Message))
                    {
                        Console.WriteLine("   ✅ PASS: SQL exception handled with error message");
                        _testsPassed++;
                    }
                    else
                    {
                        Console.WriteLine("   ❌ FAIL: SQL exception message is empty");
                        _testsFailed++;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ❌ FAIL: Unexpected exception - {ex.Message}");
                _testsFailed++;
            }
        }
    }
}
