# 前後端串接架構

> 給組員：說明前台（Vue 3）如何呼叫後端（ASP.NET Core）API、資料夾怎麼分層，以及每一層負責什麼。
> 新增任何需要後端資料的功能前，請先讀完這份。樣式規則見 [STYLING.md](STYLING.md)。

## 1. 整體架構

```text
┌──────────────────────── 瀏覽器（Vue 3 前台） ────────────────────────┐
│                                                                        │
│  views/*.vue ──→ stores/*.js ──→ services/*Service.js ──→ services/http.js
│   畫面            狀態            業務 API                 連線         │
│                                                                        │
└───────────────────────────────────────┬────────────────────────────────┘
                                        │ HTTPS + JSON
                                        │ 登入狀態：HttpOnly Cookie（自動附帶）
┌───────────────────────────────────────▼────────────────────────────────┐
│ ASP.NET Core Web API                                                    │
│   Controller ──→ Service ──→ Repository / EF Core ──→ 資料庫            │
└─────────────────────────────────────────────────────────────────────────┘
```

**最重要的原則：資料庫才是真正的資料來源。** 前端的 store 只是後端資料的暫存副本，方便多個頁面共用，不用重複呼叫 API。

## 2. 前端資料夾結構

```text
src/
├─ views/                        # 頁面：表單、按鈕、顯示 loading / 錯誤
│  ├─ vendor/                    # 攤商後台
│  └─ organizer/                 # 主辦方後台
├─ components/                   # 共用元件：只透過 props / emit 溝通，不直接呼叫 API
├─ layouts/                      # DefaultLayout（前台）、VendorLayout、OrganizerLayout
├─ stores/                       # Pinia：保存後端資料的副本，提供 action 給頁面呼叫
│  ├─ auth.js                    # 目前登入者 profile、isVendor / isOrganizer、登入 / 登出
│  ├─ vendor.js                  # 我的攤位、我的申請、我的文件、行事曆與公告
│  ├─ market.js                  # 搜尋條件、收藏（一般會員與攤商，/api/favorites/markets）
│  ├─ notification.js            # 主辦方的報名通知（目前是假資料）
│  ├─ memberNotification.js      # 一般會員與攤商的通知（Header 小鈴鐺）
│  └─ ui.js                      # 彈窗、提示訊息（純前端，不呼叫 API）
├─ services/                     # 和後端溝通的唯一出口
│  ├─ http.js                    # 共用連線：API 位址、Cookie、JSON、錯誤處理
│  ├─ accountService.js          # /api/ApiAccount/*（登入、登出、目前登入者、註冊、主辦方資料）
│  ├─ categoryService.js         # /api/CategoryApi/GetCategories
│  ├─ marketService.js           # /api/markets（公開市集列表、詳情）
│  ├─ brandService.js            # /api/brands（含品牌行事曆、公告、追蹤）
│  ├─ calendarService.js         # /api/vendor/calendar、events、announcements
│  ├─ notificationService.js     # /api/notifications
│  ├─ favoriteService.js         # /api/favorites/markets
│  ├─ vendorService.js           # /api/vendor/stall
│  ├─ documentService.js         # /api/vendor/documents
│  ├─ applyService.js            # /api/applications
│  ├─ organizerMarketService.js  # /api/organizer/markets
│  ├─ supportTicketService.js    # /api/support-tickets
│  ├─ uploadService.js           # /api/uploads/images、/api/organizer/uploads/images
│  └─ storage.js                 # localStorage 讀寫（尚未接後端的功能用）
├─ utils/dateUtils.js            # 日期顯示格式（2026/10/12）
├─ router/index.js               # 路由與登入守門
└─ main.js                       # 建立 App，註冊 401 處理
```

依功能領域（auth、market、vendor…）拆檔，**不要把所有 API 都寫在同一個檔案**。

## 3. 每一層的職責

