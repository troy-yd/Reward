namespace Reward.Models.DTOs
{
    public class VoucherTemplateDto
    {
        public int Id { get; set; }
        public string VoucherCode { get; set; } = string.Empty;
        public string VoucherName { get; set; } = string.Empty;
        public int VoucherType { get; set; }
        public string VoucherTypeText { get; set; } = string.Empty;
        public decimal DiscountValue { get; set; }
        public string DiscountDisplay { get; set; } = string.Empty;
        public decimal? MinimumSpend { get; set; }
        public decimal? MaxDiscountAmount { get; set; }
        public int? PointsCost { get; set; }
        public int? ValidityDays { get; set; }
        public string? Description { get; set; }
        public string? Terms { get; set; }
        public string IconEmoji { get; set; } = "🎫";
        public bool IsActive { get; set; }
        public bool CanCombine { get; set; }
        public int IssuedCount { get; set; }
        public int UsedCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class VoucherTemplateSearchDto
    {
        public string? Keyword { get; set; }
        public int? VoucherType { get; set; }
        public bool? IsActive { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class CreateVoucherTemplateDto
    {
        public string VoucherCode { get; set; } = string.Empty;
        public string VoucherName { get; set; } = string.Empty;
        public int VoucherType { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal? MinimumSpend { get; set; }
        public decimal? MaxDiscountAmount { get; set; }
        public string? ApplicableCategories { get; set; }
        public string? ApplicableProductIds { get; set; }
        public int? PointsCost { get; set; }
        public int? ValidityDays { get; set; }
        public bool CanCombine { get; set; }
        public int? UsageLimit { get; set; }
        public string? Description { get; set; }
        public string? Terms { get; set; }
        public string IconEmoji { get; set; } = "🎫";
        public int SortOrder { get; set; } = 0;
    }

    public class UpdateVoucherTemplateDto : CreateVoucherTemplateDto
    {
        public bool IsActive { get; set; }
    }
}
