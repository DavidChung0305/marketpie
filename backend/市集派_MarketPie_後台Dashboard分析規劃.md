# 市集派 MarketPie：後台 Dashboard 分析與規劃

> 分析日期：2026-10-29  
> 原則：本報告依目前專案程式碼進行唯讀分析；未假設未完成功能已可用，未修改程式、資料庫或既有頁面。

## 1. 現有後台功能盤點表

| 模組 | 已確認功能 | 可做 Dashboard 統計 | 現況判定 |
|---|---|---|---|
| 會員管理 | 查詢主辦方、攤商、一般會員；停權／解除停權 | 三類帳號數、帳號狀態數、近期註冊數 | 已確認可實作 |
| 平台人員管理 | 查詢、新增、編輯 Staff | Staff 總數、角色／帳號狀態統計 | 已確認可實作 |
| 角色權限 | 權限矩陣查詢與修改 | 快速入口 | 已確認功能，非首頁優先項 |
| 市集管理 | 市集查詢、詳細、編輯、審核 | 待審核、退回補件、已通過、近期舉辦、即將截止報名 | 已確認可實作 |
| 市集分類 | 分類 CRUD | 啟用分類數 | 可實作，但管理價值低 |
| 系統公告 | 清單、新增、啟停、軟刪除 | 有效公告數、最近公告 | 已確認可實作 |
| 刊登方案／額度 | 方案管理、額度及購買紀錄 | 有效方案數、近期購買數 | 部分需新增唯讀查詢 |
| 曝光方案 | CRUD | 啟用方案數 | 可實作，但優先度低 |
| 付款紀錄 | 查詢、建立、修改、刪除 | 已付款筆數／金額、未付款筆數 | 可實作，但付款類型有定義不一致風險 |
| 客服案件 | 列表、回覆、狀態更新 | 未處理、處理中、已結案、最近案件 | 已確認可實作 |
| 前台市集／報名／攤位 | 主辦方市集、攤商報名、攤位分配、付款 API／Service | 待審核報名、已付款攤商、攤位分配進度 | 資料完整；後台尚無對應管理頁，首版不建議納入 |
| 通知／登入紀錄 | 有通知及登入紀錄資料表 | 部分近期活動 | 缺少統一後台活動查詢，待確認 |

目前 `HomeController.Index` 僅為未受保護的 Welcome 頁面，並非後台 Dashboard。

## 2. 可直接使用的資料來源

| 需求 | 現有資料表／欄位 | 現有 Service／結構 | 建議 |
|---|---|---|---|
| 使用者統計 | `Accounts.Status`、`Members`、`Organizers`、`Vendors`、`CreatedTime` | `CAdminUserService.GetUserList/SearchUsers` | Dashboard 應以 `AsNoTracking()` 聚合，不先載入完整個資清單 |
| Staff 統計 | `Staffs.RoleId`、`Staffs.CreatedTime`、`Accounts.Status` | `CAdminStaffService.GetStaffList/SearchStaffs` | 新增聚合唯讀查詢 |
| 市集審核 | `Markets.ReviewStatus`、`Status`、`StartDate`、`ApplicationEndDate`、`SubmittedTime` | `AdminMarketController` 的查詢條件 | Dashboard 主資料來源 |
| 市集狀態 | `ReviewStatus`: 0 草稿、1 待審核、2 退回修改、3 審核通過、4 審核不通過 | `AdminMarketController.GetReviewStatusText` | 新 Service 集中處理顯示文字，避免複製 Controller 私有方法 |
| 客服案件 | `SupportTickets.Status`、`CreatedTime`、`UpdatedTime`、`CategoryId` | `CSupportTicketWrap.StatusName` | 0 未處理、1 已讀、2 已回覆、3 已結案 |
| 公告 | `SystemAnnouncements.IsActive`、`IsDeleted`、起訖日 | `SystemAnnouncementService.GetAllAdminAnnouncementsAsync` | 可顯示有效數與最近 3 筆 |
| 付款 | `Payments.Amount`、`PaymentStatus`、`PaidTime`、`CreatedTime` | `CPaymentFactory.SearchPayments` | 首版僅做付款狀態與合計 |
| 刊登方案 | `ListingPlanPurchases`、`ListingCreditUsages`、`ListingPlans` | `ListingCreditService`、`CListingCreditFactory` | 全平台彙總需新增唯讀查詢 |
| 近期活動 | 市集送審、客服建立、公告建立時間 | 無統一 Service | 分成獨立清單，不宜硬湊完整系統動態 |

