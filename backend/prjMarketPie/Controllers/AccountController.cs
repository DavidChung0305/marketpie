
using Microsoft.AspNetCore.Mvc;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;
using prjMarketPie.ViewModels;

namespace prjMarketPie.Controllers
{
    public class AccountController : Controller
    {
        private readonly CAccountService _aService;
        private readonly CCurrentPersonService _cpService;
        private readonly CLoginService _logService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            CAccountService aService,
            CCurrentPersonService cpService,
            CLoginService logService,
            ILogger<AccountController> logger)
        {
            _aService = aService;
            _cpService = cpService;
            _logService = logService;
            _logger = logger;
        }

        // 登入頁面
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // 後台登入
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(CLoginViewModel vm)
        {
            // 帳號密碼是否有填
            if (!ModelState.IsValid)
                return View(vm);

            var result = await _logService.LoginAsync(
                vm.AccountEmail,
                vm.Password,
                CEnums.LoginType.Admin);

            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);
                return View(vm);
            }

            TempData["Message"] = result.Message;
            TempData["MessageType"] = "Success";

            return RedirectToAction("Index", "Home");
        }

        // 後台登出
        [HttpGet]
        public IActionResult Logout()
        {
            _cpService.Logout(CEnums.LoginType.Admin);

            TempData["Message"] = "登出成功";
            TempData["MessageType"] = "Success";

            return RedirectToAction("Login", "Account");
        }

        // 忘記密碼頁面
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // 寄送重設密碼信件
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(CForgotPasswordDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            try
            {
                await _aService.ForgotPasswordAsync(dto, CEnums.LoginType.Admin);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "密碼重設信寄送失敗");
                ModelState.AddModelError("", "目前無法處理密碼重設申請，請稍後再試");

                return View(dto);
            }

            ViewBag.SuccessMessage = "密碼重設信件已寄出，請檢查收件匣及垃圾郵件。";

            return View();
        }

        // 從 Email 連結進入重設密碼頁面
        [HttpGet]
        public IActionResult ResetPassword(string? token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                TempData["Message"] = "重設密碼連結無效";
                TempData["MessageType"] = "Error";

                return RedirectToAction("Login");
            }

            return View(new CResetPasswordDTO
            {
                Token = token
            });
        }

        // 執行重設密碼
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(CResetPasswordDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            string result = await _aService.ResetPasswordAsync(dto, CEnums.LoginType.Admin);

            if (!string.IsNullOrEmpty(result))
            {
                ModelState.AddModelError("", result);
                return View(dto);
            }

            TempData["Message"] = "密碼重設成功，請使用新密碼登入";
            TempData["MessageType"] = "Success";

            return RedirectToAction("Login");
        }
    }
}