| 層 | 負責 | 不可以做 |
| --- | --- | --- |
| **views / components** | 呼叫 store action、顯示 loading 和錯誤訊息、表單驗證提示 | 直接呼叫 `fetch` 或 service、自己拼 API 網址 |
| **stores** | 保存資料、決定要不要重新抓、成功後更新狀態、登出時清空 | 寫網址、處理 HTTP 細節、顯示提示訊息 |
| **services**（`*Service.js`） | 決定打哪個網址、用哪個 HTTP 方法、送什麼資料；必要時轉換欄位格式 | 讀寫 store、顯示提示訊息、處理 Cookie 或錯誤格式 |
| **http.js** | API 位址、`credentials`、JSON 轉換、檢查狀態碼、丟出統一格式的錯誤 | 知道任何業務（攤位、報名…）、import store |

判斷一段程式碼該放哪裡：

- 和**畫面**有關（按鈕停用、提示文字）→ view
- 和**資料要放哪、誰能共用**有關 → store
- 和**哪支 API**有關 → service
- **每支 API 都一樣**的事 → http.js

## 4. 一次請求的完整流程

### 4.1 讀取資料（以「我的攤位」為例）

```text
1. VendorProfileView.vue  onMounted → vendor.fetchStall()
2. stores/vendor.js       loading = true → vendorService.getMyStall()
3. vendorService.js       http("/api/vendor/stall")
4. http.js                fetch(GET {API位址}/api/vendor/stall, credentials: "include")
5. 後端                   從 Cookie 認出使用者 → 查資料庫 → 回傳 200 + JSON
6. http.js                res.ok？→ 回傳物件；否則丟出 ApiError
7. stores/vendor.js       stall = 回傳資料，loading = false
8. VendorProfileView.vue  畫面因 store 改變自動更新
```

### 4.2 寫入資料

```text
1. 使用者按「儲存」     view 停用按鈕，呼叫 vendor.saveStall(form)
2. store                await vendorService.updateStall(form)
3. 後端                 驗證 → 寫入資料庫 → 回傳「儲存後的完整資料」
4. store                用「後端回傳的資料」更新 stall（不是用表單的值）
5. view                 顯示「儲存成功」，恢復按鈕
```

**後端成功之後才更新 store。** 用後端回傳的資料，因為後端可能補上 `id`、`updatedAt`、圖片正式網址等前端沒有的欄位。

### 4.3 發生錯誤

```text
後端回 400 / 404 / 500
  → http.js 丟出 ApiError（含 status 和後端錯誤內容）
  → service、store 不攔截，直接往上傳
  → view 的 try / catch 接住，依 status 顯示對應訊息
```

例外：service 或 store 可以處理「在業務上不算錯誤」的狀態碼，例如 `accountService.getCurrentUser()` 收到 401 代表「未登入」，直接回傳 `null`。

> 攤位在攤商註冊時就由後端建立，所以 `GET /api/vendor/stall` 回 404 是真的錯誤，`vendor` store 不會攔截。

## 5. 登入流程（Session Cookie）

後端用 ASP.NET Core **Session** 保存登入狀態，Session Cookie 是 HttpOnly。前端 JavaScript 讀不到 Cookie，**前端程式完全不需要處理 token**，瀏覽器會在每次請求自動附帶。

| 時機 | 流程 |
| --- | --- |
| 登入 | 登入頁 `/login`（`LoginView`）→ `POST /api/ApiAccount/UserLogIn` → 後端驗證帳密並寫入 Session → `auth.login()` 接著呼叫 `fetchMe()` 取得登入者 |
| 開啟網站 / 重新整理 | router 守門第一次執行時呼叫 `GET /api/ApiAccount/GetCurrentUser` → 200 存入 `profile`（`accountId`、`roleId`、`roleName`、`name`）；401 代表未登入 |
| 進入需要權限的頁面 | router 守門檢查 `meta.requiresVendor`（`auth.isVendor`）或 `meta.requiresOrganizer`（`roleId === 5`）：未登入導向 `/login?redirect=原網址`；已登入但身分不符就提示並導回首頁 |
| 呼叫 API 時 Session 過期 | 後端回 401 → http.js 呼叫 `main.js` 註冊的處理函式 → 清空 auth store；目前在攤商頁面時，提示後導向登入頁並帶上 `redirect` |
| 登出 | `POST /api/ApiAccount/LogOut` → 後端清除 Session → 前端清空 auth 與 vendor store |

