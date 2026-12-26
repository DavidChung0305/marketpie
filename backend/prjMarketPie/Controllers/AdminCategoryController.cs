using prjMarketPie.Helpers;
using Microsoft.AspNetCore.Mvc;
using prjMarketPie.Filters;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.Controllers
{
    public class AdminCategoryController : SuperController
    {
        private readonly MarketpiedbContext _context;
        private readonly CCurrentPersonService _cpService;

        public AdminCategoryController(MarketpiedbContext context, CCurrentPersonService cpService)
        {
            _context = context;
            _cpService = cpService;
        }

        // 平台人員 ID 對應姓名，給畫面顯示建立人員用
        private Dictionary<int, string> GetStaffNames()
        {
            return _context.Staffs.ToDictionary(s => s.StaffId, s => s.StaffName);
        }

        [Permission("A0007R")]
        public IActionResult Index(string? keyword)
        {
            IQueryable<Category> datas = _context.Categories;
            keyword = keyword?.Trim();
            if (!string.IsNullOrEmpty(keyword))
                datas = datas.Where(t => t.CategoryName.Contains(keyword) || (t.Description != null && t.Description.Contains(keyword)));

            var wrapDatas = datas.ToList().Select(t => new CCategoryWrap { Category = t });

            ViewBag.Keyword = keyword;
            ViewBag.StaffNames = GetStaffNames();
            return View(wrapDatas);
        }

        //create
        [HttpGet]
        [Permission("A0007C")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Permission("A0007C")]
        public IActionResult Create(CCategoryWrap p)
        {

            if (!ModelState.IsValid)
            {
                return View(p);
            }
            int? staffId = _cpService.GetLoginStaffId();
            if (staffId == null)
            {
                ModelState.AddModelError("", "找不到登入的平台人員資料，請重新登入");
                return View(p);
            }
            p.Category.CreatedTime = TaiwanTime.Now;
            p.Category.CreatedStaffId = staffId.Value;
            _context.Categories.Add(p.Category);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        //delete
        [HttpGet]
        [Permission("A0007D")]
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            Category t = _context.Categories.FirstOrDefault(t => t.CategoryId == id);
            if (t == null)
                return RedirectToAction("Index");
            _context.Categories.Remove(t);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        //edit
        [HttpGet]
        [Permission("A0007U")]
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            Category t = _context.Categories.FirstOrDefault(t => t.CategoryId == id);

            if (t == null)
                return RedirectToAction("Index");
            CCategoryWrap w = new CCategoryWrap();
            w.Category = t;
            ViewBag.StaffNames = GetStaffNames();
            return View(w);
        }

        [HttpPost]
        [Permission("A0007U")]
        public IActionResult Edit(CCategoryWrap p)
        {
            Category t = _context.Categories.FirstOrDefault(t => t.CategoryId == p.Category.CategoryId);
            if (t == null)
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
            {
                // 建立時間、建立人員為唯讀，從資料庫帶回畫面
                p.CreatedTime = t.CreatedTime;
                p.CreatedStaffId = t.CreatedStaffId;
                ViewBag.StaffNames = GetStaffNames();
                return View(p);
            }

            t.CategoryName = p.Category.CategoryName;
            t.Description = p.Category.Description;
            t.IsActive = p.Category.IsActive;
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
