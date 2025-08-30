using Microsoft.Data.SqlClient;
using Dapper;

namespace Reward.Middleware
{
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _connectionString;

        public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // 只對外部API進行API Key驗證
            if (context.Request.Path.StartsWithSegments("/api/v1"))
            {
                if (!context.Request.Headers.TryGetValue("X-API-Key", out var apiKeyValue))
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("API Key is required");
                    return;
                }

                var isValidKey = await ValidateApiKeyAsync(apiKeyValue!);
                if (!isValidKey)
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Invalid API Key");
                    return;
                }
            }

            await _next(context);
        }

        private async Task<bool> ValidateApiKeyAsync(string apiKey)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                var sql = @"
                    SELECT COUNT(*) 
                    FROM ApiKeys 
                    WHERE ApiKey = @ApiKey 
                    AND IsActive = 1 
                    AND (ExpiryDate IS NULL OR ExpiryDate > GETDATE())";
                
                var count = await connection.QuerySingleAsync<int>(sql, new { ApiKey = apiKey });
                return count > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}