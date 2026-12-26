# MarketPie 市集派｜Vue 3 前台

**Vite + Vue 3 單檔元件 + Vue Router + Pinia**，樣式使用 **Tailwind CSS 4.3.3 Browser CDN**。後端是 ASP.NET Core 專案 `prjMarketPie`（另一個 repo：MarketPieCore），資料庫是本機 SQL Server `marketpiedb`。

前後端怎麼串接、API 清單、錯誤格式，請看 [docs/API-INTEGRATION.md](docs/API-INTEGRATION.md)；樣式規則看 [docs/STYLING.md](docs/STYLING.md)。

## 專案架構

```text
vue-marketpie/
├─ public/favicon.svg
├─ src/
│  ├─ assets/
│  │  ├─ images/                 # Logo、插圖、AI 生成圖片（提示詞見 docs/IMAGE-PROMPTS.md）
│  │  └─ styles/                 # main.css、theme.css（Tailwind 主題）、components.css
│  ├─ components/                # 共用元件：Header、Footer、彈窗、Sidebar、卡片…
│  ├─ layouts/
│  │  ├─ DefaultLayout.vue       # 前台：導覽、頁尾、彈窗
│  │  ├─ VendorLayout.vue        # 攤商後台
│  │  └─ OrganizerLayout.vue     # 主辦方後台
│  ├─ views/                     # 前台頁面（首頁、探索、市集詳情、品牌、登入、註冊、結帳、客服…）
│  │  ├─ vendor/                 # 攤商：總覽、我的攤位、我的文件、我的申請、報名
│  │  └─ organizer/              # 主辦方：總覽、市集管理、報名管理、刊登、曝光、主辦資料
│  ├─ router/index.js            # 路由、登入與身分守門、頁面標題
│  ├─ stores/                    # Pinia：auth、vendor、market、notification、ui
│  ├─ services/                  # 呼叫後端 API（http.js 是共用連線）
│  ├─ utils/dateUtils.js         # 日期顯示格式
│  ├─ data/                      # 還沒有後端的假資料、分類群組、報名狀態文字
│  ├─ App.vue
│  └─ main.js
├─ docs/                         # 開發文件
├─ preview/                      # 早期的桌面／手機截圖與備份
├─ index.html
├─ package.json
├─ vite.config.js
└─ jsconfig.json                 # 編輯器 @ 路徑別名
```

`node_modules/`、`.npm-cache/` 與 `dist/` 是安裝／建置產物，由 `.gitignore` 排除。

## 開發與建置

需求：Node.js `^22.18.0 || >=24.12.0`。

1. 先啟動後端 `prjMarketPie`（http profile，`http://localhost:5062`）
2. 在 `vue-marketpie` 資料夾執行：

```powershell
npm install
npm run dev
```

預覽網址：**http://127.0.0.1:5173/**。Vite 會把 `/api`、`/uploads`、`/Account` 轉送到後端（設定在 `vite.config.js`），所以不需要設定 CORS 或 `.env`。

```powershell
npm run build       # 編譯 .vue 元件、打包至 dist/
npm run preview     # 預覽 dist/，網址 http://127.0.0.1:4173/
npm run format      # 用 Prettier 格式化 src/、index.html、vite.config.js
```

`npm start` 等同 `npm run dev`。5173 被其他程式占用時會直接失敗（`strictPort`），可改用 `npm run dev -- --port 5174`，但綠界付款完成後導回的網址（後端 `EcPay:FrontendResultUrl`）也要一起改。

## 頁面與資料流

- `main.js → App.vue → 各 Layout → RouterView → views/*`
- 使用 hash history，網址是 `#/explore`、`#/vendor/profile` 這種格式，重新整理不需要伺服器設定
- 登入狀態存在後端 Session（HttpOnly Cookie），前端不處理 token；`router.beforeEach` 第一次進站時呼叫 `GET /api/ApiAccount/GetCurrentUser` 取得登入者
- `/vendor/*` 需要攤商身分、`/organizer/*` 需要主辦方身分，未登入會導到 `#/login?redirect=原網址`
- 頁面 → store → `services/*Service.js` → `services/http.js` → 後端；細節見 [docs/API-INTEGRATION.md](docs/API-INTEGRATION.md)

**還沒接後端的部分**：收藏（`data/markets.js` 加 localStorage，key 前綴 `marketpie-`）、通知（`notification` store 假資料）、主辦方報名管理與攤位安排。

## 視覺與素材

暖橘色主題，支援手機版排版。中文字型使用 Google Fonts 的 Noto Sans TC / Noto Serif TC，連線不可用時回退至系統字型。圖示使用 Font Awesome（npm 套件）與 Heroicons。

## Tailwind CDN

`main.js` 先將 `theme.css?raw` 注入為 `text/tailwindcss`，再載入固定版本的 `https://cdn.jsdelivr.net/npm/@tailwindcss/browser@4.3.3`。CDN 會偵測 Vue 懶載入頁面及動態 class，產生所需樣式；不需要安裝 Tailwind npm 套件或 Vite 插件。

開啟網站需要連線至 CDN。`npm run build` 建置的是 Vue 應用程式，Tailwind utilities 仍由瀏覽器產生，建置成功不代表樣式一定正常。官方將 Play CDN 定位為開發／展示用途，日後上線可改為 Vite 整合。[官方說明](https://tailwindcss.com/docs/installation/play-cdn)

## 驗證

修改後至少執行 `npm run build`，確認元件能編譯，再實際在瀏覽器操作一次（後端要開著）。

`package.json` 的 `npm run test:browser` 指向 `tests/check-browser.mjs`，但這個檔案目前不在 repo 裡，執行會失敗。
