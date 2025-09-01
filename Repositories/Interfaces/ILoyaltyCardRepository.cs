using Reward.Models.Entities;

namespace Reward.Repositories.Interfaces
{
    public interface ILoyaltyCardRepository
    {
        Task<List<MemberCardProgress>> GetMemberCardsAsync(int memberId);
        Task<MemberCardProgress?> GetMemberCardAsync(int memberCardProgressId);
        Task<MemberCardProgress> CreateMemberCardAsync(int memberId, int pointCardId, DateTime? expiryDate, string customName, string theme = "theme-1");
        Task<bool> StampCardAsync(int memberCardProgressId, int stampCount, string operatorName);
        Task<bool> UpdateThemeAsync(int memberCardProgressId, string theme);
        Task<bool> CompleteCardAsync(int memberCardProgressId, string operatorName);
        Task<bool> DeleteMemberCardAsync(int memberCardProgressId);
        Task<List<PointCard>> GetAvailableCardTypesAsync();
    }
}