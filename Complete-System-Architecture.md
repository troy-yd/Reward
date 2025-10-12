# 會員集點系統 - 完整架構規劃

## 📋 目錄
1. [系統現況分析](#系統現況分析)
2. [整體架構設計](#整體架構設計)
3. [頁面功能規劃](#頁面功能規劃)
4. [導航體系設計](#導航體系設計)
5. [實作優先順序](#實作優先順序)

---

## 系統現況分析

### 現有頁面清單

| 頁面路徑 | 檔案 | 行數 | 主要功能 | 問題 |
|---------|------|------|---------|------|
| `/Home/POS` | POS.cshtml | 801 | POS 銷售介面 | ✓ 架構清晰 |
| `/Home/Points` | Points.cshtml | **3028** | 點數/集點卡/抵用券 | ❌ 過度龐大 |
| `/Home/Admin` | Admin.cshtml | 637 | 管理後台 | ⚠️ 功能分散 |
| `/Reports/*` | (未建立) | 0 | 數據報表 | ❌ 尚未開發 |

### 核心問題

1. **Points.cshtml 檔案過大** (3028 行)
   - 包含三個獨立系統:累積點數、集點卡、抵用券
   - 維護困難、載入緩慢
   - 功能疊床架屋

2. **Admin 功能分散**
   - 營運儀表板、會員管理、系統設定混雜
   - 缺少獨立的報表系統
   - 與管理功能(備註模板、集點卡類型、抵用券管理)分離不清

3. **缺少統一的導航體系**
   - 各頁面獨立運作
   - 角色權限不明確
   - 使用者需記憶不同的 URL

---

## 整體架構設計

### 系統角色定義

#### 1️⃣ **店員角色** (Front-end Operations)
**使用場景：** 門市第一線人員,處理日常銷售和會員服務

**核心功能：**
- POS 銷售結帳
- 會員查詢與快速操作
- 點數加減
- 集點卡蓋章
- 抵用券使用與發放

#### 2️⃣ **管理者角色** (Back-end Management)
**使用場景：** 店長或總部人員,管理系統設定和查看報表

**核心功能：**
- 營運儀表板
- 會員管理 (CRUD)
- 系統設定 (範本、類型、券種)
- 數據報表與分析

---

### 新架構設計圖

```
會員集點系統
│
├─ 店員介面 (Front-end)
│  ├─ 🏠 POS 銷售頁面         [/Home/POS]
│  ├─ 👤 會員查詢頁面         [/Home/MemberLookup]  ⭐ 新增
│  ├─ 💰 點數操作頁面         [/Home/PointsOperation] ⭐ 新增
│  ├─ 🎫 集點卡管理頁面       [/Home/StampCards]     ⭐ 新增
│  └─ 🎁 抵用券管理頁面       [/Home/Vouchers]       ⭐ 新增
│
└─ 管理者介面 (Back-end)
   ├─ 📊 營運儀表板           [/Admin/Dashboard]      ⭐ 重構
   ├─ 👥 會員管理             [/Admin/Members]        ⭐ 獨立
   ├─ ⚙️ 系統設定
   │  ├─ 📝 備註模板管理      [/Admin/ReasonTemplates]
   │  ├─ 🎫 集點卡類型管理    [/Admin/CardTypes]
   │  └─ 🎁 抵用券範本管理    [/Admin/VoucherTemplates]
   └─ 📈 數據報表
      ├─ 📊 營運報表          [/Reports/Operations]    ⭐ 新增
      ├─ 💰 點數報表          [/Reports/Points]        ⭐ 新增
      ├─ 🎫 集點卡報表        [/Reports/Cards]         ⭐ 新增
      └─ 🎁 抵用券報表        [/Reports/Vouchers]      ⭐ 新增
```

---

## 頁面功能規劃

### 📱 店員介面 (Front-end Operations)

#### 1. POS 銷售頁面 `/Home/POS`
**現狀：** ✅ 已完成,架構良好
**功能：**
- 商品分類選擇
- 購物車管理
- 會員選擇
- 結帳流程
- 自動累積點數

**保持不變，不需重構**

---

#### 2. 會員查詢頁面 `/Home/MemberLookup` ⭐ 新增
**目的：** 快速查詢會員資訊,作為其他操作的入口

**功能：**
- 🔍 會員搜尋 (電話/會員代碼)
- ➕ 快速新增會員
- 📊 會員資訊卡片
  - 基本資料 (姓名、電話、代碼)
  - 累積點數統計
  - 集點卡進度
  - 抵用券數量
- ⚡ 快速操作連結
  - 前往點數操作
  - 前往集點卡管理
  - 前往抵用券管理
  - 查看歷史記錄

**設計重點：**
- 簡潔的查詢介面
- 清晰的資訊展示
- 快速導航到其他功能

---

#### 3. 點數操作頁面 `/Home/PointsOperation` ⭐ 新增
**目的：** 專注於累積點數的加減操作

**功能：**
- 👤 會員資訊固定顯示區 (頂部)
- 模式切換
  - ➕ 加點模式
  - ➖ 扣點模式
- 💡 備註選擇區
  - 常用備註模板按鈕
  - 自訂備註輸入框
  - 當前選擇的備註顯示
- ⚡ 快速操作區
  - 快速點數按鈕 (1/5/10/20 點)
  - 自訂點數輸入
  - 確認執行按鈕
- 📋 即時歷史記錄
  - 今日操作記錄
  - 點數變動明細

**設計重點：**
- 大按鈕設計,適合快速操作
- 左右分欄佈局:左側備註、右側點數
- 即時回饋,操作後立即顯示結果

---

#### 4. 集點卡管理頁面 `/Home/StampCards` ⭐ 新增
**目的：** 集點卡的新增、蓋章、兌換管理

**功能：**
- 👤 會員資訊固定顯示區
- 📋 集點卡列表 (左側側邊欄)
  - 進行中的集點卡
  - 已完成的集點卡
  - 新增集點卡按鈕
- 🎫 集點卡詳細展示 (右側主區域)
  - 視覺化格子顯示
  - 進度條
  - 已蓋章/未蓋章狀態
  - 蓋章日期記錄
- ⚡ 快速操作
  - ➕ 蓋章 (點擊格子或按鈕)
  - ↩️ 取消最後一格
  - 🎁 完成兌換
  - 📋 查看歷史

**設計重點：**
- 視覺化的集點卡展示
- 直覺的蓋章互動 (點擊格子)
- 清楚的進度顯示

---

#### 5. 抵用券管理頁面 `/Home/Vouchers` ⭐ 新增
**目的：** 抵用券的發放、兌換、使用管理

**功能：**
- 👤 會員資訊固定顯示區
- 📊 抵用券統計
  - 可用抵用券數量
  - 已使用數量
  - 已過期數量
- 💳 會員擁有的抵用券 (左側)
  - Tab 切換: 可用/已使用/已過期
  - 抵用券卡片展示
    - 券名、面額、使用條件
    - 有效期限
    - 券碼
  - 操作按鈕
    - ✅ 使用
    - ↩️ 撤銷使用
    - 📋 詳情
- 💎 點數兌換區 (右側)
  - 可兌換的抵用券清單
  - 所需點數顯示
  - 兌換條件說明
  - 兌換按鈕
- 🎯 手動發放區 (底部)
  - 選擇抵用券範本
  - 設定有效天數
  - 輸入發放備註
  - 發放按鈕

**設計重點：**
- 分類清楚的抵用券狀態
- 便捷的發放與使用流程
- 完整的操作記錄追蹤

---

### 🔧 管理者介面 (Back-end Management)

#### 6. 營運儀表板 `/Admin/Dashboard` ⭐ 重構
**目的：** 快速瀏覽系統整體營運狀況

**功能：**
- 📊 關鍵指標卡片
  - 總會員數
  - 累計發出點數
  - 已完成集點卡
  - 本月活躍會員
  - 本月新增會員
  - 平均會員點數
  - 可用抵用券總數
  - 本月已使用抵用券
- 📈 趨勢圖表
  - 本月會員增長趨勢
  - 點數發放趨勢
  - 抵用券使用趨勢
- 🔥 快速連結
  - 會員管理
  - 系統設定
  - 查看報表

**設計重點：**
- 一目了然的數據展示
- 圖表視覺化
- 提供快速操作入口

---

#### 7. 會員管理 `/Admin/Members` ⭐ 獨立頁面
**目的：** 完整的會員資料管理

**功能：**
- 🔍 會員搜尋與篩選
  - 關鍵字搜尋 (姓名/電話/代碼)
  - 狀態篩選 (啟用/停用)
  - 點數範圍篩選
  - 註冊日期篩選
- 📋 會員列表
  - 分頁顯示
  - 排序功能
  - 批量操作
- ➕ 新增會員
- ✏️ 編輯會員
  - 基本資料修改
  - 狀態切換
- 🗑️ 停用會員 (軟刪除)
- 📊 會員詳細資訊
  - 點數異動記錄
  - 集點卡記錄
  - 抵用券記錄
  - 消費記錄

**設計重點：**
- 強大的搜尋與篩選功能
- 清晰的列表展示
- 詳細的會員資訊查詢

---

#### 8. 系統設定

##### 8.1 備註模板管理 `/Admin/ReasonTemplates`
**功能：**
- 📝 模板列表 (加點/扣點分類)
- ➕ 新增模板
- ✏️ 編輯模板
- 🗑️ 刪除模板
- 排序調整

##### 8.2 集點卡類型管理 `/Admin/CardTypes`
**功能：**
- 🎫 集點卡類型列表
- ➕ 新增類型
  - 卡片名稱
  - 格數設定
  - 兌換說明
  - 有效期限設定
- ✏️ 編輯類型
- 🗑️ 刪除類型
- 啟用/停用狀態

##### 8.3 抵用券範本管理 `/Admin/VoucherTemplates`
**功能：**
- 🎁 抵用券範本列表
- ➕ 新增範本
  - 券名
  - 面額
  - 使用條件 (滿額、折抵上限)
  - 兌換所需點數
  - 預設有效天數
- ✏️ 編輯範本
- 🗑️ 刪除範本
- 啟用/停用狀態

---

#### 9. 數據報表 `/Reports/*` ⭐ 全新功能

##### 9.1 營運報表 `/Reports/Operations`
**功能：**
- 📊 會員統計
  - 總會員數趨勢
  - 新增會員趨勢
  - 活躍會員統計
  - 會員流失分析
- 💰 營收統計 (如有串接 POS)
  - 日/週/月營收
  - 會員 vs 非會員消費佔比
- 📈 匯出報表 (Excel/PDF)

##### 9.2 點數報表 `/Reports/Points`
**功能：**
- 📊 點數統計
  - 總發出點數
  - 總扣除點數
  - 目前流通點數
  - 平均會員點數
- 📈 點數異動分析
  - 加點原因統計
  - 扣點原因統計
  - 異動趨勢圖
- 🔍 明細查詢
  - 日期區間篩選
  - 會員篩選
  - 操作類型篩選
- 💾 匯出報表

##### 9.3 集點卡報表 `/Reports/Cards`
**功能：**
- 📊 集點卡統計
  - 總發出集點卡
  - 進行中集點卡
  - 已完成集點卡
  - 完成率分析
- 📈 類型分析
  - 各類型集點卡統計
  - 熱門集點卡排行
  - 完成時間分析
- 🔍 明細查詢
- 💾 匯出報表

##### 9.4 抵用券報表 `/Reports/Vouchers`
**功能：**
- 📊 抵用券統計
  - 總發出抵用券
  - 已使用抵用券
  - 使用率分析
  - 過期抵用券統計
- 📈 券種分析
  - 各券種使用統計
  - 兌換點數統計
  - 使用時間分析
- 💰 成本分析
  - 抵用券折抵金額統計
- 🔍 明細查詢
- 💾 匯出報表

---

## 導航體系設計

### 統一導航列設計

#### 店員介面導航 (Front-end)
```html
┌─────────────────────────────────────────────────────────────┐
│  [🏠 POS] [👤 會員] [💰 點數] [🎫 集點卡] [🎁 抵用券] [⚙️ 管理]  │
└─────────────────────────────────────────────────────────────┘
```

- 🏠 POS → `/Home/POS`
- 👤 會員 → `/Home/MemberLookup`
- 💰 點數 → `/Home/PointsOperation` (需先選擇會員)
- 🎫 集點卡 → `/Home/StampCards` (需先選擇會員)
- 🎁 抵用券 → `/Home/Vouchers` (需先選擇會員)
- ⚙️ 管理 → `/Admin/Dashboard` (需管理者權限)

#### 管理者介面導航 (Back-end)
```html
┌──────────────────────────────────────────────────────────────────┐
│  [📊 儀表板] [👥 會員] [⚙️ 系統設定] [📈 報表] [🏠 返回店員介面]  │
└──────────────────────────────────────────────────────────────────┘
```

- 📊 儀表板 → `/Admin/Dashboard`
- 👥 會員 → `/Admin/Members`
- ⚙️ 系統設定 → 下拉選單
  - 📝 備註模板 → `/Admin/ReasonTemplates`
  - 🎫 集點卡類型 → `/Admin/CardTypes`
  - 🎁 抵用券範本 → `/Admin/VoucherTemplates`
- 📈 報表 → 下拉選單
  - 📊 營運報表 → `/Reports/Operations`
  - 💰 點數報表 → `/Reports/Points`
  - 🎫 集點卡報表 → `/Reports/Cards`
  - 🎁 抵用券報表 → `/Reports/Vouchers`
- 🏠 返回店員介面 → `/Home/POS`

---

### 會員上下文傳遞

**核心概念：** 在店員介面中,會員資訊需要在不同頁面間傳遞

**實作方式：**

#### 方案 1: Session 儲存 (推薦)
```csharp
// 選擇會員後儲存到 Session
Session["SelectedMemberId"] = memberId;

// 各頁面讀取
var memberId = Session["SelectedMemberId"];
```

#### 方案 2: URL 參數
```
/Home/PointsOperation?memberId=123
/Home/StampCards?memberId=123
/Home/Vouchers?memberId=123
```

#### 方案 3: LocalStorage (前端)
```javascript
// 儲存會員資訊
localStorage.setItem('selectedMember', JSON.stringify(memberData));

// 讀取會員資訊
const member = JSON.parse(localStorage.getItem('selectedMember'));
```

**建議使用方案 1 + 方案 3 混合:**
- Session 用於伺服器端驗證
- LocalStorage 用於前端快速讀取,減少 API 呼叫

---

## 實作優先順序

### Phase 1: 緊急重構 (優先度: 🔥🔥🔥)
**目標：** 拆分 Points.cshtml,解決當前最大問題

1. ✅ 建立新頁面架構
   - [x] MemberLookup.html (雛形已完成)
   - [x] PointsOperation.html (雛形已完成)
   - [x] StampCards.html (雛形已完成)
   - [x] Vouchers.html (雛形已完成)

2. 🔄 轉換為 .cshtml 並整合後端
   - [ ] 建立對應的 Controller Actions
   - [ ] 整合現有的 Service 和 Repository
   - [ ] API 端點調整
   - [ ] Session/Context 管理

3. 🧪 測試與驗證
   - [ ] 功能完整性測試
   - [ ] 資料流測試
   - [ ] 使用者體驗測試

4. 🚀 上線部署
   - [ ] 逐步切換到新頁面
   - [ ] 保留舊頁面作為備援
   - [ ] 移除舊 Points.cshtml

**預估時間：** 2-3 週

---

### Phase 2: 管理後台優化 (優先度: 🔥🔥)
**目標：** 完善管理功能,提升管理效率

1. 📊 重構 Admin 頁面
   - [ ] 拆分為 Dashboard 和 Members 兩個獨立頁面
   - [ ] 優化儀表板圖表展示
   - [ ] 強化會員管理功能

2. ⚙️ 系統設定頁面
   - [ ] 備註模板管理頁面
   - [ ] 集點卡類型管理頁面
   - [ ] 抵用券範本管理頁面

**預估時間：** 2 週

---

### Phase 3: 報表系統開發 (優先度: 🔥)
**目標：** 建立完整的數據報表功能

1. 📈 報表基礎架構
   - [ ] 建立 ReportsController
   - [ ] 設計報表資料查詢 Service
   - [ ] 匯出功能 (Excel/PDF)

2. 📊 各類報表頁面
   - [ ] 營運報表
   - [ ] 點數報表
   - [ ] 集點卡報表
   - [ ] 抵用券報表

**預估時間：** 3-4 週

---

### Phase 4: 優化與擴展 (優先度: ⭐)
**目標：** 提升整體使用者體驗

1. 🎨 UI/UX 優化
   - [ ] 響應式設計調整
   - [ ] 深色模式支援
   - [ ] 載入動畫優化

2. 🔐 權限管理
   - [ ] 角色權限系統
   - [ ] 操作日誌記錄

3. 📱 行動裝置支援
   - [ ] 觸控優化
   - [ ] PWA 支援

**預估時間：** 持續改進

---

## 技術實作細節

### 共用元件設計

#### 1. 會員資訊列 Partial View
```csharp
// Views/Shared/_MemberInfoBar.cshtml
@model MemberDto

<div class="member-info-bar">
    <div class="member-basic">
        👤 @Model.Name (@Model.MemberCode) | 📞 @Model.Phone
    </div>
    <div class="member-stats">
        💰 累積點數: @Model.CurrentPoints |
        🎫 集點卡: @Model.ActiveCardsCount 張 |
        🎁 可用抵用券: @Model.AvailableVouchersCount 張
    </div>
    <button class="btn-change" onclick="changeMember()">切換會員</button>
</div>
```

#### 2. 導航列 Partial View
```csharp
// Views/Shared/_FrontendNavigation.cshtml
<nav class="navigation">
    <a href="/Home/POS" class="nav-item @(ViewContext.RouteData.Values["action"].ToString() == "POS" ? "active" : "")">
        🏠 POS
    </a>
    <a href="/Home/MemberLookup" class="nav-item @(ViewContext.RouteData.Values["action"].ToString() == "MemberLookup" ? "active" : "")">
        👤 會員
    </a>
    <a href="/Home/PointsOperation" class="nav-item @(ViewContext.RouteData.Values["action"].ToString() == "PointsOperation" ? "active" : "")">
        💰 點數
    </a>
    <a href="/Home/StampCards" class="nav-item @(ViewContext.RouteData.Values["action"].ToString() == "StampCards" ? "active" : "")">
        🎫 集點卡
    </a>
    <a href="/Home/Vouchers" class="nav-item @(ViewContext.RouteData.Values["action"].ToString() == "Vouchers" ? "active" : "")">
        🎁 抵用券
    </a>
    <a href="/Admin/Dashboard" class="nav-item">
        ⚙️ 管理
    </a>
</nav>
```

---

### JavaScript 模組化

```javascript
// wwwroot/js/modules/member-context.js
// 會員上下文管理
const MemberContext = {
    get: function() {
        const data = localStorage.getItem('selectedMember');
        return data ? JSON.parse(data) : null;
    },

    set: function(memberData) {
        localStorage.setItem('selectedMember', JSON.stringify(memberData));
        this.triggerChangeEvent();
    },

    clear: function() {
        localStorage.removeItem('selectedMember');
        this.triggerChangeEvent();
    },

    triggerChangeEvent: function() {
        window.dispatchEvent(new Event('memberContextChanged'));
    }
};

// 使用範例
window.addEventListener('memberContextChanged', function() {
    const member = MemberContext.get();
    if (member) {
        updateMemberInfoDisplay(member);
    }
});
```

---

## 資料庫考量

### 新增欄位需求 (如需要)

#### Members 表
- 可能需要新增的欄位已足夠

#### PointTransactions 表
- 可能需要新增 `OperatorId` (操作人員 ID)

#### 其他考量
- 考慮增加操作日誌表 `AuditLogs`
- 考慮增加系統設定表 `SystemSettings`

---

## 總結

### ✅ 優點

1. **可維護性大幅提升**
   - 每個頁面職責單一
   - 程式碼行數合理
   - 易於定位問題

2. **使用者體驗改善**
   - 清晰的功能分類
   - 統一的導航體系
   - 更快的頁面載入

3. **開發效率提升**
   - 模組化設計
   - 共用元件復用
   - 易於團隊協作

4. **擴展性良好**
   - 新增功能有明確位置
   - 不影響現有功能
   - 支援角色權限擴展

### 📋 下一步行動

1. **確認架構規劃** - 與團隊討論並確認設計方向
2. **開始 Phase 1** - 優先重構 Points 頁面
3. **漸進式遷移** - 逐步切換到新架構,降低風險
4. **持續優化** - 根據使用者回饋持續改進

---

**文件版本：** 1.0
**最後更新：** 2024-01-20
**負責人：** Claude AI
