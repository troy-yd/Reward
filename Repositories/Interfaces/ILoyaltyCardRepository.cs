using Reward.Models.Entities;
using Reward.Models.DTOs;

namespace Reward.Repositories.Interfaces
{
    public interface ILoyaltyCardRepository
    {
        // 原有的集點卡進度相關方法
        Task<List<MemberCardProgress>> GetMemberCardsAsync(int memberId);
        Task<MemberCardProgress?> GetMemberCardAsync(int memberCardProgressId);
        Task<List<MemberCardProgress>> GetMemberCardsWithStampDatesAsync(int memberId);
        Task<List<LoyaltyCardStamp>> GetStampRecordsAsync(int memberCardProgressId);
        Task<MemberCardProgress> CreateMemberCardAsync(int memberId, int pointCardId, DateTime? expiryDate, string customName, string theme = "theme-1");
        Task<bool> StampCardAsync(int memberCardProgressId, int stampCount, string operatorName);
        Task<bool> UpdateThemeAsync(int memberCardProgressId, string theme);
        Task<bool> CompleteCardAsync(int memberCardProgressId, string operatorName);
        Task<bool> ResetCardProgressAsync(int memberCardProgressId, int newProgress, string operatorName);
        Task<bool> DeleteMemberCardAsync(int memberCardProgressId);
        Task<List<PointCard>> GetAvailableCardTypesAsync();

        // 新增的集點卡類型管理方法
        Task<PaginatedResponse<PointCard>> GetPointCardsAsync(PointCardSearchDto searchDto);
        Task<PointCard?> GetPointCardByIdAsync(int id);
        Task<int> CreatePointCardAsync(PointCard pointCard);
        Task<bool> UpdatePointCardAsync(PointCard pointCard);
        Task<bool> DeletePointCardAsync(int id);
        Task<bool> CheckPointCardInUseAsync(int id);
        Task<int> GetPointCardUsageCountAsync(int id);
        Task<int> GetPointCardCompletionCountAsync(int id);

        // 統計相關方法
        Task<int> GetTotalCompletedCardsAsync();
        Task<int> GetCompletedCardsCountAsync(DateTime startDate, DateTime endDate);
    }
}