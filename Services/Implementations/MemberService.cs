using AutoMapper;
using Microsoft.Data.SqlClient;
using Reward.Models.Entities;
using Reward.Models.DTOs;
using Reward.Repositories.Interfaces;
using Reward.Services.Interfaces;

namespace Reward.Services.Implementations
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IPointTransactionRepository _transactionRepository;
        private readonly IMapper _mapper;

        public MemberService(
            IMemberRepository memberRepository,
            IPointTransactionRepository transactionRepository,
            IMapper mapper)
        {
            _memberRepository = memberRepository;
            _transactionRepository = transactionRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponseDto<MemberDto>> GetMemberByIdentifierAsync(string identifier)
        {
            try
            {
                var member = await _memberRepository.GetByIdentifierAsync(identifier);
                if (member == null)
                {
                    return ApiResponseDto<MemberDto>.ErrorResult("找不到該會員", "MEMBER_NOT_FOUND");
                }

                var memberDto = _mapper.Map<MemberDto>(member);
                return ApiResponseDto<MemberDto>.SuccessResult(memberDto);
            }
            catch (Exception ex)
            {
                return ApiResponseDto<MemberDto>.ErrorResult($"查詢會員時發生錯誤: {ex.Message}", "INTERNAL_ERROR");
            }
        }

        public async Task<ApiResponseDto<List<MemberDto>>> SearchMembersAsync(string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    return ApiResponseDto<List<MemberDto>>.ErrorResult("搜尋關鍵字不能為空", "INVALID_KEYWORD");
                }

                // 智慧搜尋驗證：根據輸入類型採用不同策略
                var validationResult = ValidateSearchKeyword(keyword);
                if (!validationResult.IsValid)
                {
                    return ApiResponseDto<List<MemberDto>>.ErrorResult(validationResult.ErrorMessage, "INVALID_KEYWORD");
                }

                var members = await _memberRepository.SearchMembersAsync(keyword);
                var memberDtos = _mapper.Map<List<MemberDto>>(members);

                return ApiResponseDto<List<MemberDto>>.SuccessResult(memberDtos, $"找到 {members.Count} 位會員");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<List<MemberDto>>.ErrorResult($"搜尋會員時發生錯誤: {ex.Message}", "INTERNAL_ERROR");
            }
        }

        private (bool IsValid, string ErrorMessage) ValidateSearchKeyword(string keyword)
        {
            var trimmedKeyword = keyword.Trim();

            // 會員代碼格式：允許任何長度
            if (trimmedKeyword.StartsWith("A", StringComparison.OrdinalIgnoreCase))
            {
                return (true, string.Empty);
            }

            // 純數字（電話號碼）：要求至少3位數
            if (IsAllDigits(trimmedKeyword))
            {
                if (trimmedKeyword.Length < 3)
                {
                    return (false, "電話號碼搜尋請輸入至少3位數字");
                }
                return (true, string.Empty);
            }

            // 包含中文字元（姓名）：允許1個字元起搜尋
            if (ContainsChinese(trimmedKeyword))
            {
                return (true, string.Empty);
            }

            // 英文字母或混合：要求至少2個字元
            if (trimmedKeyword.Length < 2)
            {
                return (false, "請輸入至少2個字元進行搜尋");
            }

            return (true, string.Empty);
        }

        private bool IsAllDigits(string input)
        {
            return !string.IsNullOrEmpty(input) && input.All(char.IsDigit);
        }

        private bool ContainsChinese(string input)
        {
            return !string.IsNullOrEmpty(input) && input.Any(c => c >= 0x4e00 && c <= 0x9fff);
        }

        public async Task<ApiResponseDto<PaginatedResponse<MemberDto>>> GetMembersAsync(MemberSearchDto searchDto)
        {
            try
            {
                var result = await _memberRepository.GetMembersAsync(searchDto);
                var memberDtos = _mapper.Map<List<MemberDto>>(result.Items);
                
                var response = new PaginatedResponse<MemberDto>
                {
                    Items = memberDtos,
                    TotalCount = result.TotalCount,
                    PageIndex = result.PageIndex,
                    PageSize = result.PageSize
                };

                return ApiResponseDto<PaginatedResponse<MemberDto>>.SuccessResult(response);
            }
            catch (Exception ex)
            {
                return ApiResponseDto<PaginatedResponse<MemberDto>>.ErrorResult($"查詢會員列表時發生錯誤: {ex.Message}", "INTERNAL_ERROR");
            }
        }

        public async Task<ApiResponseDto<MemberDto>> CreateMemberAsync(CreateMemberDto createDto)
        {
            try
            {
                // 檢查電話是否已存在
                var existingMember = await _memberRepository.GetByPhoneAsync(createDto.Phone);
                if (existingMember != null)
                {
                    return ApiResponseDto<MemberDto>.ErrorResult("該電話號碼已被註冊", "PHONE_EXISTS");
                }

                // 生成會員代碼
                var memberCode = await _memberRepository.GenerateNextMemberCodeAsync();

                var member = new Member
                {
                    MemberCode = memberCode,
                    Name = createDto.Name,
                    Phone = createDto.Phone,
                    Email = createDto.Email,
                    CurrentPoints = createDto.InitialPoints,
                    TotalEarnedPoints = createDto.InitialPoints,
                    Status = 1,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                var memberId = await _memberRepository.CreateAsync(member);
                member.Id = memberId;

                // 如果有初始點數，記錄交易
                if (createDto.InitialPoints > 0)
                {
                    var transaction = new PointTransaction
                    {
                        MemberId = memberId,
                        TransactionType = (int)TransactionType.AddPoints,
                        Points = createDto.InitialPoints,
                        Description = "新會員註冊獎勵",
                        OperatorName = "系統",
                        CreatedAt = DateTime.Now
                    };
                    await _transactionRepository.CreateAsync(transaction);
                }

                var memberDto = _mapper.Map<MemberDto>(member);
                return ApiResponseDto<MemberDto>.SuccessResult(memberDto, "會員建立成功");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<MemberDto>.ErrorResult($"建立會員時發生錯誤: {ex.Message}", "INTERNAL_ERROR");
            }
        }

        public async Task<ApiResponseDto<MemberDto>> UpdateMemberAsync(int id, UpdateMemberDto updateDto)
        {
            try
            {
                var member = await _memberRepository.GetByIdAsync(id);
                if (member == null)
                {
                    return ApiResponseDto<MemberDto>.ErrorResult("找不到該會員", "MEMBER_NOT_FOUND");
                }

                member.Name = updateDto.Name;
                member.Email = updateDto.Email;
                member.Status = updateDto.Status;
                member.UpdatedAt = DateTime.Now;

                var success = await _memberRepository.UpdateAsync(member);
                if (!success)
                {
                    return ApiResponseDto<MemberDto>.ErrorResult("更新會員失敗", "UPDATE_FAILED");
                }

                var memberDto = _mapper.Map<MemberDto>(member);
                return ApiResponseDto<MemberDto>.SuccessResult(memberDto, "會員更新成功");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<MemberDto>.ErrorResult($"更新會員時發生錯誤: {ex.Message}", "INTERNAL_ERROR");
            }
        }

        public async Task<ApiResponseDto<bool>> DeleteMemberAsync(int id)
        {
            try
            {
                var member = await _memberRepository.GetByIdAsync(id);
                if (member == null)
                {
                    return ApiResponseDto<bool>.ErrorResult("找不到該會員", "MEMBER_NOT_FOUND");
                }

                var success = await _memberRepository.DeleteAsync(id);
                return ApiResponseDto<bool>.SuccessResult(success, "會員刪除成功");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<bool>.ErrorResult($"刪除會員時發生錯誤: {ex.Message}", "INTERNAL_ERROR");
            }
        }

        public async Task<ApiResponseDto<MemberDto>> AddPointsAsync(PointOperationDto operationDto)
        {
            try
            {
                var member = await _memberRepository.GetByIdentifierAsync(operationDto.MemberIdentifier);
                if (member == null)
                {
                    return ApiResponseDto<MemberDto>.ErrorResult("找不到該會員", "MEMBER_NOT_FOUND");
                }

                if (operationDto.Points <= 0)
                {
                    return ApiResponseDto<MemberDto>.ErrorResult("點數必須大於0", "INVALID_POINTS");
                }

                // 更新點數
                member.CurrentPoints += operationDto.Points;
                member.TotalEarnedPoints += operationDto.Points;

                var updateSuccess = await _memberRepository.UpdatePointsAsync(
                    member.Id, member.CurrentPoints, member.TotalEarnedPoints);

                if (!updateSuccess)
                {
                    return ApiResponseDto<MemberDto>.ErrorResult("更新點數失敗", "UPDATE_FAILED");
                }

                // 記錄交易
                var transaction = new PointTransaction
                {
                    MemberId = member.Id,
                    TransactionType = (int)TransactionType.AddPoints,
                    Points = operationDto.Points,
                    Description = operationDto.Description ?? "手動加點",
                    OperatorName = operationDto.OperatorName ?? "系統",
                    CreatedAt = DateTime.Now
                };

                await _transactionRepository.CreateAsync(transaction);

                var memberDto = _mapper.Map<MemberDto>(member);
                return ApiResponseDto<MemberDto>.SuccessResult(memberDto, $"成功加點 {operationDto.Points} 點");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<MemberDto>.ErrorResult($"加點時發生錯誤: {ex.Message}", "INTERNAL_ERROR");
            }
        }

        public async Task<ApiResponseDto<MemberDto>> DeductPointsAsync(PointOperationDto operationDto)
        {
            try
            {
                var member = await _memberRepository.GetByIdentifierAsync(operationDto.MemberIdentifier);
                if (member == null)
                {
                    return ApiResponseDto<MemberDto>.ErrorResult("找不到該會員", "MEMBER_NOT_FOUND");
                }

                if (operationDto.Points <= 0)
                {
                    return ApiResponseDto<MemberDto>.ErrorResult("點數必須大於0", "INVALID_POINTS");
                }

                if (member.CurrentPoints < operationDto.Points)
                {
                    return ApiResponseDto<MemberDto>.ErrorResult("點數不足", "INSUFFICIENT_POINTS");
                }

                // 更新點數
                member.CurrentPoints -= operationDto.Points;

                var updateSuccess = await _memberRepository.UpdatePointsAsync(
                    member.Id, member.CurrentPoints, member.TotalEarnedPoints);

                if (!updateSuccess)
                {
                    return ApiResponseDto<MemberDto>.ErrorResult("更新點數失敗", "UPDATE_FAILED");
                }

                // 記錄交易
                var transaction = new PointTransaction
                {
                    MemberId = member.Id,
                    TransactionType = (int)TransactionType.DeductPoints,
                    Points = operationDto.Points,
                    Description = operationDto.Description ?? "手動扣點",
                    OperatorName = operationDto.OperatorName ?? "系統",
                    CreatedAt = DateTime.Now
                };

                await _transactionRepository.CreateAsync(transaction);

                var memberDto = _mapper.Map<MemberDto>(member);
                return ApiResponseDto<MemberDto>.SuccessResult(memberDto, $"成功扣點 {operationDto.Points} 點");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<MemberDto>.ErrorResult($"扣點時發生錯誤: {ex.Message}", "INTERNAL_ERROR");
            }
        }

        public async Task<ApiResponseDto<PaginatedResponse<PointTransactionDto>>> GetMemberPointHistoryAsync(PointTransactionSearchDto searchDto)
        {
            try
            {
                var result = await _transactionRepository.GetMemberTransactionsAsync(searchDto.MemberId, searchDto.PageIndex, searchDto.PageSize);
                var transactionDtos = _mapper.Map<List<PointTransactionDto>>(result.Items);

                var paginatedResult = new PaginatedResponse<PointTransactionDto>
                {
                    Items = transactionDtos,
                    TotalCount = result.TotalCount,
                    PageIndex = result.PageIndex,
                    PageSize = result.PageSize
                };

                return ApiResponseDto<PaginatedResponse<PointTransactionDto>>.SuccessResult(paginatedResult);
            }
            catch (Exception ex)
            {
                return ApiResponseDto<PaginatedResponse<PointTransactionDto>>.ErrorResult($"查詢歷史記錄時發生錯誤: {ex.Message}", "INTERNAL_ERROR");
            }
        }

        // 統計相關方法實作
        public async Task<MemberStatsDto> GetMemberStatsAsync()
        {
            try
            {
                var totalMembers = await _memberRepository.GetTotalMembersCountAsync();
                var totalPoints = await _memberRepository.GetTotalPointsAsync();
                var averagePoints = await _memberRepository.GetAveragePointsPerMemberAsync();

                // 計算本月範圍
                var now = DateTime.Now;
                var monthStart = new DateTime(now.Year, now.Month, 1);
                var monthEnd = monthStart.AddMonths(1);

                var activeMembers = await _memberRepository.GetActiveMembers(monthStart, monthEnd);
                var newMembers = await _memberRepository.GetNewMembersCount(monthStart, monthEnd);

                return new MemberStatsDto
                {
                    TotalMembers = totalMembers,
                    TotalPoints = totalPoints,
                    AveragePointsPerMember = averagePoints,
                    ActiveMembers = activeMembers,
                    NewMembers = newMembers,
                    CompletedCards = 0 // 這個會在 LoyaltyCardService 中計算
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"取得會員統計時發生錯誤: {ex.Message}");
            }
        }

        public async Task<int> GetMonthlyActiveMembers(DateTime startDate, DateTime endDate)
        {
            return await _memberRepository.GetActiveMembers(startDate, endDate);
        }

        public async Task<int> GetMonthlyNewMembers(DateTime startDate, DateTime endDate)
        {
            return await _memberRepository.GetNewMembersCount(startDate, endDate);
        }
    }
}