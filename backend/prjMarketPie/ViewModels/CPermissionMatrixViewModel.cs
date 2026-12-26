using System.ComponentModel;

namespace prjMarketPie.ViewModels
{
    public class CPermissionMatrixViewModel
    {
        public int PermissionId { get; set; }
        [DisplayName("權限代碼")]
        public string PermissionCode { get; set; } = null!;
        [DisplayName("權限名稱")]
        public string PermissionName { get; set; } = null!;
        [DisplayName("權限說明")]
        public string Description { get; set; } = null!;
        // 列出權限要分別給哪些角色使用
        public List<CRolesViewModel> Roles { get; set; } = new List<CRolesViewModel>();
    }
}
