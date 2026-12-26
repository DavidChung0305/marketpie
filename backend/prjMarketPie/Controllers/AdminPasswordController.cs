using Microsoft.AspNetCore.Mvc;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.Controllers
{
    public class AdminPasswordController : Controller
    {
        private readonly CAccountService _accountService;
        private readonly IConfiguration _config;
        public AdminPasswordController(CAccountService accountService, IConfiguration config)
        {
            _accountService = accountService;
            _config = config;
        }

        // 顯示忘記密碼頁面
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // 送出忘記密碼申請
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(CForgotPasswordDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            // 尚未設定 Gmail 應用程式密碼
            if (string.IsNullOrWhiteSpace(_config["EmailSettings:AppPassword"]))
            {
                ModelState.AddModelError("", "密碼重設信件服務目前尚未開放，請稍後再試");
                return View(dto);
            }
            try
            {
                await _accountService.ForgotPasswordAsync(dto, CEnums.LoginType.Admin);
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "目前無法處理密碼重設申請，請稍後再試");
                return View(dto);
            }
            // 不透露 Email 是否存在
            TempData["SuccessMessage"] = "密碼重設信件已寄出，請檢查收件匣及垃圾郵件";
            return RedirectToAction(nameof(ForgotPassword));
        }
    }
}
