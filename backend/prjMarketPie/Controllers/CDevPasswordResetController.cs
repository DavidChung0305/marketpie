
using Microsoft.AspNetCore.Mvc;
using prjMarketPie.Services.Development;
using System.Net;

namespace prjMarketPie.Controllers
{
    [Route("dev/password-reset")]
    public class CDevPasswordResetController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IServiceProvider _serviceProvider;

        public CDevPasswordResetController(
            IWebHostEnvironment env,
            IServiceProvider serviceProvider)
        {
            _env = env;
            _serviceProvider = serviceProvider;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reset()
        {
            // 只允許開發環境
            if (!_env.IsDevelopment())
            {
                return NotFound();
            }

            // 只允許本機請求
            var remoteIp = HttpContext.Connection.RemoteIpAddress;

            if (remoteIp == null ||
                !IPAddress.IsLoopback(remoteIp))
            {
                return NotFound();
            }

            try
            {
                // 確認環境後才取得 Service
                var resetService = _serviceProvider
                    .GetRequiredService<CDevPasswordResetService>();

                // 重設本機測試帳號密碼
                int count = await resetService.ResetAllPasswordsAsync();

                // 顯示成功訊息
                TempData["DevResetMessage"] =
                    $"成功重設 {count} 筆測試帳號密碼！";
            }
            catch (InvalidOperationException ex)
            {
                TempData["DevResetError"] = ex.Message;
            }

            // 返回後台登入頁面
            return RedirectToAction("Login", "Account");
        }
    }
}
