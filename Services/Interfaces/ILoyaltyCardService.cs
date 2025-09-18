using Reward.Models.DTOs;
using Reward.Models.Entities;

namespace Reward.Services.Interfaces
{
    public interface ILoyaltyCardService
    {
        // 原有的集點卡進度相關方法
        Task<List<LoyaltyCardDto>> GetMemberCardsAsync(int memberId);
        Task<LoyaltyCardDto?> GetMemberCardDetailsAsync(int memberCardProgressId);
        Task<LoyaltyCardDto> CreateMemberCardByIdAsync(int memberId, int pointCardId, string theme = "theme-1");
        Task<LoyaltyCardDto> CreateMemberCardAsync(int memberId, CreateLoyaltyCardRequest request);
        Task<bool> StampCardAsync(StampCardRequest request);
        Task<bool> ChangeCardThemeAsync(ChangeThemeRequest request);
        Task<bool> RedeemCardAsync(RedeemCardRequest request);
        Task<bool> ResetCardProgressAsync(ResetCardProgressRequest request);
        Task<List<PointCard>> GetAvailableCardTypesAsync();

        // 新增的集點卡類型管理方法
        Task<ApiResponseDto<PaginatedResponse<PointCardDto>>> GetPointCardsAsync(PointCardSearchDto searchDto);
        Task<ApiResponseDto<PointCardDto>> GetPointCardByIdAsync(int id);
        Task<ApiResponseDto<PointCardDto>> CreatePointCardAsync(CreatePointCardDto createDto, string operatorName = "系統");
        Task<ApiResponseDto<PointCardDto>> UpdatePointCardAsync(int id, UpdatePointCardDto updateDto, string operatorName = "系統");
        Task<ApiResponseDto<bool>> DeletePointCardAsync(int id);

        // 統計相關方法
        Task<int> GetCompletedCardsCountAsync();
        Task<int> GetCompletedCardsCountAsync(DateTime startDate, DateTime endDate);
    }
}