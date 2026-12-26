# 攤商報名流程：決策紀錄與實作計畫

> **給接手的 AI：先讀完這份，再動手。**
> 最後更新：2026-10-17（補上 10/16 的審核、繳費、快照、繳費期限進度；通知歸 f4，移出待辦）。負責人：f3（前台攤商頁面與功能）。
> 相關文件：`README.md`、`docs/STYLING.md`、`docs/API-INTEGRATION.md`。

## 0. 工作規則（使用者要求，務必遵守）

- **先說明要做什麼，經使用者同意才動手。** 決策問題要一次問完、得到回答後才能改程式或資料庫。
- 給建議時附上理由，讓使用者選；不要自己替使用者決定範圍。
- 資料庫的修改一律寫成 `Database/` 底下可重複執行的 SQL 腳本並 commit，因為每台電腦的資料庫是各自獨立的。
- 對應分類或文件時**用名稱查 ID，不寫死數字**：新分類的 ID 是自動編號，各電腦可能不同。
- 不要隨意修改組員負責的檔案；非改不可時先告知使用者。

## 1. 專案位置

| 項目 | 位置 |
|---|---|
| 前端 | `vue-marketpie`（GitHub：MarketPieCoreFrontend），分支 `f3` |
| 後端 | `prjMarketPie`（GitHub：MarketPieCore），分支 `f3`；ASP.NET Core 10 + EF Core |
| 資料庫 | SQL Server 本機，資料庫名稱 `marketpiedb` |
| 開發連線 | Vite proxy 把 `/api`、`/uploads` 轉到後端 `http://localhost:5062`；前端 API 一律透過 `src/services/http.js` |

組員分工：f1 帳號／註冊／登入、f2 主辦方與市集、`CheckoutView` 由付款負責人製作、**通知由 f4 負責**（2026-10-17 確認）。

## 2. 目前進度

### 2026-10-17 負責功能總覽（對照程式碼整理，未重新跑瀏覽器測試）

| 項目 | 狀態 | 說明 |
|---|---|---|
| 攤商資料、商品資料 | ✅ 完成 | `GET`／`PUT /api/vendor/stall`，商品和攤位資料整包儲存 |
| 我的文件 | ✅ 完成 | `/api/vendor/documents` |
| 活動報名 | ✅ 完成 | 10/16 起送出時保存報名快照；自訂欄位不做（2026-10-25 確認） |
| 我的申請 | ✅ 完成 | 主辦方審核 API 已由 f2 完成（10/15）；待繳費時「前往繳費」連到 `#/checkout?orderId={報名ID}`；顯示繳費期限，逾期說明攤位已釋出、可重新報名。主辦方公布攤位安排後顯示攤位編號與配置圖（2026-10-25） |
| 探索市集、公開活動詳情、特色品牌 | ✅ 完成 | 都用後端 API |
| 收藏市集 | ✅ 完成 | 會員與攤商都能收藏，見下方 10/15 |
| 行事曆與公告 | ✅ 完成 | 見下方 10/15 |

**下一步（依優先順序）**
1. 結帳檢查（付款負責人的檔案，先討論）：`PaymentService.CreateEcPayCheckoutAsync` 只擋不是自己的、已付款的報名，**沒有擋未審核通過（`ReviewStatus` 不是 1）和逾期（`ReviewStatus` 3）**，逾期釋出名額的報名直接打 API 還能付款
2. ~~攤位分配~~ ✅ 完成（2026-10-25）：f2 的排攤位頁已接 API，主辦方公布後攤商看得到攤位編號；我的申請、報名詳情、總覽「需要處理」都會顯示，報名詳情另有攤位配置圖連結（`VendorApplicationMarketDTO.boothLayoutUrl`）

**不做**：
- 收藏市集的異動／取消通知等任何通知功能，是 f4 的工作（2026-10-17 確認）。已完成的收藏市集活動提醒（類型 4）、品牌通知（類型 5～7）、小鈴鐺保留不動。
- 報名自訂欄位：報名表維持固定欄位（2026-10-25 確認）。

### 2026-10-14 負責功能總覽（歷史紀錄，已由上方 10/17 取代）

| 項目 | 狀態 | 說明 |
|---|---|---|
| 攤商資料 | ✅ 完成 | 品牌、負責人、電話、Email（唯讀）、分類、介紹、大頭照、攤位照片；`GET`／`PUT /api/vendor/stall` |
| 商品資料 | ✅ 大致完成 | 新增、修改、移除、名稱、介紹、價格、照片；和攤位資料同一支 API 整包儲存，在「我的攤位」裡編輯，沒有獨立頁 |
| 活動報名 | 🟡 | 帶入攤商資料、選分類、商品說明／用電／特殊需求、必填驗證、重複報名、應附文件檢查（可在報名頁補上傳）、送出、取消都完成。**自訂欄位沒做**：欄位固定，資料庫沒有對應的表 |
| 我的申請 | 🟡 | 列表、狀態篩選、詳情、進行中／歷史分頁、審核結果與退件原因、付款狀態、攤位編號欄位都有。**缺：** 主辦方審核報名 API（報名會一直停在審核中）；待繳費時沒有連到 `#/checkout?orderId={報名ID}`，詳情頁文字還是匯款版；`OrganizerBoothAssignmentView` 還是假資料，攤位編號一直是「尚未安排」 |
| 探索市集 | ✅ 完成 | `GET /api/markets`；關鍵字、城市／日期／分類篩選、排序、清除條件、無結果提示 |
| 公開活動詳情 | 🟡 | `GET /api/markets/{id}`；圖片、介紹、時間地點、招募資訊、參與品牌、依狀態變化的報名按鈕都完成。收藏 10/15 已接後端（見下方） |
| 特色品牌 | ✅ 完成 | `GET /api/brands`；列表、介紹、圖片、品牌詳情的即將出攤／出攤紀錄連到活動頁；不顯示價格 |