角色代碼對應後端 `CEnums.Role`：5 主辦方、6 攤商、7 一般會員（1～4 是後台員工）。

> **前端守門只是使用者體驗，不是安全機制。** 前端程式可以被修改或繞過，後端每支 API 都必須自己檢查登入與角色：攤商 API 掛 `[VendorAuthorize]`、主辦方 API 掛 `[OrganizerAuthorize]`（都在後端 `API/Filters/`），或在 action 裡用 `CCurrentPersonService` 檢查。

## 6. 各層寫法範例

### 6.1 `services/http.js`：共用連線

```js
const BASE = import.meta.env.VITE_API_BASE_URL ?? "";

// http.js 不能 import store（會循環相依），所以 401 的處理由 main.js 註冊進來
let onUnauthorized = () => {};
export function setUnauthorizedHandler(fn) {
  onUnauthorized = fn;
}

export class ApiError extends Error {
  constructor(status, data) {
    // ProblemDetails 用 title；ApiAccount 的登入 API 用 message
    super(data?.title || data?.message || `HTTP ${status}`);
    this.status = status;
    this.data = data; // 後端回傳的錯誤內容，例如欄位驗證訊息
  }
}

export async function http(path, { method = "GET", body, query } = {}) {
  const isForm = body instanceof FormData;
  const url = BASE + path + (query ? "?" + new URLSearchParams(query) : "");

  const res = await fetch(url, {
    method,
    credentials: "include", // 讓瀏覽器自動附帶登入 Cookie
    headers: body && !isForm ? { "Content-Type": "application/json" } : {},
    body: isForm ? body : body && JSON.stringify(body),
  });

  if (res.status === 401) onUnauthorized();
  if (!res.ok) throw new ApiError(res.status, await res.json().catch(() => null));
  return res.status === 204 ? null : res.json();
}
```

### 6.2 `services/vendorService.js`：業務 API

```js
import { http } from "./http";

export const getMyStall = () => http("/api/vendor/stall");
export const updateStall = (data) => http("/api/vendor/stall", { method: "PUT", body: data });
```

攤位在攤商註冊時由後端建立，所以只有讀取和更新，沒有 `POST`。

上傳檔案：

```js
// services/uploadService.js
import { http } from "./http";

// 攤商圖片；主辦方用 uploadOrganizerImage()，網址是 /api/organizer/uploads/images
export function uploadImage(file) {
  const form = new FormData();
  form.append("file", file);
  return http("/api/uploads/images", { method: "POST", body: form }); // 回傳 { url }
}
```

### 6.3 `stores/vendor.js`：狀態（節錄）

```js
import { ref } from "vue";
import { defineStore } from "pinia";
import * as vendorService from "@/services/vendorService";

export const useVendorStore = defineStore("vendor", () => {
  const stall = ref(null);
  const loaded = ref(false);
  const loading = ref(false);

  // Sidebar 和頁面可能同時要攤位資料，共用同一個進行中的請求
  let pending = null;

  async function fetchStall({ force = false } = {}) {
    if (loaded.value && !force) return stall.value;
    if (pending && !force) return pending;
    loading.value = true;
    pending = vendorService
      .getMyStall()
      .then((data) => {
        stall.value = data;
        loaded.value = true;
        return data;
      })
      .finally(() => {
        loading.value = false;
        pending = null;
      });
    return pending;
  }

  // 用後端回傳的資料更新，不用表單的值
  async function saveStall(data) {
    stall.value = await vendorService.updateStall(data);
    loaded.value = true;
    return stall.value;
  }

  function $reset() {
    stall.value = null;
    loaded.value = false;
  }

  return { stall, loaded, loading, fetchStall, saveStall, $reset };
});
```

### 6.4 `views/vendor/VendorProfileView.vue`：畫面

