using Reward.Models.DTOs;

namespace Reward.Services.Interfaces
{
    public interface IMemberService
    {
        Task<ApiResponseDto<MemberDto>> GetMemberByIdentifierAsync(string identifier);
        Task<ApiResponseDto<List<MemberDto>>> SearchMembersAsync(string keyword);
        Task<ApiResponseDto<PaginatedResponse<MemberDto>>> GetMembersAsync(MemberSearchDto searchDto);
        Task<ApiResponseDto<MemberDto>> CreateMemberAsync(CreateMemberDto createDto);
        Task<ApiResponseDto<MemberDto>> UpdateMemberAsync(int id, UpdateMemberDto updateDto);
        Task<ApiResponseDto<bool>> DeleteMemberAsync(int id);
        Task<ApiResponseDto<MemberDto>> AddPointsAsync(PointOperationDto operationDto);
        Task<ApiResponseDto<MemberDto>> DeductPointsAsync(PointOperationDto operationDto);
        Task<ApiResponseDto<PaginatedResponse<PointTransactionDto>>> GetMemberPointHistoryAsync(PointTransactionSearchDto searchDto);
        Task<MemberStatsDto> GetMemberStatsAsync();
        Task<int> GetMonthlyActiveMembers(DateTime startDate, DateTime endDate);
        Task<int> GetMonthlyNewMembers(DateTime startDate, DateTime endDate);
    }
}