using AutoMapper;
using Reward.Models.DTOs;
using Reward.Models.Entities;
using Reward.Repositories.Interfaces;
using Reward.Services.Interfaces;

namespace Reward.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<ProductService> _logger;

        public ProductService(IProductRepository productRepository, IMapper mapper, ILogger<ProductService> logger)
        {
            _productRepository = productRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<ProductDto>> GetProductsAsync(ProductSearchDto searchDto)
        {
            var products = await _productRepository.GetProductsAsync(searchDto);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto?> GetProductByIdAsync(Guid id)
        {
            var product = await _productRepository.GetProductByIdAsync(id);
            return product != null ? _mapper.Map<ProductDto>(product) : null;
        }

        public async Task<Guid> CreateProductAsync(ProductDto productDto)
        {
            var product = _mapper.Map<Product>(productDto);
            product.Id = Guid.NewGuid();
            product.CreateTime = DateTime.Now;
            product.UpdateTime = DateTime.Now;

            return await _productRepository.CreateProductAsync(product);
        }

        public async Task<bool> UpdateProductAsync(ProductDto productDto)
        {
            var product = _mapper.Map<Product>(productDto);
            product.UpdateTime = DateTime.Now;

            return await _productRepository.UpdateProductAsync(product);
        }

        public async Task<bool> DeleteProductAsync(Guid id)
        {
            return await _productRepository.DeleteProductAsync(id);
        }

        public async Task<IEnumerable<ProductDto>> GetActiveProductsByCategoryAsync(string? category = null)
        {
            var products = await _productRepository.GetActiveProductsByCategoryAsync(category);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<PointsCalculationDto> CalculatePointsAsync(List<CartItemDto> cartItems)
        {
            var calculation = new PointsCalculationDto();
            var breakdown = new List<string>();

            // 計算固定點數
            var fixedPointsItems = cartItems.Where(item => item.FixedPoints.HasValue).ToList();
            if (fixedPointsItems.Any())
            {
                calculation.FixedPoints = fixedPointsItems.Sum(item => item.FixedPoints!.Value * item.Quantity);
                breakdown.Add($"商品點數：{calculation.FixedPoints} 點 ({fixedPointsItems.Count} 項商品)");
            }

            // 計算比例點數 (沒有固定點數的商品)
            var ratioPointsItems = cartItems.Where(item => !item.FixedPoints.HasValue).ToList();
            if (ratioPointsItems.Any())
            {
                calculation.AmountForRatioPoints = ratioPointsItems.Sum(item => item.SubTotal);
                calculation.RatioPoints = (int)(calculation.AmountForRatioPoints / calculation.AmountPerPoint);
                breakdown.Add($"消費點數：{calculation.RatioPoints} 點 (${calculation.AmountForRatioPoints:F0}，每${calculation.AmountPerPoint:F0}=1點)");
            }

            calculation.TotalSuggestedPoints = calculation.FixedPoints + calculation.RatioPoints;
            calculation.Breakdown = breakdown;

            _logger.LogInformation($"點數計算完成 - 固定點數: {calculation.FixedPoints}, 比例點數: {calculation.RatioPoints}, 總計: {calculation.TotalSuggestedPoints}");

            return calculation;
        }
    }
}