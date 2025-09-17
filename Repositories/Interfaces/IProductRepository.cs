using Reward.Models.DTOs;
using Reward.Models.Entities;

namespace Reward.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetProductsAsync(ProductSearchDto searchDto);
        Task<Product?> GetProductByIdAsync(Guid id);
        Task<Guid> CreateProductAsync(Product product);
        Task<bool> UpdateProductAsync(Product product);
        Task<bool> DeleteProductAsync(Guid id);
        Task<IEnumerable<Product>> GetActiveProductsByCategoryAsync(string? category = null);
        Task<int> GetProductCountAsync(ProductSearchDto searchDto);
    }
}