`OrganizerDashboardService` 是單一主辦方工作台，不能直接作為平台後台 Dashboard 使用；其攤位與報名條件可作為後續查詢的參考。

## 3. Dashboard 候選功能及成本比較

| 候選項目 | 資料來源 | 難度 | 需新增查詢 | 影響既有程式 | 優先度 |
|---|---|---:|---|---|---:|
| 待審核市集數 | `Markets.ReviewStatus = 1` | 低 | 是 | 無 | 1 |
| 即將舉辦市集 | 已通過市集、`StartDate >= Today` | 低 | 是 | 無 | 1 |
| 客服待處理數與最近案件 | `SupportTickets.Status`、`CreatedTime` | 低 | 是 | 無 | 1 |
| 主辦方／攤商／會員數 | 三種身分表與帳號狀態 | 低 | 是 | 無 | 1 |
| 市集審核狀態圖 | `Markets.ReviewStatus` 分組 | 低 | 是 | 無 | 2 |
| 有效公告／最近公告 | `SystemAnnouncements` | 低 | 少量或可重用 | 無 | 2 |
| 已付款筆數與金額 | `Payments.PaymentStatus = 1` | 低 | 是 | 無 | 2 |
| 近 30 日註冊趨勢 | 各身分 `CreatedTime` | 中 | 是 | 無 | 3 |
| 全平台待審核攤商報名 | `VendorApplications.ReviewStatus = 0` | 低 | 是 | 無 | 3 |
| 攤位分配完成度 | `MarketBooths`、報名、付款 | 中 | 是 | 無 | 有時間再做 |
| 刊登額度使用／到期 | 購買、使用、方案 | 中 | 是 | 無 | 有時間再做 |
| 付款類型營收圖 | `Payments.PaymentType` | 中 | 是 | 無 | 不建議首版 |
| 全站活動時間軸 | 多資料表／登入紀錄 | 中高 | 是 | 無 | 不建議首版 |

付款類型統計不納入首版：`CPaymentWrap` 註解與測試 SQL 對 `PaymentType` 的意義不一致，正式演示前不宜據此產出營運結論。

## 4. 最推薦的首頁配置

| 區域 | 內容 | 呈現方式 | 資料來源 |
|---|---|---|---|
| 頂部 | 待審核市集、即將舉辦市集、未處理客服案件、正常前台帳號數 | 4 張統計卡 | `Markets`、`SupportTickets`、`Accounts` 與三種身分表 |
| 中間左側 | 市集審核概況：待審核、退回修改、已通過 | 小型長條圖或圓餅圖 | `Markets.ReviewStatus` 分組 |
| 中間右側 | 最近待處理客服案件，最多 5 筆 | 表格 | `SupportTickets`，依建立時間倒序 |
| 下方左側 | 即將舉辦市集，最多 5 筆 | 表格 | 已審核通過且尚未開始的 `Markets` |
| 下方右側 | 快速入口 | 卡片／按鈕 | 指向既有市集、客服、會員、公告頁 |
| 第二階段 | 已付款筆數與總額、啟用公告數 | 補充統計卡 | `Payments`、`SystemAnnouncements` |

MVP 不需要引入新圖表套件。先以既有 Bootstrap、`_AdminLayout` 的深淺色模式、卡片與表格完成；市集圖表可作為第二階段，使用專案既有靜態 Chart.js 資源。

## 5. 四種 Staff 身分的顯示與權限建議

不可依角色名稱在前端寫死可見內容；應以資料庫中目前有效的 `RolePermissions` 為唯一依據。

| 身分 | 建議可見內容 | 後端控制 |
|---|---|---|
| 最高管理者 | 全部 Dashboard 區塊、所有快速入口 | 每區塊依實際讀取權限查詢 |
| 管理者 | 已授予讀取權限的完整營運概況 | 不因 Dashboard 取得原本沒有的操作權限 |
| 客服 | 客服待處理／近期案件；若有 `A0003R`，可見帳號概況 | 後端不可回傳市集／付款等未授權數據 |
| 一般員工 | 依實際矩陣授權顯示市集、會員、分類、方案等唯讀區塊 | `CRolePermissionService.HasPermission` 逐區塊判斷 |

建議權限對應：

