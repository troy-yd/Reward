using Dapper;
using Microsoft.Data.SqlClient;
using Reward.Models.Entities;
using Reward.Models.DTOs;
using Reward.Repositories.Interfaces;

namespace Reward.Repositories.Implementations
{
    public class PointReasonTemplateRepository : IPointReasonTemplateRepository
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public PointReasonTemplateRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<List<PointReasonTemplate>> GetTemplatesAsync(int? operationType = null, bool? isActive = null)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            try
            {
                var sql = @"
                    SELECT * FROM PointReasonTemplates 
                    WHERE (@OperationType IS NULL OR OperationType = @OperationType OR OperationType = 3)
                    AND (@IsActive IS NULL OR IsActive = @IsActive)
                    ORDER BY OperationType, SortOrder, ReasonText";

                var templates = await connection.QueryAsync<PointReasonTemplate>(sql, new
                {
                    OperationType = operationType,
                    IsActive = isActive
                });

                return templates.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetTemplatesAsync 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<List<PointReasonTemplate>> GetTemplatesForOperationAsync(int operationType)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            try
            {
                var sql = @"
                    SELECT * FROM PointReasonTemplates 
                    WHERE (OperationType = @OperationType OR OperationType = 3)
                    AND IsActive = 1
                    ORDER BY SortOrder, ReasonText";

                var templates = await connection.QueryAsync<PointReasonTemplate>(sql, new
                {
                    OperationType = operationType
                });

                return templates.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetTemplatesForOperationAsync 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<PointReasonTemplate?> GetTemplateByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            try
            {
                var sql = "SELECT * FROM PointReasonTemplates WHERE Id = @Id";
                return await connection.QueryFirstOrDefaultAsync<PointReasonTemplate>(sql, new { Id = id });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetTemplateByIdAsync 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<PointReasonTemplate> CreateTemplateAsync(CreatePointReasonTemplateDto createDto)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            try
            {
                var sql = @"
                    INSERT INTO PointReasonTemplates (ReasonText, OperationType, IsActive, SortOrder, CreatedBy)
                    OUTPUT INSERTED.*
                    VALUES (@ReasonText, @OperationType, @IsActive, @SortOrder, 'admin')";

                var template = await connection.QueryFirstAsync<PointReasonTemplate>(sql, createDto);
                return template;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CreateTemplateAsync 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<PointReasonTemplate?> UpdateTemplateAsync(int id, UpdatePointReasonTemplateDto updateDto)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            try
            {
                var sql = @"
                    UPDATE PointReasonTemplates 
                    SET ReasonText = @ReasonText, 
                        OperationType = @OperationType,
                        IsActive = @IsActive,
                        SortOrder = @SortOrder,
                        UpdatedAt = GETDATE()
                    WHERE Id = @Id";

                var rowsAffected = await connection.ExecuteAsync(sql, new
                {
                    Id = id,
                    updateDto.ReasonText,
                    updateDto.OperationType,
                    updateDto.IsActive,
                    updateDto.SortOrder
                });

                if (rowsAffected > 0)
                {
                    return await GetTemplateByIdAsync(id);
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateTemplateAsync 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteTemplateAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            try
            {
                var sql = "DELETE FROM PointReasonTemplates WHERE Id = @Id";
                var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DeleteTemplateAsync 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> ToggleActiveStatusAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            try
            {
                var sql = @"
                    UPDATE PointReasonTemplates 
                    SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END,
                        UpdatedAt = GETDATE()
                    WHERE Id = @Id";

                var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ToggleActiveStatusAsync 錯誤: {ex.Message}");
                throw;
            }
        }

        public async Task<(List<PointReasonTemplate> Items, int TotalCount)> SearchTemplatesAsync(PointReasonTemplateSearchDto searchDto)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            try
            {
                var whereConditions = new List<string>();
                var parameters = new DynamicParameters();

                if (searchDto.OperationType.HasValue)
                {
                    whereConditions.Add("(OperationType = @OperationType OR OperationType = 3)");
                    parameters.Add("OperationType", searchDto.OperationType.Value);
                }

                if (searchDto.IsActive.HasValue)
                {
                    whereConditions.Add("IsActive = @IsActive");
                    parameters.Add("IsActive", searchDto.IsActive.Value);
                }

                var whereClause = whereConditions.Any() ? "WHERE " + string.Join(" AND ", whereConditions) : "";

                // 查詢總數
                var countSql = $"SELECT COUNT(*) FROM PointReasonTemplates {whereClause}";
                var totalCount = await connection.QuerySingleAsync<int>(countSql, parameters);

                // 查詢分頁資料
                var offset = (searchDto.PageIndex - 1) * searchDto.PageSize;
                parameters.Add("Offset", offset);
                parameters.Add("PageSize", searchDto.PageSize);

                var dataSql = $@"
                    SELECT * FROM PointReasonTemplates {whereClause}
                    ORDER BY OperationType, SortOrder, ReasonText
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

                var items = await connection.QueryAsync<PointReasonTemplate>(dataSql, parameters);

                return (items.ToList(), totalCount);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SearchTemplatesAsync 錯誤: {ex.Message}");
                throw;
            }
        }
    }
}