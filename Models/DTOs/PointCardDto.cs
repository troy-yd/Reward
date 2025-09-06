namespace Reward.Models.DTOs
{
    public class PointCardDto
    {
        public int Id { get; set; }
        public string CardName { get; set; } = string.Empty;
        public int RequiredPoints { get; set; }
        public string RewardDescription { get; set; } = string.Empty;
        public int? ExpiryDays { get; set; }
        public bool IsActive { get; set; }
        public string CardColor { get; set; } = "#3498db";
        public string IconClass { get; set; } = "🎁";
        public int SortOrder { get; set; }
        public string? Terms { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        
        // 統計欄位
        public int MembersInUse { get; set; } = 0;
        public int CompletedCards { get; set; } = 0;
    }

    public class CreatePointCardDto
    {
        public string CardName { get; set; } = string.Empty;
        public int RequiredPoints { get; set; }
        public string RewardDescription { get; set; } = string.Empty;
        public int? ExpiryDays { get; set; }
        public string CardColor { get; set; } = "#3498db";
        public string IconClass { get; set; } = "🎁";
        public int SortOrder { get; set; } = 0;
        public string? Terms { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdatePointCardDto
    {
        public string CardName { get; set; } = string.Empty;
        public int RequiredPoints { get; set; }
        public string RewardDescription { get; set; } = string.Empty;
        public int? ExpiryDays { get; set; }
        public string CardColor { get; set; } = "#3498db";
        public string IconClass { get; set; } = "🎁";
        public int SortOrder { get; set; } = 0;
        public string? Terms { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class PointCardSearchDto
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}