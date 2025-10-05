namespace Reward.Models.DTOs
{
    public class MemberVoucherDto
    {
        public int Id { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public string VoucherName { get; set; } = string.Empty;
        public string VoucherCode { get; set; } = string.Empty;
        public int VoucherType { get; set; }
        public decimal DiscountValue { get; set; }
        public string DiscountDisplay { get; set; } = string.Empty;
        public decimal? MinimumSpend { get; set; }
        public int Status { get; set; }
        public string StatusText { get; set; } = string.Empty;
        public string? ExpiryDateText { get; set; }
        public string? UsedAtText { get; set; }
        public bool IsExpiringSoon { get; set; }
        public string IconEmoji { get; set; } = "🎫";
        public string? Terms { get; set; }
        public bool CanCombine { get; set; }
        public VoucherTemplateDto? Template { get; set; }
    }

    public class ExchangeVoucherRequest
    {
        public string MemberIdentifier { get; set; } = string.Empty;
        public int VoucherTemplateId { get; set; }
        public string OperatorName { get; set; } = "System";
    }

    public class UseVoucherRequest
    {
        public int MemberVoucherId { get; set; }
        public Guid? SaleId { get; set; }  // 可選，POS 結帳時提供
        public decimal? DiscountAmount { get; set; }  // 可選，POS 結帳時提供
        public string? UsageNotes { get; set; }  // 使用備註
        public string OperatorName { get; set; } = "System";
    }

    public class IssueVoucherRequest
    {
        public string MemberIdentifier { get; set; } = string.Empty;
        public int VoucherTemplateId { get; set; }
        public int? ValidityDays { get; set; }
        public string? IssueNotes { get; set; }
        public string OperatorName { get; set; } = "System";
    }

    public class VoidVoucherRequest
    {
        public int MemberVoucherId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string OperatorName { get; set; } = "System";
    }
}
