# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 專案概述

這是一個會員集點系統，使用 .NET 8.0 開發，採用混合架構（Web MVC + API）。系統提供 POS 店家操作介面和管理者後台介面，用於管理會員資料和點數異動。

## 常用指令

### 建置專案
```bash
dotnet build
```

### 運行專案
```bash
dotnet run
```
- 應用程式將在 https://localhost:5001 或 http://localhost:5000 運行
- 預設會重定向到 `/Home/POS` (POS銷售介面)
- 開發環境下可在 `/swagger` 查看 API 文檔

### 資料庫相關
- **資料庫伺服器**: orion\sql2019
- **帳號**: sa / 密碼: 1234
- **資料庫名稱**: Reward
- **連線字串**: 已配置在 appsettings.json 中
- 應用程式啟動時會自動測試資料庫連線並初始化測試資料

## 架構設計

### 核心架構模式
使用 Repository + Service 模式，符合 .NET Core MVC 架構標準：

```
專案結構
├── Controllers/              # 控制器層
│   ├── API/                 # API 控制器 (外部整合用)
│   │   └── MembersController.cs
│   └── MVC/                 # MVC 控制器 (內部介面用) 
│       └── HomeController.cs
├── Models/                  # 資料模型
│   ├── Entities/           # 實體類別
│   │   ├── Member.cs
│   │   ├── PointCard.cs
│   │   ├── PointTransaction.cs
│   │   └── User.cs
│   └── DTOs/               # 資料傳輸物件
│       ├── ApiResponseDto.cs
│       ├── MemberDto.cs
│       └── PointTransactionDto.cs
├── Services/               # 業務邏輯層
│   ├── Interfaces/
│   │   └── IMemberService.cs
│   └── Implementations/
│       └── MemberService.cs
├── Repositories/           # 資料存取層
│   ├── Interfaces/
│   │   ├── IMemberRepository.cs
│   │   └── IPointTransactionRepository.cs
│   └── Implementations/
│       ├── MemberRepository.cs
│       └── PointTransactionRepository.cs
├── Configuration/          # 配置類別
│   └── MappingProfile.cs
├── Middleware/             # 中介軟體
│   └── ApiKeyMiddleware.cs
├── Data/                   # 資料相關
│   └── DatabaseInitializer.cs
└── Views/                  # 視圖檔案
    └── Home/
        ├── POS.cshtml      # 店家操作介面
        ├── Admin.cshtml    # 管理者介面
        └── Index.cshtml
```

### 技術棧
- **.NET 8.0** Web Application
- **Dapper** ORM + SQL Server 2019
- **AutoMapper** 物件對映
- **Serilog** 日誌記錄
- **Swagger** API 文檔 (僅開發環境)
- **JWT Bearer** 認證 (API 用)

### 重要架構決策

1. **混合架構設計**：
   - MVC Controllers (`/Controllers/MVC/`) 用於內部介面 (POS、Admin)
   - API Controllers (`/Controllers/API/`) 用於外部系統整合
   - 內部介面使用 Form-based 模型綁定，外部 API 使用 JSON

2. **資料庫設計**：
   - 主要實體：Members (會員)、PointTransactions (點數異動)
   - 支援軟刪除機制和稽核欄位
   - 使用 Dapper 進行資料存取，避免 EF Core 複雜性

3. **安全機制**：
   - API Key 中介軟體保護外部 API
   - JWT Bearer 認證
   - 內部介面加入 `[IgnoreAntiforgeryToken]` 處理 CSRF

## 核心功能介面

### POS 銷售介面 (`/Home/POS`)
- 商品分類瀏覽和選擇
- 購物車功能（數量調整、項目移除）
- 會員查詢和選擇
- 結帳流程管理
- 響應式設計，適合觸控操作

### 點數管理介面 (`/Home/Points`)
- 會員查詢 (電話或會員代碼)
- 加點/扣點功能
- 集點卡操作
- 快速新增會員
- 歷史記錄查詢
- 備註模板選擇

### 管理者後台介面 (`/Home/Admin`)
- 會員管理 (CRUD)
- 會員列表分頁顯示
- 營運統計儀表板
- 點數異動查詢

## 重要技術細節

### 屬性命名規範
- **統一使用 PascalCase**，避免大小寫不一致問題
- JSON 序列化配置：`PropertyNamingPolicy = null`

### 模型綁定方式
- **內部 MVC**: Form-based 模型綁定，移除 `[FromBody]`
- **外部 API**: JSON 模型綁定，保留 `[FromBody]`

### API 回應格式
使用統一的 `ApiResponseDto` 格式：
```csharp
{
    "IsSuccess": true,
    "Message": "操作成功",
    "Data": { ... }
}
```

### 資料庫初始化
- 應用程式啟動時自動執行 `DatabaseInitializer`
- 建立資料表結構並新增測試會員資料 (A0001-A0005)
- 支援重複執行，不會覆蓋現有資料

## 開發注意事項

1. **避免過度 API 化**：內部管理介面優先使用 MVC 模式，不需要建立額外的 API 端點
2. **遵循現有模式**：新增功能時請參考現有的 Repository + Service 架構
3. **資料庫操作**：優先使用現有的 Repository 方法，需要新查詢時在 Repository 層擴展
4. **錯誤處理**：使用統一的 ApiResponseDto 格式回應錯誤
5. **日誌記錄**：使用 Serilog 記錄重要操作和錯誤

## 測試資料

系統包含預設測試會員：
- 會員代碼：A0001, A0002, A0003, A0004, A0005
- 每個會員都有相應的點數異動記錄
- 可用於功能測試和開發驗證