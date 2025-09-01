using Reward.Models.DTOs;
using Reward.Models.Entities;
using Reward.Repositories.Interfaces;
using Reward.Services.Interfaces;
using Newtonsoft.Json;

namespace Reward.Services.Implementations
{
    public class LoyaltyCardService : ILoyaltyCardService
    {
        private readonly ILoyaltyCardRepository _loyaltyCardRepository;

        public LoyaltyCardService(ILoyaltyCardRepository loyaltyCardRepository)
        {
            _loyaltyCardRepository = loyaltyCardRepository;
        }

        public async Task<List<LoyaltyCardDto>> GetMemberCardsAsync(int memberId)
        {
            var memberCards = await _loyaltyCardRepository.GetMemberCardsAsync(memberId);
            var loyaltyCards = new List<LoyaltyCardDto>();

            foreach (var memberCard in memberCards)
            {
                var stamps = JsonConvert.DeserializeObject<List<int>>(memberCard.StampData ?? "[]") ?? new List<int>();
                var dates = GenerateStampDates(stamps, memberCard.CreatedAt);

                var loyaltyCard = new LoyaltyCardDto
                {
                    Id = memberCard.Id,
                    Name = memberCard.PointCard?.CardName ?? memberCard.CustomName ?? "未知集點卡",
                    Progress = memberCard.CurrentProgress,
                    Total = memberCard.PointCard?.RequiredPoints ?? stamps.Count,
                    Expire = memberCard.ExpiryDate?.ToString("yyyy-MM-dd") ?? "",
                    Theme = memberCard.ThemeSettings ?? "theme-1",
                    Stamps = stamps,
                    Dates = dates,
                    IsCompleted = memberCard.IsCompleted,
                    RewardDescription = memberCard.PointCard?.RewardDescription ?? ""
                };

                loyaltyCards.Add(loyaltyCard);
            }

            return loyaltyCards;
        }

        public async Task<LoyaltyCardDto?> GetMemberCardDetailsAsync(int memberCardProgressId)
        {
            var memberCard = await _loyaltyCardRepository.GetMemberCardAsync(memberCardProgressId);
            if (memberCard == null) return null;

            var stamps = JsonConvert.DeserializeObject<List<int>>(memberCard.StampData ?? "[]") ?? new List<int>();
            var dates = GenerateStampDates(stamps, memberCard.CreatedAt);

            return new LoyaltyCardDto
            {
                Id = memberCard.Id,
                Name = memberCard.PointCard?.CardName ?? memberCard.CustomName ?? "未知集點卡",
                Progress = memberCard.CurrentProgress,
                Total = memberCard.PointCard?.RequiredPoints ?? stamps.Count,
                Expire = memberCard.ExpiryDate?.ToString("yyyy-MM-dd") ?? "",
                Theme = memberCard.ThemeSettings ?? "theme-1",
                Stamps = stamps,
                Dates = dates,
                IsCompleted = memberCard.IsCompleted,
                RewardDescription = memberCard.PointCard?.RewardDescription ?? ""
            };
        }

        public async Task<LoyaltyCardDto> CreateMemberCardByIdAsync(int memberId, int pointCardId, string theme = "theme-1")
        {
            // 直接使用指定的 PointCard 建立集點卡
            var memberCard = await _loyaltyCardRepository.CreateMemberCardAsync(
                memberId, pointCardId, null, null, theme); // CustomName 設為 null，使用 PointCard 名稱

            var stamps = JsonConvert.DeserializeObject<List<int>>(memberCard.StampData ?? "[]") ?? new List<int>();
            var dates = GenerateStampDates(stamps, memberCard.CreatedAt);

            return new LoyaltyCardDto
            {
                Id = memberCard.Id,
                Name = memberCard.PointCard?.CardName ?? "未知集點卡", // 使用 PointCard 的官方名稱
                Progress = 0,
                Total = memberCard.PointCard?.RequiredPoints ?? stamps.Count,
                Expire = memberCard.ExpiryDate?.ToString("yyyy-MM-dd") ?? "",
                Theme = theme,
                Stamps = stamps,
                Dates = dates,
                IsCompleted = false,
                RewardDescription = memberCard.PointCard?.RewardDescription ?? ""
            };
        }

