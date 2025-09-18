namespace Reward.Models.DTOs
{
    public class LoyaltyCardDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Progress { get; set; }
        public int Total { get; set; }
        public string Expire { get; set; } = string.Empty;
        public string Theme { get; set; } = "theme-1";
        public string CardColor { get; set; } = "#007bff";
        public string IconClass { get; set; } = "fas fa-star";
        public List<int> Stamps { get; set; } = new();
        public List<string> Dates { get; set; } = new();
        public bool IsCompleted { get; set; }
        public string RewardDescription { get; set; } = string.Empty;
    }

    public class CreateLoyaltyCardRequest
    {
        public string CardName { get; set; } = string.Empty;
        public int RequiredStamps { get; set; } = 10;
        public string? ExpiryDate { get; set; }
        public string Theme { get; set; } = "theme-1";
    }

    public class StampCardRequest
    {
        public int MemberCardProgressId { get; set; }
        public int StampCount { get; set; } = 1;
        public string OperatorName { get; set; } = string.Empty;
    }

    public class ChangeThemeRequest
    {
        public int MemberCardProgressId { get; set; }
        public string Theme { get; set; } = "theme-1";
    }

    public class RedeemCardRequest
    {
        public int MemberCardProgressId { get; set; }
        public string OperatorName { get; set; } = string.Empty;
    }

    public class ResetCardProgressRequest
    {
        public int MemberCardProgressId { get; set; }
        public int NewProgress { get; set; }
        public string OperatorName { get; set; } = string.Empty;
    }
}