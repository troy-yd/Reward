using Reward.Models.DTOs;
using Reward.Models.Entities;

namespace Reward.Repositories.Interfaces
{
    public interface ISalesRepository
    {
        Task<Guid> CreateSaleAsync(Sale sale);
        Task<Sale?> GetSaleByIdAsync(Guid id);
        Task<IEnumerable<Sale>> GetSalesByMemberIdAsync(Guid memberId);
        Task<IEnumerable<Sale>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<decimal> GetTotalSalesAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<int> GetSalesCountAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<IEnumerable<SaleItem>> GetSaleItemsBySaleIdAsync(Guid saleId);
    }
}