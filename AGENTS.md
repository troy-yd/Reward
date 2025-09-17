# Repository Guidelines

## 專案結構與模組組織
- 根目錄為 ASP.NET Core 應用程式（目標 `net8.0`），同時提供 MVC 與 Web API。
- `Controllers/` 分為 `API/` 與 `MVC/`；預設 MVC 路由為 `Home/Index`，API 以屬性路由設定。
- `Models/` 含 `Entities/` 與 `DTOs/`（如 `Member`、`PointTransactionDto`）。
- `Repositories/`、`Services/` 各有 `Interfaces/` 與 `Implementations/`；資料存取採 Dapper + SqlClient。
- `Configuration/MappingProfile.cs` 定義 AutoMapper；`Middleware/ApiKeyMiddleware.cs` 提供 API Key 認證。
- `Data/DatabaseInitializer.cs` 提供資料庫初始化與測試資料；連線字串位於 `appsettings.json` 的 `DefaultConnection`。
- 入口程式為 `Program.cs`；開發環境啟用 Swagger（`/swagger`）。

## 建置、測試與開發指令
- 還原工具：`dotnet tool restore` — 還原本機 .NET 工具。
- 還原/建置：`dotnet restore && dotnet build Reward.sln` — 取得套件並編譯方案。
- 開發執行：`dotnet run --project Reward.csproj` — 啟動站台；MVC POS銷售 `~/Home/POS`、點數作業 `~/Home/Points`，Swagger `~/swagger`。
- 監看模式：`dotnet watch --project Reward.csproj` — 檔案變更自動重新載入。

## 程式風格與命名規範
- 縮排 4 空白；啟用 `nullable` 與 `implicit usings`。
- C#：類別/方法/屬性用 PascalCase；區域變數/參數用 camelCase；私有欄位用 `_camelCase`。
- 介面以 `I*` 命名（如 `IMemberService`）；DTO 以 `*Dto` 結尾；Repository `*Repository`，Service `*Service`。
- 控制器以 `*Controller` 命名並置於 `Controllers/API` 或 `Controllers/MVC`，維持清楚路由前綴。
- 優先採用非同步 API，I/O 使用 `await`，Dapper 一律使用參數化 SQL。

## 測試指引
- 目前未建立測試專案；建議使用 xUnit + FluentAssertions，路徑 `tests/Reward.Tests`。
- 測試命名：`MethodName_ShouldExpectedBehavior`，並對應來源命名空間。
- 建立後可於根目錄執行：`dotnet test`。

## Commit 與 Pull Request 指南
- Commit 使用祈使句與清楚範圍（例：`Add MemberService validation`），必要時參照 issue（如 `#123`）。
- PR 需包含：摘要、動機、UI 變更截圖、API 變更的 Swagger 範例或描述。
- 提交前檢查：建置通過、可手動存取 `~/Home/POS`（銷售）、`~/Home/Points`（點數）與 `~/swagger`、設定變更已說明。

## 安全與設定提示
- 勿提交機密。請以 User Secrets 或環境變數保存 `JwtSettings:*`、API Key 與連線字串。
- Serilog 由 `appsettings.*` 設定；確認檔案寫入權限。可視需求啟用 `AspNetCoreRateLimit`。