        public async Task<LoyaltyCardDto> CreateMemberCardAsync(int memberId, CreateLoyaltyCardRequest request)
        {
            // 解析到期日期
            DateTime? expiryDate = null;
            if (!string.IsNullOrEmpty(request.ExpiryDate))
            {
                if (DateTime.TryParse(request.ExpiryDate, out var parsedDate))
                {
                    expiryDate = parsedDate;
                }
            }

            // 如果沒有提供到期日期，查看卡片類型設定
            var cardTypes = await _loyaltyCardRepository.GetAvailableCardTypesAsync();
            var selectedCardType = cardTypes.FirstOrDefault(c => c.RequiredPoints == request.RequiredStamps);
            
            if (selectedCardType != null && selectedCardType.ExpiryDays.HasValue && expiryDate == null)
            {
                expiryDate = DateTime.Now.AddDays(selectedCardType.ExpiryDays.Value);
            }

            // 找到或創建對應的 PointCard
            var pointCardId = selectedCardType?.Id ?? cardTypes.First().Id;

            var memberCard = await _loyaltyCardRepository.CreateMemberCardAsync(
                memberId, pointCardId, expiryDate, request.CardName, request.Theme);

            var stamps = JsonConvert.DeserializeObject<List<int>>(memberCard.StampData ?? "[]") ?? new List<int>();
            var dates = GenerateStampDates(stamps, memberCard.CreatedAt);

            return new LoyaltyCardDto
            {
                Id = memberCard.Id,
                Name = request.CardName, // 優先使用用戶輸入的名稱
                Progress = 0,
                Total = request.RequiredStamps,
                Expire = expiryDate?.ToString("yyyy-MM-dd") ?? "",
                Theme = request.Theme,
                Stamps = stamps,
                Dates = dates,
                IsCompleted = false,
                RewardDescription = memberCard.PointCard?.RewardDescription ?? ""
            };
        }

        public async Task<bool> StampCardAsync(StampCardRequest request)
        {
            try
            {
                // 驗證蓋章數量
                if (request.StampCount <= 0 || request.StampCount > 5)
                {
                    return false; // 限制單次蓋章數量
                }

                return await _loyaltyCardRepository.StampCardAsync(
                    request.MemberCardProgressId, 
                    request.StampCount, 
                    request.OperatorName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"StampCardAsync Service 錯誤: {ex.Message}");
                return false; // Service 層捕獲異常並返回失敗
            }
        }

        public async Task<bool> ChangeCardThemeAsync(ChangeThemeRequest request)
        {
            // 驗證主題
            var validThemes = new[] { "theme-1", "theme-2", "theme-3" };
            if (!validThemes.Contains(request.Theme))
            {
                return false;
            }

            return await _loyaltyCardRepository.UpdateThemeAsync(
                request.MemberCardProgressId, 
                request.Theme);
        }

        public async Task<bool> RedeemCardAsync(RedeemCardRequest request)
        {
            // 檢查卡片是否完成
            var memberCard = await _loyaltyCardRepository.GetMemberCardAsync(request.MemberCardProgressId);
            if (memberCard == null || !memberCard.IsCompleted)
            {
                return false;
            }

            // 執行兌換（實際上是刪除已完成的卡片）
            return await _loyaltyCardRepository.DeleteMemberCardAsync(request.MemberCardProgressId);
        }

        public async Task<List<PointCard>> GetAvailableCardTypesAsync()
        {
            return await _loyaltyCardRepository.GetAvailableCardTypesAsync();
        }

        private List<string> GenerateStampDates(List<int> stamps, DateTime createdAt)
        {
            var dates = new List<string>();
            var currentDate = createdAt;

            foreach (var stamp in stamps)
            {
                if (stamp == 1)
                {
                    dates.Add(currentDate.ToString("MM/dd"));
                    currentDate = currentDate.AddDays(Random.Shared.Next(1, 4)); // 模擬間隔1-3天
                }
                else
                {
                    dates.Add("");
                }
            }

            return dates;
        }
    }
}