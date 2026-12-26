# MarketPieCore 專案摘要

> 最後更新：2026-09-17

---

## 1. 專案概覽

**名稱：** MarketPieCore / prjMarketPie  
**類型：** ASP.NET Core 10.0 MVC Web 應用程式  
**資料庫：** SQL Server（本機，資料庫名稱 `marketpiedb`）  
**ORM：** Entity Framework Core 10.0  
**UI 框架：** Bootstrap 5 + Mazer Admin Template  
**語言：** C#（nullable reference types 啟用）

**核心功能：** 市集（Market）活動管理平台，支援主辦方刊登市集、攤商申請攤位、後台審核與帳號管理。

---

## 2. 目錄結構

```
MarketPieCore/
├── slnMarketPie.slnx              Solution 檔
└── prjMarketPie/
    ├── Controllers/               10 個 Controller
    ├── Models/
    │   ├── *.cs                   45+ 實體 & 業務類別
    │   ├── Factories/             業務邏輯 (Factory pattern)
    │   └── Wraps/                 ViewModel 包裝類別
    ├── ViewModels/                12 個 ViewModel
    │   └── ListingPlan/
    ├── Views/
    │   ├── Account/               註冊流程
    │   ├── AdminCategory/         分類管理
    │   ├── AdminListingPlan/      刊登方案管理
    │   ├── AdminMarket/           市集管理（核心功能）
    │   ├── AdminPromotionPlans/   推廣方案管理
    │   ├── AdminStaff/            員工管理
    │   ├── AdminUser/             使用者管理
    │   ├── Home/                  公開頁面
    │   ├── Payment/               付款管理
    │   └── Shared/                版面配置
    ├── wwwroot/                   靜態資源
    │   └── mazer/                 Mazer Admin Template
    ├── Program.cs
    └── appsettings.json
```

---

## 3. 資料庫實體（重要）

### 使用者相關
| 實體 | 說明 |
|------|------|
| `Account` | 所有使用者的帳號（Email/Password/Status） |
| `Member` | 一般會員資料 |
| `Organizer` | 主辦方資料（公司名稱、統編等） |
| `Vendor` | 攤商資料（公司名稱、統編等） |
| `Staff` | 平台員工資料 |
| `Role` | 角色定義 |
| `AccountSuspension` | 帳號停權紀錄 |

### 市集相關
| 實體 | 說明 |
|------|------|
| `Market` | 市集主表（狀態、審核狀態、攤位費等） |
| `MarketCategory` | 市集 × 分類（多對多） |
| `MarketImage` | 市集圖片 |
| `MarketAnnouncement` | 市集公告 |
| `MarketPromotion` | 市集推廣方案綁定 |

### 攤商申請
| 實體 | 說明 |
|------|------|
| `VendorApplication` | 攤商申請單（審核流程） |
| `VendorProduct` | 攤商商品 |
| `VendorDocument` | 攤商文件 |
| `VendorRecord` | 攤商違規紀錄 |

### 方案與付款
| 實體 | 說明 |
|------|------|
| `ListingPlan` | 刊登方案（有效月數、名額配額） |
| `ListingPlanPurchase` | 方案購買紀錄 |
| `ListingCreditUsage` | 刊登點數使用紀錄 |
| `PromotionPlan` | 推廣方案（日費率） |
| `Payment` | 付款記錄 |

---

## 4. 列舉值對照（CEnums.cs）

### AccountStatus
| 值 | 中文 | 說明 |
|----|------|------|
| 0 | 正常 | 正常使用 |
| 1 | 停權 | 管理員停權 |
| 2 | 封鎖 | 登入失敗 5 次自動封鎖 |
| 3 | 停用 | 軟刪除 |

### Role
| 值 | 中文 |
|----|------|
| 1 | 最高管理者 |
| 2 | 管理者 |
| 3 | 客服 |
| 4 | 一般員工 |
| 5 | 主辦方 |
| 6 | 攤商 |
| 7 | 一般會員 |

### Market ReviewStatus
| 值 | 中文 |
|----|------|
| 0 | 草稿 |
| 1 | 待審核 |
| 2 | 要求修改 |
| 3 | 審核通過 |
| 4 | 審核拒絕 |

### Market Status
| 值 | 中文 |
|----|------|
| 0 | 未上架 |
| 1 | 已上架 |
| 2 | 已下架 |
| 3 | 已結束 |
| 4 | 強制下架 |

---

## 5. Controllers 與路由

| Controller | 路由前綴 | 主要功能 |
|-----------|---------|---------|
| `HomeController` | `/Home` | 首頁、隱私權 |
| `AccountController` | `/Account` | 主辦方/攤商/會員 註冊 |
| `AdminMarketController` | `/AdminMarket` | 市集 CRUD + 審核流程 |
| `AdminCategoryController` | `/AdminCategory` | 分類 CRUD |
| `AdminPromotionPlansController` | `/AdminPromotionPlans` | 推廣方案 CRUD |
| `AdminListingPlanController` | `/AdminListingPlan` | 刊登方案 CRUD |
| `AdminStaffController` | `/AdminStaff` | 員工管理 |
| `AdminUserController` | `/AdminUser` | 使用者（廠商/主辦方/會員）管理 |
| `AdminRoleController` | `/AdminRole` | 角色管理 |
| `testPaymentController` | `/testPayment` | 付款測試 |

---

## 6. 設計模式

| 模式 | 使用方式 |
|------|---------|
| **Wrapper Pattern** | `CMarketWrap`、`CVendorWrap` 等包裝 EF 實體，加入驗證屬性與 Display Name |
| **Factory Pattern** | `CAccountFactory`、`CAdminStaffFactory` 處理複雜物件建立與查詢 |
| **ViewModel Pattern** | `CKeywordViewModel`、`CStaffFormViewModel` 等隔離 View 與 Model |
| **Soft Delete** | 使用 Status 欄位標記停用，而非實際刪除 |
| **Audit Trail** | 大多數實體有 `CreatedTime`、`UpdatedTime` |

---

## 7. 關鍵設定

**連線字串（appsettings.json）：**
```
Data Source=.; Initial Catalog=marketpiedb; Integrated Security=True; Encrypt=False
```

**啟動埠：**
- HTTP: 5062
- HTTPS: 7271

**Session：** 使用 ASP.NET Core 內建 Session 中介軟體

**DbContext：** `MarketpiedbContext`（`Models/MarketpiedbContext.cs`）

---

## 8. 前端套件

| 套件 | 用途 |
|------|------|
| Bootstrap 5.3.8 | CSS 框架 |
| Mazer Admin Template | 後台 UI 主題 |
| DataTables.net | 表格排序/分頁/搜尋 |
| Choices.js | Select 下拉增強 |
| TinyMCE | 富文字編輯器 |
| DayJS | 日期時間處理 |
| Toastify-js | Toast 通知 |
| Bootstrap Icons / Dripicons | 圖示集 |

---

## 9. Git 分支策略

| 分支 | 用途 |
|------|------|
| `main` | 穩定版本 |
| `dev` | 整合分支 |
| `f1`~`f4` | 功能開發分支（Feature branches） |