**下一步（依優先順序）**
1. 報名審核 API：和 f2 確認誰寫；來不及可以由 f3 先寫「主辦方審核報名」給他們接
2. 繳費入口（攤商端可以直接做）：詳情頁加「前往繳費」、改掉匯款文字；請付款負責人讓後端結帳擋未審核通過的報名
3. 攤位分配：等主辦方排攤位頁接 API，攤商端不用改
4. 收藏市集的異動／取消通知：要和組員討論
5. 自訂欄位：要新增資料表並改主辦方建立市集頁，範圍大，先和組員確認還要不要做

### 已完成並 push

**後端 `f3`**
- `Database/20261006_UpdateCategories.sql`：分類擴充為 25 個，`Categories` 新增 `CategoryGroup` 欄位
- `Database/20261006_AddDocumentTypes.sql`：新增 `DocumentTypes`、`CategoryRequiredDocuments`，`VendorDocuments` 新增欄位
- 模型：`Category.CategoryGroup`、`DocumentType`、`CategoryRequiredDocument`、`VendorDocument.DocumentTypeId/DocumentNo`

**前端 `f3`**
- 攤商頁面搬到 `src/views/vendor/`（`VendorDashboardView`、`VendorProfileView`、`VendorApplyListView`、`VendorApplyDetailView`）
- 「我的攤位」分類改用 `GET /api/CategoryApi` 讀資料庫（`src/services/categoryService.js`）
- 上一版的報名流程**草稿**（commit「攤商報名流程草稿（待重寫）」），處理方式見第 6 節第 5 步

### 2026-10-07 完成，已 push

**後端 `f3`**：第 6 節第 1～4 步
- `Database/test/TestMarketForApply.sql`：報名流程測試市集（重跑會重設報名期間、清掉報名）
- 文件 API：`VendorDocumentsController`、`VendorDocumentService`、`DocumentFileService`（檔案在 `App_Data/vendor-documents`，不進版控）
- 報名 API：`GET /api/applications/form/{marketId}`、`POST`、`DELETE /api/applications/{id}`；`GET /api/CategoryApi` 多回傳 `categoryGroup`
- 主辦方讀文件：`[OrganizerAuthorize]`、`OrganizerApplicationDocumentsController`
- 以 curl 實測：欄位錯誤 400、條件不符 409、權限 403／404 都符合第 6.1 節

**前端 `f3`**：第 6 節第 5～7 步
- 移除註冊頁、繳費頁草稿，還原 `LoginView`、`MarketDetailView`
- 新增「我的文件」頁（`/vendor/documents`）與共用元件 `DocumentItem`；「我的攤位」分類依群組分區
- 重寫報名頁 `VendorApplyFormView`；報名詳情可以取消報名
- 以瀏覽器實測：上傳文件（含中文檔名、假 PDF 被擋）、報名頁直接補文件、送出、重複報名提示、取消報名

### 2026-10-08 完成，已 push：「我的申請」歷史紀錄（見第 6.2 節）

- 後端：`VendorApplicationMarketDTO` 新增 `state`；歷史紀錄不能取消報名（409 `marketEnded`）；測試資料 `Database/test/TestApplyHistory.sql`
- 前端：「我的申請」分成進行中／歷史紀錄分頁；報名詳情與總覽配合調整

**另外**：桌面的 `攤商應附文件_資料庫更新_20261006.sql` 是 10/6 兩支腳本的合併版，給組員用 LINE 執行（不在 repo）

### 2026-10-13 合併 origin/dev（前後端 `f3` 都已快轉到 dev，未 push）

組員的新功能進來了，和攤商報名有關的部分：
- **主辦方市集 API**（`OrganizerMarketsController`、`OrganizerMarketService`）：建立草稿、修改草稿、送審、上下架、攤位編號、攤位配置圖；前端 `organizerMarketService.js` 與主辦方建立／編輯／詳情／列表頁已串接
- **付款**（`PaymentApiController`、`PaymentService`、`EcPayService`）：綠界信用卡付款，攤位費用 `applicationId` 結帳，刊登方案用 `planId`；前端 `CheckoutView`、`PaymentResultView`
- **客服單**（`SupportTicketApiController`）：前端 `CustomerServiceView`
- **資料表**：新增 `MarketBooths`、`MarketChangeRequests`；`Markets` 為了存草稿，日期、地點、攤位費、攤位數、招募條件、聯絡 Email 都改成可空，另加 `SubmittedTime`；`Vendors.CategoryID` 改成可空；新增 sequence `SeqMarketNo`（市集編號 `MKT00000001`）
- 這些資料庫變更**沒有附 SQL 腳本**，見下方「換電腦後要做」第 4 步

