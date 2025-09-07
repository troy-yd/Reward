using Microsoft.Data.SqlClient;
using Dapper;
using Reward.Models.Entities;
using Reward.Models.DTOs;
using Reward.Repositories.Interfaces;

namespace Reward.Repositories.Implementations
{
    public class MemberRepository : IMemberRepository
    {
        private readonly string _connectionString;

        public MemberRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<Member?> GetByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT * FROM Members WHERE Id = @Id";
            return await connection.QueryFirstOrDefaultAsync<Member>(sql, new { Id = id });
        }

        public async Task<Member?> GetByPhoneAsync(string phone)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT * FROM Members WHERE Phone = @Phone";
            return await connection.QueryFirstOrDefaultAsync<Member>(sql, new { Phone = phone });
        }

        public async Task<Member?> GetByMemberCodeAsync(string memberCode)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT * FROM Members WHERE MemberCode = @MemberCode";
            return await connection.QueryFirstOrDefaultAsync<Member>(sql, new { MemberCode = memberCode });
        }

        public async Task<Member?> GetByIdentifierAsync(string identifier)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT * FROM Members WHERE Phone = @Identifier OR MemberCode = @Identifier";
            return await connection.QueryFirstOrDefaultAsync<Member>(sql, new { Identifier = identifier });
        }

        public async Task<PaginatedResponse<Member>> GetMembersAsync(MemberSearchDto searchDto)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var whereClause = "WHERE Status = @Status";
            var parameters = new DynamicParameters();
            parameters.Add("Status", searchDto.Status);
            parameters.Add("Offset", (searchDto.PageIndex - 1) * searchDto.PageSize);
            parameters.Add("PageSize", searchDto.PageSize);

            if (!string.IsNullOrEmpty(searchDto.Keyword))
            {
                whereClause += " AND (Phone LIKE @Keyword OR MemberCode LIKE @Keyword OR Name LIKE @Keyword)";
                parameters.Add("Keyword", $"%{searchDto.Keyword}%");
            }

            var countSql = $"SELECT COUNT(*) FROM Members {whereClause}";
            var totalCount = await connection.QuerySingleAsync<int>(countSql, parameters);

            var sql = $@"
                SELECT * FROM Members 
                {whereClause}
                ORDER BY CreatedAt DESC
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY";

            var members = await connection.QueryAsync<Member>(sql, parameters);

            return new PaginatedResponse<Member>
            {
                Items = members.ToList(),
                TotalCount = totalCount,
                PageIndex = searchDto.PageIndex,
                PageSize = searchDto.PageSize
            };
        }

        public async Task<int> CreateAsync(Member member)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
                INSERT INTO Members (MemberCode, Name, Phone, Email, CurrentPoints, TotalEarnedPoints, Status)
                VALUES (@MemberCode, @Name, @Phone, @Email, @CurrentPoints, @TotalEarnedPoints, @Status);
                SELECT CAST(SCOPE_IDENTITY() as int)";
            
            return await connection.QuerySingleAsync<int>(sql, member);
        }

        public async Task<bool> UpdateAsync(Member member)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
                UPDATE Members 
                SET Name = @Name, Phone = @Phone, Email = @Email, 
                    CurrentPoints = @CurrentPoints, TotalEarnedPoints = @TotalEarnedPoints,
                    Status = @Status, UpdatedAt = GETDATE()
                WHERE Id = @Id";
            
            var affected = await connection.ExecuteAsync(sql, member);
            return affected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "UPDATE Members SET Status = 0, UpdatedAt = GETDATE() WHERE Id = @Id";
            var affected = await connection.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }

        public async Task<string> GenerateNextMemberCodeAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
                SELECT TOP 1 MemberCode 
                FROM Members 
                WHERE MemberCode LIKE 'A%' 
                ORDER BY CAST(SUBSTRING(MemberCode, 2, LEN(MemberCode)) AS INT) DESC";
            
            var lastCode = await connection.QueryFirstOrDefaultAsync<string>(sql);
            
            if (string.IsNullOrEmpty(lastCode))
            {
                return "A0001";
            }

            var number = int.Parse(lastCode.Substring(1));
            return $"A{(number + 1):D4}";
        }

        public async Task<bool> UpdatePointsAsync(int memberId, int currentPoints, int totalEarnedPoints)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
                UPDATE Members 
                SET CurrentPoints = @CurrentPoints, 
                    TotalEarnedPoints = @TotalEarnedPoints,
                    UpdatedAt = GETDATE()
                WHERE Id = @MemberId";
            
            var affected = await connection.ExecuteAsync(sql, new 
            { 
                MemberId = memberId, 
                CurrentPoints = currentPoints, 
                TotalEarnedPoints = totalEarnedPoints 
            });
            return affected > 0;
        }

        // 統計查詢方法實作
        public async Task<int> GetTotalMembersCountAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT COUNT(*) FROM Members WHERE Status = 1";
            return await connection.QuerySingleAsync<int>(sql);
        }

        public async Task<int> GetTotalPointsAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT ISNULL(SUM(CurrentPoints), 0) FROM Members WHERE Status = 1";
            return await connection.QuerySingleAsync<int>(sql);
        }

        public async Task<decimal> GetAveragePointsPerMemberAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
                SELECT 
                    CASE 
                        WHEN COUNT(*) = 0 THEN 0 
                        ELSE CAST(ISNULL(SUM(CurrentPoints), 0) AS DECIMAL(10,2)) / COUNT(*) 
                    END 
                FROM Members 
                WHERE Status = 1";
            return await connection.QuerySingleAsync<decimal>(sql);
        }

        public async Task<int> GetActiveMembers(DateTime startDate, DateTime endDate)
        {
            // 確保日期範圍在 SQL Server 支援的範圍內
            var safeStartDate = startDate < new DateTime(1753, 1, 1) ? new DateTime(1753, 1, 1) : startDate;
            var safeEndDate = endDate > new DateTime(9999, 12, 31) ? new DateTime(9999, 12, 31) : endDate;

            using var connection = new SqlConnection(_connectionString);
            var sql = @"
                SELECT COUNT(DISTINCT pt.MemberId) 
                FROM PointTransactions pt 
                INNER JOIN Members m ON pt.MemberId = m.Id 
                WHERE pt.CreatedAt >= @StartDate 
                    AND pt.CreatedAt < @EndDate 
                    AND m.Status = 1";
            return await connection.QuerySingleAsync<int>(sql, new { StartDate = safeStartDate, EndDate = safeEndDate });
        }

        public async Task<int> GetNewMembersCount(DateTime startDate, DateTime endDate)
        {
            // 確保日期範圍在 SQL Server 支援的範圍內
            var safeStartDate = startDate < new DateTime(1753, 1, 1) ? new DateTime(1753, 1, 1) : startDate;
            var safeEndDate = endDate > new DateTime(9999, 12, 31) ? new DateTime(9999, 12, 31) : endDate;

            using var connection = new SqlConnection(_connectionString);
            var sql = @"
                SELECT COUNT(*) 
                FROM Members 
                WHERE CreatedAt >= @StartDate 
                    AND CreatedAt < @EndDate 
                    AND Status = 1";
            return await connection.QuerySingleAsync<int>(sql, new { StartDate = safeStartDate, EndDate = safeEndDate });
        }
    }
}