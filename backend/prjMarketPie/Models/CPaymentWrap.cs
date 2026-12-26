using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.Models
{
    public class CPaymentWrap
    {
        private Payment _payment;
        public Payment payment
        {
            get { return _payment; }
            set { _payment = value; }
        }

        public CPaymentWrap()
        {
            _payment = new Payment();
        }

        [Key]
        public int PaymentId
        {
            get { return _payment.PaymentId; }
            set { _payment.PaymentId = value; }
        }

        [DisplayName("付款單號")]
        public string PaymentNo
        {
            get { return _payment.PaymentNo; }
            set { _payment.PaymentNo = value; }
        }

        [Required(ErrorMessage = "請輸入金額")]
        [DisplayName("金額")]
        public decimal Amount
        {
            get { return _payment.Amount; }
            set { _payment.Amount = value; }
        }

        [DisplayName("付款類型")]
        public int PaymentType
        {
            get { return _payment.PaymentType; }
            set { _payment.PaymentType = value; }
        }

        // 1攤位租金 2廣告曝光 3刊登方案
        [DisplayName("付款類型")]
        public string PaymentTypeName
        {
            get
            {
                if (PaymentType == 1)
                    return "攤位租金";
                if (PaymentType == 2)
                    return "廣告曝光";
                if (PaymentType == 3)
                    return "刊登方案";

                return "未知";
            }
        }

        [DisplayName("付款方式")]
        public int PaymentMethod
        {
            get { return _payment.PaymentMethod; }
            set { _payment.PaymentMethod = value; }
        }

        // 1信用卡 2LINE Pay 3銀行轉帳
        [DisplayName("付款方式")]
        public string PaymentMethodName
        {
            get
            {
                if (PaymentMethod == 1)
                    return "信用卡";
                if (PaymentMethod == 2)
                    return "LINE Pay";
                if (PaymentMethod == 3)
                    return "銀行轉帳";

                return "未知";
            }
        }

        [DisplayName("付款狀態")]
        public int PaymentStatus
        {
            get { return _payment.PaymentStatus; }
            set { _payment.PaymentStatus = value; }
        }

        // 0未付款 1已付款 2已退款
        [DisplayName("付款狀態")]
        public string PaymentStatusName
        {
            get
            {
                if (PaymentStatus == 0)
                    return "未付款";
                if (PaymentStatus == 1)
                    return "已付款";
                if (PaymentStatus == 2)
                    return "已退款";

                return "未知";
            }
        }

        [DisplayName("交易序號")]
        public string? TransactionNo
        {
            get { return _payment.TransactionNo; }
            set { _payment.TransactionNo = value; }
        }

        [DisplayName("付款時間")]
        public DateTime? PaidTime
        {
            get { return _payment.PaidTime; }
            set { _payment.PaidTime = value; }
        }

        [DisplayName("確認時間")]
        public DateTime? ConfirmedTime
        {
            get { return _payment.ConfirmedTime; }
            set { _payment.ConfirmedTime = value; }
        }

        [DisplayName("審核人員")]
        public int? ConfirmedStaffId
        {
            get { return _payment.ConfirmedStaffId; }
            set { _payment.ConfirmedStaffId = value; }
        }

        [DisplayName("建立時間")]
        public DateTime CreatedTime
        {
            get { return _payment.CreatedTime; }
            set { _payment.CreatedTime = value; }
        }
    }
}