### 2026-10-15 攤商行事曆、公告與會員通知（前後端 `f3` 已 commit，未 push）

**決策**：會員追蹤品牌後，攤商新增行程、發公告、臨時不出攤都會通知；平台市集的臨時不出攤另外通知收藏該場的會員（收藏功能先不做，只建 `MemberMarketFavorites` 表）。行事曆＝報名通過且已付款的平台市集（自動帶入）＋攤商自填的平台外行程。臨時不出攤不改報名與付款資料，也不通知主辦方。

- 資料庫：`Database/20261015_AddVendorCalendar.sql`（桌面另有給組員的 `攤商行事曆_資料庫更新_20261015.sql`）；`Notifications.NotificationType` 1～4 是種子資料用掉的，品牌通知用 5 新行程、6 公告、7 臨時不出攤
- 後端：`VendorCalendarController`、`NotificationsController`、`BrandsController` 新增行事曆／公告／追蹤；`VendorCalendarService`、`NotificationService`；`[MemberAuthorize]`
- 前端：攤商後台「行事曆與公告」（`/vendor/calendar`）；品牌詳情加追蹤按鈕、出攤行事曆、品牌公告；市集詳情的參與品牌標「本場暫停出攤」；Header 小鈴鐺在一般會員登入時改顯示品牌通知（`MemberNotificationPopover`、`memberNotification` store），主辦方的 `NotificationPopover` 與假資料不動
- 測試資料：`Database/test/TestVendorCalendar.sql`，建立測試會員 `member.calendar@marketpie.local`、測試攤商 `vendor.calendar@marketpie.local`（密碼都是 `test1234`）、攤商 7 已付款的測試市集，並重建小山甜點的示範行程與公告

### 2026-10-15 收藏市集與活動提醒（原 f1 的收藏與通知改由 f3 負責；前後端 `f3` 已 commit，未 push）

**決策**：一般會員和攤商都能收藏（會員存 `MemberMarketFavorites`、攤商存 `VendorMarketFavorites`），主辦方看不到愛心；沒登入按愛心會導去登入，登入回原頁後自動收藏；收藏不再存 localStorage。收藏的市集開始前 4 天發一次「收藏的市集即將開始」（NotificationType 4），4 天內才收藏的當下補發。「我的收藏」放在會員中心 `/member/favorites` 與攤商後台 `/vendor/favorites`（同一個 `FavoritesView`），舊網址 `/favorites` 依身分轉址。攤商的小鈴鐺也改接後端通知，主辦方不動。收藏市集異動、取消的通知不做（通知是 f4 的工作，2026-10-17 確認）。

- 資料庫：不用改（兩張收藏表都已存在）
- 後端：`FavoritesController`（`api/favorites/markets`）、`FavoriteService`、`MarketReminderService`＋`MarketReminderBackgroundService`（每小時，寫法同組員的 `ExpiryBackgroundService`）、`[MemberOrVendorAuthorize]`；`NotificationsController` 開放攤商；`MarketPublicService` 抽出 `ToListItemsAsync` 給收藏頁共用
- 前端：`favoriteService.js`；`market` store 的 `favorites` 改成後端 ID、`save` 改呼叫 API（移除 `savedMarkets`）；`FavoritesView` 改寫；`MarketCard`、市集詳情對主辦方隱藏愛心；`VendorSidebar` 加「收藏的市集」；`AppHeader` 攤商也用 `MemberNotificationPopover`、主辦方不顯示愛心（要告知 Ellen／eddie）；router 恢復 `/favorites`（轉址）並啟用 f1 預留的 `my-favorites`

### 2026-10-16 報名快照、前往繳費、繳費期限（前後端 `f3` 已 commit，已合併進 dev）

組員同時完成：主辦方報名管理列表、詳情、已讀、審核 API（`/api/organizer/applications`，Ellen）與前端串接。

- **前往繳費**：報名詳情在待繳費時顯示「前往繳費」，連到 `#/checkout?orderId={報名ID}`（綠界），移除匯款版文字
- **報名快照**：`VendorApplications` 新增 `SubmittedSnapshot`（`Database/20261016_AddApplicationSnapshot.sql`），送出時保存攤位資料、商品、文件複本；主辦方文件 API 與攤商報名詳情都改看快照；新增 `GET /api/applications/{id}/documents/{documentTypeId}/file`；後端啟動時替舊報名補建快照（`ApplicationSnapshotService`）
- **繳費期限**：`PaymentDeadlineService`＋每小時的背景工作。期限是審核通過當天算第 1 天、第 5 天 23:59，不晚於市集開始前 5 天、不早於審核當天（10/17 依 f2 時程規格 v1.1 把上限從「開始前一天」改成「開始前 5 天」）；超過期限 30 分鐘才把報名標成 `ReviewStatus 3`（逾期）並釋出名額，逾期的報名可以重新報名同一場。`VendorApplicationDTO` 新增 `paymentDeadline`，`paymentStatus` 多一種 `expired`；前端「我的申請」與報名詳情顯示期限與逾期說明

