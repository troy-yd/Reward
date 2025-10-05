namespace Reward.Models.Entities
{
    public class VoucherUsageHistory
    {
        public int Id { get; set; }
        public int MemberVoucherId { get; set; }
        public Guid? SaleId { get; set; }
        public decimal DiscountAmount { get; set; }
        public string? OperatorName { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public MemberVoucher? MemberVoucher { get; set; }
    }
}
