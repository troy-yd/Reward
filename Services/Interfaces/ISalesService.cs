using Reward.Models.DTOs;
using Reward.Models.Entities;

namespace Reward.Services.Interfaces
{
    public interface ISalesService
    {
        Task<CheckoutResponseDto> ProcessCheckoutAsync(CheckoutRequestDto request);
        Task<Sale?> GetSaleByIdAsync(Guid id);
        Task<IEnumerable<Sale>> GetSalesByMemberIdAsync(Guid memberId);
        Task<IEnumerable<Sale>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<decimal> GetTotalSalesAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<int> GetSalesCountAsync(DateTime? startDate = null, DateTime? endDate = null);
    }
}