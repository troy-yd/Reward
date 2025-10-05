namespace Reward.Models.Entities
{
    public class MemberVoucher
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public int VoucherTemplateId { get; set; }
        public string VoucherNumber { get; set; } = string.Empty;
        public VoucherStatus Status { get; set; } = VoucherStatus.Available;
        public string? IssuedBy { get; set; }
        public IssueMethod IssueMethod { get; set; }
        public string? IssueNotes { get; set; }
        public DateTime? UsedAt { get; set; }
        public Guid? UsedInSaleId { get; set; }
        public decimal? UsedAmount { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public VoucherTemplate? VoucherTemplate { get; set; }
        public Member? Member { get; set; }
    }

    public enum VoucherStatus
    {
        Available = 1,  // 未使用
        Used = 2,       // 已使用
        Expired = 3,    // 已過期
        Voided = 4      // 已作廢
    }

    public enum IssueMethod
    {
        PointsExchange = 1,  // 點數兌換
        EventGift = 2,       // 活動贈送
        ManualIssue = 3,     // 手動發放
        SystemIssue = 4      // 系統發放
    }
}
