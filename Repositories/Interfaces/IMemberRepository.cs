using Reward.Models.Entities;
using Reward.Models.DTOs;

namespace Reward.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<Member?> GetByIdAsync(int id);
        Task<Member?> GetByPhoneAsync(string phone);
        Task<Member?> GetByMemberCodeAsync(string memberCode);
        Task<Member?> GetByIdentifierAsync(string identifier); // 電話或會員代碼
        Task<List<Member>> SearchMembersAsync(string keyword);
        Task<PaginatedResponse<Member>> GetMembersAsync(MemberSearchDto searchDto);
        Task<int> CreateAsync(Member member);
        Task<bool> UpdateAsync(Member member);
        Task<bool> DeleteAsync(int id);
        Task<string> GenerateNextMemberCodeAsync();
        Task<bool> UpdatePointsAsync(int memberId, int currentPoints, int totalEarnedPoints);

        // 統計查詢方法
        Task<int> GetTotalMembersCountAsync();
        Task<int> GetTotalPointsAsync();
        Task<decimal> GetAveragePointsPerMemberAsync();
        Task<int> GetActiveMembers(DateTime startDate, DateTime endDate);
        Task<int> GetNewMembersCount(DateTime startDate, DateTime endDate);
    }
}