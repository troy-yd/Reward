using Microsoft.Data.SqlClient;
using Dapper;
using Reward.Models.Entities;
using Reward.Repositories.Interfaces;
using Newtonsoft.Json;

namespace Reward.Repositories.Implementations
{
    public class LoyaltyCardRepository : ILoyaltyCardRepository
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public LoyaltyCardRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<List<MemberCardProgress>> GetMemberCardsAsync(int memberId)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = @"
                SELECT mcp.*, pc.CardName, pc.RequiredPoints, pc.RewardDescription, pc.ExpiryDays
                FROM MemberCardProgress mcp
                INNER JOIN PointCards pc ON mcp.PointCardId = pc.Id
                WHERE mcp.MemberId = @MemberId AND mcp.IsCompleted = 0
                ORDER BY mcp.CreatedAt DESC";

            var results = await connection.QueryAsync<dynamic>(sql, new { MemberId = memberId });
            
            var memberCards = new List<MemberCardProgress>();
            foreach (var result in results)
            {
                var memberCard = new MemberCardProgress
                {
                    Id = result.Id,
                    MemberId = result.MemberId,
                    PointCardId = result.PointCardId,
                    CurrentProgress = result.CurrentProgress,
                    IsCompleted = result.IsCompleted,
                    CompletedAt = result.CompletedAt,
                    ExpiryDate = result.ExpiryDate,
                    StampData = result.StampData,
                    ThemeSettings = result.ThemeSettings ?? "theme-1",
                    CardTemplate = result.CardTemplate ?? "standard",
                    CreatedAt = result.CreatedAt,
                    UpdatedAt = result.UpdatedAt,
                    PointCard = new PointCard
                    {
                        Id = result.PointCardId,
                        CardName = result.CardName,
                        RequiredPoints = result.RequiredPoints,
                        RewardDescription = result.RewardDescription,
                        ExpiryDays = result.ExpiryDays
                    }
                };
                memberCards.Add(memberCard);
            }

