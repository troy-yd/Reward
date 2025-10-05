using Microsoft.Data.SqlClient;
using Dapper;
using Reward.Models.Entities;
using Reward.Models.DTOs;
using Reward.Repositories.Interfaces;

namespace Reward.Repositories.Implementations
{
    public class VoucherRepository : IVoucherRepository
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public VoucherRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection")!;
        }

        // ==================== 抵用券範本管理 ====================

        public async Task<PaginatedResponse<VoucherTemplate>> GetVoucherTemplatesAsync(VoucherTemplateSearchDto searchDto)
        {
            using var connection = new SqlConnection(_connectionString);

            var whereClause = "WHERE 1=1";
            var parameters = new DynamicParameters();
            parameters.Add("Offset", (searchDto.PageIndex - 1) * searchDto.PageSize);
            parameters.Add("PageSize", searchDto.PageSize);

            if (!string.IsNullOrEmpty(searchDto.Keyword))
            {
                whereClause += " AND (VoucherCode LIKE @Keyword OR VoucherName LIKE @Keyword OR Description LIKE @Keyword)";
                parameters.Add("Keyword", $"%{searchDto.Keyword}%");
            }

            if (searchDto.VoucherType.HasValue)
            {
                whereClause += " AND VoucherType = @VoucherType";
                parameters.Add("VoucherType", searchDto.VoucherType.Value);
            }

            if (searchDto.IsActive.HasValue)
            {
                whereClause += " AND IsActive = @IsActive";
                parameters.Add("IsActive", searchDto.IsActive.Value);
            }

            var countSql = $"SELECT COUNT(*) FROM VoucherTemplates {whereClause}";
            var totalCount = await connection.QuerySingleAsync<int>(countSql, parameters);

            var sql = $@"
                SELECT * FROM VoucherTemplates
                {whereClause}
                ORDER BY SortOrder, VoucherName
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY";

            var templates = await connection.QueryAsync<VoucherTemplate>(sql, parameters);

            return new PaginatedResponse<VoucherTemplate>
            {
                Items = templates.ToList(),
                TotalCount = totalCount,
                PageIndex = searchDto.PageIndex,
                PageSize = searchDto.PageSize
            };
        }

        public async Task<VoucherTemplate?> GetVoucherTemplateByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT * FROM VoucherTemplates WHERE Id = @Id";
            return await connection.QueryFirstOrDefaultAsync<VoucherTemplate>(sql, new { Id = id });
        }

        public async Task<VoucherTemplate?> GetVoucherTemplateByCodeAsync(string voucherCode)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT * FROM VoucherTemplates WHERE VoucherCode = @VoucherCode";
            return await connection.QueryFirstOrDefaultAsync<VoucherTemplate>(sql, new { VoucherCode = voucherCode });
        }

        public async Task<int> CreateVoucherTemplateAsync(VoucherTemplate template)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
                INSERT INTO VoucherTemplates (
                    VoucherCode, VoucherName, VoucherType, DiscountValue, MinimumSpend, MaxDiscountAmount,
                    ApplicableCategories, ApplicableProductIds, PointsCost, ValidityDays, IsActive, CanCombine,
                    UsageLimit, Description, Terms, IconEmoji, SortOrder, CreatedAt, UpdatedAt, CreatedBy, UpdatedBy
                )
                VALUES (
                    @VoucherCode, @VoucherName, @VoucherType, @DiscountValue, @MinimumSpend, @MaxDiscountAmount,
                    @ApplicableCategories, @ApplicableProductIds, @PointsCost, @ValidityDays, @IsActive, @CanCombine,
                    @UsageLimit, @Description, @Terms, @IconEmoji, @SortOrder, @CreatedAt, @UpdatedAt, @CreatedBy, @UpdatedBy
                );
                SELECT CAST(SCOPE_IDENTITY() as int)";

            return await connection.QuerySingleAsync<int>(sql, template);
        }

        public async Task<bool> UpdateVoucherTemplateAsync(VoucherTemplate template)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
                UPDATE VoucherTemplates
                SET VoucherCode = @VoucherCode, VoucherName = @VoucherName, VoucherType = @VoucherType,
                    DiscountValue = @DiscountValue, MinimumSpend = @MinimumSpend, MaxDiscountAmount = @MaxDiscountAmount,
                    ApplicableCategories = @ApplicableCategories, ApplicableProductIds = @ApplicableProductIds,
                    PointsCost = @PointsCost, ValidityDays = @ValidityDays, IsActive = @IsActive, CanCombine = @CanCombine,
                    UsageLimit = @UsageLimit, Description = @Description, Terms = @Terms, IconEmoji = @IconEmoji,
                    SortOrder = @SortOrder, UpdatedAt = @UpdatedAt, UpdatedBy = @UpdatedBy
                WHERE Id = @Id";

            var affected = await connection.ExecuteAsync(sql, template);
            return affected > 0;
        }

        public async Task<bool> DeleteVoucherTemplateAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            // 軟刪除：設為不啟用
            var sql = "UPDATE VoucherTemplates SET IsActive = 0, UpdatedAt = GETDATE() WHERE Id = @Id";
            var affected = await connection.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }

        public async Task<List<VoucherTemplate>> GetActiveVoucherTemplatesAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT * FROM VoucherTemplates WHERE IsActive = 1 ORDER BY SortOrder, VoucherName";
            var result = await connection.QueryAsync<VoucherTemplate>(sql);
            return result.ToList();
        }

        // ==================== 會員抵用券管理 ====================

        public async Task<List<MemberVoucher>> GetMemberVouchersAsync(int memberId, int? status = null)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
                SELECT mv.*, vt.*
                FROM MemberVouchers mv
                INNER JOIN VoucherTemplates vt ON mv.VoucherTemplateId = vt.Id
                WHERE mv.MemberId = @MemberId";

            if (status.HasValue)
            {
                sql += " AND mv.Status = @Status";
            }

            sql += " ORDER BY mv.CreatedAt DESC";

            var vouchers = await connection.QueryAsync<MemberVoucher, VoucherTemplate, MemberVoucher>(
                sql,
                (voucher, template) =>
                {
                    voucher.VoucherTemplate = template;
                    return voucher;
                },
                new { MemberId = memberId, Status = status },
                splitOn: "Id"
            );

            return vouchers.ToList();
        }

        public async Task<MemberVoucher?> GetMemberVoucherByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
                SELECT mv.*, vt.*
                FROM MemberVouchers mv
                INNER JOIN VoucherTemplates vt ON mv.VoucherTemplateId = vt.Id
                WHERE mv.Id = @Id";

            var result = await connection.QueryAsync<MemberVoucher, VoucherTemplate, MemberVoucher>(
                sql,
                (voucher, template) =>
                {
                    voucher.VoucherTemplate = template;
                    return voucher;
                },
                new { Id = id },
                splitOn: "Id"
            );

            return result.FirstOrDefault();
        }

        public async Task<MemberVoucher?> GetMemberVoucherByNumberAsync(string voucherNumber)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
                SELECT mv.*, vt.*
                FROM MemberVouchers mv
                INNER JOIN VoucherTemplates vt ON mv.VoucherTemplateId = vt.Id
                WHERE mv.VoucherNumber = @VoucherNumber";

            var result = await connection.QueryAsync<MemberVoucher, VoucherTemplate, MemberVoucher>(
                sql,
                (voucher, template) =>
                {
                    voucher.VoucherTemplate = template;
                    return voucher;
                },
                new { VoucherNumber = voucherNumber },
                splitOn: "Id"
            );

            return result.FirstOrDefault();
        }

        public async Task<int> IssueMemberVoucherAsync(MemberVoucher voucher)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
                INSERT INTO MemberVouchers (
                    MemberId, VoucherTemplateId, VoucherNumber, Status, IssuedBy, IssueMethod,
                    IssueNotes, ExpiryDate, CreatedAt
                )
                VALUES (
                    @MemberId, @VoucherTemplateId, @VoucherNumber, @Status, @IssuedBy, @IssueMethod,
                    @IssueNotes, @ExpiryDate, @CreatedAt
                );
                SELECT CAST(SCOPE_IDENTITY() as int)";

            return await connection.QuerySingleAsync<int>(sql, voucher);
        }

        public async Task<bool> UseVoucherAsync(int memberVoucherId, Guid? saleId, decimal? discountAmount, string? usageNotes, string operatorName)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                // 更新抵用券狀態
                var updateSql = @"
                    UPDATE MemberVouchers
                    SET Status = 2,
                        UsedAt = GETDATE(),
                        UsedInSaleId = @SaleId,
                        UsedAmount = @DiscountAmount,
                        IssueNotes = CASE
                            WHEN @UsageNotes IS NOT NULL THEN CONCAT(ISNULL(IssueNotes, ''), ' [使用:', @UsageNotes, ']')
                            ELSE IssueNotes
                        END
                    WHERE Id = @Id AND Status = 1";

                var affected = await connection.ExecuteAsync(updateSql,
                    new { Id = memberVoucherId, SaleId = saleId, DiscountAmount = discountAmount, UsageNotes = usageNotes },
                    transaction);

                if (affected == 0)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                // 如果有 SaleId，記錄使用歷史（POS 結帳用）
                if (saleId.HasValue)
                {
                    var historySql = @"
                        INSERT INTO VoucherUsageHistory (MemberVoucherId, SaleId, DiscountAmount, OperatorName, CreatedAt)
                        VALUES (@MemberVoucherId, @SaleId, @DiscountAmount, @OperatorName, GETDATE())";

                    await connection.ExecuteAsync(historySql,
                        new { MemberVoucherId = memberVoucherId, SaleId = saleId, DiscountAmount = discountAmount, OperatorName = operatorName },
                        transaction);
                }

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> VoidVoucherAsync(int memberVoucherId, string reason, string operatorName)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
                UPDATE MemberVouchers
                SET Status = 4, IssueNotes = CONCAT(ISNULL(IssueNotes, ''), ' [作廢:', @Reason, ' by ', @OperatorName, ']')
                WHERE Id = @Id AND Status = 1";

            var affected = await connection.ExecuteAsync(sql,
                new { Id = memberVoucherId, Reason = reason, OperatorName = operatorName });

            return affected > 0;
        }

        public async Task<int> ExpireVouchersAsync()
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
                UPDATE MemberVouchers
                SET Status = 3
                WHERE Status = 1 AND ExpiryDate < GETDATE()";

            return await connection.ExecuteAsync(sql);
        }

        // ==================== 統計查詢 ====================

        public async Task<int> GetVoucherIssuedCountAsync(int templateId)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT COUNT(*) FROM MemberVouchers WHERE VoucherTemplateId = @TemplateId";
            return await connection.QuerySingleAsync<int>(sql, new { TemplateId = templateId });
        }

        public async Task<int> GetVoucherUsedCountAsync(int templateId)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT COUNT(*) FROM MemberVouchers WHERE VoucherTemplateId = @TemplateId AND Status = 2";
            return await connection.QuerySingleAsync<int>(sql, new { TemplateId = templateId });
        }

        public async Task<List<VoucherUsageHistory>> GetUsageHistoryAsync(int memberVoucherId)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT * FROM VoucherUsageHistory WHERE MemberVoucherId = @MemberVoucherId ORDER BY CreatedAt DESC";
            var result = await connection.QueryAsync<VoucherUsageHistory>(sql, new { MemberVoucherId = memberVoucherId });
            return result.ToList();
        }

        // ==================== 驗證 ====================

        public async Task<bool> CheckVoucherNumberExistsAsync(string voucherNumber)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT COUNT(*) FROM MemberVouchers WHERE VoucherNumber = @VoucherNumber";
            var count = await connection.QuerySingleAsync<int>(sql, new { VoucherNumber = voucherNumber });
            return count > 0;
        }
    }
}
