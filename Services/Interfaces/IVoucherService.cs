using Reward.Models.DTOs;

namespace Reward.Services.Interfaces
{
    public interface IVoucherService
    {
        // 抵用券範本管理
        Task<ApiResponseDto<PaginatedResponse<VoucherTemplateDto>>> GetVoucherTemplatesAsync(VoucherTemplateSearchDto searchDto);
        Task<ApiResponseDto<VoucherTemplateDto>> GetVoucherTemplateByIdAsync(int id);
        Task<ApiResponseDto<VoucherTemplateDto>> CreateVoucherTemplateAsync(CreateVoucherTemplateDto dto, string operatorName);
        Task<ApiResponseDto<VoucherTemplateDto>> UpdateVoucherTemplateAsync(int id, UpdateVoucherTemplateDto dto, string operatorName);
        Task<ApiResponseDto<bool>> DeleteVoucherTemplateAsync(int id);
        Task<ApiResponseDto<List<VoucherTemplateDto>>> GetActiveVoucherTemplatesAsync();

        // 會員抵用券操作
        Task<ApiResponseDto<List<MemberVoucherDto>>> GetMemberVouchersAsync(string memberIdentifier);
        Task<ApiResponseDto<MemberVoucherDto>> ExchangeVoucherAsync(ExchangeVoucherRequest request);
        Task<ApiResponseDto<MemberVoucherDto>> IssueVoucherAsync(IssueVoucherRequest request);
        Task<ApiResponseDto<bool>> UseVoucherAsync(UseVoucherRequest request);
        Task<ApiResponseDto<bool>> VoidVoucherAsync(VoidVoucherRequest request);

        // 驗證與計算
        Task<ApiResponseDto<decimal>> CalculateVoucherDiscountAsync(int memberVoucherId, decimal orderAmount, List<string> productCategories);
        Task<ApiResponseDto<bool>> ValidateVoucherUsageAsync(int memberVoucherId, decimal orderAmount);
    }
}
