using Dapper;
using Microsoft.Data.SqlClient;
using Reward.Models.DTOs;
using Reward.Models.Entities;
using Reward.Repositories.Interfaces;
using System.Text;

namespace Reward.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        public async Task<IEnumerable<Product>> GetProductsAsync(ProductSearchDto searchDto)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = new StringBuilder("SELECT * FROM Products WHERE 1=1");
            var parameters = new DynamicParameters();

            if (!string.IsNullOrEmpty(searchDto.Category))
            {
                sql.Append(" AND Category = @Category");
                parameters.Add("Category", searchDto.Category);
            }

            if (searchDto.IsActive.HasValue)
            {
                sql.Append(" AND IsActive = @IsActive");
                parameters.Add("IsActive", searchDto.IsActive.Value);
            }

            sql.Append(" ORDER BY SortOrder, Name");
            sql.Append(" OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY");
            
            parameters.Add("Offset", (searchDto.PageIndex - 1) * searchDto.PageSize);
            parameters.Add("PageSize", searchDto.PageSize);

            return await connection.QueryAsync<Product>(sql.ToString(), parameters);
        }

        public async Task<Product?> GetProductByIdAsync(Guid id)
        {
            using var connection = new SqlConnection(_connectionString);
            
            const string sql = "SELECT * FROM Products WHERE Id = @Id";
            return await connection.QueryFirstOrDefaultAsync<Product>(sql, new { Id = id });
        }

        public async Task<Guid> CreateProductAsync(Product product)
        {
            using var connection = new SqlConnection(_connectionString);
            
            const string sql = @"
                INSERT INTO Products (Id, Name, Description, Price, Category, FixedPoints, IsActive, 
                                   ProductEmoji, SortOrder, CreateTime, UpdateTime, CreatedBy, UpdatedBy)
                VALUES (@Id, @Name, @Description, @Price, @Category, @FixedPoints, @IsActive, 
                       @ProductEmoji, @SortOrder, @CreateTime, @UpdateTime, @CreatedBy, @UpdatedBy)";

            await connection.ExecuteAsync(sql, product);
            return product.Id;
        }

        public async Task<bool> UpdateProductAsync(Product product)
        {
            using var connection = new SqlConnection(_connectionString);
            
            const string sql = @"
                UPDATE Products SET 
                    Name = @Name, Description = @Description, Price = @Price, 
                    Category = @Category, FixedPoints = @FixedPoints, IsActive = @IsActive, 
                    ProductEmoji = @ProductEmoji, SortOrder = @SortOrder, 
                    UpdateTime = @UpdateTime, UpdatedBy = @UpdatedBy
                WHERE Id = @Id";

            var rowsAffected = await connection.ExecuteAsync(sql, product);
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteProductAsync(Guid id)
        {
            using var connection = new SqlConnection(_connectionString);
            
            const string sql = "UPDATE Products SET IsActive = 0, UpdateTime = @UpdateTime WHERE Id = @Id";
            var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id, UpdateTime = DateTime.Now });
            return rowsAffected > 0;
        }

        public async Task<IEnumerable<Product>> GetActiveProductsByCategoryAsync(string? category = null)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = "SELECT * FROM Products WHERE IsActive = 1";
            var parameters = new DynamicParameters();

            if (!string.IsNullOrEmpty(category))
            {
                sql += " AND Category = @Category";
                parameters.Add("Category", category);
            }

            sql += " ORDER BY SortOrder, Name";

            return await connection.QueryAsync<Product>(sql, parameters);
        }

        public async Task<int> GetProductCountAsync(ProductSearchDto searchDto)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var sql = "SELECT COUNT(*) FROM Products WHERE 1=1";
            var parameters = new DynamicParameters();

            if (!string.IsNullOrEmpty(searchDto.Category))
            {
                sql += " AND Category = @Category";
                parameters.Add("Category", searchDto.Category);
            }

            if (searchDto.IsActive.HasValue)
            {
                sql += " AND IsActive = @IsActive";
                parameters.Add("IsActive", searchDto.IsActive.Value);
            }

            return await connection.QuerySingleAsync<int>(sql, parameters);
        }
    }
}