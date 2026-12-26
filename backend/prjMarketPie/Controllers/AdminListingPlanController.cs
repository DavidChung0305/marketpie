using prjMarketPie.Helpers;
using Microsoft.AspNetCore.Mvc;
using prjMarketPie.Filters;
using prjMarketPie.Models;
using prjMarketPie.ViewModels.ListingPlan;

namespace prjMarketPie.Controllers
{
    public class AdminListingPlanController : SuperController
    {
        private readonly MarketpiedbContext _context;

        public AdminListingPlanController(MarketpiedbContext context)
        {
            _context = context;
        }

        //GET: AdminListingPlan/Index
        [HttpGet]
        [Permission("A0011R")]
        public IActionResult Index()
        {
            var datas = from p in _context.ListingPlans
                        select p;
            List<CListingPlanViewModel> list = new List<CListingPlanViewModel>();
            foreach (var t in datas) {
                CListingPlanViewModel vm = new CListingPlanViewModel();
                vm.ListingPlanId = t.ListingPlanId;
                vm.PlanName = t.PlanName;
                vm.Price = (int)t.Price;
                vm.ListingQuota = t.ListingQuota;
                vm.ValidMonths = t.ValidMonths;
                vm.Description = t.Description;
                vm.IsActive = t.IsActive;
                list.Add(vm);
            }
            return View(list);
        }

        //GET: AdminListingPlan/Details/1
        [HttpGet]
        [Permission("A0011R")]
        public IActionResult Details(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");
            ListingPlan plan = _context.ListingPlans.FirstOrDefault(p => p.ListingPlanId == id);
            if (plan == null)
                return RedirectToAction("Index");
            CListingPlanDetailsViewModel vm = new CListingPlanDetailsViewModel();
            vm.ListingPlanId = plan.ListingPlanId;
            vm.PlanName = plan.PlanName;
            vm.Price = plan.Price;
            vm.ListingQuota = plan.ListingQuota;
            vm.ValidMonths = plan.ValidMonths;
            vm.Description = plan.Description;
            vm.IsActive = plan.IsActive;
            vm.CreatedTime = plan.CreatedTime;
            vm.UpdatedTime = plan.UpdatedTime;
            //建立人員待新增

            return View(vm);
        }

        //GET: AdminListingPlan/Create
        [HttpGet]
        [Permission("A0011C")]
        public IActionResult Create()
        {
            return View();
        }

        //POST: AdminListingPlan/Create
        [HttpPost]
        [Permission("A0011C")]
        public IActionResult Create(CListingPlanViewModel vm)
        {
            // vm驗證資料是否正確
            if (!ModelState.IsValid)
                return View(vm);

            ListingPlan plan = new ListingPlan();
            plan.PlanName = vm.PlanName;
            plan.Price = vm.Price.Value;
            plan.ListingQuota = vm.ListingQuota.Value;
            plan.ValidMonths = vm.ValidMonths.Value;
            plan.Description = vm.Description;
            plan.IsActive = vm.IsActive;

            plan.CreatedTime = TaiwanTime.Now;
            // TODO:之後登入功能完成再更改建立人員編號
            plan.CreatedStaffId = 1;

            _context.ListingPlans.Add(plan);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        //GET: AdminListingPlan/Edit/1
        [HttpGet]
        [Permission("A0011U")]
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");
            ListingPlan plan = _context.ListingPlans.FirstOrDefault(p => p.ListingPlanId == id);
            if (plan == null)
                return RedirectToAction("Index");
            CListingPlanViewModel vm = new CListingPlanViewModel();
            vm.ListingPlanId = plan.ListingPlanId;
            vm.PlanName = plan.PlanName;
            vm.Price = (int)plan.Price;
            vm.ListingQuota = plan.ListingQuota;
            vm.ValidMonths = plan.ValidMonths;
            vm.Description = plan.Description;
            vm.IsActive = plan.IsActive;
            return View(vm);
        }

        //POST: AdminListingPlan/Edit
        [HttpPost]
        [Permission("A0011U")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CListingPlanViewModel vm)
        {
            ListingPlan plan = _context.ListingPlans.FirstOrDefault(p => p.ListingPlanId == vm.ListingPlanId);
            if (plan == null)
                return RedirectToAction("Index");

            // 判斷此方案是否已有購買紀錄
            bool hasPurchase = _context.ListingPlanPurchases
                .Any(p => p.ListingPlanId == plan.ListingPlanId);

            // 已售方案不得修改影響歷史購買權益的欄位
            if (hasPurchase)
            {
                if (plan.PlanName != vm.PlanName ||
                    plan.Price != vm.Price ||
                    plan.ListingQuota != vm.ListingQuota ||
                    plan.ValidMonths != vm.ValidMonths)
                {
                    ModelState.AddModelError(
                        "",
                        "此方案已有購買紀錄，無法修改方案名稱、價格、刊登額度及有效月數。若需調整，請建立新方案。"
                    );
                }
            }


            //驗證viewmodel資料是否符合規範
            if (!ModelState.IsValid)
                return View(vm);

            // 未售方案才允許修改權益欄位
            if (!hasPurchase)
            {
                plan.PlanName = vm.PlanName;
                plan.Price = vm.Price.Value;
                plan.ListingQuota = vm.ListingQuota.Value;
                plan.ValidMonths = vm.ValidMonths.Value;
            }

            // 已售方案仍可修改說明與上下架
            plan.Description = vm.Description;
            plan.IsActive = vm.IsActive;
            plan.UpdatedTime = TaiwanTime.Now;

            _context.SaveChanges();

            return RedirectToAction("Details", new { id = vm.ListingPlanId });
        }

        //POST: AdminListingPlan/Delete
        [HttpPost]
        [Permission("A0011D")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            ListingPlan plan = _context.ListingPlans
                .FirstOrDefault(p => p.ListingPlanId == id);

            if (plan == null)
                return RedirectToAction("Index");

            bool hasPurchase = _context.ListingPlanPurchases
                .Any(p => p.ListingPlanId == id);

            if (hasPurchase)
            {
                TempData["DeleteError"] =
                    "此方案已有主辦方購買紀錄，無法刪除，請改為停用。";

                return RedirectToAction("Index");
            }

            _context.ListingPlans.Remove(plan);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

    }
}
