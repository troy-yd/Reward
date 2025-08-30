using Reward.Models.DTOs;
using Reward.Models.Entities;

namespace Reward.Services.Interfaces
{
    public interface ILoyaltyCardService
    {
        Task<List<LoyaltyCardDto>> GetMemberCardsAsync(int memberId);
        Task<LoyaltyCardDto?> GetMemberCardDetailsAsync(int memberCardProgressId);
        Task<LoyaltyCardDto> CreateMemberCardAsync(int memberId, CreateLoyaltyCardRequest request);
        Task<bool> StampCardAsync(StampCardRequest request);
        Task<bool> ChangeCardThemeAsync(ChangeThemeRequest request);
        Task<bool> RedeemCardAsync(RedeemCardRequest request);
        Task<List<PointCard>> GetAvailableCardTypesAsync();
    }
}