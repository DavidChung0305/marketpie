using Microsoft.AspNetCore.Mvc;
using prjMarketPie.Models;
using prjMarketPie.Services;
using prjMarketPie.ViewModels;

namespace prjMarketPie.Controllers
{
    public class AdminStaffProfileController : SuperController
    {
        private readonly CStaffProfileService _spService;
        private readonly CCurrentPersonService _cpService;
        public AdminStaffProfileController(CStaffProfileService spService, CCurrentPersonService cpService)
        {
            _spService = spService;
            _cpService = cpService;
        }
        [HttpGet]
        public IActionResult Index()
        {
            // 確認平台員工已登入
            int? accountId = _cpService.GetAccountId(CEnums.LoginType.Admin);
            if (!accountId.HasValue)
            {
                return Unauthorized();
            }
            // 取得目前登入的平台員工個資
            var vm = _spService.GetMyProfile();
            if (vm == null)
            {
                return NotFound("找不到員工資料");
            }
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // 可避免其他網站利用目前登入者的瀏覽器發送未經授權的修改請求
        public IActionResult UpdateStaffProfile(CStaffProfileUpdateViewModel vm)
        {
            if (!_cpService.IsLoggedIn(CEnums.LoginType.Admin))
            {
                return Unauthorized();
            }
            // 驗證資料(把寫在 ViewModel 裡面的 ErrorMessage 一次列出來)
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "資料格式不正確",
                    errors = ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .ToDictionary(
                            x => x.Key,
                            x => x.Value!.Errors
                                .Select(e => e.ErrorMessage)
                                .ToArray())
                });
            }
            // 呼叫 Service 更新資料
            bool result = _spService.UpdateMyProfile(vm);
            if (!result)
            {
                return NotFound(new
                {
                    success = false,
                    message = "找不到員工資料"
                });
            }
            // 同步更新 Session 資料
            _cpService.UpdatePersonName(CEnums.LoginType.Admin, vm.StaffName.Trim());
            return Ok(new
            {
                success = true,
                message = "個人資料更新成功",
                staffName = vm.StaffName.Trim()
            });
        }
    }
}
