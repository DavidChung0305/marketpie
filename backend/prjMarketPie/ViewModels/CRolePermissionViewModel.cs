using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace prjMarketPie.ViewModels
{
    public class CRolePermissionViewModel
    {
        [Key]
        public int PermissionId { get; set; }
        [DisplayName("權限代碼")]
        public string PermissionCode { get; set; } = null!;
        [DisplayName("權限名稱")]
        public string PermissionName { get; set; } = null!;
        [DisplayName("權限說明")]
        public string Description { get; set; } = null!;
        public int RoleId { get; set; }
        [DisplayName("身分")]
        public string RoleName { get; set; } = null!;

        public bool IsActive { get; set; }
    }
}
