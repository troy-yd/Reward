using Reward.Models.DTOs;
using Reward.Models.Entities;
using Reward.Repositories.Interfaces;
using Reward.Services.Interfaces;
using Newtonsoft.Json;

namespace Reward.Services.Implementations
{
    public class VoucherService : IVoucherService
    {
        private readonly IVoucherRepository _voucherRepository;
        private readonly IMemberRepository _memberRepository;

        public VoucherService(IVoucherRepository voucherRepository, IMemberRepository memberRepository)
        {
            _voucherRepository = voucherRepository;
            _memberRepository = memberRepository;
        }

        // ==================== 抵用券範本管理 ====================

        public async Task<ApiResponseDto<PaginatedResponse<VoucherTemplateDto>>> GetVoucherTemplatesAsync(VoucherTemplateSearchDto searchDto)
        {
            try
            {
                var result = await _voucherRepository.GetVoucherTemplatesAsync(searchDto);
                var dtos = new List<VoucherTemplateDto>();

                foreach (var template in result.Items)
                {
                    var dto = MapToVoucherTemplateDto(template);
                    dto.IssuedCount = await _voucherRepository.GetVoucherIssuedCountAsync(template.Id);
                    dto.UsedCount = await _voucherRepository.GetVoucherUsedCountAsync(template.Id);
                    dtos.Add(dto);
                }

                var response = new PaginatedResponse<VoucherTemplateDto>
                {
                    Items = dtos,
                    TotalCount = result.TotalCount,
                    PageIndex = result.PageIndex,
                    PageSize = result.PageSize
                };

                return ApiResponseDto<PaginatedResponse<VoucherTemplateDto>>.SuccessResult(response);
            }
            catch (Exception ex)
            {
                return ApiResponseDto<PaginatedResponse<VoucherTemplateDto>>.ErrorResult($"查詢抵用券範本時發生錯誤: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<VoucherTemplateDto>> GetVoucherTemplateByIdAsync(int id)
        {
            try
            {
                var template = await _voucherRepository.GetVoucherTemplateByIdAsync(id);
                if (template == null)
                {
                    return ApiResponseDto<VoucherTemplateDto>.ErrorResult("找不到該抵用券範本");
                }

                var dto = MapToVoucherTemplateDto(template);
                dto.IssuedCount = await _voucherRepository.GetVoucherIssuedCountAsync(id);
                dto.UsedCount = await _voucherRepository.GetVoucherUsedCountAsync(id);

                return ApiResponseDto<VoucherTemplateDto>.SuccessResult(dto);
            }
            catch (Exception ex)
            {
                return ApiResponseDto<VoucherTemplateDto>.ErrorResult($"查詢抵用券範本時發生錯誤: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<VoucherTemplateDto>> CreateVoucherTemplateAsync(CreateVoucherTemplateDto dto, string operatorName)
        {
            try
            {
                // 檢查券代碼是否重複
                var existing = await _voucherRepository.GetVoucherTemplateByCodeAsync(dto.VoucherCode);
                if (existing != null)
                {
                    return ApiResponseDto<VoucherTemplateDto>.ErrorResult("券代碼已存在");
                }

                var template = new VoucherTemplate
                {
                    VoucherCode = dto.VoucherCode,
                    VoucherName = dto.VoucherName,
                    VoucherType = (VoucherType)dto.VoucherType,
                    DiscountValue = dto.DiscountValue,
                    MinimumSpend = dto.MinimumSpend,
                    MaxDiscountAmount = dto.MaxDiscountAmount,
                    ApplicableCategories = dto.ApplicableCategories,
                    ApplicableProductIds = dto.ApplicableProductIds,
                    PointsCost = dto.PointsCost,
                    ValidityDays = dto.ValidityDays,
                    IsActive = true,
                    CanCombine = dto.CanCombine,
                    UsageLimit = dto.UsageLimit,
                    Description = dto.Description,
                    Terms = dto.Terms,
                    IconEmoji = dto.IconEmoji,
                    SortOrder = dto.SortOrder,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    CreatedBy = operatorName,
                    UpdatedBy = operatorName
                };

                var newId = await _voucherRepository.CreateVoucherTemplateAsync(template);
                template.Id = newId;

                return ApiResponseDto<VoucherTemplateDto>.SuccessResult(MapToVoucherTemplateDto(template), "抵用券範本建立成功");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<VoucherTemplateDto>.ErrorResult($"建立抵用券範本時發生錯誤: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<VoucherTemplateDto>> UpdateVoucherTemplateAsync(int id, UpdateVoucherTemplateDto dto, string operatorName)
        {
            try
            {
                var existing = await _voucherRepository.GetVoucherTemplateByIdAsync(id);
                if (existing == null)
                {
                    return ApiResponseDto<VoucherTemplateDto>.ErrorResult("找不到該抵用券範本");
                }

                // 檢查券代碼是否與其他範本重複
                var duplicateCheck = await _voucherRepository.GetVoucherTemplateByCodeAsync(dto.VoucherCode);
                if (duplicateCheck != null && duplicateCheck.Id != id)
                {
                    return ApiResponseDto<VoucherTemplateDto>.ErrorResult("券代碼已被其他範本使用");
                }

                existing.VoucherCode = dto.VoucherCode;
                existing.VoucherName = dto.VoucherName;
                existing.VoucherType = (VoucherType)dto.VoucherType;
                existing.DiscountValue = dto.DiscountValue;
                existing.MinimumSpend = dto.MinimumSpend;
                existing.MaxDiscountAmount = dto.MaxDiscountAmount;
                existing.ApplicableCategories = dto.ApplicableCategories;
                existing.ApplicableProductIds = dto.ApplicableProductIds;
                existing.PointsCost = dto.PointsCost;
                existing.ValidityDays = dto.ValidityDays;
                existing.IsActive = dto.IsActive;
                existing.CanCombine = dto.CanCombine;
                existing.UsageLimit = dto.UsageLimit;
                existing.Description = dto.Description;
                existing.Terms = dto.Terms;
                existing.IconEmoji = dto.IconEmoji;
                existing.SortOrder = dto.SortOrder;
                existing.UpdatedAt = DateTime.Now;
                existing.UpdatedBy = operatorName;

                var success = await _voucherRepository.UpdateVoucherTemplateAsync(existing);
                if (!success)
                {
                    return ApiResponseDto<VoucherTemplateDto>.ErrorResult("更新抵用券範本失敗");
                }

                return ApiResponseDto<VoucherTemplateDto>.SuccessResult(MapToVoucherTemplateDto(existing), "抵用券範本更新成功");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<VoucherTemplateDto>.ErrorResult($"更新抵用券範本時發生錯誤: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<bool>> DeleteVoucherTemplateAsync(int id)
        {
            try
            {
                var existing = await _voucherRepository.GetVoucherTemplateByIdAsync(id);
                if (existing == null)
                {
                    return ApiResponseDto<bool>.ErrorResult("找不到該抵用券範本");
                }

                var success = await _voucherRepository.DeleteVoucherTemplateAsync(id);
                return ApiResponseDto<bool>.SuccessResult(success, "抵用券範本刪除成功");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<bool>.ErrorResult($"刪除抵用券範本時發生錯誤: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<List<VoucherTemplateDto>>> GetActiveVoucherTemplatesAsync()
        {
            try
            {
                var templates = await _voucherRepository.GetActiveVoucherTemplatesAsync();
                var dtos = templates.Select(MapToVoucherTemplateDto).ToList();
                return ApiResponseDto<List<VoucherTemplateDto>>.SuccessResult(dtos);
            }
            catch (Exception ex)
            {
                return ApiResponseDto<List<VoucherTemplateDto>>.ErrorResult($"查詢啟用中抵用券時發生錯誤: {ex.Message}");
            }
        }

        // ==================== 會員抵用券操作 ====================

        public async Task<ApiResponseDto<List<MemberVoucherDto>>> GetMemberVouchersAsync(string memberIdentifier)
        {
            try
            {
                var member = await _memberRepository.GetByIdentifierAsync(memberIdentifier);
                if (member == null)
                {
                    return ApiResponseDto<List<MemberVoucherDto>>.ErrorResult("找不到該會員");
                }

                var vouchers = await _voucherRepository.GetMemberVouchersAsync(member.Id);
                var dtos = vouchers.Select(MapToMemberVoucherDto).ToList();

                return ApiResponseDto<List<MemberVoucherDto>>.SuccessResult(dtos);
            }
            catch (Exception ex)
            {
                return ApiResponseDto<List<MemberVoucherDto>>.ErrorResult($"查詢會員抵用券時發生錯誤: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<MemberVoucherDto>> ExchangeVoucherAsync(ExchangeVoucherRequest request)
        {
            try
            {
                var member = await _memberRepository.GetByIdentifierAsync(request.MemberIdentifier);
                if (member == null)
                {
                    return ApiResponseDto<MemberVoucherDto>.ErrorResult("找不到該會員");
                }

                var template = await _voucherRepository.GetVoucherTemplateByIdAsync(request.VoucherTemplateId);
                if (template == null)
                {
                    return ApiResponseDto<MemberVoucherDto>.ErrorResult("找不到該抵用券範本");
                }

                if (!template.IsActive)
                {
                    return ApiResponseDto<MemberVoucherDto>.ErrorResult("該抵用券已停用");
                }

                // 檢查點數是否足夠
                if (template.PointsCost.HasValue && template.PointsCost.Value > 0)
                {
                    if (member.CurrentPoints < template.PointsCost.Value)
                    {
                        return ApiResponseDto<MemberVoucherDto>.ErrorResult($"點數不足，需要 {template.PointsCost.Value} 點");
                    }

                    // 扣除點數
                    member.CurrentPoints -= template.PointsCost.Value;
                    await _memberRepository.UpdateAsync(member);

                    // 記錄點數異動
                    // TODO: 記錄點數交易
                }

                // 產生抵用券號碼
                var voucherNumber = GenerateVoucherNumber();

                // 計算到期日
                DateTime? expiryDate = null;
                if (template.ValidityDays.HasValue)
                {
                    expiryDate = DateTime.Now.AddDays(template.ValidityDays.Value);
                }

                var memberVoucher = new MemberVoucher
                {
                    MemberId = member.Id,
                    VoucherTemplateId = template.Id,
                    VoucherNumber = voucherNumber,
                    Status = VoucherStatus.Available,
                    IssuedBy = request.OperatorName,
                    IssueMethod = IssueMethod.PointsExchange,
                    IssueNotes = $"點數兌換 (扣除 {template.PointsCost} 點)",
                    ExpiryDate = expiryDate,
                    CreatedAt = DateTime.Now
                };

                var voucherId = await _voucherRepository.IssueMemberVoucherAsync(memberVoucher);
                memberVoucher.Id = voucherId;
                memberVoucher.VoucherTemplate = template;

                return ApiResponseDto<MemberVoucherDto>.SuccessResult(MapToMemberVoucherDto(memberVoucher), "抵用券兌換成功");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<MemberVoucherDto>.ErrorResult($"兌換抵用券時發生錯誤: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<MemberVoucherDto>> IssueVoucherAsync(IssueVoucherRequest request)
        {
            try
            {
                var member = await _memberRepository.GetByIdentifierAsync(request.MemberIdentifier);
                if (member == null)
                {
                    return ApiResponseDto<MemberVoucherDto>.ErrorResult("找不到該會員");
                }

                var template = await _voucherRepository.GetVoucherTemplateByIdAsync(request.VoucherTemplateId);
                if (template == null)
                {
                    return ApiResponseDto<MemberVoucherDto>.ErrorResult("找不到該抵用券範本");
                }

                // 產生抵用券號碼
                var voucherNumber = GenerateVoucherNumber();

                // 計算到期日
                DateTime? expiryDate = null;
                if (request.ValidityDays.HasValue)
                {
                    expiryDate = DateTime.Now.AddDays(request.ValidityDays.Value);
                }
                else if (template.ValidityDays.HasValue)
                {
                    expiryDate = DateTime.Now.AddDays(template.ValidityDays.Value);
                }

                var memberVoucher = new MemberVoucher
                {
                    MemberId = member.Id,
                    VoucherTemplateId = template.Id,
                    VoucherNumber = voucherNumber,
                    Status = VoucherStatus.Available,
                    IssuedBy = request.OperatorName,
                    IssueMethod = IssueMethod.ManualIssue,
                    IssueNotes = request.IssueNotes,
                    ExpiryDate = expiryDate,
                    CreatedAt = DateTime.Now
                };

                var voucherId = await _voucherRepository.IssueMemberVoucherAsync(memberVoucher);
                memberVoucher.Id = voucherId;
                memberVoucher.VoucherTemplate = template;

                return ApiResponseDto<MemberVoucherDto>.SuccessResult(MapToMemberVoucherDto(memberVoucher), "抵用券發放成功");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<MemberVoucherDto>.ErrorResult($"發放抵用券時發生錯誤: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<bool>> UseVoucherAsync(UseVoucherRequest request)
        {
            try
            {
                var voucher = await _voucherRepository.GetMemberVoucherByIdAsync(request.MemberVoucherId);
                if (voucher == null)
                {
                    return ApiResponseDto<bool>.ErrorResult("找不到該抵用券");
                }

                if (voucher.Status != VoucherStatus.Available)
                {
                    return ApiResponseDto<bool>.ErrorResult("該抵用券無法使用");
                }

                if (voucher.ExpiryDate.HasValue && voucher.ExpiryDate.Value < DateTime.Now)
                {
                    return ApiResponseDto<bool>.ErrorResult("該抵用券已過期");
                }

                var success = await _voucherRepository.UseVoucherAsync(
                    request.MemberVoucherId,
                    request.SaleId,
                    request.DiscountAmount,
                    request.UsageNotes,
                    request.OperatorName);

                if (!success)
                {
                    return ApiResponseDto<bool>.ErrorResult("使用抵用券失敗");
                }

                return ApiResponseDto<bool>.SuccessResult(true, "抵用券使用成功");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<bool>.ErrorResult($"使用抵用券時發生錯誤: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<bool>> VoidVoucherAsync(VoidVoucherRequest request)
        {
            try
            {
                var success = await _voucherRepository.VoidVoucherAsync(
                    request.MemberVoucherId,
                    request.Reason,
                    request.OperatorName);

                if (!success)
                {
                    return ApiResponseDto<bool>.ErrorResult("作廢抵用券失敗");
                }

                return ApiResponseDto<bool>.SuccessResult(true, "抵用券已作廢");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<bool>.ErrorResult($"作廢抵用券時發生錯誤: {ex.Message}");
            }
        }

        // ==================== 驗證與計算 ====================

        public async Task<ApiResponseDto<decimal>> CalculateVoucherDiscountAsync(int memberVoucherId, decimal orderAmount, List<string> productCategories)
        {
            try
            {
                var voucher = await _voucherRepository.GetMemberVoucherByIdAsync(memberVoucherId);
                if (voucher == null || voucher.VoucherTemplate == null)
                {
                    return ApiResponseDto<decimal>.ErrorResult("找不到該抵用券");
                }

                var template = voucher.VoucherTemplate;

                // 檢查最低消費限制
                if (template.MinimumSpend.HasValue && orderAmount < template.MinimumSpend.Value)
                {
                    return ApiResponseDto<decimal>.ErrorResult($"未達最低消費金額 {template.MinimumSpend.Value} 元");
                }

                // 檢查適用商品類別
                if (!string.IsNullOrEmpty(template.ApplicableCategories))
                {
                    var allowedCategories = JsonConvert.DeserializeObject<List<string>>(template.ApplicableCategories) ?? new List<string>();
                    if (!productCategories.Any(c => allowedCategories.Contains(c)))
                    {
                        return ApiResponseDto<decimal>.ErrorResult("購物車商品不符合此抵用券適用範圍");
                    }
                }

                decimal discount = 0;

                switch (template.VoucherType)
                {
                    case VoucherType.AmountOff:
                        discount = template.DiscountValue;
                        break;

                    case VoucherType.PercentageOff:
                        discount = orderAmount * (template.DiscountValue / 100);
                        // 檢查最大折抵金額
                        if (template.MaxDiscountAmount.HasValue)
                            discount = Math.Min(discount, template.MaxDiscountAmount.Value);
                        break;

                    case VoucherType.FreeProduct:
                        discount = template.DiscountValue;
                        break;
                }

                // 折扣不能超過訂單金額
                discount = Math.Min(discount, orderAmount);

                return ApiResponseDto<decimal>.SuccessResult(discount);
            }
            catch (Exception ex)
            {
                return ApiResponseDto<decimal>.ErrorResult($"計算折扣時發生錯誤: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<bool>> ValidateVoucherUsageAsync(int memberVoucherId, decimal orderAmount)
        {
            try
            {
                var voucher = await _voucherRepository.GetMemberVoucherByIdAsync(memberVoucherId);
                if (voucher == null || voucher.VoucherTemplate == null)
                {
                    return ApiResponseDto<bool>.ErrorResult("找不到該抵用券");
                }

                if (voucher.Status != VoucherStatus.Available)
                {
                    return ApiResponseDto<bool>.ErrorResult("該抵用券無法使用");
                }

                if (voucher.ExpiryDate.HasValue && voucher.ExpiryDate.Value < DateTime.Now)
                {
                    return ApiResponseDto<bool>.ErrorResult("該抵用券已過期");
                }

                var template = voucher.VoucherTemplate;
                if (template.MinimumSpend.HasValue && orderAmount < template.MinimumSpend.Value)
                {
                    return ApiResponseDto<bool>.ErrorResult($"未達最低消費金額 {template.MinimumSpend.Value} 元");
                }

                return ApiResponseDto<bool>.SuccessResult(true);
            }
            catch (Exception ex)
            {
                return ApiResponseDto<bool>.ErrorResult($"驗證抵用券時發生錯誤: {ex.Message}");
            }
        }

        // ==================== 輔助方法 ====================

        private VoucherTemplateDto MapToVoucherTemplateDto(VoucherTemplate template)
        {
            return new VoucherTemplateDto
            {
                Id = template.Id,
                VoucherCode = template.VoucherCode,
                VoucherName = template.VoucherName,
                VoucherType = (int)template.VoucherType,
                VoucherTypeText = GetVoucherTypeText(template.VoucherType),
                DiscountValue = template.DiscountValue,
                DiscountDisplay = GetDiscountDisplay(template),
                MinimumSpend = template.MinimumSpend,
                MaxDiscountAmount = template.MaxDiscountAmount,
                PointsCost = template.PointsCost,
                ValidityDays = template.ValidityDays,
                Description = template.Description,
                Terms = template.Terms,
                IconEmoji = template.IconEmoji,
                IsActive = template.IsActive,
                CanCombine = template.CanCombine,
                CreatedAt = template.CreatedAt,
                UpdatedAt = template.UpdatedAt
            };
        }

        private MemberVoucherDto MapToMemberVoucherDto(MemberVoucher voucher)
        {
            var template = voucher.VoucherTemplate;
            var isExpiringSoon = voucher.ExpiryDate.HasValue &&
                                voucher.ExpiryDate.Value <= DateTime.Now.AddDays(7) &&
                                voucher.ExpiryDate.Value > DateTime.Now;

            return new MemberVoucherDto
            {
                Id = voucher.Id,
                VoucherNumber = voucher.VoucherNumber,
                VoucherName = template?.VoucherName ?? "未知券種",
                VoucherCode = template?.VoucherCode ?? "",
                VoucherType = (int)(template?.VoucherType ?? VoucherType.AmountOff),
                DiscountValue = template?.DiscountValue ?? 0,
                DiscountDisplay = template != null ? GetDiscountDisplay(template) : "",
                MinimumSpend = template?.MinimumSpend,
                Status = (int)voucher.Status,
                StatusText = GetVoucherStatusText(voucher.Status),
                ExpiryDateText = voucher.ExpiryDate?.ToString("yyyy-MM-dd"),
                UsedAtText = voucher.UsedAt?.ToString("yyyy-MM-dd HH:mm"),
                IsExpiringSoon = isExpiringSoon,
                IconEmoji = template?.IconEmoji ?? "🎫",
                Terms = template?.Terms,
                CanCombine = template?.CanCombine ?? false,
                Template = template != null ? MapToVoucherTemplateDto(template) : null
            };
        }

        private string GetVoucherTypeText(VoucherType type)
        {
            return type switch
            {
                VoucherType.AmountOff => "金額券",
                VoucherType.PercentageOff => "折扣券",
                VoucherType.FreeProduct => "商品券",
                _ => "未知"
            };
        }

        private string GetDiscountDisplay(VoucherTemplate template)
        {
            return template.VoucherType switch
            {
                VoucherType.AmountOff => $"折 {template.DiscountValue:F0} 元",
                VoucherType.PercentageOff => $"{(100 - template.DiscountValue):F0} 折",
                VoucherType.FreeProduct => "免費兌換",
                _ => ""
            };
        }

        private string GetVoucherStatusText(VoucherStatus status)
        {
            return status switch
            {
                VoucherStatus.Available => "可使用",
                VoucherStatus.Used => "已使用",
                VoucherStatus.Expired => "已過期",
                VoucherStatus.Voided => "已作廢",
                _ => "未知"
            };
        }

        private string GenerateVoucherNumber()
        {
            // 格式: V + 年月日 + 6位隨機數字
            var datePart = DateTime.Now.ToString("yyyyMMdd");
            var randomPart = new Random().Next(100000, 999999).ToString();
            return $"V{datePart}{randomPart}";
        }
    }
}
