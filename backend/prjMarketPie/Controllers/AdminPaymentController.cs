using prjMarketPie.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.Models;
using prjMarketPie.ViewModels;
using prjMarketPie.Models.Factories;
using prjMarketPie.Filters;

namespace prjMarketPie.Controllers
{
    public class PaymentController : SuperController
    {
        private readonly MarketpiedbContext _context;
        private readonly CPaymentFactory _paymentFactory;

        public PaymentController(MarketpiedbContext context)
        {
            _context = context;
            _paymentFactory = new CPaymentFactory(context);
        }

        //付款紀錄列表
        [HttpGet]
        [Permission("A0009R")]
        public IActionResult Index(string? transactionNo)
        {
            ViewBag.TransactionNo = transactionNo;

            var list = _paymentFactory.SearchPayments(transactionNo);

            return View(list);
        }

        //顯示付款畫面
        [HttpGet]
        [Permission("A0009C")]
        public IActionResult Create()
        {
            return View();
        }

        //處理付款送出
        [HttpPost]
        [Permission("A0009C")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PaymentCreateVM vm)
        {
            if (ModelState.IsValid)
            {
                var now = TaiwanTime.Now;

                var payment = new Payment
                {
                    PaymentNo = vm.PaymentNo,
                    Amount = vm.Amount,
                    PaymentType = vm.PaymentType,
                    PaymentMethod = vm.PaymentMethod,
                    PaymentStatus = vm.PaymentStatus,
                    TransactionNo = null,             // 空值
                    PaidTime = now,                   // 抓取當前時間
                    ConfirmedTime = null,             // 空值
                    ConfirmedStaffId = null,          // 空值
                    CreatedTime = now                 // 抓取當前時間
                };

                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();

                // 儲存成功，跳轉至 HomeController 的 Index (首頁)
                return RedirectToAction("Index", "Home");
            }

            return View(vm);
        }

        //顯示修改頁面
        [HttpGet]
        [Permission("A0009U")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var payment = await _context.Payments.FindAsync(id.Value);
            if (payment == null) return NotFound();

            var vm = new PaymentEditVM
            {
                PaymentID = payment.PaymentId,
                PaymentNo = payment.PaymentNo,
                Amount = payment.Amount,
                PaymentType = payment.PaymentType,
                PaymentMethod = payment.PaymentMethod,
                PaymentStatus = payment.PaymentStatus,
                TransactionNo = payment.TransactionNo,
                PaidTime = payment.PaidTime,
                CreatedTime = payment.CreatedTime
            };

            return View(vm);
        }

        // 儲存修改
        [HttpPost]
        [Permission("A0009U")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PaymentEditVM vm)
        {
            if (id != vm.PaymentID) return BadRequest();

            if (ModelState.IsValid)
            {
                var payment = await _context.Payments.FindAsync(id);
                if (payment == null) return NotFound();

                payment.PaymentNo = vm.PaymentNo;
                payment.Amount = vm.Amount;
                payment.PaymentType = vm.PaymentType;
                payment.PaymentMethod = vm.PaymentMethod;
                payment.PaymentStatus = vm.PaymentStatus;
                payment.TransactionNo = vm.TransactionNo;
                payment.PaidTime = vm.PaidTime;
                payment.CreatedTime = vm.CreatedTime;

                try
                {
                    _context.Update(payment);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Payments.Any(e => e.PaymentId == id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(vm);
        }

        //刪除功能
        [HttpPost]
        [Permission("A0009D")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment == null) return NotFound();

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}