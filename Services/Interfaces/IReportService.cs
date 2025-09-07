using Reward.Models.DTOs;

namespace Reward.Services.Interfaces
{
    public interface IReportService
    {
        // 會員成長趨勢報表
        Task<MemberGrowthStats> GetMemberGrowthStatsAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<List<MonthlyGrowthData>> GetMonthlyGrowthDataAsync(int months = 12);

        // 點數使用統計報表
        Task<PointUsageStats> GetPointUsageStatsAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<List<DailyPointData>> GetDailyPointDataAsync(DateTime startDate, DateTime endDate);
        Task<List<OperationTypeStats>> GetOperationTypeStatsAsync(DateTime? startDate = null, DateTime? endDate = null);

        // 集點卡完成統計報表
        Task<LoyaltyCardStats> GetLoyaltyCardStatsAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<List<CardTypeStats>> GetCardTypeStatsAsync();
        Task<List<MonthlyCompletionData>> GetMonthlyCompletionDataAsync(int months = 12);

        // 綜合報表
        Task<ReportStatsDto> GetComprehensiveReportAsync(DateTime? startDate = null, DateTime? endDate = null);
    }
}