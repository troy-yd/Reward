namespace Reward.Models.Entities
{
    public class PointReasonTemplate
    {
        public int Id { get; set; }
        public string ReasonText { get; set; } = string.Empty;
        public int OperationType { get; set; } // 1:加點, 2:扣點, 3:通用
        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; } = 0;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public enum PointOperationType
    {
        Add = 1,        // 加點
        Deduct = 2,     // 扣點
        Common = 3      // 通用
    }
}