using Reward.Models.Entities;
using Reward.Models.DTOs;

namespace Reward.Repositories.Interfaces
{
    public interface IVoucherRepository
    {
        // 抵用券範本管理
        Task<PaginatedResponse<VoucherTemplate>> GetVoucherTemplatesAsync(VoucherTemplateSearchDto searchDto);
        Task<VoucherTemplate?> GetVoucherTemplateByIdAsync(int id);
        Task<VoucherTemplate?> GetVoucherTemplateByCodeAsync(string voucherCode);
        Task<int> CreateVoucherTemplateAsync(VoucherTemplate template);
        Task<bool> UpdateVoucherTemplateAsync(VoucherTemplate template);
        Task<bool> DeleteVoucherTemplateAsync(int id);
        Task<List<VoucherTemplate>> GetActiveVoucherTemplatesAsync();

        // 會員抵用券管理
        Task<List<MemberVoucher>> GetMemberVouchersAsync(int memberId, int? status = null);
        Task<MemberVoucher?> GetMemberVoucherByIdAsync(int id);
        Task<MemberVoucher?> GetMemberVoucherByNumberAsync(string voucherNumber);
        Task<int> IssueMemberVoucherAsync(MemberVoucher voucher);
        Task<bool> UseVoucherAsync(int memberVoucherId, Guid? saleId, decimal? discountAmount, string? usageNotes, string operatorName);
        Task<bool> VoidVoucherAsync(int memberVoucherId, string reason, string operatorName);
        Task<int> ExpireVouchersAsync();

        // 統計查詢
        Task<int> GetVoucherIssuedCountAsync(int templateId);
        Task<int> GetVoucherUsedCountAsync(int templateId);
        Task<List<VoucherUsageHistory>> GetUsageHistoryAsync(int memberVoucherId);

        // 驗證
        Task<bool> CheckVoucherNumberExistsAsync(string voucherNumber);
    }
}
