using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Reward.Data;
using Reward.Repositories.Interfaces;
using Reward.Repositories.Implementations;
using Reward.Services.Interfaces;
using Reward.Services.Implementations;
using Reward.Configuration;
using Reward.Middleware;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// 配置 Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();

// 註冊服務
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.JsonSerializerOptions.WriteIndented = true;
    }); // MVC
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.JsonSerializerOptions.WriteIndented = true;
    }); // API

// 資料庫相關
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IPointTransactionRepository, PointTransactionRepository>();
builder.Services.AddScoped<ILoyaltyCardRepository, LoyaltyCardRepository>();
builder.Services.AddScoped<IPointReasonTemplateRepository, PointReasonTemplateRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ISalesRepository, SalesRepository>();
builder.Services.AddScoped<IVoucherRepository, VoucherRepository>();

// 業務邏輯服務
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<ILoyaltyCardService, LoyaltyCardService>();
builder.Services.AddScoped<IPointReasonTemplateService, PointReasonTemplateService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ISalesService, SalesService>();
builder.Services.AddScoped<IVoucherService, VoucherService>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// 認證配置
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidAudience = builder.Configuration["JwtSettings:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]!))
    };
});

// 授權
builder.Services.AddAuthorization();

// Swagger (僅對外部API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Reward System API", Version = "v1" });
    c.AddSecurityDefinition("ApiKey", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "API Key needed to access the endpoints. X-API-Key: My_API_Key",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Name = "X-API-Key",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                }
            },
            new string[] { }
        }
    });
});

// 快取
builder.Services.AddMemoryCache();

var app = builder.Build();

// 測試資料庫連線
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
Console.WriteLine($"正在測試資料庫連線: {connectionString}");

//var connectionTest = await Reward.TestConnection.TestDatabaseConnection(connectionString);
//if (connectionTest)
//{
//    // 初始化資料庫
//    using (var scope = app.Services.CreateScope())
//    {
//        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
//        var dbInitializer = new DatabaseInitializer(configuration.GetConnectionString("DefaultConnection")!);
//        await dbInitializer.InitializeAsync();
//        await dbInitializer.SeedTestDataAsync();
//    }
//}
//else
//{
//    Console.WriteLine("資料庫連線失敗，將在沒有資料庫的情況下啟動應用程式");
//}

// 配置管線
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Reward System API V1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// API Key 中介軟體 (僅對外部API)
app.UseMiddleware<ApiKeyMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

// 路由配置
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// API 路由
app.MapControllers();

// 特定路由
app.MapGet("/", () => Results.Redirect("/Home/POS"));

app.Run();
