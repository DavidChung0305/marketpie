using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.Models
{
    public class CSupportTicketWrap
    {
        private SupportTicket _ticket;

        public SupportTicket ticket
        {
            get => _ticket;
            set => _ticket = value;
        }

        public CSupportTicketWrap()
        {
            _ticket = new SupportTicket();
        }

        [Key]
        public int TicketId
        {
            get => _ticket.TicketId;
            set => _ticket.TicketId = value;
        }

        [DisplayName("案件編號")]
        public string TicketNo
        {
            get => _ticket.TicketNo;
            set => _ticket.TicketNo = value;
        }

        [DisplayName("會員 ID")]
        public int AccountId
        {
            get => _ticket.AccountId;
            set => _ticket.AccountId = value;
        }

        [DisplayName("攤位/市集 ID")]
        public int? MarketId
        {
            get => _ticket.MarketId;
            set => _ticket.MarketId = value;
        }

        [DisplayName("主旨")]
        public string Subject
        {
            get => _ticket.Subject;
            set => _ticket.Subject = value;
        }

        [DisplayName("問題描述")]
        public string Description
        {
            get => _ticket.Description;
            set => _ticket.Description = value;
        }

        [DisplayName("處理狀態")]
        public int Status
        {
            get => _ticket.Status;
            set => _ticket.Status = value;
        }

        //0 未處理 / 1 已讀 / 2 已回覆 / 3 已結案
        [DisplayName("處理狀態")]
        public string StatusName
        {
            get
            {
                return Status switch
                {
                    0 => "未處理",
                    1 => "已讀",
                    2 => "已回覆",
                    3 => "已結案",
                    _ => "未知"
                };
            }
        }

        [DisplayName("審核/客服人員 ID")]
        public int? StaffId
        {
            get => _ticket.StaffId;
            set => _ticket.StaffId = value;
        }

        [DisplayName("客服回覆內容")]
        public string? Reply
        {
            get => _ticket.Reply;
            set => _ticket.Reply = value;
        }

        [DisplayName("建立時間")]
        public DateTime CreatedTime
        {
            get => _ticket.CreatedTime;
            set => _ticket.CreatedTime = value;
        }

        [DisplayName("更新時間")]
        public DateTime? UpdatedTime
        {
            get => _ticket.UpdatedTime;
            set => _ticket.UpdatedTime = value;
        }

        [DisplayName("會員 Email")]
        public string AccountEmail { get; set; }





        [DisplayName("案件類別")]
        public int CategoryId
        {
            get=>_ticket.CategoryId;
            set=>_ticket.CategoryId = value;
        }

        [DisplayName("案件類別")]
        public string CategoryName => ((CEnums.TicketCategory)CategoryId) switch
        {
            CEnums.TicketCategory.一般問題 => "一般問題",
            CEnums.TicketCategory.帳號問題 => "帳號問題",
            CEnums.TicketCategory.刊登問題 => "刊登問題",
            CEnums.TicketCategory.修改申請 => "修改申請",
            CEnums.TicketCategory.審核問題 => "審核問題",
            CEnums.TicketCategory.報名問題 => "報名問題",
            CEnums.TicketCategory.繳費問題 => "繳費問題",
            CEnums.TicketCategory.檢舉用戶 => "檢舉用戶",
            CEnums.TicketCategory.其他問題 => "其他問題",
            _ => "未知類別"
        };
    }
}