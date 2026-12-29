# ASP.NET Core Web API CRUD 觀念複習

> 2026-12-29 在筆電上複習的觀念整理。實作在桌機進行。

## 目錄

- [學習目標與路線](#學習目標與路線)
- [實作專案規格](#實作專案規格)
- [主題 1：HTTP 與 REST](#主題-1http-與-rest)
- [主題 2：Web API 專案結構](#主題-2web-api-專案結構)
- [C# 補充：欄位、屬性、介面](#c-補充欄位屬性介面)
- [需要加強的地方](#需要加強的地方)
- [還沒學的主題](#還沒學的主題)

---

## 學習目標與路線

**目標**：用 ASP.NET Core Web API 對資料庫做 CRUD，並用 Postman 驗證。

```
① 一張表的 CRUD + Postman  →  ② 不看筆記自己重寫一次  →  ③ 加 DTO、Service 分層
→  ④ 加 JWT 登入，保護 POST/PUT/DELETE  →  ⑤ 加第二張表（一對多）
```

- 做完 ①：看得懂
- 做完 ②：**會了**
- 做完 ③～⑤：能用在工作上

---

## 實作專案規格

### 資料表

```
Product（商品）
  Id        int       主鍵、自動遞增
  Name      string    必填
  Price     decimal
  CreatedAt DateTime
```

### API

| 方法 | 網址 | 成功 | 失敗 |
|---|---|---|---|
| GET | `/api/products` | 200 | — |
| GET | `/api/products/5` | 200 | 404 |
| POST | `/api/products` | 201 | 400 |
| PUT | `/api/products/5` | 204 | 400／404 |
| DELETE | `/api/products/5` | 204 | 404 |

### 步驟

| 步驟 | 做什麼 | 完成的標準 |
|---|---|---|
| 1 | `dotnet new webapi -n ProductApi --use-controllers` | `dotnet run` 後，Postman 打 `GET /weatherforecast` 拿到 200 |
| 2 | 安裝 EF Core，寫 `Product` 和 `AppDbContext`，設定連線字串 | 程式能編譯 |
| 3 | 用 Migration 建出資料表 | 資料庫裡出現 `Products` 表 |
| 4 | 寫 `ProductsController` 的 5 個端點 | 上面的 API 表格 |
| 5 | 用 Postman 測完整流程 | 新增 → 查詢 → 修改 → 刪除 → 再查詢得到 404 |
| 6 | **不看筆記，從空資料夾重寫一次** | 步驟 1～5 全部自己完成 |

第一版先**不做** DTO、Service 分層、分頁，Controller 直接使用 `DbContext`。

資料庫：桌機是 Windows 就用 SQL Server；不想安裝資料庫就用 SQLite，換成 SQL Server 只要改套件和連線字串。

---

## 主題 1：HTTP 與 REST

### 請求的四個部分

```http
POST /api/products HTTP/1.1          ← 方法 + 網址
Content-Type: application/json       ← 標頭
                                     ← 空一行
{ "name": "手沖咖啡", "price": 120 }   ← 本文
```

> **網址**說「哪一個」，**方法**說「做什麼」，**本文**是資料本身，**標頭**是這次請求的說明（格式、身分）。

用寄包裹比喻：網址是收件地址，方法是要對方做什麼，本文是箱子裡的東西，標頭是貼在箱子外面的標籤。

### 網址

```
http://localhost:5000/api/products/7?keyword=咖啡&page=2
└─┬─┘ └───┬───┘ └─┬┘ └──────┬──────┘ └────────┬────────┘
 協定    主機   埠號      路徑            查詢字串
```

- 路徑由左到右**從大範圍到小範圍**：`products`（全部商品）→ `7`（其中一個）。表示的是層級，不是執行順序
- 查詢字串的條件用 `&` 連接，順序不影響結果

### 標頭為什麼需要

| 標頭 | 回答的問題 |
|---|---|
| `Content-Type: application/json` | 本文是什麼格式？ |
| `Authorization: Bearer ...` / `Cookie: ...` | 你是誰？ |
| `Accept: application/json` | 你想收到什麼格式？ |

- Postman 的 Body 沒選 JSON → `Content-Type` 不對 → **415 Unsupported Media Type**
- 登入資訊放標頭而不放本文：GET、DELETE 沒有本文；身分和資料是不同的東西；伺服器可以在進入 Controller 前先檢查

### 資料格式

| Content-Type | 用途 |
|---|---|
| `application/json` | 一般 API，ASP.NET Core 預設只處理這個 |
| `multipart/form-data` | 上傳檔案（`[FromForm]`、`IFormFile`） |
| `application/x-www-form-urlencoded` | 傳統表單，例如綠界付款回呼 |
| `application/xml` | 舊系統、SOAP。要用的話需加 `AddXmlSerializerFormatters()` |

### HTTP 方法

| 方法 | CRUD | 安全 | 冪等 |
|---|---|---|---|
| GET | Read | ✅ | ✅ |
| POST | Create | ❌ | ❌ |
| PUT | Update（整筆取代） | ❌ | ✅ |
| PATCH | Update（部分修改） | ❌ | 不一定 |
| DELETE | Delete | ❌ | ✅ |

- **安全**：不改資料。搜尋引擎、瀏覽器預先載入、LINE 連結預覽都會自動送 GET，所以**會改資料的動作絕對不用 GET**
- **冪等**：送 1 次和送 10 次結果一樣。POST 送 10 次會新增 10 筆

### 狀態碼

```
2xx 成功          4xx 用戶端錯了              5xx 伺服器錯了
 200 OK           400 資料格式錯誤           500 程式出錯
 201 新增成功      401 沒登入
 204 成功但沒內容   403 沒權限
                  404 找不到
```

- 收到 4xx → 檢查**送出的請求**；收到 5xx → 檢查**後端程式**
- 204 只是沒有本文，狀態碼本身就表示成功。成功訊息由前端決定怎麼顯示
- 不要全部回 200 再用 `"success": false` 表示失敗

### REST 網址設計

| ❌ | ✅ |
|---|---|
| `GET /api/getAllProducts` | `GET /api/products` |
| `GET /api/getProduct?id=7` | `GET /api/products/7` |
| `GET /api/deleteProduct?id=7` | `DELETE /api/products/7` |

1. 網址用**名詞複數**，動作交給 HTTP 方法
2. 某一筆放路徑：`/products/7`
3. 篩選、排序、分頁放查詢字串：`/products?keyword=咖啡&page=2&pageSize=10`
4. 從屬關係用巢狀：`/vendors/3/products`

**無狀態**：每個請求自帶所有需要的資訊。

| | Session | JWT |
|---|---|---|
| 登入狀態存在哪 | 伺服器（Cookie 裡只有編號） | Token 本身（含使用者資訊和簽章） |
| 怎麼送 | `Cookie` 標頭，瀏覽器自動帶 | `Authorization` 標頭，用戶端自己加 |
| 無狀態 | ❌ 伺服器要記住 | ✅ |

---

## 主題 2：Web API 專案結構

### 專案檔案

```
ProductApi/
├── Controllers/                   ← 寫 API 端點
├── Properties/launchSettings.json ← port（每個專案隨機）
├── appsettings.json               ← 連線字串
├── Program.cs                     ← 程式進入點
└── ProductApi.csproj              ← .NET 版本、套件
```

- 用 `--use-controllers`：產生 Controller 寫法。不加會產生 Minimal API（端點直接寫在 Program.cs）
- 範本的 `WeatherForecastController` 路由是 `[Route("[controller]")]`，沒有 `api/`，網址是 `/weatherforecast`

### Program.cs 兩個階段

```csharp
var builder = WebApplication.CreateBuilder(args);

// 階段一：註冊服務（開店前備料）
builder.Services.AddControllers();

var app = builder.Build();   // 分界線

// 階段二：中介軟體，請求由上往下經過（客人進門後的流程）
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

- 中介軟體**順序很重要**，例如 MarketPie 的 `UseSession` 必須在 `UseAuthorization` 前面
- `AddControllers()`：只有 API；`AddControllersWithViews()`：API + MVC 網頁

### DI（相依性注入）

```csharp
private readonly AppDbContext _db;           // ① 欄位，目前是 null

public ProductsController(AppDbContext db)   // ② 建構式宣告「我需要 AppDbContext」
{
    _db = db;                                // ③ 存進欄位
}
```

- DI 是 **ASP.NET Core 框架在執行時提供的機制**，不是語法糖
- Program.cs 只是**登記**；真正建立物件、傳進建構式的是 **DI 容器**
- `_db = db` 存的是**參考**（指向同一個物件），不是複製物件
- 為什麼要存進欄位：**參數只活在建構式的大括號裡**，`GetAll` 等方法看不到 `db`
- `_` 開頭：命名慣例，區分欄位 `_db` 和參數 `db`
- `readonly`：只能在建構式設定一次
- C# 12 的主要建構式 `class ProductsController(AppDbContext db)` 才是語法糖，會自動產生隱藏欄位

### 生命週期

| 登記方式 | 規則 | 例子 |
|---|---|---|
| `AddSingleton` | 不管哪個請求，**永遠同一份** | MarketPie 的 `CRateLimitService`（要跨請求記住登入失敗次數） |
| `AddScoped` | **同一次請求**共用一份，請求結束就丟掉 | `AppDbContext`、大部分 Service |
| `AddTransient` | **每次要都給新的** | 不記任何資料的小工具 |

同一個情境比較（Controller 和 Service 都需要 `AppDbContext`，兩個請求同時進來）：

| | A 的 Controller | A 的 Service | B 的 Controller | B 的 Service | 共幾個 |
|---|---|---|---|---|---|
| Singleton | #1 | #1 | #1 | #1 | 1 |
| Scoped | #1 | #1 | #2 | #2 | 2 |
| Transient | #1 | #2 | #3 | #4 | 4 |

- Scoped 是看「**哪一次請求**」，不是看「誰」。同一個人送兩次請求，拿到兩份
- 生命週期在**登記時**決定，使用的一方沒辦法選。每個服務只有一種生命週期
- `AddDbContext` 預設就是 Scoped
- `DbContext` 不能用 Singleton：它**不能同時被兩個請求使用**；而且一個請求還沒準備好的修改，會被另一個請求的 `SaveChanges()` 一起存進去

⚠️ **變數的 scope**（變數在哪裡看得到，單位是 `{ }`）和 **DI 的 Scoped**（物件存活多久，單位是一個請求）是兩回事。

### DbContext

`DbContext` **不是資料庫的內容**，是 C# 程式和資料庫之間的窗口（像銀行櫃台行員）。它是 EF Core 提供的類別，我們繼承它寫自己的版本：

```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; }   // 一個 DbSet = 一張資料表
}
```

它做三件事：

1. **把 LINQ 翻譯成 SQL**：`_db.Products.Where(p => p.Price > 100)` → `SELECT ... WHERE Price > 100`
2. **記住改了什麼**（像購物車）：`product.Price = 150;` 這時還沒寫進資料庫
3. **`SaveChanges()` 一次存檔**：全部成功或全部失敗（交易 Transaction）

不用 EF Core 就沒有 DbContext。其他做法：

| 做法 | 特色 |
|---|---|
| ADO.NET | .NET 內建，SQL 和讀取結果都要自己寫 |
| Dapper | SQL 自己寫，自動把結果轉成物件。台灣不少公司使用 |

### LINQ：在資料庫執行 vs 在記憶體執行

LINQ 是 **C# 本身的功能**，可以查詢任何資料集合：

```csharp
myList.Where(p => p > 100)                // List：在 C# 記憶體執行
_db.Products.Where(p => p.Price > 100)    // DbSet：EF Core 翻譯成 SQL，在資料庫執行
```

寫法一樣，執行的地方不同：

```csharp
// ✅ 在資料庫篩選，只傳回符合的資料
_db.Products.Where(p => p.Price > 100).ToList();

// ❌ 先把整張表抓進記憶體，再篩選
_db.Products.ToList().Where(p => p.Price > 100);
```

- **`ToList()` 之前在資料庫執行，之後在記憶體執行**
- 資料表有 100 萬筆時，第二種寫法會把 100 萬筆經過網路搬進伺服器記憶體
- `_db.Products.Where(...)` 的型別是 **`IQueryable`**：還沒執行，只是準備好的 SQL
- `ToList()` 之後是 `List`／`IEnumerable`：資料已經在記憶體裡

### Attribute（屬性標籤）

方括號 `[...]` 是貼在類別、方法、屬性上的標籤，讓框架讀取後決定怎麼處理。

⚠️ Attribute（`[Route]`）和 Property（`{ get; set; }`）中文都可能叫「屬性」，是兩回事。

| Attribute | 貼在哪 | 負責 |
|---|---|---|
| `[ApiController]` | 類別 | 開啟 API 的自動功能 |
| `[Route("...")]` | 類別或方法 | 設定網址 |
| `[HttpGet]`、`[HttpPost]`... | 方法 | HTTP 方法 + 網址剩下那段 |
| `[Required]` | 屬性 | 驗證規則 |

### 路由

```csharp
[Route("api/[controller]")]                    // 共同前綴：一個 Controller = 一種資源
public class ProductsController : ControllerBase
{
    [HttpGet]          public IActionResult GetAll()            // GET    /api/products
    [HttpGet("{id}")]  public IActionResult GetById(int id)     // GET    /api/products/7
    [HttpPost]         public IActionResult Create(...)         // POST   /api/products
    [HttpPut("{id}")]  public IActionResult Update(...)         // PUT    /api/products/7
    [HttpDelete("{id}")] public IActionResult Delete(int id)    // DELETE /api/products/7
}
```

- `[controller]` = 類別名稱去掉 `Controller`：`VendorsController` → `/api/vendors`
- 網址不分大小寫
- `{id}` 是佔位符號，值會放進**同名**參數
- **網址 + HTTP 方法**才能決定執行哪個方法
- 前綴寫在類別上，就不用在 5 個方法重複寫 `api/products`

### `[ApiController]`：在你的方法執行前做兩件事

```
請求 → ① 把本文 JSON 轉成物件放進參數 → ② 檢查驗證規則（沒通過直接回 400）→ 執行你的方法
```

| | 有 `[ApiController]` | 沒有 |
|---|---|---|
| 讀 JSON 本文 | 自動 | 要自己寫 `[FromBody]`，不然讀不到 |
| 驗證失敗 | 自動回 400（ProblemDetails 格式），方法不會執行 | 要自己寫 `if (!ModelState.IsValid) return BadRequest(ModelState);` |

- 框架內建（`Microsoft.AspNetCore.Mvc`），範本已經貼好
- 它不負責路由，但貼了它就**一定要**用 `[Route]`

### Model Binding：參數從哪裡來

```
PUT /api/products/7?keyword=test
本文：{ "name": "咖啡" }
```

```csharp
[HttpPut("{id}")]
public IActionResult Update(int id, string? keyword, Product product)
```

| 參數 | 來源 | 判斷方式 |
|---|---|---|
| `id` = 7 | 路徑 | 名稱出現在路由的 `{ }` 裡 |
| `keyword` = "test" | 查詢字串 | 簡單型別，路由裡沒有它 |
| `product` | 本文 | 複雜型別（類別） |

要明確指定時用 `[FromRoute]`、`[FromQuery]`、`[FromBody]`、`[FromForm]`（上傳檔案）。

### 回傳結果

`ControllerBase` 提供的方法，回傳的類別都實作了 `IActionResult`：

| CRUD | 成功 | 失敗 |
|---|---|---|
| 查全部 | `Ok(list)` → 200 | — |
| 查一筆 | `Ok(product)` → 200 | `NotFound()` → 404 |
| 新增 | `CreatedAtAction(...)` → 201 | 驗證失敗自動 400 |
| 修改 | `NoContent()` → 204 | `NotFound()`、`BadRequest()` |
| 刪除 | `NoContent()` → 204 | `NotFound()` → 404 |

```csharp
[HttpPost]
public IActionResult Create(Product product)
{
    _db.Products.Add(product);
    _db.SaveChanges();                         // 存檔後才有 product.Id

    return CreatedAtAction(
        nameof(GetById),                       // 新資料用哪個方法查得到
        new { id = product.Id },               // 那個方法的參數
        product);                              // 本文
}
// 回應：201 Created，Location: /api/products/8
```

- 物件會自動轉成 JSON
- `nameof(GetById)` 比 `"GetById"` 好：打錯字或改名時編譯就會報錯

### Web API vs MVC

| | MVC | Web API |
|---|---|---|
| 回傳 | HTML 網頁 | JSON 資料 |
| 畫面由誰產生 | 伺服器（Razor View） | 前端（Vue、手機 App） |
| 繼承 | `Controller`（有 `View()`） | `ControllerBase` |
| Program.cs | `AddControllersWithViews()` | `AddControllers()` |
| 誰能用 | 瀏覽器 | 瀏覽器、App、其他伺服器 |

MarketPie：`/Admin` 是 MVC 後台，`/api` 是給 Vue 的 Web API。

### 一個請求的完整流程與分層

```
① 路由：網址 + HTTP 方法 → 找到方法               ← 找不到 404
② Model Binding：JSON → DTO 物件                   ← 格式錯 400／415
③ 驗證：[Required] 等規則                          ← 沒通過 400
④ Controller：把資料交給 Service
⑤ Service：處理邏輯，透過 DbContext 存取資料庫
⑥ Controller：把結果翻譯成狀態碼                    ← 例如 null → 404
⑦ 物件轉成 JSON 回傳                               ← 任何地方拋例外 → 500
```

| 層 | 拿到 | 回傳 |
|---|---|---|
| Controller | DTO（框架已轉好） | `IActionResult`（狀態碼 + 資料） |
| Service | DTO 或簡單參數 | 資料、`null`、`true`／`false` |
| DbContext | LINQ | Entity |

**Service 不知道 HTTP**，找不到資料回 `null`，由 Controller 決定回 404。因為同一個 Service 也可能給 MVC 後台（顯示錯誤頁）或背景服務（沒有 HTTP）使用。MarketPie 的 `SystemAnnouncementService` 就同時被 MVC 和 Web API 使用。

### 設計 API 的思考順序

1. 前端要操作什麼**資源**？→ 網址
2. 要做什麼**動作**？→ HTTP 方法
3. 前端要**給**什麼？→ 路徑、查詢字串或本文 DTO
4. 前端要**拿到**什麼？→ 回傳資料，以及成功、失敗的狀態碼

先設計 API 表格，再寫程式。

---

## C# 補充：欄位、屬性、介面

### 欄位 vs 屬性

```csharp
public class Product
{
    private int _price;           // 欄位：直接存資料的抽屜

    public int Price              // 屬性：抽屜前面的櫃台
    {
        get { return _price; }    // 讀取時執行
        set                       // 存進來時執行，value 是要存的值
        {
            if (value < 0) throw new ArgumentException("價格不能是負數");
            _price = value;
        }
    }
}
```

| | 欄位 | 屬性 |
|---|---|---|
| 本質 | 變數 | 一組方法（get／set） |
| 能檢查資料 | ❌ | ✅ |
| JSON、EF Core 認得 | ❌ 預設不認 | ✅ |
| 慣例 | `private`、`_price` | `public`、`Price` |

- `public int Price { get; set; }` 是**自動屬性**（語法糖），本身沒有檢查
- DTO、Entity 一律用屬性，因為 JSON 和 EF Core 只認屬性：用欄位的話回應會是 `{}`
- 為什麼不用「欄位 + 外面寫 if」：檢查要寫在**每個使用的地方**，有人忘記就出錯；寫在 set 裡只寫一次，不可能忘記
- 分辨欄位或屬性：看命名、滑鼠移上去看 `(property)`／`(field)`、F12 跳到定義
- `{ get; private set; }`：外面只能讀

### 介面

介面是**合約**：只規定要有什麼，不寫怎麼做。名稱用 `I` 開頭。

```csharp
public interface IAnimal { string Speak(); }

public class Dog : IAnimal { public string Speak() => "汪汪"; }
public class Cat : IAnimal { public string Speak() => "喵喵"; }
```

- 類別後面 `: 介面` 叫**實作**；一個類別只能繼承一個類別，但可以實作多個介面
- **介面不能 `new`**，只能當變數、參數、回傳值的型別

Controller 為什麼回傳 `IActionResult`：

```csharp
// ❌ 寫成類別：NotFoundResult 不是 OkObjectResult，編譯錯誤
public OkObjectResult GetById(int id) { ... return NotFound(); ... }

// ✅ 寫成介面：Ok() 和 NotFound() 回傳的類別都實作了 IActionResult
public IActionResult GetById(int id)
{
    if (product == null) return NotFound();
    return Ok(product);
}
```

分辨介面、類別、struct：看命名（`I` 開頭）、滑鼠提示的第一個字（`interface`／`class`／`struct`）。`int`、`decimal`、`bool`、`DateTime` 都是 struct。

### 寫 CRUD 需要的 C#

| 程度 | 語法 |
|---|---|
| 一定要會 | 類別與屬性、建構式與欄位、繼承、`async`／`await`、`Task<T>`、Lambda、`null` 與 `string?` |
| 要看得懂 | 介面、Attribute、泛型 `List<T>`、`DbSet<T>` |
| 之後再學 | enum、struct 與類別的差別 |

---

## 需要加強的地方

- **參數從哪裡來（Model Binding）**：路徑、查詢字串、本文的判斷規則
- `[ApiController]` 的第二件事是「驗證失敗自動回 400」，和標頭無關
- Scoped 是「每個**請求**一份」

---

## 還沒學的主題

| 主題 | 內容 |
|---|---|
| 3. EF Core | Entity、`DbContext` 設定、連線字串、Migration（Code First vs MarketPie 的 DB First） |
| 4. CRUD 端點 | 5 個端點逐行解釋、`async`／`await` 版本 |
| 5. Postman | Collection、Environment 變數 `{{baseUrl}}`、Tests 腳本 `pm.test`、Collection Runner |
| 6. 補充 | struct 與類別、SQL、Session 與 JWT |

實作時遇到這些主題，再邊做邊學。
