namespace Reward.Models.DTOs
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; } = string.Empty;
        public int? FixedPoints { get; set; }
        public bool IsActive { get; set; }
        public string? ProductEmoji { get; set; }
        public int SortOrder { get; set; }
    }

    public class ProductSearchDto
    {
        public string? Category { get; set; }
        public bool? IsActive { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class CartItemDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int? FixedPoints { get; set; }
        public decimal SubTotal => UnitPrice * Quantity;
    }

    public class CheckoutRequestDto
    {
        public Guid? MemberId { get; set; }
        public List<CartItemDto> Items { get; set; } = new();
        public decimal TotalAmount { get; set; }
        public int ManualPoints { get; set; }
        public string PaymentMethod { get; set; } = "cash";
        public string? Notes { get; set; }
    }

    public class CheckoutResponseDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public Guid SaleId { get; set; }
        public int PointsEarned { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class PointsCalculationDto
    {
        public int FixedPoints { get; set; }
        public int RatioPoints { get; set; }
        public int TotalSuggestedPoints { get; set; }
        public decimal AmountForRatioPoints { get; set; }
        public decimal AmountPerPoint { get; set; } = 100m;
        public List<string> Breakdown { get; set; } = new();
    }
}