namespace prjMarketPie.ViewModels
{
    public class CRolesViewModel
    {
        public int RoleId { get; set; }

        public string RoleName { get; set; } = null!;
        // 會對應畫面上的 Checkbox
        public bool IsActive { get; set; }
    }
}
