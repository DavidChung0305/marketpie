using Microsoft.EntityFrameworkCore;
using prjMarketPie.API;
using prjMarketPie.Filters;
using prjMarketPie.Models;
using prjMarketPie.Services;
using prjMarketPie.Services.Development;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddCors(options =>
{
    options.AddPolicy("VueFrontend", policy =>
    {
        policy
        .WithOrigins("http://127.0.0.1:5173", "http://localhost:5173")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});
builder.Services.AddControllersWithViews()
    // 只影響 [ApiController]：驗證失敗的錯誤欄位名稱改成 camelCase，MVC 頁面不受影響
    .ConfigureApiBehaviorOptions(options =>
        options.InvalidModelStateResponseFactory = context =>
            ApiValidationResponse.Create(context.ModelState));
// Vue 前台透過 Vite proxy 呼叫 API，和後端算同一個網站，Session Cookie 用預設的 SameSite=Lax 即可
// （跨域的 SameSite=None 必須搭配 Secure，在 http 的 proxy 下瀏覽器會拒收 Cookie）
builder.Services.AddSession();
builder.Services.AddDbContext<MarketpiedbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MarketPieDB")
    )
);
builder.Services.AddScoped<SystemAnnouncementService>();
builder.Services.AddScoped<OrganizerMarketService>();
builder.Services.AddScoped<MarketCorrectionExpiryService>();
builder.Services.AddHostedService<ExpiryBackgroundService>();
builder.Services.AddScoped<ListingCreditService>();
builder.Services.AddScoped<OrganizerListingPurchaseService>();
builder.Services.AddScoped<OrganizerApplicationService>();
builder.Services.AddScoped<OrganizerBoothAssignmentService>();
builder.Services.AddScoped<OrganizerDashboardService>();
builder.Services.AddScoped<ImageUploadService>();
builder.Services.AddScoped<VendorStallService>();
builder.Services.AddScoped<DocumentFileService>();
builder.Services.AddScoped<VendorDocumentService>();
builder.Services.AddScoped<ApplicationSnapshotService>();
builder.Services.AddScoped<VendorApplicationService>();
builder.Services.AddScoped<EcPayService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<BrandService>();
builder.Services.AddScoped<MarketPublicService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<VendorCalendarService>();
builder.Services.AddScoped<MarketReminderService>();
builder.Services.AddHostedService<MarketReminderBackgroundService>();
builder.Services.AddScoped<PaymentDeadlineService>();
builder.Services.AddHostedService<PaymentDeadlineBackgroundService>();
builder.Services.AddScoped<FavoriteService>();
builder.Services.AddScoped<CAdminStaffService>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<CRateLimitService>();
builder.Services.AddScoped<CAccountService>();
builder.Services.AddScoped<CPasswordService>();
builder.Services.AddScoped<CLoginService>();
builder.Services.AddScoped<CLoginLogService>();
builder.Services.AddScoped<CRegisterService>();
builder.Services.AddScoped<CCurrentPersonService>();
builder.Services.AddScoped<CStaffProfileService>();
builder.Services.AddScoped<CUserProfileService>();
builder.Services.AddScoped<CAdminUserService>();
builder.Services.AddScoped<CRolePermissionService>();
builder.Services.AddScoped<SupportTicketService>();
builder.Services.AddScoped<FrontLoginFilter>();
builder.Services.AddScoped<CEmailService>();
builder.Services.AddScoped<CEmailOtpService>();

// 一次性程式碼
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddScoped<CDevPasswordResetService>();
}

var app = builder.Build();

// 快照功能上線前的報名沒有快照，啟動時用目前的攤位資料補建；失敗不擋網站啟動
// （例如還沒執行 Database/20261016_AddApplicationSnapshot.sql）
using (var scope = app.Services.CreateScope())
{
    try
    {
        await scope.ServiceProvider.GetRequiredService<ApplicationSnapshotService>().BackfillAsync();
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "補建報名快照失敗");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// 開發時 Vue 透過 Vite proxy 用 http 呼叫 /api、/uploads、/vendorImages，不能被轉到 https://localhost:7271：
// 轉過去就變成跨網站請求，Session Cookie 帶不過去，登入後永遠是未登入
app.UseWhen(
    context => !(app.Environment.IsDevelopment() &&
        (context.Request.Path.StartsWithSegments("/api") ||
         context.Request.Path.StartsWithSegments("/uploads") ||
         context.Request.Path.StartsWithSegments("/vendorImages"))),
    branch => branch.UseHttpsRedirection());
// 靜態檔只用 UseStaticFiles（請求進來才去 wwwroot 找檔案，執行期間上傳的圖片也找得到）。
// 不用 MapStaticAssets：它啟動時會替每個靜態檔建立端點（mazer 等共 6 萬多筆），記憶體約 950 MB，
// 免費主機只有 256 MB；拿掉後約 145 MB
app.UseStaticFiles(new StaticFileOptions
{
    // .html 的檔名不會變（例如 /app/index.html），瀏覽器若用快取，重新發佈後會看到舊版，
    // 所以要求每次先問伺服器有沒有新版。JS、CSS 檔名帶雜湊，內容一改檔名就變，照常快取
    OnPrepareResponse = ctx =>
    {
        if (ctx.File.Name.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Context.Response.Headers.CacheControl = "no-cache";
        }
    }
});
app.UseRouting();
app.UseCors("VueFrontend");
app.UseSession();

app.UseAuthorization();

// 打開網站首頁時，帶到 Vue 前台
app.MapGet("/", () => Results.Redirect("/app/index.html"));

app.MapControllerRoute(
    name: "adminHome",
    pattern: "Admin",
    defaults: new { controller = "Home", action = "Index" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();