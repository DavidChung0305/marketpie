# MarketPie 市集派｜市集攤位報名與管理平台

讓**主辦方**刊登市集、招募攤商，**攤商**建立攤位與品牌、線上報名與繳費，**一般民眾**搜尋市集、追蹤喜歡的品牌。

資展國際全端工程師養成班的 4 人團隊專題（2026/06–11），**我負責攤商模組的前後端**。結訓後，我把專案部署上線，並處理了上線時遇到的幾個問題。

開發與部署過程使用 AI 輔助撰寫程式碼；需求與規則的釐清、測試驗收與除錯由我負責。

**線上展示：https://marketpie.runasp.net/**

| 首頁 | 探索市集 |
|---|---|
| ![首頁](docs/images/home.jpg) | ![探索市集：用城市、日期、類別篩選](docs/images/explore.jpg) |
| **市集詳情** | **品牌頁** |
| ![市集詳情：活動資訊與招募類別](docs/images/market-detail.jpg) | ![品牌頁：攤位照片、分類、追蹤品牌](docs/images/brand.jpg) |

---

## 展示帳號

登入頁有「展示帳號」區塊，按一下就能帶入帳號密碼。

| 角色 | 帳號 | 密碼 |
|---|---|---|
| 攤商（浪花咖啡） | `demo.vendor@example.com` | `Demo-Market-5688` |
| 主辦方 | `organizer01@test.com` | `Demo-Market-5688` |
| 會員 | `member1.test@marketpie.local` | `Demo-Market-5688` |

### 建議操作路線（約 5 分鐘）

1. **訪客**：在「探索市集」用城市、日期、類別篩選市集，點進市集詳情
2. **攤商**：登入後選一個「招募中」的市集（例如「信義午後咖啡市集」）→ 選分類、確認文件 → 送出報名
3. **主辦方**：登入後到「報名管理」審核剛剛那筆報名 → 系統計算繳費期限並通知攤商
4. **攤商**：在報名詳情頁點「前往繳費」→ 綠界**測試環境**付款

   測試信用卡號 `4311-9522-2222-2222`，有效期限填未來的月份和年份，安全碼 `222`，簡訊驗證碼 `1234`（綠界官方測試卡，不會真的扣款）

5. **會員**：在品牌頁追蹤品牌，攤商出攤時會收到通知

### 展示環境的限制

- **寄信功能已關閉**：忘記密碼、Email 驗證碼等功能在線上不會寄出信件（沒有放寄信帳號的密碼）
- 展示帳號是大家共用的，可能會看到其他人操作留下的資料
- 免費主機在歐洲，第一次開啟可能需要等幾秒
- 不提供後台管理者帳號

---

## 我負責的部分：攤商模組

攤商從「建立攤位」到「經營品牌」的整段流程：攤位與商品管理、法規文件上傳、市集報名、繳費期限、行事曆與公告、品牌頁與追蹤通知。

### 技術重點

| 主題 | 做了什麼 | 程式碼 |
|---|---|---|
| **報名快照** | 送出報名時，把當下的攤位、商品、文件存成快照（JSON 欄位＋檔案複本）。攤商事後修改資料，主辦方審核看到的仍然是送出時的版本 | [ApplicationSnapshotService.cs](backend/prjMarketPie/Services/ApplicationSnapshotService.cs)、[VendorApplicationService.cs](backend/prjMarketPie/Services/VendorApplicationService.cs) |
| **繳費期限背景服務** | 繳費期限＝「審核通過當天起算 5 天（含當天）的 23:59，且不晚於市集開始前 5 天」。`BackgroundService` 每小時檢查逾期報名並釋出名額；多保留 30 分鐘緩衝，避免綠界付款結果晚到而誤判逾期。每一輪建立新的 DI scope 取得 `DbContext` | [PaymentDeadlineBackgroundService.cs](backend/prjMarketPie/Services/PaymentDeadlineBackgroundService.cs)、[PaymentDeadlineService.cs](backend/prjMarketPie/Services/PaymentDeadlineService.cs) |
| **分頁搜尋 composable** | 把分頁搜尋抽成共用的 Vue composable；用請求序號（request id）丟掉過期的回應，避免快速切換篩選條件時，舊結果蓋掉新結果 | [usePagedSearch.js](frontend/vue-marketpie/src/composables/usePagedSearch.js) |
| **公開市集 API** | 幫主辦方組寫的公開查詢 API，用 `IQueryable` 組合篩選條件、在資料庫端分頁 | [MarketPublicService.cs](backend/prjMarketPie/Services/MarketPublicService.cs) |
| **前後端雙重驗證** | 前端即時檢查報名條件並說明原因；後端送出時再驗一次，以統一的 ProblemDetails 格式回應錯誤 | [API/](backend/prjMarketPie/API/) |

## 結訓後：部署上線與修正（2026/12）