```js
const vendor = useVendorStore();
const { notify } = useUiStore();
const saving = ref(false);

onMounted(async () => {
  try {
    await vendor.fetchStall({ force: true });
  } catch {
    notify("載入失敗，請重新整理頁面");
  }
});

async function submit() {
  saving.value = true;
  try {
    await vendor.saveStall(form.value);
    notify("資料更新成功！");
  } catch (err) {
    notify(err.status === 400 ? "資料格式有誤，請檢查欄位" : "儲存失敗，請稍後再試");
  } finally {
    saving.value = false;
  }
}
```

### 6.5 `main.js` 與 `router/index.js`：登入處理

```js
// main.js
const app = createApp(App).use(createPinia()).use(router);

// 後端回 401：清空登入資料；在攤商專屬頁面就導向登入頁，登入後回到原頁
setUnauthorizedHandler(() => {
  useAuthStore().$reset();
  const route = router.currentRoute.value;
  if (!route.meta.requiresVendor) return;
  useUiStore().notify("登入已過期，請重新登入");
  router.push({ name: "login", query: { redirect: route.fullPath } });
});

app.mount("#app");
```

```js
// router/index.js（節錄）
router.beforeEach(async (to) => {
  const auth = useAuthStore();
  if (!auth.checked) await auth.fetchMe(); // 只在第一次進站時問後端

  const requiresVendor = to.matched.some((r) => r.meta.requiresVendor);
  if (requiresVendor && !auth.isVendor) {
    if (!auth.profile) return { name: "login", query: { redirect: to.fullPath } };
    useUiStore().notify("此頁面僅限攤商使用");
    return { name: "home" };
  }
  // requiresOrganizer 的檢查方式相同，判斷 roleId === 5
});
```

攤商後台的父路由 `/vendor` 加上 `meta: { requiresVendor: true }`，主辦方後台的父路由 `/organizer` 加上 `meta: { requiresOrganizer: true }`，子路由都會繼承（守門用 `to.matched` 檢查）。

## 7. 什麼時候要重新向後端抓資料

| 資料 | 策略 | 原因 |
| --- | --- | --- |
| 目前登入者 | 進站時抓一次 | 登入 / 登出時才會改變 |
| 分類 | 需要的頁面自己呼叫 `categoryService`（目前沒有放進 store） | 變動少，之後可以改成抓一次後沿用 |
| 我的攤位 | 進入編輯頁時強制重抓 | 避免用舊資料覆蓋 |
| 我的申請、報名狀態、我的文件 | **每次進入頁面都重抓** | 狀態由主辦在後台修改；應附文件跟著攤位分類變 |
| 主辦方的市集 | 每次進入頁面都重抓（沒有 store） | 送審、審核結果會改變狀態 |
| 搜尋條件、彈窗、提示訊息 | 不呼叫 API | 純畫面狀態 |

**只在使用者明確動作時才寫入後端**（按下儲存、送出、取消），不要用 `watch` 監看資料變化就自動呼叫 API，否則每打一個字就會送一次請求。

## 8. API 約定（前後端組員共同遵守）

### 8.1 網址與方法

- 一律以 `/api/` 開頭，資源名稱用小寫複數名詞：`/api/markets`、`/api/applications/{id}`
- 「自己的資料」不在網址帶使用者 id，後端從 Cookie 認人：`/api/vendor/stall`、`/api/ApiAccount/GetCurrentUser`
- 既有例外：帳號（`/api/ApiAccount/*`）和分類（`/api/CategoryApi/GetCategories`）沿用 `[controller]/動作` 的寫法，已在使用中，不另外改名；新的 API 照上面的規則

| 動作 | 方法 | 成功狀態碼 | 回應內容 |
| --- | --- | --- | --- |
| 查詢 | `GET` | 200 | 資料 |
| 新增 | `POST` | 201 | 新增後的完整資料 |
| 整筆更新 | `PUT` | 200 | 更新後的完整資料 |
| 部分更新、狀態變更 | `PATCH` 或 `POST /{id}/動作` | 200 | 更新後的完整資料 |
| 刪除 | `DELETE` | 204 | 無 |