### 換電腦後要做

1. 前後端都切到 `f3` 並 `git pull`
2. 依序執行 `Database/20261006_UpdateCategories.sql`、`Database/20261006_AddDocumentTypes.sql`、`Database/20261015_AddVendorCalendar.sql`、`Database/20261016_AddApplicationSnapshot.sql`、`Database/20261019_AddNotificationAnnouncement.sql`、`Database/20261019_AddBoothAssignmentAndMustChangePassword.sql`（都可重複執行；10/19 第一支沒跑的話，後端讀寫通知會出現「無效的資料行名稱 VendorAnnouncementID」；第二支補 dev 沒附腳本的攤位安排與改密碼欄位，沒跑的話市集列表等 API 會出現「無效的資料行名稱 BoothAssignmentStartedAt」）；要測行事曆與通知再執行 `Database/test/TestVendorCalendar.sql`；要測報名再執行 `Database/test/TestMarketForApply.sql`，用 `#/vendor/apply/{市集ID}` 進入；要測歷史紀錄再執行 `Database/test/TestApplyHistory.sql`（預設攤商 VendorID 7，其他電腦要改腳本開頭的 @vendorId）
3. 若該電腦的攤商 `Vendors.RoleID` 還是 3（舊代碼），角色資料是舊的：`Roles` 要改成 1 最高管理者、2 管理者、3 客服、4 一般員工、5 主辦方、6 攤商、7 一般會員，並把 `Organizers` 2→5、`Vendors` 3→6、`Members` 4→7。組員的資料庫本來就正確，所以這支腳本沒有放在 repo
4. 確認 2026-10-13 合併進來的資料表變更（dev 沒有附腳本）：`MarketBooths`、`MarketChangeRequests` 兩張表存在；`Markets` 有 `SubmittedTime`，草稿用到的欄位可空；`Vendors.CategoryID` 可空；有 sequence `dbo.SeqMarketNo`。缺的部分可以參考：
   ```sql
   IF COL_LENGTH('dbo.Markets','SubmittedTime') IS NULL
       ALTER TABLE dbo.Markets ADD SubmittedTime datetime NULL;
   ALTER TABLE dbo.Vendors ALTER COLUMN CategoryID int NULL;
   IF NOT EXISTS (SELECT 1 FROM sys.sequences WHERE name = 'SeqMarketNo')
       CREATE SEQUENCE dbo.SeqMarketNo AS bigint START WITH 1 INCREMENT BY 1 MINVALUE 1 MAXVALUE 99999999;
   ```

## 3. 範圍

- **這次只做到「報名送出」為止。**
- 不做：註冊（f1 全權決定）、繳費、社群連結（FB／IG）、主辦方端畫面（f2）、依市集規模的文件（第二階段）。

## 4. 已確認的決策

### 報名流程

1. 主辦方建立市集時勾選招募分類（**已存在**：`MarketCategories`）
2. 攤商在報名頁選 1 個分類：從「我的攤位分類」與「市集招募分類」的**交集**中選（存在 `VendorApplications.CategoryID`）
3. 系統依分類查出應附文件，比對攤商已上傳的文件：已上傳／已過期／未上傳；缺少的可以直接在報名頁上傳
4. 送出前顯示確認視窗；後端再檢查一次條件後寫入 `VendorApplications`

**擋報名的條件（後端都要檢查）**
- 不在報名期間（`Markets.ApplicationStartDate`～`ApplicationEndDate`）
- 市集不是「已上架且審核通過」（`Markets.Status = 1` 且 `ReviewStatus = 3`）
- 重複報名同一場（資料庫沒有限制，程式要檢查）
- 攤位已滿：占用名額的報名數 ≥ `BoothLimit`；占用名額＝審核通過（`ReviewStatus` 1）且沒有退款，逾期（3）與已退款不占名額（10/17 依 f2 時程規格 v1.1，`VendorApplicationService.OccupyingBooths`）
- 攤位資料不完整：品牌名稱、負責人、電話、品牌介紹、大頭照、至少 1 個分類、攤位照片至少 3 張、至少 1 項商品（和 `VendorStallUpdateDTO` 的驗證一致）
- 該分類的**必附**文件缺少或已過期

**其他**
- 招募條件 `Markets.RecruitmentRequirements` 顯示在報名頁，要勾選「我已閱讀」才能送出（只在前端檢查，資料庫沒有欄位）
- 「待審核」時可以取消報名，取消就刪除這筆資料（目前沒有「已取消」狀態）
- 報名編號格式比照現有資料：`APP` + `yyMMdd` + 4 位流水號，例如 `APP2609070007`

### 文件

