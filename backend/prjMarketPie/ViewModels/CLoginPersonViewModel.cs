namespace prjMarketPie.ViewModels
{
    public class CLoginPersonViewModel
    {
        public int AccountId { get; set; }
        public string AccountEmail { get; set; } = "";
        public int Status { get; set; }
        public string StatusName { get; set; } = "";
        public int RoleId { get; set; }
        public string RoleName { get; set; } = "";
        public string PersonName { get; set; } = "";
    }
}
