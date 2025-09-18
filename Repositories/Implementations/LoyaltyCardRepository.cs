using Microsoft.Data.SqlClient;
using Dapper;
using Reward.Models.Entities;
using Reward.Models.DTOs;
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
            await connection.OpenAsync(); // 明確打開連線
            
            try
            {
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
                        CustomName = result.CustomName,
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
            catch (Exception ex)
            {
                Console.WriteLine($"GetMemberCardsAsync 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<MemberCardProgress?> GetMemberCardAsync(int memberCardProgressId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(); // 明確打開連線
            
            try
            {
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
            catch (Exception ex)
            {
                Console.WriteLine($"GetMemberCardAsync 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<MemberCardProgress> CreateMemberCardAsync(int memberId, int pointCardId, DateTime? expiryDate, string customName, string theme = "theme-1")
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(); // 明確打開連線
            
            try
            {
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
                    (MemberId, PointCardId, CustomName, CurrentProgress, StampData, ThemeSettings, ExpiryDate)
                    OUTPUT INSERTED.*
                    VALUES (@MemberId, @PointCardId, @CustomName, 0, @StampData, @ThemeSettings, @ExpiryDate)";

                var result = await connection.QueryFirstAsync<MemberCardProgress>(sql, new
                {
                    MemberId = memberId,
                    PointCardId = pointCardId,
                    CustomName = customName,
                    StampData = stampData,
                    ThemeSettings = theme,
                    ExpiryDate = expiryDate
                });

                result.PointCard = pointCard;
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CreateMemberCardAsync 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> StampCardAsync(int memberCardProgressId, int stampCount, string operatorName)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(); // 明確打開連線
            using var transaction = connection.BeginTransaction();

            try
            {
                // 獲取當前集點卡進度
                var memberCard = await connection.QueryFirstOrDefaultAsync<MemberCardProgress>(
                    "SELECT * FROM MemberCardProgress WHERE Id = @Id",
                    new { Id = memberCardProgressId },
                    transaction);

                if (memberCard == null) 
                {
                    transaction.Rollback();
                    return false;
                }

                // 解析印章資料
                var stamps = JsonConvert.DeserializeObject<List<int>>(memberCard.StampData ?? "[]") ?? new List<int>();
                
                // 檢查是否可以蓋章
                var availableSlots = stamps.Count(s => s == 0);
                if (availableSlots < stampCount) 
                {
                    transaction.Rollback();
                    return false;
                }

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
                            @"INSERT INTO LoyaltyCardStamps (MemberCardProgressId, StampIndex, OperatorName, StampedAt)
                              VALUES (@MemberCardProgressId, @StampIndex, @OperatorName, GETDATE())",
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

                await transaction.CommitAsync(); // 使用異步版本
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(); // 使用異步版本
                // 記錄錯誤供調試用
                Console.WriteLine($"StampCardAsync 錯誤: {ex.Message}");
                throw; // 重新拋出異常，讓上層處理
            }
        }

        public async Task<bool> UpdateThemeAsync(int memberCardProgressId, string theme)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(); // 明確打開連線
            
            try
            {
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
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateThemeAsync 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> CompleteCardAsync(int memberCardProgressId, string operatorName)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(); // 明確打開連線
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

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"CompleteCardAsync 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> ResetCardProgressAsync(int memberCardProgressId, int newProgress, string operatorName)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                // 獲取當前集點卡進度
                var memberCard = await connection.QueryFirstOrDefaultAsync<MemberCardProgress>(
                    "SELECT * FROM MemberCardProgress WHERE Id = @Id",
                    new { Id = memberCardProgressId },
                    transaction);

                if (memberCard == null)
                {
                    transaction.Rollback();
                    return false;
                }

                // 解析印章資料並重設到指定進度
                var stamps = JsonConvert.DeserializeObject<List<int>>(memberCard.StampData ?? "[]") ?? new List<int>();

                // 重設印章資料：保留前 newProgress 個印章，其餘設為 0
                for (int i = 0; i < stamps.Count; i++)
                {
                    stamps[i] = i < newProgress ? 1 : 0;
                }

                var stampData = JsonConvert.SerializeObject(stamps);

                // 刪除被移除的印章記錄
                await connection.ExecuteAsync(
                    @"DELETE FROM LoyaltyCardStamps
                      WHERE MemberCardProgressId = @MemberCardProgressId
                        AND StampIndex >= @NewProgress",
                    new
                    {
                        MemberCardProgressId = memberCardProgressId,
                        NewProgress = newProgress
                    },
                    transaction);

                // 更新進度
                await connection.ExecuteAsync(
                    @"UPDATE MemberCardProgress
                      SET CurrentProgress = @CurrentProgress,
                          StampData = @StampData,
                          IsCompleted = 0,
                          CompletedAt = NULL,
                          UpdatedAt = GETDATE()
                      WHERE Id = @Id",
                    new
                    {
                        Id = memberCardProgressId,
                        CurrentProgress = newProgress,
                        StampData = stampData
                    },
                    transaction);

                // 記錄重設操作（可選）
                await connection.ExecuteAsync(
                    @"INSERT INTO LoyaltyCardStamps (MemberCardProgressId, StampIndex, OperatorName, StampedAt)
                      VALUES (@MemberCardProgressId, @StampIndex, @OperatorName, GETDATE())",
                    new
                    {
                        MemberCardProgressId = memberCardProgressId,
                        StampIndex = -1, // 特殊標記表示重設操作
                        OperatorName = $"{operatorName} (重設至第{newProgress}章)"
                    },
                    transaction);

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"ResetCardProgressAsync 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteMemberCardAsync(int memberCardProgressId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(); // 明確打開連線
            
            try
            {
                var sql = "DELETE FROM MemberCardProgress WHERE Id = @Id";
                var rowsAffected = await connection.ExecuteAsync(sql, new { Id = memberCardProgressId });

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DeleteMemberCardAsync 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<List<PointCard>> GetAvailableCardTypesAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(); // 明確打開連線
            
            try
            {
                var sql = "SELECT * FROM PointCards WHERE IsActive = 1 ORDER BY CardName";
                var result = await connection.QueryAsync<PointCard>(sql);

                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetAvailableCardTypesAsync 錯誤: {ex.Message}");
                throw;
            }
        }

        // ================== 集點卡類型管理相關方法 ==================

        public async Task<PaginatedResponse<PointCard>> GetPointCardsAsync(PointCardSearchDto searchDto)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var whereClause = "WHERE 1=1";
            var parameters = new DynamicParameters();
            parameters.Add("Offset", (searchDto.PageIndex - 1) * searchDto.PageSize);
            parameters.Add("PageSize", searchDto.PageSize);

            if (!string.IsNullOrEmpty(searchDto.Keyword))
            {
                whereClause += " AND (CardName LIKE @Keyword OR RewardDescription LIKE @Keyword)";
                parameters.Add("Keyword", $"%{searchDto.Keyword}%");
            }

            if (searchDto.IsActive.HasValue)
            {
                whereClause += " AND IsActive = @IsActive";
                parameters.Add("IsActive", searchDto.IsActive.Value);
            }

            var countSql = $"SELECT COUNT(*) FROM PointCards {whereClause}";
            var totalCount = await connection.QuerySingleAsync<int>(countSql, parameters);

            var sql = $@"
                SELECT * FROM PointCards 
                {whereClause}
                ORDER BY SortOrder, CardName
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY";

            var pointCards = await connection.QueryAsync<PointCard>(sql, parameters);

            return new PaginatedResponse<PointCard>
            {
                Items = pointCards.ToList(),
                TotalCount = totalCount,
                PageIndex = searchDto.PageIndex,
                PageSize = searchDto.PageSize
            };
        }

        public async Task<PointCard?> GetPointCardByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT * FROM PointCards WHERE Id = @Id";
            return await connection.QueryFirstOrDefaultAsync<PointCard>(sql, new { Id = id });
        }

        public async Task<int> CreatePointCardAsync(PointCard pointCard)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
                INSERT INTO PointCards (CardName, RequiredPoints, RewardDescription, ExpiryDays, IsActive, 
                                      CardColor, IconClass, SortOrder, Terms, CreatedAt, UpdatedAt, CreatedBy, UpdatedBy)
                VALUES (@CardName, @RequiredPoints, @RewardDescription, @ExpiryDays, @IsActive,
                        @CardColor, @IconClass, @SortOrder, @Terms, @CreatedAt, @UpdatedAt, @CreatedBy, @UpdatedBy);
                SELECT CAST(SCOPE_IDENTITY() as int)";
            
            return await connection.QuerySingleAsync<int>(sql, pointCard);
        }

        public async Task<bool> UpdatePointCardAsync(PointCard pointCard)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
                UPDATE PointCards 
                SET CardName = @CardName, RequiredPoints = @RequiredPoints, RewardDescription = @RewardDescription,
                    ExpiryDays = @ExpiryDays, IsActive = @IsActive, CardColor = @CardColor, IconClass = @IconClass,
                    SortOrder = @SortOrder, Terms = @Terms, UpdatedAt = @UpdatedAt, UpdatedBy = @UpdatedBy
                WHERE Id = @Id";
            
            var affected = await connection.ExecuteAsync(sql, pointCard);
            return affected > 0;
        }

        public async Task<bool> DeletePointCardAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "UPDATE PointCards SET IsActive = 0, UpdatedAt = GETDATE() WHERE Id = @Id";
            var affected = await connection.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }

        public async Task<bool> CheckPointCardInUseAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT COUNT(*) FROM MemberCardProgress WHERE PointCardId = @Id AND IsCompleted = 0";
            var count = await connection.QuerySingleAsync<int>(sql, new { Id = id });
            return count > 0;
        }

        public async Task<int> GetPointCardUsageCountAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT COUNT(*) FROM MemberCardProgress WHERE PointCardId = @Id";
            return await connection.QuerySingleAsync<int>(sql, new { Id = id });
        }

        public async Task<int> GetPointCardCompletionCountAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT COUNT(*) FROM MemberCardProgress WHERE PointCardId = @Id AND IsCompleted = 1";
            return await connection.QuerySingleAsync<int>(sql, new { Id = id });
        }

        // 獲取單個集點卡的蓋章記錄
        public async Task<List<LoyaltyCardStamp>> GetStampRecordsAsync(int memberCardProgressId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            try
            {
                var sql = @"
                    SELECT * FROM LoyaltyCardStamps
                    WHERE MemberCardProgressId = @MemberCardProgressId
                    ORDER BY StampIndex";

                var result = await connection.QueryAsync<LoyaltyCardStamp>(sql, new { MemberCardProgressId = memberCardProgressId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetStampRecordsAsync 錯誤: {ex.Message}");
                throw;
            }
        }

        // 高效能批次查詢：一次獲取集點卡和蓋章日期
        public async Task<List<MemberCardProgress>> GetMemberCardsWithStampDatesAsync(int memberId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            try
            {
                var sql = @"
                    SELECT mcp.*, pc.*,
                           lcs.StampIndex, lcs.StampedAt
                    FROM MemberCardProgress mcp
                    LEFT JOIN PointCards pc ON mcp.PointCardId = pc.Id
                    LEFT JOIN LoyaltyCardStamps lcs ON mcp.Id = lcs.MemberCardProgressId
                    WHERE mcp.MemberId = @MemberId
                    ORDER BY mcp.Id, lcs.StampIndex";

                var cardDictionary = new Dictionary<int, MemberCardProgress>();

                await connection.QueryAsync<MemberCardProgress, PointCard, LoyaltyCardStamp, MemberCardProgress>(
                    sql,
                    (memberCard, pointCard, stampRecord) =>
                    {
                        if (!cardDictionary.TryGetValue(memberCard.Id, out var existingCard))
                        {
                            memberCard.PointCard = pointCard;
                            memberCard.StampRecords = new List<LoyaltyCardStamp>();
                            cardDictionary[memberCard.Id] = memberCard;
                            existingCard = memberCard;
                        }

                        if (stampRecord != null)
                        {
                            existingCard.StampRecords.Add(stampRecord);
                        }

                        return existingCard;
                    },
                    new { MemberId = memberId },
                    splitOn: "Id,StampIndex");

                return cardDictionary.Values.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetMemberCardsWithStampDatesAsync 錯誤: {ex.Message}");
                throw;
            }
        }

        // 統計相關方法實作
        public async Task<int> GetTotalCompletedCardsAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT COUNT(*) FROM MemberCardProgress WHERE IsCompleted = 1";
            return await connection.QuerySingleAsync<int>(sql);
        }

        public async Task<int> GetCompletedCardsCountAsync(DateTime startDate, DateTime endDate)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
                SELECT COUNT(*) 
                FROM MemberCardProgress 
                WHERE IsCompleted = 1 
                    AND CompletedAt >= @StartDate 
                    AND CompletedAt < @EndDate";
            return await connection.QuerySingleAsync<int>(sql, new { StartDate = startDate, EndDate = endDate });
        }
    }
}