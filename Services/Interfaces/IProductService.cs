using Reward.Models.DTOs;
using Reward.Models.Entities;

namespace Reward.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetProductsAsync(ProductSearchDto searchDto);
        Task<ProductDto?> GetProductByIdAsync(Guid id);
        Task<Guid> CreateProductAsync(ProductDto productDto);
        Task<bool> UpdateProductAsync(ProductDto productDto);
        Task<bool> DeleteProductAsync(Guid id);
        Task<IEnumerable<ProductDto>> GetActiveProductsByCategoryAsync(string? category = null);
        Task<PointsCalculationDto> CalculatePointsAsync(List<CartItemDto> cartItems);
    }
}