using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Reward.Models.Entities
{
    [Table("Sales")]
    public class Sale
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid? MemberId { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }

        public int PointsEarned { get; set; } = 0;

        [MaxLength(50)]
        public string PaymentMethod { get; set; } = "cash";

        public DateTime SaleDate { get; set; } = DateTime.Now;

        [MaxLength(100)]
        public string? Notes { get; set; }

        public DateTime CreateTime { get; set; } = DateTime.Now;

        [MaxLength(50)]
        public string CreatedBy { get; set; } = "System";

        [ForeignKey("MemberId")]
        public virtual Member? Member { get; set; }

        public virtual ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    }

    [Table("SaleItems")]
    public class SaleItem
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid SaleId { get; set; }

        public Guid ProductId { get; set; }

        [Required]
        [MaxLength(100)]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal SubTotal { get; set; }

        public int? ItemPoints { get; set; }

        [ForeignKey("SaleId")]
        public virtual Sale Sale { get; set; } = null!;

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } = null!;
    }
}