- **一種文件一筆資料**，不做「很多欄位的寬表」。原因：新增文件類型只要新增一列，不用改資料表與程式。
- **攤商種類＝現有的 `Categories` 分類**。
- **主辦方建立市集時只選招募分類，不選文件**（2026-10-08 再次確認）：應附文件全部由攤商端依分類決定（`CategoryRequiredDocuments`），主辦方依市集加要求文件（`MarketRequiredDocuments`）不排進目前範圍。
- **文件跟著攤商**：上傳一次，所有市集通用；同一攤商同一種文件只保留一份，重新上傳就是更新。
- **第一版由主辦方在審核報名時看文件**，平台員工不審核（`VerificationStatus`、`StaffID` 欄位保留但不使用）。
- 文件有 `ExpiryDate` 且早於今天，視為已過期，等同沒有上傳。
- **必附**＝法規強制，沒有就不能送出；**選附**＝市集常要求，會顯示但不上傳也能送出。
- **所有文件都存在不公開的資料夾**（不放 `wwwroot`），只能透過檢查權限的 API 讀取：本人，以及這筆報名所屬市集的主辦方。
- 檔案接受 jpg、png、webp、PDF，上限 5MB。
- 攤商後台新增「我的文件」頁，可以查看、更新文件。
- 原始檔名存在 `VendorDocuments.DocumentName`（最多 50 字，只用來顯示）；實際存檔用後端產生的檔名。

### 其他

- 25 個分類在畫面上**依群組分區顯示**；`GET /api/CategoryApi` 要多回傳 `categoryGroup`（f2 的檔案，只新增欄位）。
- 市集詳情頁（`MarketDetailView`）2026-10-13 起改用公開 API `GET /api/markets/{id}`（f3 幫 f2 寫）。報名頁不依賴它，改用攤商專用的「報名表資料」API。

## 5. 資料表現況

### 分類（`Categories`，啟用 25 個）

| 群組 | 分類 |
|---|---|
| 文創手作 | 其他手作設計、手作飾品與配件、原創插畫與印刷周邊、香氛蠟燭與擴香、手工皂與保養品、工藝與生活器皿、皮革與布藝手作 |
| 美食餐飲 | 手作甜點與烘焙、咖啡茶飲與軟性飲料（不含酒類）、餐車與行動攤車、在地特色小吃 |
| 小農特產 | 生鮮蔬果、小農加工品、茶葉與咖啡豆 |
| 古董二手 | 古著與二手衣物、古玩與懷舊雜貨、西洋古董與底片相機 |
| 體驗服務 | 植栽與綠意、身心靈與占卜、現場 DIY 體驗教學 |
| 其他 | 生活雜貨、寵物用品（非食品）、服飾配件（非手作）、寵物食品、包裝食品與伴手禮 |

- 不收：現場按摩、酒類。
- 既有 ID 1～6 只改名不刪除（市集、攤位、報名都有用到）；ID 7「舊分類測試」原本就停用。

### 文件類型（`DocumentTypes`）

| ID | 文件 | 填字號 | 填期限 | 個資 | 階段 |
|---|---|---|---|---|---|
| 1 | 食品業者登錄 | ✔ | | | 第一版 |
| 2 | 健康檢查證明 | | ✔ | ✔ | 第一版 |
| 3 | 產品責任險投保證明 | ✔ | ✔ | | 第一版 |
| 4 | 寵物食品申報 | ✔ | | | 第一版 |
| 5 | 化粧品產品登錄 | ✔ | | | 第一版 |
| 6 | 有機驗證證書 | ✔ | ✔ | | 第一版 |
| 7～10 | 商業登記、負責人身分證明、減免資格證明、營運事實證明 | | | | 第二階段（依市集要求） |

### 分類 → 應附文件（`CategoryRequiredDocuments`）

| 分類 | 必附 | 選附 |
|---|---|---|
| 手作甜點與烘焙、咖啡茶飲與軟性飲料、餐車與行動攤車、在地特色小吃 | 食品業者登錄 | 健康檢查、產品責任險 |
| 小農加工品、茶葉與咖啡豆、包裝食品與伴手禮 | 食品業者登錄 | 產品責任險 |
| 寵物食品 | 寵物食品申報 | 產品責任險 |
| 手工皂與保養品 | 化粧品產品登錄 | — |
| 生鮮蔬果 | — | 有機驗證 |
| 其餘分類 | — | — |

### `VendorDocuments`

- 新增 `DocumentTypeID`（對應 `DocumentTypes`）、`DocumentNo`（字號／保單號碼）
- 舊的文字欄位 `DocumentType` 保留（NOT NULL），新增資料時填文件類型名稱
- 唯一索引 `UX_VendorDocuments_Vendor_Type`：(VendorID, DocumentTypeID)

### 相關狀態代碼

- `VendorApplications.ReviewStatus`：0 待審核、1 通過、2 未通過
- `Markets.Status`：0 尚未上架、1 已上架、2 已下架、3 已過期、4 強制下架
- `Markets.ReviewStatus`：0 草稿、1 待審核、2 退回修改、3 審核通過、4 審核不通過
  - 主辦方建立草稿時 `Status = 0`、`ReviewStatus = 0`；送審改 `ReviewStatus = 1` 並記錄 `SubmittedTime`；審核通過後主辦方可以自行下架（`Status` 1→2）或重新上架（2→1）
  - 草稿的日期、攤位費、攤位數可以是空的；報名檢查只對「已上架且審核通過」的市集，所以不受影響
