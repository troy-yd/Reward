namespace Reward.Models.DTOs
{
    public class MemberDto
    {
        public int Id { get; set; }
        public string MemberCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public int CurrentPoints { get; set; }
        public int TotalEarnedPoints { get; set; }
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateMemberDto
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public int InitialPoints { get; set; } = 0;
    }

    public class UpdateMemberDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public int Status { get; set; }
    }

    public class MemberSearchDto
    {
        public string? Keyword { get; set; } // 可以是電話或會員代碼
        public int Status { get; set; } = 1;
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}