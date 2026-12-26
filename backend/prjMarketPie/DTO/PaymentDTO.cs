using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.DTO
{
    // 前端載入結帳頁時，向後端查詢真實訂單資訊的回應
    public class CheckoutOrderInfoDTO
    {
        public int ApplicationId { get; set; }
        public string ApplicationNo { get; set; } = string.Empty;
        public string MarketName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int PaymentType { get; set; }
        public string PaymentTypeName { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
    }
    // 前端點擊付款時送給後端的請求（只傳訂單ID與付款方式，不傳金額）
    public class EcPayCheckoutRequestDTO
    {
        [Required(ErrorMessage = "請提供申請單編號")]
        public int ApplicationId { get; set; }

        public int PaymentMethod { get; set; } = 1; // 預設 1: 信用卡
    }

    // 後端回傳給前端的跳轉 Form HTML
    public class EcPayCheckoutResponseDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string HtmlForm { get; set; } = string.Empty;
        public string PaymentNo { get; set; } = string.Empty;
    }

    // 前端付款結果頁查詢交易狀態的回應
    public class PaymentStatusResultDTO
    {
        public string PaymentNo { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int Status { get; set; } // 0: 未付款, 1: 已付款, 2: 已退款
        public string StatusName { get; set; } = string.Empty;
        public string? TransactionNo { get; set; }
        public DateTime? PaidTime { get; set; }
        public int? ApplicationId { get; set; }
        public int PaymentType { get; set; } // 1 攤位租金, 3 刊登方案
    }

    // 主辦方點擊購買方案時送給後端的請求 (只傳方案ID)
    //目前該段已無作用
    //public class CreatePlanOrderRequestDTO
    //{
    //    [Required(ErrorMessage = "請提供方案編號")]
    //    public int ListingPlanId { get; set; }
    //}

    // 主辦方發起綠界結帳請求 (只傳方案編號與付款方式，不傳金額)
    public class EcPayPlanCheckoutRequestDTO
    {
        [Required(ErrorMessage = "請提供刊登方案編號")]
        public int PlanId { get; set; }

        public int PaymentMethod { get; set; } = 1; // 預設 1: 信用卡
    }
}
