namespace Reward.Models.Entities
{
    public class VoucherTemplate
    {
        public int Id { get; set; }
        public string VoucherCode { get; set; } = string.Empty;
        public string VoucherName { get; set; } = string.Empty;
        public VoucherType VoucherType { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal? MinimumSpend { get; set; }
        public decimal? MaxDiscountAmount { get; set; }
        public string? ApplicableCategories { get; set; }
        public string? ApplicableProductIds { get; set; }
        public int? PointsCost { get; set; }
        public int? ValidityDays { get; set; }
        public bool IsActive { get; set; } = true;
        public bool CanCombine { get; set; } = false;
        public int? UsageLimit { get; set; }
        public string? Description { get; set; }
        public string? Terms { get; set; }
        public string IconEmoji { get; set; } = "🎫";
        public int SortOrder { get; set; } = 0;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
    }

    public enum VoucherType
    {
        AmountOff = 1,      // 金額券
        PercentageOff = 2,  // 折扣券
        FreeProduct = 3     // 商品券
    }
}
