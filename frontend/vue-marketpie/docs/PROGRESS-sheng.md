# sheng 分支進度紀錄

> **⚠ 已過時的歷史紀錄（2026-10-13 註記）**：這份記錄的是還沒有後端、資料存 localStorage 的版本。之後已經接上 ASP.NET Core 後端，攤商頁面搬到 `src/views/vendor/`、檔名改成 `*View.vue`，`isVendor` 移到 `stores/auth.js`，「建議下一步」的 Router 守門、帳號分開、照片上傳都已完成。
> 目前的做法請看 `README.md`、`docs/API-INTEGRATION.md`、`docs/VENDOR-APPLY-PLAN.md`；這份只保留當時的決策脈絡。
>
> 原始說明：給下一位接手的人（或 AI）：先讀這份，再讀 `README.md` 和 `docs/STYLING.md`。
> 最後更新：2026-09-26

## 分支目標

在 MarketPie 市集派前台加入「攤商專區」：攤商登入後可以管理自己的攤位，並追蹤市集報名進度。
參考網站：擺個市集 `https://app.17847market.com.tw/admin/vendor/profile`、`/admin/vendor/myapply`。它要登入才看得到，流程是從它公開的前端程式讀出來的。

## 技術背景

- Vue 3 + Vite + Pinia + Vue Router（hash 模式，網址是 `#/...`）
- 樣式用 Tailwind CSS 4 Browser CDN，共用樣式寫在 `src/assets/styles/theme.css` 的 `@utility`，規則見 `docs/STYLING.md`
- **沒有後端**：資料都存在瀏覽器 localStorage，key 前綴是 `marketpie-`
  - 資料流：Store 的 `watch` → `services/marketService.js` → `services/storage.js` → localStorage
  - 之後接 ASP.NET Core 後端時，只要改 `marketService.js`

## 已完成

### 1. 攤商身分
- 登入視窗多了「登入身分」選單（一般會員／攤商），存在 `profile.role`
- `stores/market.js` 的 `isVendor`（computed）判斷是不是攤商
- `AppHeader.vue` 用 `<template v-if="isVendor">`，攤商才看得到「我的攤位」「我的申請」

### 2. 我的攤位 `/vendor/profile`（`views/VendorProfile.vue`）
- 三種模式 `mode`：`empty`（還沒有攤位，顯示提示）→ `create`（建立）→ `edit`（編輯）
- 欄位：品牌名稱、負責人、電話（`/^09\d{8}$/` 即時驗證）、Email（唯讀）、分類、介紹、大頭照、攤位照片（至少 3 張）、商品（至少 1 項）
- `valid`：必填檢查，沒通過時按鈕停用並說明原因
- `dirty`：`JSON.stringify(form)` 和原始值比對；編輯模式有改才能「儲存變更」，可「取消變更」還原
- `onBeforeRouteLeave`：有未儲存的變更時，離開前先確認
- 照片用 canvas 縮小後轉成 data URL 存進 localStorage（localStorage 只能存字串）
- 資料：store 的 `stall`、`saveStall()` → localStorage 的 `marketpie-stall`

### 3. 我的申請 `/vendor/myapply`（`views/VendorApply.vue`）
- 篩選分頁（含筆數）：全部報名／待審核／待繳費／繳費待確認／報名成功／報名失敗
- 卡片：市集照片、名稱、地點、日期、狀態徽章；最新的在最前面

### 4. 報名狀態詳情 `/vendor/myapply/:id`（`views/VendorApplyDetail.vue`）
- 進度條：送出報名 → 主辦審核 → 繳費 → 報名成功
- 依狀態顯示：待審核「取消報名」、待繳費「回報匯款資訊」表單、繳費待確認顯示匯款資訊
- 找不到 id 時顯示 `NotFoundView`

### 5. 報名資料格式調整
- 每筆報名從 `status: "待審核"` 改成兩個欄位：
  - `reviewStatus`：`pending` / `approved` / `rejected`
  - `paymentStatus`：`null` / `unpaid` / `checking` / `paid` / `expired`
- 「階段」和顯示文字由 `src/data/applyStatus.js` 的 `getStage()`、`stageLabel()` 決定，列表、詳情、會員中心共用
- 舊格式資料在 store 載入時自動轉換
- store 新增 `cancelApplication(id)`、`reportPayment(id, payment)`
- 報名視窗（`AppModal.vue`）會自動帶入「我的攤位」的負責人、品牌、分類、介紹

### 其他
- `package.json`：`vue-router` 升到 `^4.6.4`

## 刻意的決定（使用者已確認）

- **審核不做模擬**：沒有主辦後台，所以使用者操作時報名會一直停在「待審核」。要看其他狀態的畫面，就手動改 localStorage 的 `marketpie-applications`
- 拿掉參考網站的「現場繳費」「延三天」「已退款」
- 「不通過」和「逾期」都歸在「報名失敗」分頁，但徽章文字分開顯示

## 尚未完成／建議下一步

1. **Router 守門**：一般會員或未登入的人直接輸入 `#/vendor/...` 還是進得去。建議在 `router.beforeEach` 檢查 `isVendor`，沒通過就導到登入並帶上 redirect
2. **資料沒有依帳號分開**：`stall` 和 `applications` 全瀏覽器只有一份，換帳號看到的還是同一份
3. **報名前檢查攤位**：參考網站要先建立攤位才能報名，目前還沒擋
4. **localStorage 容量約 5MB**：照片多了可能存不下（網站會跳「瀏覽器無法儲存資料」）。接後端後，照片應改成上傳到伺服器
5. `tests/check-browser.mjs` 還沒有加入攤商相關測試

## 開發注意事項（踩過的坑）

- **Vite 開發伺服器有時漏抓檔案變更**：短時間連續存檔時，瀏覽器可能拿到舊版程式碼。遇到怪現象，先按 Ctrl+Shift+R；還不行就重開 `start.cmd` 啟動的背景伺服器（port 5173）
- **`structuredClone()` 不能複製 Vue 的響應式物件**（Proxy），會直接出錯。複製 store 或 ref 的資料請用 `JSON.parse(JSON.stringify(...))`
- `RouterLink` 的 `:to="{ name: 'xxx' }"` 名稱要加引號，不然會被當成變數
- `.vue` 檔不能是空的，至少要有 `<template>` 或 `<script>`
- 動態 Tailwind class 要寫完整字串，例如 `ApplyStatusBadge.vue` 的顏色表，CDN 才抓得到
