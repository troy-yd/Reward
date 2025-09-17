using Dapper;
using Microsoft.Data.SqlClient;
using Reward.Models.Entities;
using Reward.Repositories.Interfaces;

namespace Reward.Repositories.Implementations
{
    public class SalesRepository : ISalesRepository
    {
        private readonly string _connectionString;

        public SalesRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        public async Task<Guid> CreateSaleAsync(Sale sale)
        {
            using var connection = new SqlConnection(_connectionString);
            using var transaction = await connection.BeginTransactionAsync();

            try
            {
                // 插入銷售主記錄
                const string saleSql = @"
                    INSERT INTO Sales (Id, MemberId, TotalAmount, PointsEarned, PaymentMethod, 
                                     SaleDate, Notes, CreateTime, CreatedBy)
                    VALUES (@Id, @MemberId, @TotalAmount, @PointsEarned, @PaymentMethod, 
                           @SaleDate, @Notes, @CreateTime, @CreatedBy)";

                await connection.ExecuteAsync(saleSql, sale, transaction);

                // 插入銷售明細
                if (sale.SaleItems?.Any() == true)
                {
                    const string itemSql = @"
                        INSERT INTO SaleItems (Id, SaleId, ProductId, ProductName, UnitPrice, 
                                             Quantity, SubTotal, ItemPoints)
                        VALUES (@Id, @SaleId, @ProductId, @ProductName, @UnitPrice, 
                               @Quantity, @SubTotal, @ItemPoints)";

                    await connection.ExecuteAsync(itemSql, sale.SaleItems, transaction);
                }

                await transaction.CommitAsync();
                return sale.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Sale?> GetSaleByIdAsync(Guid id)
        {
            using var connection = new SqlConnection(_connectionString);
            
            const string sql = @"
                SELECT * FROM Sales WHERE Id = @Id;
                SELECT * FROM SaleItems WHERE SaleId = @Id;";

            using var multi = await connection.QueryMultipleAsync(sql, new { Id = id });
            
            var sale = await multi.ReadFirstOrDefaultAsync<Sale>();
            if (sale != null)
            {
                sale.SaleItems = (await multi.ReadAsync<SaleItem>()).ToList();
            }

            return sale;
        }

        public async Task<IEnumerable<Sale>> GetSalesByMemberIdAsync(Guid memberId)
        {
            using var connection = new SqlConnection(_connectionString);
            
            const string sql = @"
                SELECT * FROM Sales WHERE MemberId = @MemberId ORDER BY SaleDate DESC";

            return await connection.QueryAsync<Sale>(sql, new { MemberId = memberId });
        }

        public async Task<IEnumerable<Sale>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            using var connection = new SqlConnection(_connectionString);
            
            const string sql = @"
                SELECT * FROM Sales 
                WHERE SaleDate >= @StartDate AND SaleDate <= @EndDate 
                ORDER BY SaleDate DESC";

            return await connection.QueryAsync<Sale>(sql, new { StartDate = startDate, EndDate = endDate });
        }

        public async Task<decimal> GetTotalSalesAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = "SELECT COALESCE(SUM(TotalAmount), 0) FROM Sales WHERE 1=1";
            var parameters = new DynamicParameters();

            if (startDate.HasValue)
            {
                sql += " AND SaleDate >= @StartDate";
                parameters.Add("StartDate", startDate.Value);
            }

            if (endDate.HasValue)
            {
                sql += " AND SaleDate <= @EndDate";
                parameters.Add("EndDate", endDate.Value);
            }

            return await connection.QuerySingleAsync<decimal>(sql, parameters);
        }

        public async Task<int> GetSalesCountAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = "SELECT COUNT(*) FROM Sales WHERE 1=1";
            var parameters = new DynamicParameters();

            if (startDate.HasValue)
            {
                sql += " AND SaleDate >= @StartDate";
                parameters.Add("StartDate", startDate.Value);
            }

            if (endDate.HasValue)
            {
                sql += " AND SaleDate <= @EndDate";
                parameters.Add("EndDate", endDate.Value);
            }

            return await connection.QuerySingleAsync<int>(sql, parameters);
        }

        public async Task<IEnumerable<SaleItem>> GetSaleItemsBySaleIdAsync(Guid saleId)
        {
            using var connection = new SqlConnection(_connectionString);
            
            const string sql = "SELECT * FROM SaleItems WHERE SaleId = @SaleId";
            return await connection.QueryAsync<SaleItem>(sql, new { SaleId = saleId });
        }
    }
}