### 8.2 資料格式

- JSON 欄位使用 **camelCase**（ASP.NET Core 預設即是），前端直接使用，不另外轉換
- 日期：後端回 ISO 8601 字串（例如 `"2026-10-02T14:30:00"`，不帶時區，視為台灣時間）；前端送 `yyyy-MM-dd`。畫面顯示用 `utils/dateUtils.js` 的 `formatDate()`、`formatDateTime()`、`formatDateRange()`
- 金額使用整數（新台幣元）
- 圖片欄位存**網址**，不存檔案內容；檔案先透過 `/api/uploads/images` 上傳取得網址

### 8.3 錯誤格式

攤商 API 使用 ASP.NET Core 的 `ProblemDetails`；欄位驗證失敗由後端 `ApiValidationResponse` 產生，`errors` 的 key 是 camelCase：

```json
{
  "status": 400,
  "title": "資料驗證失敗",
  "errors": {
    "phone": ["請輸入 09 開頭的 10 碼手機號碼"],
    "photoUrls": ["攤位照片至少 3 張"]
  }
}
```

| 狀態碼 | 意義 | 前端處理 |
| --- | --- | --- |
| 400 | 資料驗證失敗 | 依 `errors` 把訊息標在對應欄位 |
| 401 | 未登入或登入過期 | http.js 統一處理，導向登入 |
| 403 | 已登入但沒有權限 | 顯示「沒有權限」 |
| 404 | 資料不存在 | 依情境：顯示找不到頁面，或視為「尚未建立」 |
| 409 | 狀態衝突（例如重複報名） | 顯示後端的 `title` |
| 500 | 伺服器錯誤 | 顯示「系統忙碌，請稍後再試」 |

**目前不一致的地方**：帳號、主辦方市集、客服單 API 的錯誤不是 ProblemDetails，而是 `{ message }`、`{ message, errors: [...] }` 或純文字。`http.js` 的 `ApiError` 會依序取 `title`、`message` 當錯誤訊息，所以兩種格式的 `err.message` 都能直接顯示；純文字回應讀不到內容，只會顯示 `HTTP 400`。新的 API 請統一用 ProblemDetails。

**驗證規則前後端都要做。** 前端驗證是為了即時提示，後端驗證才是真正的把關。

## 9. 環境設定與部署

### 9.1 環境變數

`http.js` 讀 `VITE_API_BASE_URL` 當 API 前綴，沒設定時是空字串（用相對網址，走 Vite proxy 或同網域）。目前 repo 沒有 `.env` 檔，開發時不需要設定；前後端分開網域部署時才要加：

```text
.env.production     VITE_API_BASE_URL=https://api.example.com
```

只有 `VITE_` 開頭的變數會被打包進前端，**不要放任何密碼或金鑰**。

### 9.2 開發時：用 Vite proxy

開發時前端在 `http://127.0.0.1:5173`，後端（`prjMarketPie` 的 http profile）在 `http://localhost:5062`。透過 Vite proxy 轉送，瀏覽器會把它當成同一個網站，Cookie 和 CORS 都不用額外設定：

```js
// vite.config.js
server: {
  proxy: {
    "/api": { target: "http://localhost:5062", changeOrigin: true },
    "/uploads": { target: "http://localhost:5062", changeOrigin: true }, // 後端 wwwroot/uploads 的圖片
    "/Account": { target: "http://localhost:5062", changeOrigin: true },
  },
},
```

`vite.config.js` 裡另外註解了一組 https profile（`https://localhost:7271`）的設定，後端改用 https 啟動時切換即可。

綠界付款完成後，後端會把瀏覽器導回 `appsettings.json` 的 `EcPay:FrontendResultUrl`（預設 `http://127.0.0.1:5173/#/payment-result`），前端換 port 時要一起改。

### 9.3 上線時：建議前後端同網域

