namespace Reward.Models.Entities
{
    public class PointCard
    {
        public int Id { get; set; }
        public string CardName { get; set; } = string.Empty;
        public int RequiredPoints { get; set; }
        public string RewardDescription { get; set; } = string.Empty;
        public int? ExpiryDays { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}