- `Payments.PaymentType`：1 攤位租金、3 刊登方案；`Payments.PaymentStatus`：0 未付款、1 已付款，其他為付款失敗；綠界付款寫入 `PaymentMethod = 1` 信用卡。攤位費付款成功後回寫 `VendorApplications.PaymentId`
- 角色 `CEnums.Role`：1～4 後台，5 主辦方、6 攤商、7 一般會員；前端 `auth.js` 以 6 判斷攤商

## 6. 實作計畫（2026-10-07 全部完成，見第 2 節）

### 後端（`f3`）

1. **測試資料**：新增 `Database/test/TestMarketForApply.sql`（開頭註明僅供測試，可重複執行）
   - 新增「報名流程測試市集」：主辦方 1、已上架且審核通過、報名期間今天起 30 天、攤位 5 攤
   - 招募分類：其他手作設計、寵物用品（非食品）、手作甜點與烘焙、手工皂與保養品
   - 使用者的測試攤商（`Vendors.VendorID = 7`「測試用」）分類是其他手作設計、寵物用品，攤位資料已完整，可以直接測「不用附文件」；在「我的攤位」加食品或手工皂分類即可測文件流程
2. **文件 API**（新增 `VendorDocumentService`、`VendorDocumentsController`，掛 `[VendorAuthorize]`）
   - `GET /api/vendor/documents`：依我的攤位分類列出需要的文件與狀態
   - `PUT /api/vendor/documents/{documentTypeId}`：multipart 上傳或更新（檔案、字號、期限）
   - `DELETE /api/vendor/documents/{documentTypeId}`
   - `GET /api/vendor/documents/{documentTypeId}/file`：只有本人
   - 檔案存在 ContentRoot 底下不公開的資料夾（不放 `wwwroot`），檔名由後端產生；檢查檔頭確認真的是圖片或 PDF（比照 `ImageUploadService`）
3. **報名 API**（擴充 `VendorApplicationService`、`VendorApplicationsController`）
   - `GET /api/applications/form/{marketId}`：市集摘要、招募條件、報名期間、剩餘攤位數、可選分類、每個分類的應附文件與狀態、能否報名與原因
   - `POST /api/applications`：`{ marketId, categoryId, productDescription, needElectricity, electricityNote, specialRequest }`，檢查第 4 節所有條件
   - `DELETE /api/applications/{id}`：只有待審核可以取消
   - `GET /api/CategoryApi` 多回傳 `categoryGroup`
   - 報名期間：`ApplicationStartDate` 當天 00:00 起，到 `ApplicationEndDate` **當天結束**（23:59:59）為止
   - 報名編號：`VendorApplications.ApplicationNo` 原本就有唯一索引 `IX_VendorApplications`；同時送出撞號時重新取號再存
   - 給主辦方（f2 接畫面）：見第 4 步
4. **主辦方讀文件**（2026-10-07 確認：由 f3 寫 API，f2 在「報名詳細」頁 `OrganizerApplicationDetailView` 呼叫）
   - 新增 `API/Filters/OrganizerAuthorizeAttribute.cs`：比照 `VendorAuthorizeAttribute`，只放行角色 5 主辦方；f2 的主辦方 API 直接沿用，不另寫一份
     - 2026-10-13 現況：付款的主辦方 API 有掛 `[OrganizerAuthorize]`；主辦方市集（`OrganizerMarketsController`）和上傳（`OrganizerUploadsController`）沒有掛，是在 action 裡自己查登入與主辦方
   - 新增 `OrganizerApplicationDocumentsController`，掛 `[OrganizerAuthorize]`：
     - `GET /api/organizer/applications/{id}/documents`：這筆報名的分類應附的文件與狀態
     - `GET /api/organizer/applications/{id}/documents/{documentTypeId}/file`
   - 只有這筆報名所屬市集的主辦方能讀（`Markets.OrganizerID` 是自己），否則回 404；也只能讀這筆報名的分類應附的文件
   - **不放在 `VendorApplicationsController`**：它在 class 上掛了 `[VendorAuthorize]`，主辦方會被擋（403）；而且 `/api/applications/{id}` 的 id 是「攤商自己的報名」，主辦方的 id 是「報到我市集的報名」，權限不同不要混在同一個前綴
   - `/api/organizer/applications` 這個前綴和 f2 共用：f2 的報名列表、審核 API 放在 f2 自己的 controller，網址不重複即可

### 6.1 DTO 設計（2026-10-07 確認）

**慣例（沿用後端現有寫法）**
- DTO 放在 `DTO/`；回應用 `XxxDTO`，請求用 `XxxCreateDTO`／`XxxUpdateDTO`／`XxxUploadDTO`
- 請求 DTO 用 DataAnnotations 寫中文錯誤訊息，長度依資料庫欄位
- JSON 欄位是 camelCase；狀態用英文字串（例如 `pending`、`missing`）；前端直接用後端欄位名稱，不另外轉換
- 日期：後端回 ISO 字串；前端送 `yyyy-MM-dd`

