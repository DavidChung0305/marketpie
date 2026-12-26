namespace prjMarketPie.ViewModels
{
    public class CAccountSuspensionListViewModel
    {
        public int SuspensionId { get; set; }

        public int AccountId { get; set; }

        public string AccountEmail { get; set; } = "";

        public string UserName { get; set; } = "";

        public string RoleName { get; set; } = "";

        public int StaffId { get; set; }

        public string StaffName { get; set; } = "";

        public string Reason { get; set; } = "";

        public DateTime StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public bool IsActive { get; set; }

        // 由停權紀錄判斷狀態，不直接使用 Accounts.Status
        public string SuspensionStatus =>
            IsActive ? "停權中" : "已解除";
    }
}