建議用同一個網域提供前台和 API（例如 `https://marketpie.tw/` 和 `https://marketpie.tw/api/`，由反向代理或 ASP.NET Core 同時提供靜態檔）。好處：

- Cookie 可以設 `SameSite=Lax`，降低 CSRF 風險
- 不需要設定 CORS

如果一定要分開網域（例如 `api.marketpie.tw`），後端必須：

- CORS 指定前台網域，並設定 `AllowCredentials()`（不能用 `*`）
- Cookie 設定 `SameSite=None; Secure`，並加上防 CSRF 機制（ASP.NET Core Antiforgery）

## 10. 新增一個需要後端的功能：步驟清單

1. **和後端組員確認 API**：網址、方法、request / response DTO、錯誤狀態碼，寫進第 11 節
2. **service**：在對應的 `*Service.js` 加函式；沒有適合的檔案就依領域新增一個
3. **store**：加狀態（資料、`loading`、`loaded`）和 action；需要的話在 `$reset` 清空
4. **view**：呼叫 store action，處理 loading、成功訊息、`try / catch` 錯誤
5. **權限**：需要登入或攤商身分的頁面，路由加上 `meta`
6. **測試**：正常流程、驗證失敗（400）、未登入（401）、資料不存在（404）

## 11. API 清單

後端已經有的 API（依後端 `prjMarketPie/API/` 整理，2026-10-13）。

**帳號與共用**

| 功能 | 方法與網址 | 權限 | 前端呼叫位置 |
| --- | --- | --- | --- |
| 登入 | `POST /api/ApiAccount/UserLogIn` | 公開 | `accountService` → auth store |
| 登出 | `POST /api/ApiAccount/LogOut` | 登入 | `accountService` → auth store |
| 目前登入者 | `GET /api/ApiAccount/GetCurrentUser` | 登入（未登入回 401） | `accountService` → auth store |
| 主辦方註冊 | `POST /api/ApiAccount/OrganizerRegister` | 公開 | `accountService` |
| 攤商註冊 | `POST /api/ApiAccount/VendorRegister` | 公開 | `accountService` |
| 一般會員註冊 | `POST /api/ApiAccount/MemberRegister` | 公開 | `accountService` |
| 分類 | `GET /api/CategoryApi/GetCategories` | 公開 | `categoryService`、`accountService` |
| 公開市集列表 | `GET /api/markets?keyword=&city=&categoryGroup=&dateFrom=&dateTo=&sort=date&page=1&pageSize=12` | 公開 | `marketService.getPublicMarkets` → `ExploreView` |
| 公開市集詳情 | `GET /api/markets/{id}`（已結束的也能看；未上架、已下架回 404） | 公開 | `marketService.getPublicMarket` → `MarketDetailView` |
| 品牌列表 | `GET /api/brands` | 公開 | `brandService` |
| 品牌詳情 | `GET /api/brands/{stallId}`（含 `followerCount`；一般會員登入時 `isFollowing`） | 公開 | `brandService` |
| 品牌行事曆 | `GET /api/brands/{stallId}/calendar?from=&to=`（平台市集一天一筆＋自填行程，含臨時不出攤） | 公開 | `brandService` → `BrandDetailView` |
| 品牌公告 | `GET /api/brands/{stallId}/announcements?page=&pageSize=` | 公開 | `brandService` → `BrandDetailView` |
| 追蹤／取消追蹤品牌 | `PUT`／`DELETE /api/brands/{stallId}/follow` | 一般會員（`[MemberAuthorize]`） | `brandService` → `BrandDetailView`、`FavoritesView` |
| 我追蹤的品牌 | `GET /api/brands/following`（`BrandListItemDTO[]`，最近追蹤的在前；未公開的品牌不列出） | 一般會員（`[MemberAuthorize]`） | `brandService` → `FavoritesView`（`/member/favorites?tab=brands`） |
| 我的通知 | `GET /api/notifications?page=&pageSize=`、`POST /api/notifications/{id}/read`、`POST /api/notifications/read-all`（type 4 收藏市集的活動提醒、5 新行程、6 公告、7 臨時不出攤） | 一般會員、攤商（`[MemberOrVendorAuthorize]`） | `notificationService` → memberNotification store |
| 收藏市集 | `GET /api/favorites/markets/ids`（給愛心）、`GET /api/favorites/markets`（收藏頁，含 `state`：upcoming／ongoing／ended／unavailable）、`PUT`／`DELETE /api/favorites/markets/{marketId}`（成功都回 204；不能收藏的回 404） | 一般會員、攤商（`[MemberOrVendorAuthorize]`） | `favoriteService` → market store、`FavoritesView`（`/member/favorites`、`/vendor/favorites`） |
| 我的客服單 | `GET /api/support-tickets` | 登入 | `supportTicketService` |
| 建立客服單 | `POST /api/support-tickets` | 登入 | `supportTicketService` |

