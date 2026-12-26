using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using prjMarketPie.Filters;
using prjMarketPie.DTO;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.API
{
    [Route("api/payment")]
    [ApiController]

    public class PaymentApiController : ControllerBase
    {
        private readonly PaymentService _paymentService;
        private readonly IConfiguration _config;

        public PaymentApiController(PaymentService paymentService, IConfiguration config)
        {
            _paymentService = paymentService;
            _config = config;
        }

        // 取得結帳訂單真實明細 (需登入攤商)
        // GET: api/PaymentApi/checkout-order?applicationId=1
        [HttpGet("checkout-order")]
        [VendorAuthorize]
        public async Task<IActionResult> GetCheckoutOrder([FromQuery] int applicationId)
        {
            var accountId = HttpContext.Session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID)!.Value;
            var orderInfo = await _paymentService.GetCheckoutOrderInfoAsync(applicationId, accountId);

            if (orderInfo == null)
            {
                return NotFound(new { success = false, message = "查無此報名單，或您無權查看此訂單" });
            }
            return Ok(new { success = true, data = orderInfo });
        }

        //  發起綠界結帳交易 (需登入攤商)
        // POST: api/PaymentApi/ecpay-checkout
        [HttpPost("ecpay-checkout")]
        [VendorAuthorize]
        public async Task<IActionResult> EcPayCheckout([FromBody] EcPayCheckoutRequestDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "請求參數格式錯誤" });
            }

            var accountId = HttpContext.Session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID)!.Value;
            var response = await _paymentService.CreateEcPayCheckoutAsync(dto.ApplicationId, accountId);

            if (!response.Success)
            {
                return BadRequest(new { success = false, message = response.Message });
            }
            return Ok(response);
        }


        

        // 1. 主辦方讀取方案結帳資訊 (純讀取、零寫入)
        // GET: api/payment/organizer/plan-preview?planId=1
        [HttpGet("organizer/plan-preview")]
        [OrganizerAuthorize]
        public async Task<IActionResult> GetOrganizerPlanPreview([FromQuery] int planId)
        {
            var accountId = HttpContext.Session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID)!.Value;
            var orderInfo = await _paymentService.GetOrganizerPlanPreviewInfoAsync(planId, accountId);

            if (orderInfo == null)
            {
                return NotFound(new { success = false, message = "查無此刊登方案或方案已下架" });
            }

            return Ok(new { success = true, data = orderInfo });
        }

        // 2. 主辦方發起綠界結帳交易
        // POST: api/payment/organizer/ecpay-checkout
        [HttpPost("organizer/ecpay-checkout")]
        [OrganizerAuthorize]
        public async Task<IActionResult> EcPayPlanCheckout([FromBody] EcPayPlanCheckoutRequestDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "請求參數格式錯誤" });
            }

            var accountId = HttpContext.Session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID)!.Value;
            var response = await _paymentService.CreateEcPayPlanCheckoutAsync(dto.PlanId, accountId);

            if (!response.Success)
            {
                return BadRequest(new { success = false, message = response.Message });
            }

            return Ok(response);
        }



        // 綠界背景 Server-to-Server Webhook 通知 (公開端點，需驗證簽章)
        // POST: api/PaymentApi/ecpay-return
        [HttpPost("ecpay-return")]
        [AllowAnonymous]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> EcPayReturn()
        {
            var form = await Request.ReadFormAsync();
            var feedback = form.ToDictionary(k => k.Key, v => v.Value.ToString());

            var result = await _paymentService.ProcessEcPayReturnAsync(feedback);

            // 綠界規定必須回傳 1|OK
            return Content(result, "text/plain");
        }

        // 綠界刷卡結束後，瀏覽器導回的中轉端點 (自動 302 跳回 Vue前端)
        // POST: api/PaymentApi/ecpay-client-return

        [HttpPost("ecpay-client-return")]
        [HttpGet("ecpay-client-return")]
        [AllowAnonymous]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> EcPayClientReturn()
        {
            string merchantTradeNo = "";

            if (Request.HasFormContentType)
            {
                var form = await Request.ReadFormAsync();
                merchantTradeNo = form["MerchantTradeNo"].ToString();
            }
            else if (Request.Query.ContainsKey("MerchantTradeNo"))
            {
                merchantTradeNo = Request.Query["MerchantTradeNo"].ToString();
            }

            var frontendUrl = _config["EcPay:FrontendResultUrl"] ?? "http://127.0.0.1:5173/#/payment-result";

            // 如果使用者的請求 host 是 127.0.0.1，確保導回時也是 127.0.0.1
            if(Request.Host.Host.Contains("127.0.0.1"))
            {
                frontendUrl = frontendUrl.Replace("localhost", "127.0.0.1");
            }

            // 將使用者瀏覽器轉向回 Vue SPA 結果頁
            return Redirect($"{frontendUrl}?paymentNo={merchantTradeNo}");
        }

        // 前端結果頁查詢付款狀態
        // GET: api/PaymentApi/result?paymentNo=MPxxxx
        [HttpGet("result")]
        public async Task<IActionResult> GetPaymentResult([FromQuery] string paymentNo)
        {
            if (string.IsNullOrWhiteSpace(paymentNo))
            
                return BadRequest(new
                {
                    success = false,
                    message = "請提供單號"
                });

                var result = await _paymentService.GetPaymentResultAsync(paymentNo);
                if (result == null)
                    return NotFound(new { success = false, message = "查無此交易紀錄" });
            
            return Ok(new { success = true, data = result });
        }


        // 本地開發專用：未開 ngrok 時的本機安全逃生門
        // POST: api/payment/simulate-return?paymentNo=MPxxxx
        [HttpPost("simulate-return")]
        public async Task<IActionResult> SimulateReturn([FromQuery] string paymentNo)
        {
            // 【資安防禦 1】阻絕 ngrok 隧道：只要封包帶有公網轉發 Header 或來自 ngrok 網域，直接 403 
            if (Request.Headers.ContainsKey("X-Forwarded-For") ||
                Request.Headers.ContainsKey("X-Original-Host") ||
                Request.Host.Host.Contains("ngrok", StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "【資安警告】嚴禁從公網隧道調用測試端點！" });
            }

            // 【資安防禦 2】檢查 Host 網域：只允許純粹的 localhost 或 127.0.0.1
            if (!Request.Host.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase) &&
                !Request.Host.Host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "【資安警告】非本地網址存取！" });
            }

            // 【資安防禦 3】連線來源必須是本機內部迴路 (Loopback)
            var remoteIp = HttpContext.Connection.RemoteIpAddress;
            if (remoteIp != null && !System.Net.IPAddress.IsLoopback(remoteIp))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "【資安警告】禁止非本機 IP 存取！" });
            }

            // 三道安全檢驗全部通過（確認是組員坐在自己電腦前親手點擊），才允許入帳
            var success = await _paymentService.DirectConfirmPaymentAsync(paymentNo);
            if (!success) return NotFound(new { message = "單號不存在" });

            return Ok(new { success = true, message = "本機安全入帳成功！已更新為已付款" });
        }
    }
}
