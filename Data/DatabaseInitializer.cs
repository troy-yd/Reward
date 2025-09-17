using Microsoft.Data.SqlClient;
using Dapper;

namespace Reward.Data
{
    public class DatabaseInitializer
    {
        private readonly string _connectionString;

        public DatabaseInitializer(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task InitializeAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            // 建立會員表
            var createMembersTable = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Members' and xtype='U')
                CREATE TABLE Members (
                    Id int IDENTITY(1,1) PRIMARY KEY,
                    MemberCode nvarchar(10) NOT NULL UNIQUE,
                    Name nvarchar(100) NOT NULL,
                    Phone nvarchar(20) NOT NULL UNIQUE,
                    Email nvarchar(100) NULL,
                    CurrentPoints int NOT NULL DEFAULT 0,
                    TotalEarnedPoints int NOT NULL DEFAULT 0,
                    Status int NOT NULL DEFAULT 1, -- 1:啟用, 0:停用
                    CreatedAt datetime2 NOT NULL DEFAULT GETDATE(),
                    UpdatedAt datetime2 NOT NULL DEFAULT GETDATE()
                )";

            // 建立集點卡設定表
            var createPointCardsTable = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PointCards' and xtype='U')
                CREATE TABLE PointCards (
                    Id int IDENTITY(1,1) PRIMARY KEY,
                    CardName nvarchar(100) NOT NULL,
                    RequiredPoints int NOT NULL,
                    RewardDescription nvarchar(500) NOT NULL,
                    ExpiryDays int NULL, -- NULL表示無期限
                    IsActive bit NOT NULL DEFAULT 1,
                    CreatedAt datetime2 NOT NULL DEFAULT GETDATE(),
                    UpdatedAt datetime2 NOT NULL DEFAULT GETDATE()
                )";

            // 建立會員集點卡進度表
            var createMemberCardProgressTable = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='MemberCardProgress' and xtype='U')
                CREATE TABLE MemberCardProgress (
                    Id int IDENTITY(1,1) PRIMARY KEY,
                    MemberId int NOT NULL REFERENCES Members(Id),
                    PointCardId int NOT NULL REFERENCES PointCards(Id),
                    CustomName nvarchar(100) NULL,
                    CurrentProgress int NOT NULL DEFAULT 0,
                    IsCompleted bit NOT NULL DEFAULT 0,
                    CompletedAt datetime2 NULL,
                    ExpiryDate datetime2 NULL,
                    StampData nvarchar(1000) NULL,
                    ThemeSettings nvarchar(500) NULL DEFAULT 'theme-1',
                    CardTemplate nvarchar(50) NULL DEFAULT 'standard',
                    CreatedAt datetime2 NOT NULL DEFAULT GETDATE(),
                    UpdatedAt datetime2 NOT NULL DEFAULT GETDATE()
                )";

            // 建立集點卡印章紀錄表
            var createLoyaltyCardStampsTable = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='LoyaltyCardStamps' and xtype='U')
                CREATE TABLE LoyaltyCardStamps (
                    Id int IDENTITY(1,1) PRIMARY KEY,
                    MemberCardProgressId int NOT NULL REFERENCES MemberCardProgress(Id),
                    StampIndex int NOT NULL,
                    StampedAt datetime2 NOT NULL DEFAULT GETDATE(),
                    OperatorId int NULL,
                    OperatorName nvarchar(100) NULL
                )";

            // 建立點數交易記錄表
            var createPointTransactionsTable = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PointTransactions' and xtype='U')
                CREATE TABLE PointTransactions (
                    Id int IDENTITY(1,1) PRIMARY KEY,
                    MemberId int NOT NULL REFERENCES Members(Id),
                    TransactionType int NOT NULL, -- 1:加點, 2:扣點, 3:兌換
                    Points int NOT NULL,
                    Description nvarchar(500) NULL,
                    OperatorId int NULL, -- 操作員ID
                    OperatorName nvarchar(100) NULL,
                    CreatedAt datetime2 NOT NULL DEFAULT GETDATE()
                )";

