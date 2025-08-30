namespace Reward.Models.DTOs
{
    public class PointTransactionDto
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string MemberCode { get; set; } = string.Empty;
        public int TransactionType { get; set; }
        public string TransactionTypeName { get; set; } = string.Empty;
        public int Points { get; set; }
        public string? Description { get; set; }
        public string? OperatorName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreatePointTransactionDto
    {
        public int MemberId { get; set; }
        public int TransactionType { get; set; }
        public int Points { get; set; }
        public string? Description { get; set; }
        public string? OperatorName { get; set; }
    }

    public class PointOperationDto
    {
        public string MemberIdentifier { get; set; } = string.Empty; // 電話或會員代碼
        public int Points { get; set; }
        public string? Description { get; set; }
        public string? OperatorName { get; set; }
    }

    public class PointTransactionSearchDto
    {
        public int MemberId { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}