**錯誤格式**
- 欄位格式錯誤：400，`ApiValidationResponse`（`errors` 的 key 是 camelCase，例如 `expiryDate`），前端顯示在欄位下方
- 報名條件不符（不在期間、重複、已滿、資料不完整、缺文件）：409，ProblemDetails 的 `title` 是訊息，`code` 是原因代碼（見下方 `blockers`），前端顯示整條訊息
- 找不到或不是自己的資料：404

**檔案網址**：後端在 DTO 回傳 `fileUrl`，前端不自己組網址。攤商拿到 `/api/vendor/documents/{documentTypeId}/file`，主辦方拿到 `/api/organizer/applications/{id}/documents/{documentTypeId}/file`。

**1. `GET /api/CategoryApi` → `CategoryOptionDTO`**（f2 的檔案，只新增欄位）

```json
{ "categoryId": 8, "categoryName": "手作甜點與烘焙", "categoryGroup": "美食餐飲" }
```

**2. `DocumentStatusDTO`**：「我的文件」、報名頁、主辦方讀文件共用同一個格式

```json
{
  "documentTypeId": 1,
  "name": "食品業者登錄",
  "description": "食品業者登錄字號（食品販售依法必須登錄）",
  "needNumber": true,
  "needExpiry": false,
  "isRequired": true,
  "categories": ["手作甜點與烘焙"],
  "status": "missing | uploaded | expired",
  "documentNo": null,
  "expiryDate": null,
  "uploadedTime": null,
  "fileName": null,
  "fileType": "image | pdf | null",
  "fileUrl": null
}
```

- `categories`：哪些分類需要這份文件（「我的文件」用；報名頁只看選定的分類）
- `fileName`：上傳時的原始檔名（`VendorDocuments.DocumentName`）
- `GET /api/vendor/documents` 回 `DocumentStatusDTO[]`；`GET /api/organizer/applications/{id}/documents` 也回 `DocumentStatusDTO[]`

**3. `PUT /api/vendor/documents/{documentTypeId}` → `VendorDocumentUploadDTO`**（multipart，`[FromForm]`）

| 欄位 | 規則 |
|---|---|
| `file` | 第一次上傳必填；之後只改字號或期限時可不附。jpg／png／webp／pdf，上限 5MB，檢查檔頭 |
| `documentNo` | 最多 50 字；文件類型 `NeedNumber` 為 true 時必填（Service 檢查） |
| `expiryDate` | `yyyy-MM-dd`；`NeedExpiry` 為 true 時必填，且不能早於今天 |

成功回更新後的 `DocumentStatusDTO`。`DELETE` 成功回 204。

**4. `GET /api/applications/form/{marketId}` → `ApplyFormDTO`**

```json
{
  "market": {
    "id": 12, "name": "…", "city": "…", "address": "…",
    "startDate": "…", "endDate": "…",
    "applicationStartDate": "…", "applicationEndDate": "…",
    "boothFee": 800, "boothLimit": 5, "remainingBooths": 3,
    "posterUrl": null, "recruitmentRequirements": "…"
  },
  "marketCategoryNames": ["其他手作設計", "寵物用品（非食品）"],
  "categories": [
    {
      "categoryId": 3, "categoryName": "其他手作設計", "categoryGroup": "文創手作",
      "documents": [],
      "canApply": true
    }
  ],
  "canApply": true,
  "blockers": [{ "code": "stallIncomplete", "message": "攤位照片至少 3 張" }],
  "existingApplicationId": null
}
```

- `categories`：只放「我的攤位分類」∩「市集招募分類」，每個分類附自己的文件清單，切換分類不用再打 API；`canApply` 為 false 代表該分類有必附文件缺少或過期
- `marketCategoryNames`：交集是空的時候提示「這場市集招募的是…」
- `blockers[].code`：`notInPeriod`、`marketUnavailable`、`alreadyApplied`、`full`、`stallIncomplete`、`noMatchingCategory`；POST 回 409 時的 `code` 用同一組，另外加 `documentMissing`
- `existingApplicationId`：已報名時給前端連到報名詳情

**5. `POST /api/applications` → `VendorApplicationCreateDTO`**

| 欄位 | 規則 |
|---|---|
| `marketId`、`categoryId` | 必填 |
| `productDescription` | 必填，最多 500 字 |
| `needElectricity` | bool |
| `electricityNote` | 最多 300 字；需要用電時必填 |
| `specialRequest` | 最多 300 字 |

成功回 201 與現有的 `VendorApplicationDTO`。「我已閱讀」只在前端檢查，不在 DTO。

**6. `DELETE /api/applications/{id}`**：成功回 204；不是待審核回 409。現有 `VendorApplicationDTO` 不用改（已有分類名稱，能否取消由前端看 `reviewStatus === "pending"`）。

### 前端（`f3`）

