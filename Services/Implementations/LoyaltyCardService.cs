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
            // 使用高效能批次查詢，一次獲取集點卡和蓋章日期
            var memberCards = await _loyaltyCardRepository.GetMemberCardsWithStampDatesAsync(memberId);
            var loyaltyCards = new List<LoyaltyCardDto>();

            foreach (var memberCard in memberCards)
            {
                var stamps = JsonConvert.DeserializeObject<List<int>>(memberCard.StampData ?? "[]") ?? new List<int>();
                var dates = GenerateStampDatesFromRecords(stamps, memberCard.StampRecords);

                var loyaltyCard = new LoyaltyCardDto
                {
                    Id = memberCard.Id,
                    Name = memberCard.PointCard?.CardName ?? memberCard.CustomName ?? "未知集點卡",
                    Progress = memberCard.CurrentProgress,
                    Total = memberCard.PointCard?.RequiredPoints ?? stamps.Count,
                    Expire = memberCard.ExpiryDate?.ToString("yyyy-MM-dd") ?? "",
                    Theme = memberCard.ThemeSettings ?? "theme-1",
                    CardColor = memberCard.PointCard?.CardColor ?? "#007bff",
                    IconClass = memberCard.PointCard?.IconClass ?? "fas fa-star",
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

            // 獲取真實的蓋章記錄
            var stampRecords = await _loyaltyCardRepository.GetStampRecordsAsync(memberCardProgressId);

            var stamps = JsonConvert.DeserializeObject<List<int>>(memberCard.StampData ?? "[]") ?? new List<int>();
            var dates = GenerateStampDatesFromRecords(stamps, stampRecords);

            return new LoyaltyCardDto
            {
                Id = memberCard.Id,
                Name = memberCard.PointCard?.CardName ?? memberCard.CustomName ?? "未知集點卡",
                Progress = memberCard.CurrentProgress,
                Total = memberCard.PointCard?.RequiredPoints ?? stamps.Count,
                Expire = memberCard.ExpiryDate?.ToString("yyyy-MM-dd") ?? "",
                Theme = memberCard.ThemeSettings ?? "theme-1",
                CardColor = memberCard.PointCard?.CardColor ?? "#007bff",
                IconClass = memberCard.PointCard?.IconClass ?? "fas fa-star",
                Stamps = stamps,
                Dates = dates,
                IsCompleted = memberCard.IsCompleted,
                RewardDescription = memberCard.PointCard?.RewardDescription ?? ""
            };
        }

        public async Task<LoyaltyCardDto> CreateMemberCardByIdAsync(int memberId, int pointCardId, string theme = "theme-1")
        {
            // 取得 PointCard 資訊來計算到期日
            var pointCard = await _loyaltyCardRepository.GetPointCardByIdAsync(pointCardId);
            DateTime? expiryDate = null;
            if (pointCard?.ExpiryDays.HasValue == true)
            {
                expiryDate = DateTime.Now.AddDays(pointCard.ExpiryDays.Value);
            }

            // 直接使用指定的 PointCard 建立集點卡
            var memberCard = await _loyaltyCardRepository.CreateMemberCardAsync(
                memberId, pointCardId, expiryDate, null, theme); // CustomName 設為 null，使用 PointCard 名稱

            var stamps = JsonConvert.DeserializeObject<List<int>>(memberCard.StampData ?? "[]") ?? new List<int>();
            // 新建立的集點卡沒有蓋章記錄，所以日期都是空的
            var dates = GenerateStampDatesFromRecords(stamps, new List<LoyaltyCardStamp>());

            return new LoyaltyCardDto
            {
                Id = memberCard.Id,
                Name = memberCard.PointCard?.CardName ?? "未知集點卡", // 使用 PointCard 的官方名稱
                Progress = 0,
                Total = memberCard.PointCard?.RequiredPoints ?? stamps.Count,
                Expire = memberCard.ExpiryDate?.ToString("yyyy-MM-dd") ?? "",
                Theme = theme,
                CardColor = memberCard.PointCard?.CardColor ?? "#007bff",
                IconClass = memberCard.PointCard?.IconClass ?? "fas fa-star",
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
            // 新建立的集點卡沒有蓋章記錄，所以日期都是空的
            var dates = GenerateStampDatesFromRecords(stamps, new List<LoyaltyCardStamp>());

            return new LoyaltyCardDto
            {
                Id = memberCard.Id,
                Name = request.CardName, // 優先使用用戶輸入的名稱
                Progress = 0,
                Total = request.RequiredStamps,
                Expire = expiryDate?.ToString("yyyy-MM-dd") ?? "",
                Theme = request.Theme,
                CardColor = memberCard.PointCard?.CardColor ?? "#007bff",
                IconClass = memberCard.PointCard?.IconClass ?? "fas fa-star",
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

        public async Task<bool> ResetCardProgressAsync(ResetCardProgressRequest request)
        {
            try
            {
                // 取得會員卡片資訊
                var memberCard = await _loyaltyCardRepository.GetMemberCardAsync(request.MemberCardProgressId);
                if (memberCard == null)
                {
                    return false;
                }

                // 驗證新進度合理性
                if (request.NewProgress < 0 || request.NewProgress >= memberCard.CurrentProgress)
                {
                    return false; // 新進度必須小於目前進度且不能為負數
                }

                // 重設集點卡進度
                return await _loyaltyCardRepository.ResetCardProgressAsync(
                    request.MemberCardProgressId,
                    request.NewProgress,
                    request.OperatorName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ResetCardProgressAsync Service 錯誤: {ex.Message}");
                return false;
            }
        }

        public async Task<List<PointCard>> GetAvailableCardTypesAsync()
        {
            return await _loyaltyCardRepository.GetAvailableCardTypesAsync();
        }

        // ================== 集點卡類型管理相關方法 ==================

        public async Task<ApiResponseDto<PaginatedResponse<PointCardDto>>> GetPointCardsAsync(PointCardSearchDto searchDto)
        {
            try
            {
                var result = await _loyaltyCardRepository.GetPointCardsAsync(searchDto);
                var pointCardDtos = new List<PointCardDto>();

                foreach (var pointCard in result.Items)
                {
                    var dto = MapToPointCardDto(pointCard);
                    // 加入使用統計
                    dto.MembersInUse = await _loyaltyCardRepository.GetPointCardUsageCountAsync(pointCard.Id);
                    dto.CompletedCards = await _loyaltyCardRepository.GetPointCardCompletionCountAsync(pointCard.Id);
                    pointCardDtos.Add(dto);
                }

                var response = new PaginatedResponse<PointCardDto>
                {
                    Items = pointCardDtos,
                    TotalCount = result.TotalCount,
                    PageIndex = result.PageIndex,
                    PageSize = result.PageSize
                };

                return ApiResponseDto<PaginatedResponse<PointCardDto>>.SuccessResult(response);
            }
            catch (Exception ex)
            {
                return ApiResponseDto<PaginatedResponse<PointCardDto>>.ErrorResult($"查詢集點卡類型時發生錯誤: {ex.Message}", "INTERNAL_ERROR");
            }
        }

        public async Task<ApiResponseDto<PointCardDto>> GetPointCardByIdAsync(int id)
        {
            try
            {
                var pointCard = await _loyaltyCardRepository.GetPointCardByIdAsync(id);
                if (pointCard == null)
                {
                    return ApiResponseDto<PointCardDto>.ErrorResult("找不到該集點卡類型", "NOT_FOUND");
                }

                var dto = MapToPointCardDto(pointCard);
                dto.MembersInUse = await _loyaltyCardRepository.GetPointCardUsageCountAsync(id);
                dto.CompletedCards = await _loyaltyCardRepository.GetPointCardCompletionCountAsync(id);

                return ApiResponseDto<PointCardDto>.SuccessResult(dto);
            }
            catch (Exception ex)
            {
                return ApiResponseDto<PointCardDto>.ErrorResult($"查詢集點卡類型時發生錯誤: {ex.Message}", "INTERNAL_ERROR");
            }
        }

        public async Task<ApiResponseDto<PointCardDto>> CreatePointCardAsync(CreatePointCardDto createDto, string operatorName = "系統")
        {
            try
            {
                // 檢查卡片名稱是否重複
                var searchDto = new PointCardSearchDto { Keyword = createDto.CardName, PageSize = 1 };
                var existingCards = await _loyaltyCardRepository.GetPointCardsAsync(searchDto);
                if (existingCards.Items.Any(x => x.CardName.Equals(createDto.CardName, StringComparison.OrdinalIgnoreCase)))
                {
                    return ApiResponseDto<PointCardDto>.ErrorResult("集點卡名稱已存在", "DUPLICATE_NAME");
                }

                var pointCard = new PointCard
                {
                    CardName = createDto.CardName,
                    RequiredPoints = createDto.RequiredPoints,
                    RewardDescription = createDto.RewardDescription,
                    ExpiryDays = createDto.ExpiryDays,
                    CardColor = createDto.CardColor,
                    IconClass = createDto.IconClass,
                    SortOrder = createDto.SortOrder,
                    Terms = createDto.Terms,
                    IsActive = createDto.IsActive,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    CreatedBy = operatorName,
                    UpdatedBy = operatorName
                };

                var newId = await _loyaltyCardRepository.CreatePointCardAsync(pointCard);
                pointCard.Id = newId;

                var dto = MapToPointCardDto(pointCard);
                return ApiResponseDto<PointCardDto>.SuccessResult(dto, "集點卡類型建立成功");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<PointCardDto>.ErrorResult($"建立集點卡類型時發生錯誤: {ex.Message}", "INTERNAL_ERROR");
            }
        }

        public async Task<ApiResponseDto<PointCardDto>> UpdatePointCardAsync(int id, UpdatePointCardDto updateDto, string operatorName = "系統")
        {
            try
            {
                var existingCard = await _loyaltyCardRepository.GetPointCardByIdAsync(id);
                if (existingCard == null)
                {
                    return ApiResponseDto<PointCardDto>.ErrorResult("找不到該集點卡類型", "NOT_FOUND");
                }

                // 檢查名稱是否與其他卡片重複
                var searchDto = new PointCardSearchDto { Keyword = updateDto.CardName, PageSize = 100 };
                var existingCards = await _loyaltyCardRepository.GetPointCardsAsync(searchDto);
                if (existingCards.Items.Any(x => x.Id != id && x.CardName.Equals(updateDto.CardName, StringComparison.OrdinalIgnoreCase)))
                {
                    return ApiResponseDto<PointCardDto>.ErrorResult("集點卡名稱已存在", "DUPLICATE_NAME");
                }

                // 更新實體
                existingCard.CardName = updateDto.CardName;
                existingCard.RequiredPoints = updateDto.RequiredPoints;
                existingCard.RewardDescription = updateDto.RewardDescription;
                existingCard.ExpiryDays = updateDto.ExpiryDays;
                existingCard.CardColor = updateDto.CardColor;
                existingCard.IconClass = updateDto.IconClass;
                existingCard.SortOrder = updateDto.SortOrder;
                existingCard.Terms = updateDto.Terms;
                existingCard.IsActive = updateDto.IsActive;
                existingCard.UpdatedAt = DateTime.Now;
                existingCard.UpdatedBy = operatorName;

                var success = await _loyaltyCardRepository.UpdatePointCardAsync(existingCard);
                if (!success)
                {
                    return ApiResponseDto<PointCardDto>.ErrorResult("更新集點卡類型失敗", "UPDATE_FAILED");
                }

                var dto = MapToPointCardDto(existingCard);
                return ApiResponseDto<PointCardDto>.SuccessResult(dto, "集點卡類型更新成功");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<PointCardDto>.ErrorResult($"更新集點卡類型時發生錯誤: {ex.Message}", "INTERNAL_ERROR");
            }
        }

        public async Task<ApiResponseDto<bool>> DeletePointCardAsync(int id)
        {
            try
            {
                var existingCard = await _loyaltyCardRepository.GetPointCardByIdAsync(id);
                if (existingCard == null)
                {
                    return ApiResponseDto<bool>.ErrorResult("找不到該集點卡類型", "NOT_FOUND");
                }

                // 檢查是否有會員正在使用
                var inUse = await _loyaltyCardRepository.CheckPointCardInUseAsync(id);
                if (inUse)
                {
                    return ApiResponseDto<bool>.ErrorResult("該集點卡類型正在被使用中，無法刪除", "IN_USE");
                }

                var success = await _loyaltyCardRepository.DeletePointCardAsync(id);
                return ApiResponseDto<bool>.SuccessResult(success, "集點卡類型刪除成功");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<bool>.ErrorResult($"刪除集點卡類型時發生錯誤: {ex.Message}", "INTERNAL_ERROR");
            }
        }

        private static PointCardDto MapToPointCardDto(PointCard pointCard)
        {
            return new PointCardDto
            {
                Id = pointCard.Id,
                CardName = pointCard.CardName,
                RequiredPoints = pointCard.RequiredPoints,
                RewardDescription = pointCard.RewardDescription,
                ExpiryDays = pointCard.ExpiryDays,
                IsActive = pointCard.IsActive,
                CardColor = pointCard.CardColor,
                IconClass = pointCard.IconClass,
                SortOrder = pointCard.SortOrder,
                Terms = pointCard.Terms,
                CreatedAt = pointCard.CreatedAt,
                UpdatedAt = pointCard.UpdatedAt,
                CreatedBy = pointCard.CreatedBy,
                UpdatedBy = pointCard.UpdatedBy
            };
        }

        private List<string> GenerateStampDatesFromRecords(List<int> stamps, List<LoyaltyCardStamp>? stampRecords)
        {
            var dates = new List<string>();

            for (int i = 0; i < stamps.Count; i++)
            {
                if (stamps[i] == 1)
                {
                    // 從真實的蓋章記錄中查找對應的日期
                    var stampRecord = stampRecords?.FirstOrDefault(sr => sr.StampIndex == i);
                    if (stampRecord != null)
                    {
                        dates.Add(stampRecord.StampedAt.ToString("MM/dd HH:mm"));
                    }
                    else
                    {
                        // 如果找不到記錄，顯示空字串（這種情況不應該發生）
                        dates.Add("");
                    }
                }
                else
                {
                    dates.Add("");
                }
            }

            return dates;
        }

        // 統計相關方法實作
        public async Task<int> GetCompletedCardsCountAsync()
        {
            return await _loyaltyCardRepository.GetTotalCompletedCardsAsync();
        }

        public async Task<int> GetCompletedCardsCountAsync(DateTime startDate, DateTime endDate)
        {
            return await _loyaltyCardRepository.GetCompletedCardsCountAsync(startDate, endDate);
        }
    }
}