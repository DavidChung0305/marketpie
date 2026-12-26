using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels
{
    public class SupportTicketReplyViewModel
    {
        public int TicketId { get; set; }

        [DisplayName("案件編號")]
        public string TicketNo { get; set; } = null!;

        [DisplayName("會員 ID")]
        public int AccountId { get; set; }

        [DisplayName("主旨")]
        public string Subject { get; set; } = null!;

        [DisplayName("問題詳細描述")]
        public string Description { get; set; } = null!;

        [DisplayName("建立時間")]
        public DateTime CreatedTime { get; set; }

        //[Required(ErrorMessage = "請輸入回覆內容")]
        [DisplayName("客服回覆")]
        public string? Reply { get; set; } = null!;

        [Required(ErrorMessage = "請選擇案件狀態")]
        [DisplayName("案件狀態")]
        public int Status { get; set; }

        [ValidateNever]
        public string AccountEmail { get; set; }
        [ValidateNever]
        public string AccountName { get; set; }
        [ValidateNever]
        public string CategoryName {  get; set; }=null!;
    }
}