            return memberCards;
        }

        public async Task<MemberCardProgress?> GetMemberCardAsync(int memberCardProgressId)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = @"
                SELECT mcp.*, pc.CardName, pc.RequiredPoints, pc.RewardDescription, pc.ExpiryDays
                FROM MemberCardProgress mcp
                INNER JOIN PointCards pc ON mcp.PointCardId = pc.Id
                WHERE mcp.Id = @Id";

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(sql, new { Id = memberCardProgressId });
            
            if (result == null) return null;

            return new MemberCardProgress
            {
                Id = result.Id,
                MemberId = result.MemberId,
                PointCardId = result.PointCardId,
                CurrentProgress = result.CurrentProgress,
                IsCompleted = result.IsCompleted,
                CompletedAt = result.CompletedAt,
                ExpiryDate = result.ExpiryDate,
                StampData = result.StampData,
                ThemeSettings = result.ThemeSettings ?? "theme-1",
                CardTemplate = result.CardTemplate ?? "standard",
                CreatedAt = result.CreatedAt,
                UpdatedAt = result.UpdatedAt,
                PointCard = new PointCard
                {
                    Id = result.PointCardId,
                    CardName = result.CardName,
                    RequiredPoints = result.RequiredPoints,
                    RewardDescription = result.RewardDescription,
                    ExpiryDays = result.ExpiryDays
                }
            };
        }

        public async Task<MemberCardProgress> CreateMemberCardAsync(int memberId, int pointCardId, DateTime? expiryDate, string theme = "theme-1")
        {
            using var connection = new SqlConnection(_connectionString);
            
            // 獲取集點卡設定
            var pointCard = await connection.QueryFirstAsync<PointCard>(
                "SELECT * FROM PointCards WHERE Id = @Id", new { Id = pointCardId });

            // 初始化印章資料
            var stamps = new List<int>();
            for (int i = 0; i < pointCard.RequiredPoints; i++)
            {
                stamps.Add(0);
            }
            var stampData = JsonConvert.SerializeObject(stamps);

            var sql = @"
                INSERT INTO MemberCardProgress 
                (MemberId, PointCardId, CurrentProgress, StampData, ThemeSettings, ExpiryDate)
                OUTPUT INSERTED.*
                VALUES (@MemberId, @PointCardId, 0, @StampData, @ThemeSettings, @ExpiryDate)";

            var result = await connection.QueryFirstAsync<MemberCardProgress>(sql, new
            {
                MemberId = memberId,
                PointCardId = pointCardId,
                StampData = stampData,
                ThemeSettings = theme,
                ExpiryDate = expiryDate
            });

            result.PointCard = pointCard;
            return result;
        }

        public async Task<bool> StampCardAsync(int memberCardProgressId, int stampCount, string operatorName)
        {
            using var connection = new SqlConnection(_connectionString);
            using var transaction = connection.BeginTransaction();

            try
            {
                // 獲取當前集點卡進度
                var memberCard = await connection.QueryFirstOrDefaultAsync<MemberCardProgress>(
                    "SELECT * FROM MemberCardProgress WHERE Id = @Id",
                    new { Id = memberCardProgressId },
                    transaction);

                if (memberCard == null) return false;

                // 解析印章資料
                var stamps = JsonConvert.DeserializeObject<List<int>>(memberCard.StampData ?? "[]") ?? new List<int>();
                
                // 檢查是否可以蓋章
                var availableSlots = stamps.Count(s => s == 0);
                if (availableSlots < stampCount) return false;

                // 蓋章
                int stampedCount = 0;
                for (int i = 0; i < stamps.Count && stampedCount < stampCount; i++)
                {
                    if (stamps[i] == 0)
                    {
                        stamps[i] = 1;
                        stampedCount++;

                        // 記錄印章
                        await connection.ExecuteAsync(
                            @"INSERT INTO LoyaltyCardStamps (MemberCardProgressId, StampIndex, OperatorName)
                              VALUES (@MemberCardProgressId, @StampIndex, @OperatorName)",
                            new
                            {
                                MemberCardProgressId = memberCardProgressId,
                                StampIndex = i,
                                OperatorName = operatorName
                            },
                            transaction);
                    }
                }

                // 更新進度
                var newProgress = memberCard.CurrentProgress + stampCount;
                var stampData = JsonConvert.SerializeObject(stamps);
                var isCompleted = newProgress >= stamps.Count;

                await connection.ExecuteAsync(
                    @"UPDATE MemberCardProgress 
                      SET CurrentProgress = @CurrentProgress, 
                          StampData = @StampData, 
                          IsCompleted = @IsCompleted,
                          CompletedAt = CASE WHEN @IsCompleted = 1 THEN GETDATE() ELSE CompletedAt END,
                          UpdatedAt = GETDATE()
                      WHERE Id = @Id",
                    new
                    {
                        Id = memberCardProgressId,
                        CurrentProgress = newProgress,
                        StampData = stampData,
                        IsCompleted = isCompleted
                    },
                    transaction);

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }

        public async Task<bool> UpdateThemeAsync(int memberCardProgressId, string theme)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = @"
                UPDATE MemberCardProgress 
                SET ThemeSettings = @Theme, UpdatedAt = GETDATE()
                WHERE Id = @Id";

            var rowsAffected = await connection.ExecuteAsync(sql, new
            {
                Id = memberCardProgressId,
                Theme = theme
            });

            return rowsAffected > 0;
        }

        public async Task<bool> CompleteCardAsync(int memberCardProgressId, string operatorName)
        {
            using var connection = new SqlConnection(_connectionString);
            using var transaction = connection.BeginTransaction();

            try
            {
                // 標記卡片完成並記錄兌換
                await connection.ExecuteAsync(
                    @"UPDATE MemberCardProgress 
                      SET IsCompleted = 1, CompletedAt = GETDATE(), UpdatedAt = GETDATE()
                      WHERE Id = @Id",
                    new { Id = memberCardProgressId },
                    transaction);

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }

        public async Task<bool> DeleteMemberCardAsync(int memberCardProgressId)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = "DELETE FROM MemberCardProgress WHERE Id = @Id";
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = memberCardProgressId });

            return rowsAffected > 0;
        }

        public async Task<List<PointCard>> GetAvailableCardTypesAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = "SELECT * FROM PointCards WHERE IsActive = 1 ORDER BY CardName";
            var result = await connection.QueryAsync<PointCard>(sql);

            return result.ToList();
        }
    }
}