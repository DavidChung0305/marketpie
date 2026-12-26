
using Microsoft.AspNetCore.Mvc;
using prjMarketPie.Filters;
using prjMarketPie.Models;
using prjMarketPie.Services;
using prjMarketPie.ViewModels;

namespace prjMarketPie.Controllers
{
    public class AdminStaffController : SuperController
    {
        private readonly CRegisterService _registerService;
        private readonly CAdminStaffService _staffService;
        private readonly CCurrentPersonService _cpService;

        public AdminStaffController(
            CRegisterService registerService,
            CAdminStaffService staffService,
            CCurrentPersonService cpService)
        {
            _registerService = registerService;
            _staffService = staffService;
            _cpService = cpService;
        }

        // 平台人員查詢
        [HttpGet]
        [Permission("A0001R")]
        public IActionResult Index(
            string? keyword,
            string? dateType,
            DateTime? startDate,
            DateTime? endDate)
        {
            dateType ??= "入職日";

            ViewBag.Keyword = keyword;
            ViewBag.DateType = dateType;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;

            var staffs = _staffService.SearchStaffs(
                keyword,
                dateType,
                startDate,
                endDate);

            return View(staffs);
        }

        // 新增平台人員頁面
        [HttpGet]
        [Permission("A0001C")]
        public IActionResult Create()
        {
            CStaffFormViewModel vm = _staffService.GetCreateViewModel();
            return View(vm);
        }

        // 新增平台人員
        [HttpPost]
        [Permission("A0001C")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CStaffFormViewModel vm)
        {
            if (!string.IsNullOrWhiteSpace(vm.AccountEmail) &&
                _registerService.IsEmailRegistered(vm.AccountEmail))
            {
                ModelState.AddModelError(nameof(vm.AccountEmail), "此 Email 已註冊");
            }

            if (!_staffService.IsValidStaffRole(vm.RoleId))
            {
                ModelState.AddModelError(nameof(vm.RoleId),"請選擇有效的平台人員身分");
            }

            if (!ModelState.IsValid)
            {
                vm.RoleList = _staffService.GetStaffRolesList();
                return View(vm);
            }

            _staffService.StaffRegister(vm);

            TempData["RegisterSuccess"] = "人員新增成功";

            return RedirectToAction(nameof(Create));
        }

        // 修改平台人員頁面
        [HttpGet]
        [Permission("A0001U")]
        public IActionResult Edit(int? id)
        {
            if (!id.HasValue)
                return NotFound("無此員工");

            CStaffFormViewModel? vm = _staffService.GetStaffById(id.Value);

            if (vm == null)
                return NotFound("無此員工");

            ViewBag.EditingAccountId = _staffService.GetStaffAccountId(id.Value);

            return View(vm);
        }

        // 儲存平台人員身分與帳號狀態
        [HttpPost]
        [Permission("A0001U")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([Bind("StaffId,RoleId,Status")] CStaffFormViewModel vm)
        {
            int? currentAccountId = _cpService.GetAccountId(CEnums.LoginType.Admin);

            if (!currentAccountId.HasValue)
                return Unauthorized();

            // 只允許修改身分與帳號狀態，員工基本資料不接受此頁面的 POST 修改
            try
            {
                bool result = _staffService.UpdateStaff(vm, currentAccountId.Value);

                if (!result)
                    return NotFound("無此員工");

                TempData["StaffUpdateSuccess"] = "平台人員資料更新成功";

                return RedirectToAction(nameof(Index));
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            // 修改失敗時，重新取得資料庫中的員工資料，不使用使用者送出的基本資料
            CStaffFormViewModel? originalVm = _staffService.GetStaffById(vm.StaffId);

            if (originalVm == null)
                return NotFound("無此員工");

            ViewBag.EditingAccountId = _staffService.GetStaffAccountId(vm.StaffId);

            return View(originalVm);
        }
    }
}
