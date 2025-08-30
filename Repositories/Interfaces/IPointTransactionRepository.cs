using Reward.Models.Entities;
using Reward.Models.DTOs;

namespace Reward.Repositories.Interfaces
{
    public interface IPointTransactionRepository
    {
        Task<int> CreateAsync(PointTransaction transaction);
        Task<List<PointTransaction>> GetByMemberIdAsync(int memberId, int limit = 10);
        Task<PaginatedResponse<PointTransactionDto>> GetTransactionsAsync(
            int? memberId = null, 
            DateTime? startDate = null, 
            DateTime? endDate = null,
            int pageIndex = 1, 
            int pageSize = 10);
        Task<List<PointTransactionDto>> GetRecentTransactionsAsync(int limit = 20);
        Task<PaginatedResponse<PointTransaction>> GetMemberTransactionsAsync(int memberId, int pageIndex = 1, int pageSize = 20);
    }
}