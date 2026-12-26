using prjMarketPie.Helpers;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace prjMarketPie.Services
{
    public class EcPayService
    {
        private readonly IConfiguration _config;
        public EcPayService(IConfiguration config)
        {
            _config = config;  
        }

        // 產生送往綠界的自動提交表單 HTML
        public string GenerateAutoSubmitForm(string merchantTradeNo, int totalAmount, string tradeDesc, string itemName, string customField = "")
        {
            var merchantId = _config["EcPay:MerchantID"]!;
            var hashKey = _config["EcPay:HashKey"]!;
            var hashIV = _config["EcPay:HashIV"]!;
            var serviceUrl = _config["EcPay:ServiceUrl"]!;
            var returnUrl = _config["EcPay:ReturnUrl"]!;
            // 若設定檔為 ngrok 網址，瀏覽器跳轉自動導回本機 127.0.0.1，杜絕沒開 ngrok 時跳 ERR_NGROK_3200 離線錯誤
            var clientReturnUrl = _config["EcPay:ClientReturnUrl"]?.Contains("ngrok") == true
                ? "http://127.0.0.1:5062/api/payment/ecpay-client-return"
                : _config["EcPay:ClientReturnUrl"]!;

            var tradeDate = TaiwanTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

            //組裝綠界必要參數
            var parameters = new SortedDictionary<string, string>(StringComparer.Ordinal)
            {
                { "MerchantID", merchantId },
                    { "MerchantTradeNo", merchantTradeNo },
                    { "MerchantTradeDate", tradeDate },
                    { "PaymentType", "aio" },
                    { "TotalAmount", totalAmount.ToString() },
                    { "TradeDesc", tradeDesc },
                    { "ItemName", itemName },
                    { "ReturnURL", returnUrl },
                    { "OrderResultURL", clientReturnUrl },
                    { "ChoosePayment", "Credit" },
                    { "EncryptType", "1" },
                    { "CustomField1", customField } // 存放內部關聯單號(例如 ApplicationId)
            };

            //計算SHA256檢查碼(CheckMacValue)
            parameters.Add("CheckMacValue", GenerateCheckMacValue(parameters, hashKey, hashIV));

            //拼裝成自動送出的HTML Form
            var sb = new StringBuilder();
            sb.AppendLine($"<form id=\"ecpay-form\" method=\"post\" action =\"{serviceUrl}\" style=\"display:none;\">");
            foreach (var kvp in parameters)
            {
                sb.AppendLine($"  <input type=\"hidden\" name=\"{kvp.Key}\" value=\"{HttpUtility.HtmlEncode(kvp.Value)}\" />");
            }
            sb.AppendLine("</form>");
            sb.AppendLine("<script>document.getElementById('ecpay-form').submit();</script>");

                return sb.ToString();
        }

        //驗證綠界回傳的 CheckMacValue 是否正確
        public bool ValidateCheckMacValue(IDictionary<string, string> feedbackData)
        {
            var hashKey = _config["EcPay:HashKey"]!;
            var hadhIV = _config["EcPay:HashIV"]!;

            if (!feedbackData.TryGetValue("CheckMacValue", out var receivedCheckMacValue))
                return false;

            //排除 CheckMacValue 本身後進行排序比對
            var parameters = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var kvp in feedbackData) 
            {
                if (!kvp.Key.Equals("CheckMacValue", StringComparison.OrdinalIgnoreCase))
                {
                    parameters.Add(kvp.Key, kvp.Value);
                }
            }

            var calculatedCheckMacValue = GenerateCheckMacValue(parameters, hashKey, hadhIV);
            return string.Equals(receivedCheckMacValue, calculatedCheckMacValue, StringComparison.OrdinalIgnoreCase);
        }
        // 綠界專用 SHA256 演算法
        private string GenerateCheckMacValue(SortedDictionary<string,
  string> parameters, string hashKey, string hashIV)
        {
            var sb = new StringBuilder();
            sb.Append($"HashKey={hashKey}&");
            foreach (var kvp in parameters)
            {
                sb.Append($"{kvp.Key}={kvp.Value}&");
            }
            sb.Append($"HashIV={hashIV}");

            // 遵循綠界規範：URL Encode 並轉為小寫
            string rawUrlEncoded = HttpUtility.UrlEncode(sb.ToString()).ToLower();

            // 特殊字元替換（依綠界官方規範）
            rawUrlEncoded = rawUrlEncoded
                .Replace("%2d", "-")
                .Replace("%5f", "_")
                .Replace("%2e", ".")
                .Replace("%21", "!")
                .Replace("%2a", "*")
                .Replace("%28", "(")
                .Replace("%29", ")")
                .Replace("%20", "+");

            using var sha256 = SHA256.Create();
            byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawUrlEncoded));

            // 轉為全大寫 16 進位字串
            return Convert.ToHexString(hashBytes).ToUpper();
        }
    }
}
