using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Reward.Models.Entities
{
    [Table("Products")]
    public class Product
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [MaxLength(50)]
        public string Category { get; set; } = "food";

        public int? FixedPoints { get; set; }

        public bool IsActive { get; set; } = true;

        [MaxLength(10)]
        public string? ProductEmoji { get; set; }

        public int SortOrder { get; set; } = 0;

        public DateTime CreateTime { get; set; } = DateTime.Now;
        public DateTime UpdateTime { get; set; } = DateTime.Now;

        [MaxLength(50)]
        public string CreatedBy { get; set; } = "System";

        [MaxLength(50)]
        public string UpdatedBy { get; set; } = "System";
    }
}