namespace Reward.Models.Entities
{
    public class LoyaltyCardStamp
    {
        public int Id { get; set; }
        public int MemberCardProgressId { get; set; }
        public int StampIndex { get; set; }
        public DateTime StampedAt { get; set; }
        public int? OperatorId { get; set; }
        public string? OperatorName { get; set; }

        // 導航屬性
        public MemberCardProgress? MemberCardProgress { get; set; }
    }
}