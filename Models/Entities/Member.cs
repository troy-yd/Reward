namespace Reward.Models.Entities
{
    public class Member
    {
        public int Id { get; set; }
        public string MemberCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public int CurrentPoints { get; set; }
        public int TotalEarnedPoints { get; set; }
        public int Status { get; set; } = 1;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}