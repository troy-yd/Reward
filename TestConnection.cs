using Microsoft.Data.SqlClient;
using Dapper;

namespace Reward
{
    public class TestConnection
    {
        public static async Task<bool> TestDatabaseConnection(string connectionString)
        {
            try
            {
                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();
                
                // 測試基本查詢
                var result = await connection.QuerySingleAsync<int>("SELECT 1");
                Console.WriteLine($"資料庫連線成功！測試查詢結果: {result}");
                
                // 檢查資料庫是否存在
                var dbExists = await connection.QuerySingleAsync<int>(
                    "SELECT COUNT(*) FROM sys.databases WHERE name = 'Reward'");
                
                if (dbExists == 0)
                {
                    Console.WriteLine("Reward 資料庫不存在，正在建立...");
                    await connection.ExecuteAsync("CREATE DATABASE Reward");
                    Console.WriteLine("資料庫建立成功！");
                }
                else
                {
                    Console.WriteLine("Reward 資料庫已存在");
                }
                
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"資料庫連線失敗: {ex.Message}");
                return false;
            }
        }
    }
}