- 市集資料：`A0006R`
- 會員資料：`A0003R`
- Staff 資料：`A0001R`
- 客服資料：`A0010R`
- 付款資料：`A0009R`
- 公告資料：`A0012R`
- 刊登方案／額度：`A0011R`

Dashboard Controller 可用既有讀取碼的 `PermissionMode.Any` 作入口檢查，但每個敏感區塊仍必須在後端依對應權限決定是否查詢和填入 ViewModel；不能只以 Razor 或 JavaScript 隱藏。

## 6. 建議新增的檔案及用途

- `Controllers/AdminDashboardController.cs`：繼承 `SuperController`，處理登入與既有權限驗證。
- `Services/AdminDashboardService.cs`：集中唯讀 `AsNoTracking()` 聚合查詢，不寫入資料庫。
- `ViewModels/AdminDashboard/AdminDashboardViewModel.cs`：統計卡、可見區塊旗標、清單資料。
- `ViewModels/AdminDashboard/...ItemViewModel.cs`：近期市集、客服案件等最小資料投影。
- `Views/AdminDashboard/Index.cshtml`：使用既有 `_AdminLayout`。
- 選用 `wwwroot/css/AdminDashboard.css`：僅 Dashboard 專屬樣式。

### 首頁入口前提

現有 `_AdminLayout` 的「首頁總覽」指向 `Home/Index`，而 `Home/Index` 為公開 Welcome 頁。若完全禁止修改既有 Controller 和 View，新 Dashboard 不會成為目前後台首頁，也沒有側欄入口。

需要由 `_AdminLayout` 維護者同意最小整合：將「首頁總覽」連結改為 `AdminDashboard/Index`。若此項也不允許，Dashboard 僅能以直接網址進入，不符合後台首頁目標。

## 7. 實作優先順序

1. 確認並修正既有權限套用責任歸屬，至少確認 Dashboard 所用讀取碼在正式資料庫有效。
2. 建立獨立 Dashboard Service、ViewModel、Controller，完成權限化統計卡。
3. 新增近期待處理客服案件與即將舉辦市集清單。
4. 由版型維護者接上側欄首頁入口。
5. 追加市集審核圖與快速入口。
6. 有餘裕再評估付款、刊登額度、攤位／報名進度。

### MVP

僅完成待審核市集、即將舉辦市集、未處理客服案件、使用者總覽，以及兩個近期清單。這些均是低成本、唯讀且展示價值最高的資料。

## 8. 可能的整合風險

- `AdminMarketController` 使用 `A0005R`，但資料庫權限清單中的市集查詢碼為 `A0006R`，側欄也檢查 `A0006R`；已確認存在不一致。
- `PaymentController`、`SupportTicketController`、`AdminCategoryController`、`AdminAnnouncementController`、`AdminListingPlanController`、`AdminListingCreditController`、`AdminPromotionPlansController` 等既有 Controller 目前未見 `Permission` Attribute，不應視為已完成後端授權。
- `HomeController` 未繼承 `SuperController`，目前首頁未受後台登入保護。
- `SupportTicketController.Reply` 現將 `StaffId` 寫死為 `1`；不可將案件歸屬人員作為可靠 Dashboard 指標。
- 付款類型定義不一致，首版只適合做付款狀態與合計。
- 權限矩陣可由資料庫調整，正式展示庫可能與專案 SQL 備份不同；展示前需實測四種 Staff 實際可見區塊。
- 首頁連結若需變更會碰到共同 `_AdminLayout`，應由版型負責組員集中合併。

## 9. 最終推薦方案與理由

採用「權限感知的最小營運總覽」：

- 建立獨立 `AdminDashboardController`、`AdminDashboardService`、ViewModel、View。
- 僅進行唯讀聚合查詢，不修改現有 Service、業務 Controller、資料庫或既有 View。
- MVP 顯示市集審核、近期市集、客服案件、前台帳號概況。
- 使用既有 Session、`SuperController`、`PermissionAttribute`、`CRolePermissionService`，不建立新身分系統，也不新增權限資料。
- 每個區塊均在後端依既有權限碼決定是否查詢與回傳；前端僅負責呈現。
- 首版不納入全站活動軸、付款類型營收、攤位分配進度、額度到期分析。

此方案與現有 CRUD 耦合最低、資料來源穩定且展示價值高，最適合以 2026-11-02 正式演示前可穩定完成為目標。唯一需優先協調的是首頁入口，以及既有權限代碼與 Attribute 套用的一致性。
