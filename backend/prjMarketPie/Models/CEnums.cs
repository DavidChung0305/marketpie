namespace prjMarketPie.Models
{
    public class CEnums
    {
        public enum AccountStatus
        { //帳號狀態
            正常 = 0,
            停權 = 1,
            封鎖 = 2, //密碼連續錯誤5次
            停用 = 3 //軟刪除帳號
        }
        public enum Role
        { 
            最高管理者 = 1,
            管理者 = 2,
            客服 = 3,
            一般員工 = 4,
            主辦方 = 5,
            攤商 = 6,
            一般會員 = 7
        }
        public enum LoginType
        { 
            // 後端使用者
            Admin,
            // 前端使用者
            User
        }
        public enum TicketCategory
        {
            一般問題 = 1,
            帳號問題 = 2,
            刊登問題 = 3,
            修改申請 = 4,
            審核問題 = 5,
            報名問題 = 6,
            繳費問題 = 7,
            檢舉用戶 = 8,
            其他問題 = 9
        }
    }
}