            // 建立系統用戶表
            var createUsersTable = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' and xtype='U')
                CREATE TABLE Users (
                    Id int IDENTITY(1,1) PRIMARY KEY,
                    Username nvarchar(50) NOT NULL UNIQUE,
                    PasswordHash nvarchar(255) NOT NULL,
                    Email nvarchar(100) NULL,
                    Role nvarchar(20) NOT NULL DEFAULT 'User', -- Admin, User
                    IsActive bit NOT NULL DEFAULT 1,
                    LastLoginAt datetime2 NULL,
                    CreatedAt datetime2 NOT NULL DEFAULT GETDATE()
                )";

            // 建立API金鑰表
            var createApiKeysTable = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ApiKeys' and xtype='U')
                CREATE TABLE ApiKeys (
                    Id int IDENTITY(1,1) PRIMARY KEY,
                    KeyName nvarchar(100) NOT NULL,
                    ApiKey nvarchar(255) NOT NULL UNIQUE,
                    IsActive bit NOT NULL DEFAULT 1,
                    AllowedIPs nvarchar(500) NULL,
                    RateLimitPerMinute int NOT NULL DEFAULT 100,
                    CreatedAt datetime2 NOT NULL DEFAULT GETDATE(),
                    ExpiryDate datetime2 NULL
                )";

