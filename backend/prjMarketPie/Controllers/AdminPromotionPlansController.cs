using prjMarketPie.Helpers;
using Microsoft.AspNetCore.Mvc;
using prjMarketPie.Filters;
using prjMarketPie.Models;
using prjMarketPie.Services;
using System.Linq;

namespace prjMarketPie.Controllers
{
    public class AdminPromotionPlansController : SuperController
    {
        private readonly MarketpiedbContext _context;
        private readonly CCurrentPersonService _cpService;

        public AdminPromotionPlansController(MarketpiedbContext context, CCurrentPersonService cpService)
        {
            _context = context;
            _cpService = cpService;
        }

        // 平台人員 ID 對應姓名，給畫面顯示建立人員用
        private Dictionary<int, string> GetStaffNames()
        {
            return _context.Staffs.ToDictionary(s => s.StaffId, s => s.StaffName);
        }

        //list
        [HttpGet]
        [Permission("A0008R")]
        public IActionResult Index(string? keyword)
        {
            IQueryable<PromotionPlan> datas = _context.PromotionPlans;
            keyword = keyword?.Trim();
            if (!string.IsNullOrEmpty(keyword))
                datas = datas.Where(t => t.PlanName.Contains(keyword) || t.Description.Contains(keyword));

            var wrapDatas = datas.ToList().Select(t => new CPromotionPlanWrap { PromotionPlan = t });

            ViewBag.Keyword = keyword;
            ViewBag.StaffNames = GetStaffNames();
            return View(wrapDatas);
        }


        //create
        [HttpGet]
        [Permission("A0008C")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Permission("A0008C")]
        public IActionResult Create(CPromotionPlanWrap p)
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

            p.PromotionPlan.CreatedTime = TaiwanTime.Now;
            p.PromotionPlan.UpdatedTime = null;
            p.PromotionPlan.CreatedStaffId = staffId.Value;
            _context.PromotionPlans.Add(p.PromotionPlan);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        //delete
        [HttpGet]
        [Permission("A0008D")]
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            PromotionPlan t = _context.PromotionPlans.FirstOrDefault(t => t.PromotionPlanId == id);
            if (t == null)
                return RedirectToAction("Index");
            _context.PromotionPlans.Remove(t);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        //edit
        [HttpGet]
        [Permission("A0008U")]
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            PromotionPlan t = _context.PromotionPlans.FirstOrDefault(t => t.PromotionPlanId == id);

            if (t == null)
                return RedirectToAction("Index");
            CPromotionPlanWrap w = new CPromotionPlanWrap();
            w.PromotionPlan = t;
            ViewBag.StaffNames = GetStaffNames();
            return View(w);
        }

        [HttpPost]
        [Permission("A0008U")]
        public IActionResult Edit(CPromotionPlanWrap p)
        {
            PromotionPlan t = _context.PromotionPlans.FirstOrDefault(t => t.PromotionPlanId == p.PromotionPlanId);
            if (t == null)
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
            {
                // 建立時間、更新時間、建立人員為唯讀，從資料庫帶回畫面
                p.CreatedTime = t.CreatedTime;
                p.UpdatedTime = t.UpdatedTime;
                p.CreatedStaffId = t.CreatedStaffId;
                ViewBag.StaffNames = GetStaffNames();
                return View(p);
            }

            t.PlanName = p.PromotionPlan.PlanName;
            t.Description = p.PromotionPlan.Description;
            t.DailyPrice = p.PromotionPlan.DailyPrice;
            t.IsActive = p.PromotionPlan.IsActive;
            t.UpdatedTime = TaiwanTime.Now;
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
