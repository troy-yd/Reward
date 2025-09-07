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

    public class MemberStatsDto
    {
        public int TotalMembers { get; set; }
        public int TotalPoints { get; set; }
        public int ActiveMembers { get; set; } // 本月有點數異動的會員
        public int NewMembers { get; set; } // 本月新增會員
        public int CompletedCards { get; set; } // 已完成集點卡數量
        public decimal AveragePointsPerMember { get; set; } // 平均每位會員點數
    }
}