using Microsoft.Data.SqlClient;
using Dapper;
using Reward.Models.Entities;
using Reward.Models.DTOs;
using Reward.Repositories.Interfaces;

namespace Reward.Repositories.Implementations
{
    public class PointTransactionRepository : IPointTransactionRepository
    {
        private readonly string _connectionString;

        public PointTransactionRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<int> CreateAsync(PointTransaction transaction)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
                INSERT INTO PointTransactions (MemberId, TransactionType, Points, Description, OperatorId, OperatorName)
                VALUES (@MemberId, @TransactionType, @Points, @Description, @OperatorId, @OperatorName);
                SELECT CAST(SCOPE_IDENTITY() as int)";
            
            return await connection.QuerySingleAsync<int>(sql, transaction);
        }

        public async Task<List<PointTransaction>> GetByMemberIdAsync(int memberId, int limit = 10)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
                SELECT TOP (@Limit) * 
                FROM PointTransactions 
                WHERE MemberId = @MemberId 
                ORDER BY CreatedAt DESC";
            
            var transactions = await connection.QueryAsync<PointTransaction>(sql, new { MemberId = memberId, Limit = limit });
            return transactions.ToList();
        }

        public async Task<PaginatedResponse<PointTransactionDto>> GetTransactionsAsync(
            int? memberId = null, 
            DateTime? startDate = null, 
            DateTime? endDate = null,
            int pageIndex = 1, 
            int pageSize = 10)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var whereClause = "WHERE 1=1";
            var parameters = new DynamicParameters();
            parameters.Add("Offset", (pageIndex - 1) * pageSize);
            parameters.Add("PageSize", pageSize);

            if (memberId.HasValue)
            {
                whereClause += " AND pt.MemberId = @MemberId";
                parameters.Add("MemberId", memberId.Value);
            }

            if (startDate.HasValue)
            {
                whereClause += " AND pt.CreatedAt >= @StartDate";
                parameters.Add("StartDate", startDate.Value);
            }

            if (endDate.HasValue)
            {
                whereClause += " AND pt.CreatedAt <= @EndDate";
                parameters.Add("EndDate", endDate.Value.AddDays(1));
            }

            var countSql = $@"
                SELECT COUNT(*) 
                FROM PointTransactions pt
                INNER JOIN Members m ON pt.MemberId = m.Id
                {whereClause}";
                
            var totalCount = await connection.QuerySingleAsync<int>(countSql, parameters);

            var sql = $@"
                SELECT 
                    pt.Id, pt.MemberId, pt.TransactionType, pt.Points, 
                    pt.Description, pt.OperatorName, pt.CreatedAt,
                    m.Name as MemberName, m.MemberCode,
                    CASE 
                        WHEN pt.TransactionType = 1 THEN '加點'
                        WHEN pt.TransactionType = 2 THEN '扣點'
                        WHEN pt.TransactionType = 3 THEN '兌換'
                        ELSE '未知'
                    END as TransactionTypeName
                FROM PointTransactions pt
                INNER JOIN Members m ON pt.MemberId = m.Id
                {whereClause}
                ORDER BY pt.CreatedAt DESC
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY";

            var transactions = await connection.QueryAsync<PointTransactionDto>(sql, parameters);

            return new PaginatedResponse<PointTransactionDto>
            {
                Items = transactions.ToList(),
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }

        public async Task<List<PointTransactionDto>> GetRecentTransactionsAsync(int limit = 20)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
                SELECT TOP (@Limit)
                    pt.Id, pt.MemberId, pt.TransactionType, pt.Points, 
                    pt.Description, pt.OperatorName, pt.CreatedAt,
                    m.Name as MemberName, m.MemberCode,
                    CASE 
                        WHEN pt.TransactionType = 1 THEN '加點'
                        WHEN pt.TransactionType = 2 THEN '扣點'
                        WHEN pt.TransactionType = 3 THEN '兌換'
                        ELSE '未知'
                    END as TransactionTypeName
                FROM PointTransactions pt
                INNER JOIN Members m ON pt.MemberId = m.Id
                ORDER BY pt.CreatedAt DESC";

            var transactions = await connection.QueryAsync<PointTransactionDto>(sql, new { Limit = limit });
            return transactions.ToList();
        }

        public async Task<PaginatedResponse<PointTransaction>> GetMemberTransactionsAsync(int memberId, int pageIndex = 1, int pageSize = 20)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var parameters = new DynamicParameters();
            parameters.Add("MemberId", memberId);
            parameters.Add("Offset", (pageIndex - 1) * pageSize);
            parameters.Add("PageSize", pageSize);

            var countSql = @"
                SELECT COUNT(*) 
                FROM PointTransactions 
                WHERE MemberId = @MemberId";
                
            var totalCount = await connection.QuerySingleAsync<int>(countSql, parameters);

            var sql = @"
                SELECT *
                FROM PointTransactions
                WHERE MemberId = @MemberId
                ORDER BY CreatedAt DESC
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY";

            var transactions = await connection.QueryAsync<PointTransaction>(sql, parameters);

            return new PaginatedResponse<PointTransaction>
            {
                Items = transactions.ToList(),
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }
    }
}