**攤商**（後端掛 `[VendorAuthorize]`）

| 功能 | 方法與網址 | 前端呼叫位置 |
| --- | --- | --- |
| 取得我的攤位 | `GET /api/vendor/stall` | `vendorService` → vendor store |
| 更新攤位 | `PUT /api/vendor/stall` | `vendorService` → vendor store |
| 上傳攤位圖片 | `POST /api/uploads/images` | `uploadService.uploadImage` → vendor store |
| 我的文件 | `GET /api/vendor/documents` | `documentService` → vendor store |
| 上傳／更新文件 | `PUT /api/vendor/documents/{documentTypeId}` | `documentService` → vendor store |
| 刪除文件 | `DELETE /api/vendor/documents/{documentTypeId}` | `documentService` → vendor store |
| 讀取文件檔案 | `GET /api/vendor/documents/{documentTypeId}/file` | 後端回傳的 `fileUrl` |
| 我的報名列表 | `GET /api/applications`（待繳費、逾期附 `paymentDeadline`；逾期未繳費 `paymentStatus` 是 `expired`） | `applyService` → vendor store |
| 報名詳情 | `GET /api/applications/{id}`（`snapshot` 是送出當下的攤位資料與文件） | `applyService` → vendor store |
| 讀取送出時的文件檔案 | `GET /api/applications/{id}/documents/{documentTypeId}/file`（送出當下複製的那份） | 後端回傳的 `snapshot.documents[].fileUrl` |
| 報名表資料 | `GET /api/applications/form/{marketId}`（逾期未繳費的報名不算「已報名過」，可以重新報名） | `applyService` → vendor store |
| 送出報名 | `POST /api/applications` | `applyService` → vendor store |
| 取消報名 | `DELETE /api/applications/{id}` | `applyService` → vendor store |
| 我的行事曆 | `GET /api/vendor/calendar?from=&to=` | `calendarService` → vendor store |
| 新增／修改／刪除自填行程 | `POST /api/vendor/events`、`PUT`／`DELETE /api/vendor/events/{id}`（刪除已通知過追蹤者、還沒過去的行程時，會再通知追蹤者「取消了出攤行程」，type 7） | `calendarService` → vendor store |
| 臨時不出攤 | `POST /api/vendor/calendar/cancel`（`{ source: market \| event, id, reason }`） | `calendarService` → vendor store |
| 我的公告 | `GET`／`POST /api/vendor/announcements`、`DELETE /api/vendor/announcements/{id}`（連同已送給追蹤者的通知一起刪除） | `calendarService` → vendor store |
| 攤位費結帳明細 | `GET /api/payment/checkout-order?applicationId=` | `CheckoutView`（直接用 axios） |
| 攤位費綠界付款 | `POST /api/payment/ecpay-checkout` | `CheckoutView`（直接用 axios） |

**主辦方**

