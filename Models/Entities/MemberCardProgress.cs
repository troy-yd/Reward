namespace Reward.Models.Entities
{
    public class MemberCardProgress
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public int PointCardId { get; set; }
        public string? CustomName { get; set; }
        public int CurrentProgress { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? StampData { get; set; }
        public string? ThemeSettings { get; set; }
        public string? CardTemplate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // 導航屬性
        public Member? Member { get; set; }
        public PointCard? PointCard { get; set; }
        public List<LoyaltyCardStamp>? StampRecords { get; set; }
    }
}