using Microsoft.AspNetCore.Mvc;
using prjMarketPie.Filters;
using prjMarketPie.Models;
using prjMarketPie.Models.Factories;
using prjMarketPie.ViewModels.ListingCredit;

namespace prjMarketPie.Controllers
{
    public class AdminListingCreditController : SuperController
    {
        private readonly MarketpiedbContext _context;
        private readonly CListingCreditFactory _factory;

        public AdminListingCreditController(MarketpiedbContext context)
        {
            _context = context;
            _factory = new CListingCreditFactory(_context);
        }

        //GET: AdminListingCredit/Index
        [HttpGet]
        [Permission("A0011R")]
        public IActionResult Index()
        {
            List<Organizer> listOrganizers = _context.Organizers.ToList();

            var data = new List<CListingCreditIndexViewModel>();
            foreach (Organizer o in listOrganizers)
            {
                CListingCreditIndexViewModel vm = new CListingCreditIndexViewModel();
                vm.OrganizerId = o.OrganizerId;
                vm.OrganizerName = o.OrganizerName;
                vm.AvailableCredits = _factory.GetAvailableCredits(o.OrganizerId);
                vm.NearestExpireDate = _factory.GetNearestExpireDate(o.OrganizerId);
                //vm.TotalPurchaseAmount = _factory.GetTotalPurchaseAmount(o.OrganizerId);
                data.Add(vm);
            }
            return View(data);
        }

        //GET: AdminListingCredit/PurchaseIndex/{id}
        [HttpGet]
        [Permission("A0011R")]
        public IActionResult PurchaseIndex(int? id)
        {
            if(id == null)
                return RedirectToAction("Index");
            var organizer = _context.Organizers.FirstOrDefault(o => o.OrganizerId == id);
            if (organizer == null)
                return RedirectToAction("Index");

            ViewBag.OrganizerId = organizer.OrganizerId;
            ViewBag.OrganizerName = organizer.OrganizerName;

            var listingPlanPurchases = _context.ListingPlanPurchases.Where(p => p.OrganizerId == id && p.PaymentId != null).ToList();
            var data = new List<CListingCreditDetailsViewModel>();

            foreach (var p in listingPlanPurchases)
            {
                var vm = new CListingCreditDetailsViewModel();
                var lp = _context.ListingPlans.FirstOrDefault(lp => lp.ListingPlanId == p.ListingPlanId);
                
                if (lp == null) //FK建完後就不需要
                    continue;
                vm.PurchaseId = p.PurchaseId;
                vm.OrganizerId = organizer.OrganizerId;
                vm.OrganizerName = organizer.OrganizerName;
                vm.PlanName = lp.PlanName;
                vm.PurchasePrice = p.PurchasePrice;
                vm.PurchasedTime = p.PurchasedTime;
                vm.ListingQuota = lp.ListingQuota;
                //計算剩餘額度
                int usedCredits = _factory.GetUsedCredits(p.PurchaseId);
                vm.RemainingCredits = _factory.GetRemainingCredits(p.PurchaseId);
                //判斷額度狀態
                vm.StatusText=_factory.GetPurchaseStatusText(p.PurchaseId);

                data.Add(vm);
            }

            return View(data);
        }

        //GET: AdminListingCredit/PurchaseDetails
        [HttpGet]
        [Permission("A0011R")]
        public IActionResult PurchaseDetails(int? id) 
        {
            if (id == null)
                return RedirectToAction("Index");
            var purchase = _context.ListingPlanPurchases.FirstOrDefault(p => p.PurchaseId == id && p.PaymentId != null);
            if (purchase == null)
                return RedirectToAction("Index");
            CListingPurchaseDetailsViewModel vm = new CListingPurchaseDetailsViewModel();
            vm.OrganizerId = purchase.OrganizerId;
            vm.PurchaseId = purchase.PurchaseId;
            vm.OrganizerName = _context.Organizers.FirstOrDefault(o => o.OrganizerId == purchase.OrganizerId)?.OrganizerName ?? "查無主辦";
            var plan = _context.ListingPlans.FirstOrDefault(lp => lp.ListingPlanId == purchase.ListingPlanId);
            vm.PlanName = plan?.PlanName ?? "查無方案";
            vm.PurchasePrice = purchase.PurchasePrice;
            vm.PurchasedTime = purchase.PurchasedTime;
            vm.StartDate = purchase.StartDate;
            vm.ExpireDate = purchase.ExpireDate;
            vm.ListingQuota = plan?.ListingQuota ?? 0;
            vm.UsedCredits = _factory.GetUsedCredits(purchase.PurchaseId);
            vm.RemainingCredits = _factory.GetRemainingCredits(purchase.PurchaseId);
            vm.StatusText = _factory.GetPurchaseStatusText(purchase.PurchaseId);
            //取得使用紀錄
            List<ListingCreditUsage> usageRecords = _context.ListingCreditUsages.Where(r => r.PurchaseId == purchase.PurchaseId).OrderByDescending(r => r.UsedTime).ToList();
            foreach(var r in usageRecords)
            {
                var market = _context.Markets.FirstOrDefault(m => m.MarketId == r.MarketId);
                CUsageRecord ur = new CUsageRecord();
                ur.MarketNo = market?.MarketNo ?? "查無市集編號";
                ur.MarketName = market?.MarketName ?? "查無市集";
                ur.CreditUsageId = r.CreditUsageId;
                ur.UsedTime = r.UsedTime;
                vm.UsageRecords.Add(ur);
            }

            return View(vm);   
        }
    }
}
