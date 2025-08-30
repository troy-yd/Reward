namespace Reward.Models.Entities
{
    public class PointTransaction
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public int TransactionType { get; set; } // 1:加點, 2:扣點, 3:兌換
        public int Points { get; set; }
        public string? Description { get; set; }
        public int? OperatorId { get; set; }
        public string? OperatorName { get; set; }
        public DateTime CreatedAt { get; set; }
        
        // Navigation properties
        public Member? Member { get; set; }
    }
    
    public enum TransactionType
    {
        AddPoints = 1,
        DeductPoints = 2,
        Redeem = 3
    }
}