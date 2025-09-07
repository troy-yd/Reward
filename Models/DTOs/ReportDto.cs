namespace Reward.Models.DTOs
{
    public class ReportStatsDto
    {
        public MemberGrowthStats MemberGrowth { get; set; } = new();
        public PointUsageStats PointUsage { get; set; } = new();
        public LoyaltyCardStats LoyaltyCard { get; set; } = new();
    }

    public class MemberGrowthStats
    {
        public List<MonthlyGrowthData> MonthlyData { get; set; } = new();
        public int TotalMembers { get; set; }
        public int MonthlyNewMembers { get; set; }
        public decimal GrowthRate { get; set; }
    }

    public class MonthlyGrowthData
    {
        public string Month { get; set; } = string.Empty;
        public int NewMembers { get; set; }
        public int CumulativeMembers { get; set; }
        public int ActiveMembers { get; set; }
    }

    public class PointUsageStats
    {
        public List<DailyPointData> DailyData { get; set; } = new();
        public List<OperationTypeStats> OperationStats { get; set; } = new();
        public int TotalPointsIssued { get; set; }
        public int TotalPointsUsed { get; set; }
        public int CurrentTotalPoints { get; set; }
    }

    public class DailyPointData
    {
        public string Date { get; set; } = string.Empty;
        public int PointsAdded { get; set; }
        public int PointsDeducted { get; set; }
        public int NetPoints { get; set; }
    }

    public class OperationTypeStats
    {
        public string OperationType { get; set; } = string.Empty;
        public int Count { get; set; }
        public int TotalPoints { get; set; }
        public string MostUsedReason { get; set; } = string.Empty;
    }

    public class LoyaltyCardStats
    {
        public List<CardTypeStats> CardTypeData { get; set; } = new();
        public List<MonthlyCompletionData> CompletionData { get; set; } = new();
        public int TotalCardsIssued { get; set; }
        public int TotalCardsCompleted { get; set; }
        public decimal CompletionRate { get; set; }
    }

    public class CardTypeStats
    {
        public string CardTypeName { get; set; } = string.Empty;
        public int IssuedCount { get; set; }
        public int CompletedCount { get; set; }
        public decimal CompletionRate { get; set; }
        public string Color { get; set; } = string.Empty;
    }

    public class MonthlyCompletionData
    {
        public string Month { get; set; } = string.Empty;
        public int CompletedCards { get; set; }
        public int IssuedCards { get; set; }
    }

    public class ReportSearchDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? ReportType { get; set; } // "growth", "points", "cards"
        public int? MemberId { get; set; }
        public int? CardTypeId { get; set; }
    }
}