            // 建立稽核日誌表
            var createAuditLogsTable = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='AuditLogs' and xtype='U')
                CREATE TABLE AuditLogs (
                    Id int IDENTITY(1,1) PRIMARY KEY,
                    TableName nvarchar(100) NOT NULL,
                    Operation nvarchar(20) NOT NULL, -- INSERT, UPDATE, DELETE
                    PrimaryKeyValue nvarchar(50) NOT NULL,
                    OldValues nvarchar(max) NULL,
                    NewValues nvarchar(max) NULL,
                    UserId int NULL,
                    UserName nvarchar(100) NULL,
                    IpAddress nvarchar(50) NULL,
                    UserAgent nvarchar(500) NULL,
                    CreatedAt datetime2 NOT NULL DEFAULT GETDATE()
                )";

            // 建立點數操作備註模板表
            var createPointReasonTemplatesTable = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PointReasonTemplates' AND xtype='U')
                CREATE TABLE PointReasonTemplates (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    ReasonText NVARCHAR(200) NOT NULL,
                    OperationType INT NOT NULL, -- 1:加點, 2:扣點, 3:通用
                    IsActive BIT NOT NULL DEFAULT 1,
                    SortOrder INT NOT NULL DEFAULT 0,
                    CreatedAt DATETIME2 DEFAULT GETDATE(),
                    UpdatedAt DATETIME2 DEFAULT GETDATE(),
                    CreatedBy NVARCHAR(100) NULL
                )";

            // 建立商品表
            var createProductsTable = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Products' AND xtype='U')
                CREATE TABLE Products (
                    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
                    Name NVARCHAR(100) NOT NULL,
                    Description NVARCHAR(500) NULL,
                    Price DECIMAL(10,2) NOT NULL,
                    Category NVARCHAR(50) NOT NULL DEFAULT 'food',
                    FixedPoints INT NULL,
                    IsActive BIT NOT NULL DEFAULT 1,
                    ProductEmoji NVARCHAR(10) NULL,
                    SortOrder INT NOT NULL DEFAULT 0,
                    CreateTime DATETIME2 NOT NULL DEFAULT GETDATE(),
                    UpdateTime DATETIME2 NOT NULL DEFAULT GETDATE(),
                    CreatedBy NVARCHAR(50) NOT NULL DEFAULT 'System',
                    UpdatedBy NVARCHAR(50) NOT NULL DEFAULT 'System'
                )";

            // 建立銷售記錄表
            var createSalesTable = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Sales' AND xtype='U')
                CREATE TABLE Sales (
                    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
                    MemberId INT NULL,
                    TotalAmount DECIMAL(10,2) NOT NULL,
                    PointsEarned INT NOT NULL DEFAULT 0,
                    PaymentMethod NVARCHAR(50) NOT NULL DEFAULT 'cash',
                    SaleDate DATETIME2 NOT NULL DEFAULT GETDATE(),
                    Notes NVARCHAR(100) NULL,
                    CreateTime DATETIME2 NOT NULL DEFAULT GETDATE(),
                    CreatedBy NVARCHAR(50) NOT NULL DEFAULT 'System',
                    FOREIGN KEY (MemberId) REFERENCES Members(Id)
                )";

            // 建立銷售明細表
            var createSaleItemsTable = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SaleItems' AND xtype='U')
                CREATE TABLE SaleItems (
                    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
                    SaleId UNIQUEIDENTIFIER NOT NULL,
                    ProductId UNIQUEIDENTIFIER NOT NULL,
                    ProductName NVARCHAR(100) NOT NULL,
                    UnitPrice DECIMAL(10,2) NOT NULL,
                    Quantity INT NOT NULL,
                    SubTotal DECIMAL(10,2) NOT NULL,
                    ItemPoints INT NULL,
                    FOREIGN KEY (SaleId) REFERENCES Sales(Id),
                    FOREIGN KEY (ProductId) REFERENCES Products(Id)
                )";

            await connection.ExecuteAsync(createMembersTable);
            await connection.ExecuteAsync(createPointCardsTable);
            await connection.ExecuteAsync(createMemberCardProgressTable);
            await connection.ExecuteAsync(createLoyaltyCardStampsTable);
            await connection.ExecuteAsync(createPointTransactionsTable);
            await connection.ExecuteAsync(createUsersTable);
            await connection.ExecuteAsync(createApiKeysTable);
            await connection.ExecuteAsync(createAuditLogsTable);
            await connection.ExecuteAsync(createPointReasonTemplatesTable);
            await connection.ExecuteAsync(createProductsTable);
            await connection.ExecuteAsync(createSalesTable);
            await connection.ExecuteAsync(createSaleItemsTable);

            // 補齊既有資料表缺少的欄位（相容舊版資料庫結構）
            var alterMemberCardProgressColumns = @"
                IF EXISTS (SELECT 1 FROM sysobjects WHERE name='MemberCardProgress' and xtype='U')
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'StampData' AND Object_ID = Object_ID('dbo.MemberCardProgress'))
                        ALTER TABLE dbo.MemberCardProgress ADD StampData nvarchar(1000) NULL;

                    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'ThemeSettings' AND Object_ID = Object_ID('dbo.MemberCardProgress'))
                        ALTER TABLE dbo.MemberCardProgress ADD ThemeSettings nvarchar(500) NULL CONSTRAINT DF_MCP_ThemeSettings DEFAULT 'theme-1';
                    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'CustomName' AND Object_ID = Object_ID('dbo.MemberCardProgress'))
                        ALTER TABLE dbo.MemberCardProgress ADD CustomName nvarchar(100) NULL;

                    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'CardTemplate' AND Object_ID = Object_ID('dbo.MemberCardProgress'))
                        ALTER TABLE dbo.MemberCardProgress ADD CardTemplate nvarchar(50) NULL CONSTRAINT DF_MCP_CardTemplate DEFAULT 'standard';
                END";

            // 補齊 PointCards 表缺少的新欄位
            var alterPointCardsColumns = @"
                IF EXISTS (SELECT 1 FROM sysobjects WHERE name='PointCards' and xtype='U')
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'CardColor' AND Object_ID = Object_ID('dbo.PointCards'))
                        ALTER TABLE dbo.PointCards ADD CardColor nvarchar(20) NULL DEFAULT '#007bff';

                    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'IconClass' AND Object_ID = Object_ID('dbo.PointCards'))
                        ALTER TABLE dbo.PointCards ADD IconClass nvarchar(50) NULL DEFAULT 'fas fa-star';

                    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'SortOrder' AND Object_ID = Object_ID('dbo.PointCards'))
                        ALTER TABLE dbo.PointCards ADD SortOrder int NOT NULL DEFAULT 0;

                    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'Terms' AND Object_ID = Object_ID('dbo.PointCards'))
                        ALTER TABLE dbo.PointCards ADD Terms nvarchar(1000) NULL;

                    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'CreatedBy' AND Object_ID = Object_ID('dbo.PointCards'))
                        ALTER TABLE dbo.PointCards ADD CreatedBy nvarchar(100) NULL DEFAULT 'system';

                    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'UpdatedBy' AND Object_ID = Object_ID('dbo.PointCards'))
                        ALTER TABLE dbo.PointCards ADD UpdatedBy nvarchar(100) NULL DEFAULT 'system';
                END";

            await connection.ExecuteAsync(alterMemberCardProgressColumns);
            await connection.ExecuteAsync(alterPointCardsColumns);
        }

        public async Task SeedTestDataAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            // 檢查是否已有測試資料
            var memberCount = await connection.QuerySingleAsync<int>("SELECT COUNT(*) FROM Members");
            if (memberCount > 0) return;

            // 插入測試會員
            var insertMembers = @"
                INSERT INTO Members (MemberCode, Name, Phone, Email, CurrentPoints, TotalEarnedPoints)
                VALUES 
                    ('A0001', '王小明', '0912345678', 'wang@example.com', 85, 185),
                    ('A0002', '李小華', '0987654321', 'lee@example.com', 120, 220),
                    ('A0003', '張小美', '0956789123', 'chang@example.com', 45, 95),
                    ('A0004', '陳大偉', '0923456789', 'chen@example.com', 200, 400),
                    ('A0005', '林小雅', '0934567890', 'lin@example.com', 15, 65)";

            // 插入集點卡設定
            var insertPointCards = @"
                INSERT INTO PointCards (CardName, RequiredPoints, RewardDescription, ExpiryDays)
                VALUES 
                    ('便當買十送一', 10, '免費便當一份', 30),
                    ('飲料集點優惠', 5, '飲料半價優惠', NULL),
                    ('甜品特惠卡', 8, '免費甜品一份', 60),
                    ('午餐套餐優惠', 15, '午餐套餐8折', 45),
                    ('新客戶體驗', 3, '招待小點心', 7)";

            // 插入系統用戶
            var insertUsers = @"
                INSERT INTO Users (Username, PasswordHash, Email, Role)
                VALUES 
                    ('admin', 'AQAAAAEAACcQAAAAEJ5O8vFjCqYyT9hJ9c0Qj1r2T0vX5K9N3Z7L8M4P6Q8S', 'admin@reward.com', 'Admin'),
                    ('operator1', 'AQAAAAEAACcQAAAAEJ5O8vFjCqYyT9hJ9c0Qj1r2T0vX5K9N3Z7L8M4P6Q8S', 'op1@reward.com', 'User'),
                    ('operator2', 'AQAAAAEAACcQAAAAEJ5O8vFjCqYyT9hJ9c0Qj1r2T0vX5K9N3Z7L8M4P6Q8S', 'op2@reward.com', 'User')";

            // 插入API金鑰
            var insertApiKeys = @"
                INSERT INTO ApiKeys (KeyName, ApiKey, RateLimitPerMinute)
                VALUES 
                    ('POS系統', 'pos-api-key-12345678901234567890', 200),
                    ('第三方整合', 'third-party-api-key-09876543210987654321', 50),
                    ('測試金鑰', 'test-api-key-11111111111111111111', 10)";

            await connection.ExecuteAsync(insertMembers);
            await connection.ExecuteAsync(insertPointCards);
            await connection.ExecuteAsync(insertUsers);
            await connection.ExecuteAsync(insertApiKeys);

            // 插入一些測試會員集點卡進度
            var insertMemberCardProgress = @"
                INSERT INTO MemberCardProgress (MemberId, PointCardId, CurrentProgress, StampData, ThemeSettings, ExpiryDate)
                VALUES 
                    (1, 1, 6, '[1,1,1,1,1,1,0,0,0,0]', 'theme-1', DATEADD(DAY, 30, GETDATE())),
                    (1, 2, 3, '[1,1,1,0,0]', 'theme-2', NULL),
                    (2, 3, 9, '[1,1,1,1,1,1,1,1,1,0]', 'theme-3', DATEADD(DAY, 60, GETDATE())),
                    (3, 1, 2, '[1,1,0,0,0,0,0,0,0,0]', 'theme-1', DATEADD(DAY, 30, GETDATE())),
                    (4, 4, 8, '[1,1,1,1,1,1,1,1,0,0,0,0,0,0,0]', 'theme-2', DATEADD(DAY, 45, GETDATE()))";

            await connection.ExecuteAsync(insertMemberCardProgress);

            // 插入一些測試交易記錄
            var insertTransactions = @"
                INSERT INTO PointTransactions (MemberId, TransactionType, Points, Description, OperatorName)
                VALUES 
                    (1, 1, 10, '購買便當套餐', 'operator1'),
                    (1, 2, 50, '兌換免費便當', 'operator1'),
                    (1, 1, 25, '生日特別加點', 'admin'),
                    (2, 1, 15, '購買飲料', 'operator2'),
                    (2, 1, 5, '推薦朋友獎勵', 'admin'),
                    (3, 1, 20, '購買甜品', 'operator1'),
                    (4, 1, 100, '大額消費獎勵', 'operator2'),
                    (5, 1, 15, '首次消費獎勵', 'operator1')";

            await connection.ExecuteAsync(insertTransactions);

            // 插入預設的點數操作備註模板
            var insertPointReasonTemplates = @"
                IF NOT EXISTS (SELECT 1 FROM PointReasonTemplates)
                INSERT INTO PointReasonTemplates (ReasonText, OperationType, SortOrder, CreatedBy)
                VALUES 
                    -- 加點模板 (OperationType = 1)
                    ('購買便當套餐', 1, 1, 'system'),
                    ('購買飲品', 1, 2, 'system'),
                    ('購買甜品', 1, 3, 'system'),
                    ('生日特別加點', 1, 4, 'system'),
                    ('推薦朋友獎勵', 1, 5, 'system'),
                    ('首次消費獎勵', 1, 6, 'system'),
                    ('活動促銷加點', 1, 7, 'system'),
                    ('大額消費獎勵', 1, 8, 'system'),
                    ('會員升級獎勵', 1, 9, 'system'),
                    ('節日特別獎勵', 1, 10, 'system'),
                    
                    -- 扣點模板 (OperationType = 2)
                    ('兌換免費便當', 2, 1, 'system'),
                    ('兌換免費飲品', 2, 2, 'system'),
                    ('兌換優惠券', 2, 3, 'system'),
                    ('兌換小禮品', 2, 4, 'system'),
                    ('折抵餐費', 2, 5, 'system'),
                    ('管理員調整', 2, 6, 'system'),
                    ('系統錯誤修正', 2, 7, 'system'),
                    ('兌換會員專屬商品', 2, 8, 'system'),
                    
                    -- 通用模板 (OperationType = 3)
                    ('人工調整', 3, 1, 'system'),
                    ('客服處理', 3, 2, 'system'),
                    ('補償點數', 3, 3, 'system')";

            await connection.ExecuteAsync(insertPointReasonTemplates);

            // 插入測試商品資料
            var insertProducts = @"
                IF NOT EXISTS (SELECT 1 FROM Products)
                INSERT INTO Products (Id, Name, Description, Price, Category, FixedPoints, ProductEmoji, SortOrder)
                VALUES 
                    -- 主餐類 (有固定點數)
                    (NEWID(), '經典便當', '招牌便當套餐', 120.00, 'food', 12, '🍱', 1),
                    (NEWID(), '燒肉定食', '日式燒肉套餐', 180.00, 'food', 18, '🥩', 2),
                    (NEWID(), '海鮮炒飯', '新鮮海鮮炒飯', 150.00, 'food', NULL, '🍤', 3),
                    
                    -- 飲料類 (部分有固定點數)
                    (NEWID(), '珍珠奶茶', '經典珍珠奶茶', 60.00, 'drink', 6, '🧋', 4),
                    (NEWID(), '鮮榨果汁', '當季新鮮果汁', 80.00, 'drink', NULL, '🍊', 5),
                    (NEWID(), '精品咖啡', '現磨精品咖啡', 50.00, 'drink', 5, '☕', 6),
                    
                    -- 甜點類 (部分有固定點數)
                    (NEWID(), '經典蛋糕', '招牌蛋糕', 100.00, 'snack', NULL, '🍰', 7),
                    (NEWID(), '法式馬卡龍', '精緻馬卡龍', 90.00, 'snack', 9, '🍪', 8),
                    
                    -- 套餐類 (有固定點數加贈)
                    (NEWID(), '超值套餐A', '便當+飲料+湯', 200.00, 'combo', 25, '🎯', 9),
                    (NEWID(), '家庭套餐', '適合3-4人分享', 350.00, 'combo', 40, '👨‍👩‍👧‍👦', 10)";

            await connection.ExecuteAsync(insertProducts);
        }
    }
}