| 問題 | 做法 |
|---|---|
| **快照照片破圖**：攤商換照片時會刪掉舊檔，但快照只存網址，主辦方看到的快照就破圖了 | 送出報名時把圖片**複製一份**給快照使用，取消報名時只刪複本 → [ImageUploadService.cs](backend/prjMarketPie/Services/ImageUploadService.cs) |
| 專案原本沒有自動化測試 | 用 xUnit 替繳費期限的 3 條規則寫測試 → [prjMarketPie.Tests](backend/prjMarketPie.Tests/) |
| **部署**：免費主機只有 256 MB 記憶體，正式模式要 948 MB | 量測後發現是 `MapStaticAssets()` 替 6 萬多個靜態檔建立端點，改用 `UseStaticFiles` 後降到 **149 MB** |
| **時區**：主機在歐洲，`DateTime.Now` 是柏林時間，繳費期限會算錯 | 新增 [TaiwanTime.cs](backend/prjMarketPie/Helpers/TaiwanTime.cs)（先取 UTC 再換算台灣時間），替換 87 處 `DateTime.Now`／`Today` |
| **綠界付款回呼**：本機是 localhost，綠界的伺服器打不到 | 上線後用環境變數設定 3 個回呼網址，用測試卡驗證入帳，並查資料庫確認付款狀態 |
| 展示帳號被輸錯密碼 5 次就會封鎖，又沒有寄信功能可以解鎖 | 展示帳號清單放在設定檔，不套用封鎖 |
| 重新發佈後瀏覽器還在用舊版頁面 | 對 `.html` 回應加上 `Cache-Control: no-cache`（JS、CSS 檔名有雜湊，照常快取） |

---

## 技術架構

```mermaid
flowchart LR
    Browser["瀏覽器"] -->|"/app"| Vue["前台 Vue 3 SPA<br/>會員、攤商、主辦方"]
    Browser -->|"/Admin"| MVC["平台後台<br/>ASP.NET Core MVC"]
    Vue -->|"/api"| API["Web API<br/>Controller → Service"]
    MVC --> EF["EF Core"]
    API --> EF
    BG["BackgroundService<br/>繳費期限、市集提醒"] --> EF
    EF --> DB[("SQL Server")]
    API <-->|"付款、回呼"| ECPay["綠界金流（測試環境）"]
```

- Vue 打包後放在後端的 `wwwroot/app`，前後端同一個網域，登入用 Session Cookie
- 前台（會員、攤商、主辦方）是 Vue 3 SPA，平台後台（平台員工的審核與管理）是 ASP.NET Core MVC，兩者共用同一個資料庫

| 類別 | 使用技術 |
|---|---|
| 後端 | C#、ASP.NET Core 10（MVC＋Web API）、EF Core、BackgroundService、BCrypt |
| 前端 | Vue 3、Vite、Pinia、Vue Router、Tailwind CSS |
| 資料庫 | SQL Server（43 張資料表） |
| 測試 | xUnit |
| 部署 | MonsterASP.NET（IIS）、環境變數設定、Let's Encrypt HTTPS |
| 金流 | 綠界 ECPay（測試環境） |

## 資料夾結構

```
marketpie/
├── backend/
│   ├── prjMarketPie/          ASP.NET Core 專案
│   │   ├── API/               Web API Controller（給 Vue 用）
│   │   ├── Controllers/       MVC Controller（後台）
│   │   ├── Services/          商業邏輯、背景服務
│   │   ├── Models/            EF Core 實體
│   │   ├── DTO/               API 的輸入輸出格式
│   │   └── marketpiedb.txt    建立資料庫的 SQL 腳本（資料表＋測試資料）
│   └── prjMarketPie.Tests/    xUnit 測試
└── frontend/
    └── vue-marketpie/         Vue 3 前台
```

## 本機執行

需要：.NET 10 SDK、SQL Server、Node.js 20.19 以上

```powershell
# 1. 資料庫：在 SQL Server 建立 marketpiedb，再執行建表腳本
sqlcmd -S . -E -C -Q "CREATE DATABASE marketpiedb"
sqlcmd -S . -E -C -f 65001 -i backend\prjMarketPie\marketpiedb.txt

# 2. 後端：http://localhost:5062
cd backend\prjMarketPie
dotnet run --launch-profile http

# 3. 前端（另開一個終端機）：http://127.0.0.1:5173
cd frontend\vue-marketpie
npm ci
npm run dev
```

- 連線字串預設是本機 SQL Server、Windows 驗證（`appsettings.json`）
- 寄信需要自己的 Gmail 應用程式密碼，可參考 `backend/appsettings.Development.json.example`
- 執行測試：`dotnet test backend\prjMarketPie.Tests`

## 已知限制與之後的改進

- 同一個攤商重複報名同一個市集，目前只在程式裡檢查，資料表還沒有唯一索引
- 部分資料表的時間預設值（`getdate()`）還是主機時區，程式寫入的時間已經改成台灣時間
- 還沒有 CI（GitHub Actions）和線上錯誤紀錄
- 市集的攤位配置圖還是示意圖

## 關於這個 repo

- 原本是團隊的前端、後端兩個私人 repo，為了公開展示合併成這一個，**只放最新版**；完整的開發歷史保留在私人 repo
- 品牌頁和商品的圖片來源與授權：[IMAGE_CREDITS.md](backend/IMAGE_CREDITS.md)
