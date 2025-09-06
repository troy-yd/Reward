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
        
        // 視覺設計欄位
        public string CardColor { get; set; } = "#3498db";
        public string IconClass { get; set; } = "🎁";
        
        // 業務邏輯欄位
        public int SortOrder { get; set; } = 0;
        public string? Terms { get; set; }
        
        // 稽核欄位
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
    }
}