using Microsoft.AspNetCore.Mvc;
using prjMarketPie.DTO;
using prjMarketPie.Filters;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.Controllers
{
    public class AdminAnnouncementController : SuperController
    {
        private readonly SystemAnnouncementService _service;
        private readonly CCurrentPersonService _cpService;

        public AdminAnnouncementController(SystemAnnouncementService service, CCurrentPersonService cpService)
        {
            _service = service;
            _cpService = cpService;
        }

        // 公告清單頁
        [Permission("A0012R")]
        public async Task<IActionResult> Index()
        {
            var list = await _service.GetAllAdminAnnouncementsAsync();
            return View(list);
        }

        // 新增公告頁面
        [Permission("A0012C")]
        public async Task<IActionResult> Create()
        {
            ViewBag.MarketOptions = await _service.GetMarketOptionsAsync();
            ViewBag.BrandOptions = await _service.GetBrandOptionsAsync();
            return View(new AdminAnnouncementCreateVM());
        }

        // 提交新增公告
        [HttpPost]
        [Permission("A0012C")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdminAnnouncementCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.MarketOptions = await _service.GetMarketOptionsAsync();
                ViewBag.BrandOptions = await _service.GetBrandOptionsAsync();
                return View(vm);
            }

            int? staffId = _cpService.GetLoginStaffId();
            bool success = await _service.CreateAnnouncementAsync(vm, staffId);
            if (!success)
            {
                ModelState.AddModelError("", "所選的市集或攤商不存在，請重新選擇");
                ViewBag.MarketOptions = await _service.GetMarketOptionsAsync();
                ViewBag.BrandOptions = await _service.GetBrandOptionsAsync();
                return View(vm);
            }

            TempData["SuccessMessage"] = "首頁跑馬燈公告已成功建立！";
            return RedirectToAction(nameof(Index));
        }

        // 切換啟用狀態（AJAX 調用）
        [HttpPost]
        [Permission("A0012U")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var result = await _service.ToggleActiveAsync(id);
            if (result == null) return NotFound(new { success = false, message = "找不到該公告" });

            return Ok(new { success = true, isActive = result.Value });
        }

        // 軟刪除
        [HttpPost]
        [Permission("A0012D")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            bool success = await _service.SoftDeleteAsync(id);
            if (!success) TempData["ErrorMessage"] = "刪除失敗，該項目不存在";
            else TempData["SuccessMessage"] = "公告已成功刪除";

            return RedirectToAction(nameof(Index));
        }
    }
}