5. **整理草稿**
   - 刪除 `RegisterView.vue`、`vendor/VendorPaymentView.vue` 與其路由（`register`、`myapply-payment`）
   - `LoginView.vue` 的「註冊帳號」、`MarketDetailView.vue` 的報名按鈕還原成原本的樣子（組員的檔案）
   - `VendorApplyDetailView.vue` 移除「前往繳費」
6. **我的攤位、我的文件**
   - `VendorProfileView.vue` 的分類改成依群組分區
   - 新增 `vendor/VendorDocumentsView.vue`（路由 `/vendor/documents`），Sidebar 加入「我的文件」
7. **報名頁、報名詳情**
   - 重寫 `vendor/VendorApplyFormView.vue`（路由 `vendor-apply`，`/vendor/apply/:marketId`）：市集摘要與招募條件 → 選分類 → 文件清單（必附／選附，可直接上傳）→ 商品說明、用電、特殊需求 → 勾選已閱讀 → 確認視窗 → 送出；不能報名時顯示原因
   - `VendorApplyDetailView.vue`：待審核時顯示「取消報名」，並顯示報名的分類
   - 報名頁入口：探索市集 → 市集詳情的「我要報名出攤」（2026-10-13 起是真資料）；也可以直接輸入網址 `#/vendor/apply/{市集ID}`

每一步建置成功、實際測試後再 commit；全部完成並經使用者確認後再 push。

### 6.2 「我的申請」歷史紀錄（2026-10-08 確認並完成）

**決策**
- 歷史紀錄＝**市集已結束或下架**的報名，不是單筆報名的狀態時間軸
- 由後端判斷，`VendorApplicationMarketDTO` 新增 `state`：
  - `removed`：`Markets.Status` 是 2 已下架或 4 強制下架（優先判斷）
  - `ended`：`Status` 是 3 已過期，或今天已過 `EndDate` 當天
  - `open`：其他；只有 `open` 算進行中
- 「我的申請」上方切換「進行中／歷史紀錄」，網址 `?tab=history`；列表只打一支 `GET /api/applications`，前端依 `market.state` 分
- 歷史紀錄只顯示最後結果，依序判斷：未通過 → 已退款 → 市集已下架 → 已參加（已繳費）→ 未完成（市集結束時還在待審核或待繳費）；排序是最近結束的市集在前
- 歷史紀錄不能取消報名：前端不顯示按鈕，`DELETE /api/applications/{id}` 回 409，`code` 是 `marketEnded`
- 總覽的報名統計只算進行中，另加一格「歷史紀錄」連到 `?tab=history`；「最近報名」仍列全部
- 取消報名維持刪除資料，不保留「已取消」紀錄

**`VendorApplicationDTO.market` 新增欄位**

```json
{ "market": { "id": 12, "name": "…", "endDate": "…", "state": "open | ended | removed" } }
```

## 7. 待和組員確認

| 對象 | 事項 |
|---|---|
| f1 | 攤商註冊 API 的格式與時程（全權由 f1 決定）；統一編號目前後端驗證為必填，是否改成選填 |
| f2 | 主辦方的「報名詳細」頁接上文件 API（`/api/organizer/applications/{id}/documents`，f3 寫；`OrganizerApplicationDetailView` 目前還是 TODO）；主辦方市集 API 是否改掛 f3 寫的 `[OrganizerAuthorize]`（目前在 action 裡自己檢查）；`/api/organizer/applications` 前綴雙方共用，各自寫在自己的 controller |
| 付款負責人 | 攤位費付給平台還是主辦方；`CheckoutView` 畫面有三種付款方式可選，但後端目前一律走綠界信用卡（`PaymentMethod = 1`）；後端結帳要擋「還沒審核通過」與「逾期」（`ReviewStatus` 3）的報名（目前只擋不是自己的、已付款的） |

**已解決（2026-10-16）**
- 主辦方審核報名 API：f2 完成（`PUT /api/organizer/applications/{id}/review`）
- 報名詳情連到結帳：待繳費時顯示「前往繳費」，連到 `#/checkout?orderId={報名ID}`

**已解決（2026-10-13 合併 dev 後確認）**
- 招募類別勾選畫面依群組分區：`OrganizerMarketCreateView` 已用 `groupCategories()`
- 建立市集只選招募分類：`OrganizerMarketDraftCreateDTO` 只有 `CategoryIds`，沒有文件欄位
- `CheckoutView` 的後端 API：已改用 `/api/payment/*`

## 8. 已知問題

- `Accounts.Status` 的種子資料大多是 1，但程式碼定義 1 是「停權」（0 才是正常），種子帳號可能無法登入。
- `CheckoutView`、`PaymentResultView` 直接用 axios 呼叫 `/api/payment/*`，沒有經過 `http.js`，所以 401 不會走共用的登入過期處理。
- 2026-10-13 合併的資料庫變更沒有放進 `Database/` 腳本，組員換電腦要自己對照，見第 2 節「換電腦後要做」第 4 步。
- 後端上傳的攤位圖片（`wwwroot/uploads`）任何人知道網址都能看；文件改用不公開資料夾就是為了避開這點。
