namespace Reward.Models.DTOs
{
    public class PointReasonTemplateDto
    {
        public int Id { get; set; }
        public string ReasonText { get; set; } = string.Empty;
        public int OperationType { get; set; }
        public string OperationTypeName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreatePointReasonTemplateDto
    {
        public string ReasonText { get; set; } = string.Empty;
        public int OperationType { get; set; }
        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; } = 0;
    }

    public class UpdatePointReasonTemplateDto
    {
        public string ReasonText { get; set; } = string.Empty;
        public int OperationType { get; set; }
        public bool IsActive { get; set; }
        public int SortOrder { get; set; }
    }

    public class PointReasonTemplateSearchDto
    {
        public int? OperationType { get; set; }
        public bool? IsActive { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}