| 功能 | 方法與網址 | 前端呼叫位置 |
| --- | --- | --- |
| 我的市集列表 | `GET /api/organizer/markets` | `organizerMarketService` |
| 市集詳情 | `GET /api/organizer/markets/{id}` | `organizerMarketService` |
| 建立草稿 | `POST /api/organizer/markets/drafts` | `organizerMarketService` |
| 修改草稿 | `PUT /api/organizer/markets/{id}/draft` | `organizerMarketService` |
| 送出審核 | `POST /api/organizer/markets/{id}/submit` | `organizerMarketService` |
| 下架／重新上架 | `PUT /api/organizer/markets/{id}/unpublish`、`/republish` | `organizerMarketService` |
| 更新攤位編號 | `PUT /api/organizer/markets/{id}/booths` | `organizerMarketService` |
| 更新攤位配置圖 | `PUT /api/organizer/markets/{id}/booth-layout` | `organizerMarketService` |
| 上傳市集圖片 | `POST /api/organizer/uploads/images` | `uploadService.uploadOrganizerImage` |
| 報名的應附文件 | `GET /api/organizer/applications/{id}/documents`（送出報名當下的文件快照，攤商之後更新不影響） | 尚未串接（`OrganizerApplicationDetailView` 有 TODO） |
| 讀取報名文件檔案 | `GET /api/organizer/applications/{id}/documents/{documentTypeId}/file`（送出當下複製的那份） | 尚未串接 |
| 刊登方案結帳明細 | `GET /api/payment/organizer/plan-preview?planId=` | `CheckoutView`（直接用 axios） |
| 刊登方案綠界付款 | `POST /api/payment/organizer/ecpay-checkout` | `CheckoutView`（直接用 axios） |

主辦方市集與上傳 API 沒有掛 `[OrganizerAuthorize]`，是在 action 裡自己檢查登入與主辦方身分；報名文件與付款 API 掛 `[OrganizerAuthorize]`。

建立／編輯市集的縣市與鄉鎮選單直接呼叫內政部國土測繪中心的公開 API（`https://api.nlsc.gov.tw/other/ListCounty`、`ListTown/{縣市代碼}`），不經過後端。

**付款回呼**（綠界或結果頁使用）

| 功能 | 方法與網址 | 說明 |
| --- | --- | --- |
| 綠界背景通知 | `POST /api/payment/ecpay-return` | 綠界伺服器呼叫，驗證簽章 |
| 綠界導回 | `GET`／`POST /api/payment/ecpay-client-return` | 轉址回前端 `#/payment-result` |
| 付款結果 | `GET /api/payment/result?paymentNo=` | `PaymentResultView`（直接用 axios） |
| 模擬付款成功 | `POST /api/payment/simulate-return?paymentNo=` | 本機測試用，不用 ngrok |

**還沒有後端的功能**（前端用假資料或 localStorage）

| 功能 | 目前做法 |
| --- | --- |
| 首頁精選市集 | `data/markets.js` |
| 主辦方的報名通知 | `notification` store 假資料（一般會員與攤商的鈴鐺已接 `/api/notifications`） |
| 主辦方報名列表、報名詳細、攤位安排 | `notification` store 或頁面內的假資料 |
| 公告列 | `AnnouncementBar` 內的固定文字 |

> 新增或修改 API 時，請同步更新這張表。

## 12. 常見錯誤

- **在 view 裡直接寫 `fetch` 或 axios**：之後網址、錯誤處理都要逐頁修改，也收不到 http.js 的 401 處理。一律經過 service。目前 `CheckoutView`、`PaymentResultView` 還是直接用 axios，之後要搬進 service（例如 `paymentService.js`）。
- **忘了 `await`**：沒有 `await` 的 action，`try / catch` 接不到錯誤，畫面也不會等資料回來。
- **送出前先更新 store**：後端失敗時畫面會顯示錯誤的資料。等後端成功再更新。
- **以為 `fetch` 遇到 404 / 500 會丟錯**：不會，只有網路斷線才會。所以一律透過 http.js 檢查 `res.ok`。
- **登出沒有清空 store**：下一個登入的人會看到上一個人的攤位和報名。
- **只做前端權限檢查**：後端 API 沒檢查，任何人都能直接呼叫 API 取得資料。
- **把密碼、金鑰放進 `VITE_` 環境變數**：會被打包進前端，任何人都看得到。
