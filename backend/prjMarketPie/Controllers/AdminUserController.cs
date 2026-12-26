using Microsoft.AspNetCore.Mvc;
using prjMarketPie.Filters;
using prjMarketPie.Models;
using prjMarketPie.Services;
using prjMarketPie.ViewModels;

namespace prjMarketPie.Controllers
{
    public class AdminUserController : SuperController
    {
        private readonly CAdminUserService _auService;

        public AdminUserController(CAdminUserService auService)
        { 
            _auService = auService;
        }

        [Permission("A0003R")]
        public IActionResult Index(string? keyword, DateTime? startDate, DateTime? endDate)
        {
            ViewBag.Keyword = keyword;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            try
            {
                var users = _auService.SearchUsers(keyword, startDate, endDate);
                return View(users);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(new List<CUserListViewModel>());
            }
        }

        [HttpGet]
        [Permission("A0004U")]
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return NotFound("無此使用者");
            CUserFormViewModel? userVm = _auService.GetUserByAccountId(id.Value);
            if (userVm == null)
                return NotFound("無此使用者");
            return View(userVm);
        }

        [HttpPost]
        [Permission("A0004U")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CUserFormViewModel vm, string? suspensionReason)
        {
            try
            {
                var user = _auService.GetUserByAccountId(vm.AccountId);
                if (user == null)
                    return NotFound("無此使用者");
                CEnums.AccountStatus currentStatus = (CEnums.AccountStatus)user.AccountWrap.account.Status;
                if (!Enum.TryParse<CEnums.AccountStatus>(vm.StatusName, out var newStatus) ||
                    !Enum.IsDefined(typeof(CEnums.AccountStatus), newStatus))
                {
                    throw new ArgumentException("無效的帳號狀態");
                }
                // 正常轉停權
                if (currentStatus == CEnums.AccountStatus.正常 && newStatus == CEnums.AccountStatus.停權)
                {
                    await _auService.SuspendUserAsync(vm.AccountId, suspensionReason);
                }
                // 停權轉正常
                else if (currentStatus == CEnums.AccountStatus.停權 && newStatus == CEnums.AccountStatus.正常)
                {
                    await _auService.UnsuspendUserAsync(vm.AccountId);
                }
                else
                {
                    throw new InvalidOperationException("後台僅允許停權及解除停權操作");
                }
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            // 發生驗證錯誤時，重新載入資料
            var userVM = _auService.GetUserByAccountId(vm.AccountId);
            if (userVM == null)
                return NotFound("無此使用者");
            return View(userVM);

        }


        // 停權紀錄查詢
        [HttpGet]
        [Permission("A0004R")]
        public IActionResult SuspensionHistory(
            string? keyword,
            DateTime? startDate,
            DateTime? endDate,
            bool? isActive)
        {
            ViewBag.Keyword = keyword;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.IsActive = isActive;

            try
            {
                var records = _auService.GetSuspensionHistory(
                    keyword,
                    startDate,
                    endDate,
                    isActive);

                return View(records);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(new List<CAccountSuspensionListViewModel>());
            }
        }

    }
}
