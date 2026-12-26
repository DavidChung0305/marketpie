using prjMarketPie.Helpers;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    public class PaymentService
    {
        private readonly MarketpiedbContext _context;
        private readonly EcPayService _ecPayService;

        public PaymentService(MarketpiedbContext context, EcPayService ecPayService)
        {
            _context = context;
            _ecPayService = ecPayService;
        }

        //  取得結帳訂單資訊（附帶身分與防重複檢查）
        public async Task<CheckoutOrderInfoDTO?> GetCheckoutOrderInfoAsync(int applicationId, int currentAccountId)
        {
            var vendor = await _context.Vendors.FirstOrDefaultAsync(v => v.AccountId == currentAccountId);
            if (vendor == null) return null;

            var application = await _context.VendorApplications.FirstOrDefaultAsync(a => a.VendorApplicationId == applicationId);
            if (application == null || application.VendorId != vendor.VendorId) return null;

            var market = await _context.Markets.FirstOrDefaultAsync(m => m.MarketId == application.MarketId);
            if (market == null) return null;

            return new CheckoutOrderInfoDTO
            {
                ApplicationId = application.VendorApplicationId,
                ApplicationNo = application.ApplicationNo,
                MarketName = market.MarketName,
                Amount = (int)market.BoothFee,
                PaymentType = 1,
                PaymentTypeName = "攤位租金",
                VendorName = vendor.VendorName
            };
        }

        // 建立綠界結帳交易（全權限檢查 + 產生唯一特店單號 + 寫入未付款記錄）
        public async Task<EcPayCheckoutResponseDTO> CreateEcPayCheckoutAsync(int applicationId, int currentAccountId)
        {
            var vendor = await _context.Vendors.FirstOrDefaultAsync(v => v.AccountId == currentAccountId);
            if (vendor == null)
                return new EcPayCheckoutResponseDTO { Success = false, Message = "找不到攤商身分" };

            var application = await _context.VendorApplications.FirstOrDefaultAsync(a => a.VendorApplicationId == applicationId);
            if (application == null || application.VendorId != vendor.VendorId)
                return new EcPayCheckoutResponseDTO { Success = false, Message = "無權存取此申請單" };

            if (application.PaymentId != null)
                return new EcPayCheckoutResponseDTO { Success = false, Message = "此報名已完成繳費，請勿重複付款" };

            var market = await _context.Markets.FirstOrDefaultAsync(m => m.MarketId == application.MarketId);
            if (market == null)
                return new EcPayCheckoutResponseDTO { Success = false, Message = "關聯市集不存在" };

            // 產生唯一特店訂單編號 (長度20以內，不可重複)
            var paymentNo = $"MP{TaiwanTime.Now:yyMMddHHmmss}{Random.Shared.Next(100, 999)}";

            // 建立本地端 Payment 實體 (狀態為 0: 未付款)
            var payment = new Payment
            {
                PaymentNo = paymentNo,
                Amount = (int)market.BoothFee,
                PaymentType = 1, // 攤位租金
                PaymentMethod = 1, // 信用卡
                PaymentStatus = 0, // 未付款
                TransactionNo = $"PENDING_APP_{application.VendorApplicationId}", // ★ 暫存報名 ID
                CreatedTime = TaiwanTime.Now
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            // 產生綠界自動提交 Form HTML
            var htmlForm = _ecPayService.GenerateAutoSubmitForm(
                merchantTradeNo: paymentNo,
                totalAmount: (int)market.BoothFee,
                tradeDesc: "MarketPie市集攤位報名費",
                itemName: $"{market.MarketName} - 攤位租金",
                customField: application.VendorApplicationId.ToString()
            );

            return new EcPayCheckoutResponseDTO
            {
                Success = true,
                PaymentNo = paymentNo,
                HtmlForm = htmlForm
            };
        }

        // 處理綠界 Server-to-Server Webhook 回呼 (含冪等性檢查)
        public async Task<string> ProcessEcPayReturnAsync(IDictionary<string, string> feedbackData)
        {
            // 驗證簽章
            if (!_ecPayService.ValidateCheckMacValue(feedbackData))
                return "0|CheckMacValue Error";

            var paymentNo = feedbackData["MerchantTradeNo"];
            var rtnCode = feedbackData["RtnCode"];
            var tradeNo = feedbackData["TradeNo"];

            var payment = await _context.Payments.FirstOrDefaultAsync(p => p.PaymentNo == paymentNo);
            if (payment == null) return "0|Payment Not Found";

            // 冪等性防護 (若已付款，直接回 1|OK，絕不重複執行業務更新)
            if (payment.PaymentStatus == 1)
                return "1|OK";

            // 【資安防禦 1】特店編號比對：防止接收到偽造或混淆的其他特店封包
            if (feedbackData.TryGetValue("MerchantID", out var feedbackMerchantId) && feedbackMerchantId != "3002607")
            {
                return "0|MerchantID Error";
            }

            // 【資安防禦 2】實付金額嚴格比對：防止客戶端竄改金額支付（CWE-602 商業邏輯漏洞）
            if (!feedbackData.TryGetValue("TradeAmt", out var tradeAmtStr) ||
                !decimal.TryParse(tradeAmtStr, out var tradeAmt) ||
                tradeAmt != payment.Amount)
            {
                return "0|Amount Error";
            }

            // 確認交易成功
            if (rtnCode == "1")
            {
                var pendingToken = payment.TransactionNo;

                payment.PaymentStatus = 1; // 已付款
                payment.TransactionNo = tradeNo;
                payment.PaidTime = TaiwanTime.Now;

                if (payment.PaymentType == 1)
                {
                    // 若有自訂欄位回傳 ApplicationId，立即連動回寫申請單
                    if (feedbackData.TryGetValue("CustomField1", out var appIdStr) && int.TryParse(appIdStr, out var appId))
                    {
                        var application = await _context.VendorApplications.FirstOrDefaultAsync(a => a.VendorApplicationId == appId);
                        if (application != null)
                        {
                            application.PaymentId = payment.PaymentId;
                            application.UpdatedTime = TaiwanTime.Now;
                        }
                    }
                }
                else if (payment.PaymentType == 3)
                {
                    // 刊登方案：從 TransactionNo解析出主辦方與方案編號，正式寫入購案表
                    var parts = pendingToken?.Split('_');
                    if (parts != null && parts.Length >= 5 &&
                        int.TryParse(parts[2], out var orgId) &&
                        int.TryParse(parts[4], out var planId))
                    {
                        var plan = await _context.ListingPlans.FindAsync(planId);
                        if (plan != null)
                        {
                            var purchase = new ListingPlanPurchase
                            {
                                OrganizerId = orgId,
                                ListingPlanId = plan.ListingPlanId,
                                PurchasePrice = payment.Amount,
                                PurchasedTime = TaiwanTime.Now,
                                PaymentId = payment.PaymentId,
                                StartDate = TaiwanTime.Today,
                                ExpireDate = TaiwanTime.Today.AddMonths(plan.ValidMonths)
                            };
                            _context.ListingPlanPurchases.Add(purchase);
                        }
                    }
                }
                await _context.SaveChangesAsync();
            }

            return "1|OK";
        }

        // 查詢付款結果
        public async Task<PaymentStatusResultDTO?> GetPaymentResultAsync(string paymentNo)
        {
            var payment = await _context.Payments.FirstOrDefaultAsync(p => p.PaymentNo == paymentNo);
            if (payment == null) return null;

            var app = await _context.VendorApplications.FirstOrDefaultAsync(a => a.PaymentId == payment.PaymentId);

            return new PaymentStatusResultDTO
            {
                PaymentNo = payment.PaymentNo,
                Amount = payment.Amount,
                Status = payment.PaymentStatus,
                StatusName = payment.PaymentStatus switch
                {
                    0 => "未付款",
                    1 => "已付款",
                    2 => "已退款",
                    _ => "未知"
                },
                TransactionNo = payment.TransactionNo,
                PaidTime = payment.PaidTime,
                ApplicationId = app?.VendorApplicationId,
                PaymentType = payment.PaymentType
            };
        }



        //  本地模擬入帳（直接將單號標記為已付款並回寫申請單）
        public async Task<bool> DirectConfirmPaymentAsync(string paymentNo)
        {
            var payment = await _context.Payments.FirstOrDefaultAsync(p => p.PaymentNo == paymentNo);
            if (payment == null) return false;

            if (payment.PaymentStatus != 1)
            {
                var pendingToken = payment.TransactionNo;

                payment.PaymentStatus = 1;
                payment.TransactionNo = $"SIM_{TaiwanTime.Now:yyyyMMddHHmmss}";
                payment.PaidTime = TaiwanTime.Now;

                if (payment.PaymentType == 1)
                {
                    // 從 pendingToken 解析出這筆付款最初對應的 VendorApplicationId
                    if (!string.IsNullOrEmpty(pendingToken) && pendingToken.StartsWith("PENDING_APP_"))
                    {
                        var appIdStr = pendingToken.Replace("PENDING_APP_", "");
                        if (int.TryParse(appIdStr, out var appId))
                        {
                            var app = await _context.VendorApplications.FirstOrDefaultAsync(a => a.VendorApplicationId == appId);
                            if (app != null)
                            {
                                app.PaymentId = payment.PaymentId;
                                app.UpdatedTime = TaiwanTime.Now;
                            }
                        }
                    }
                }
                else if (payment.PaymentType == 3)
                {
                    //刊登方案：從暫存解析出主辦方與方案編號，正式寫入購案表
                    var parts = pendingToken?.Split('_');
                    if (parts != null && parts.Length >= 5 &&
                            int.TryParse(parts[2], out var orgId) &&
                            int.TryParse(parts[4], out var planId))
                    {
                        var plan = await _context.ListingPlans.FindAsync(planId);
                        if (plan != null)
                        {
                            var purchase = new ListingPlanPurchase
                            {
                                OrganizerId = orgId,
                                ListingPlanId = plan.ListingPlanId,
                                PurchasePrice = payment.Amount,
                                PurchasedTime = TaiwanTime.Now,
                                PaymentId = payment.PaymentId,
                                StartDate = TaiwanTime.Today,
                                ExpireDate = TaiwanTime.Today.AddMonths(plan.ValidMonths)
                            };
                            _context.ListingPlanPurchases.Add(purchase);
                        }
                    }
                }
                await _context.SaveChangesAsync();
            }
            return true;
        }

        // ==================== 主辦方刊登方案模組 (付款成功才寫入購案) ====================

        // 純讀取方案結帳資訊 (零資料庫寫入，Session 認主辦方，DB 官方定價)
        public async Task<CheckoutOrderInfoDTO?> GetOrganizerPlanPreviewInfoAsync(int planId, int currentAccountId)
        {
            var organizer = await _context.Organizers.FirstOrDefaultAsync(o => o.AccountId == currentAccountId);
            if (organizer == null) return null;

            var plan = await _context.ListingPlans.FirstOrDefaultAsync(p => p.ListingPlanId == planId && p.IsActive);
            if (plan == null) return null;

            return new CheckoutOrderInfoDTO
            {
                ApplicationId = plan.ListingPlanId, // 結帳台統一識別 ID
                ApplicationNo = $"PLAN-{plan.ListingPlanId:D4}",
                MarketName = plan.PlanName, // 購買項目：方案名稱
                Amount = plan.Price, // 資料庫官方權威金額
                PaymentType = 3, // 3: 刊登方案
                PaymentTypeName = "刊登方案",
                VendorName = organizer.OrganizerName
            };
        }

        // 主辦方發起綠界結帳 (暫存待生效資訊於 TransactionNo，仍不寫入 ListingPlanPurchases)
        public async Task<EcPayCheckoutResponseDTO> CreateEcPayPlanCheckoutAsync(int planId, int currentAccountId)
        {
            var organizer = await _context.Organizers.FirstOrDefaultAsync(o => o.AccountId == currentAccountId);
            if (organizer == null)
                return new EcPayCheckoutResponseDTO { Success = false, Message = "找不到主辦方身分" };

            var plan = await _context.ListingPlans.FirstOrDefaultAsync(p => p.ListingPlanId == planId && p.IsActive);
            if (plan == null)
                return new EcPayCheckoutResponseDTO { Success = false, Message = "查無此刊登方案或該方案已下架" };

            var paymentNo = $"MP{TaiwanTime.Now:yyMMddHHmmss}{Random.Shared.Next(100, 999)}";

            // 建立金流紀錄，將主辦方與方案編號暫存於 TransactionNo 欄位
            var payment = new Payment
            {
                PaymentNo = paymentNo,
                Amount = plan.Price,
                PaymentType = 3, // 刊登方案
                PaymentMethod = 1, // 信用卡
                PaymentStatus = 0, // 未付款
                TransactionNo = $"PENDING_ORG_{organizer.OrganizerId}_PLAN_{plan.ListingPlanId}",
                CreatedTime = TaiwanTime.Now
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            var htmlForm = _ecPayService.GenerateAutoSubmitForm(
                merchantTradeNo: paymentNo,
                totalAmount: (int)plan.Price,
                tradeDesc: "MarketPie主辦方刊登方案購買",
                itemName: $"MarketPie - {plan.PlanName}",
                customField: $"{plan.ListingPlanId}_{organizer.OrganizerId}"
            );

            return new EcPayCheckoutResponseDTO
            {
                Success = true,
                PaymentNo = paymentNo,
                HtmlForm = htmlForm
            };
        }
    }
}