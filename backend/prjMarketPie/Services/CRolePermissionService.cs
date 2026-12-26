using prjMarketPie.Models;
using prjMarketPie.ViewModels;

namespace prjMarketPie.Services
{
    public class CRolePermissionService
    {   // 此 Service 用來處理：身分權限相關功能
        private readonly MarketpiedbContext _context;
        public CRolePermissionService(MarketpiedbContext context)
        {
            _context = context;
        }
        // 平台方身分群組
        private List<int> GetStaffRoleIds()
        {
            return new List<int>
            {
                (int)CEnums.Role.最高管理者,
                (int)CEnums.Role.管理者,
                (int)CEnums.Role.客服,
                (int)CEnums.Role.一般員工
            };
        }
        // 使用者身分群組
        private List<int> GetUserRoleIds()
        {
            return new List<int>
            {
                (int)CEnums.Role.主辦方,
                (int)CEnums.Role.攤商,
                (int)CEnums.Role.一般會員
            };
        }
        // 取得已啟用的身分
        public List<Role> GetActiveRoles()
        {
            return _context.Roles.Where(r => r.IsActive).OrderBy(r => r.RoleId).ToList();
        }
        // 取得平台方身分
        public List<Role> GetActiveStaffRoles()
        {
            var roleIds = GetStaffRoleIds();
            return _context.Roles.Where(r => r.IsActive && roleIds.Contains(r.RoleId)).OrderBy(r => r.RoleId).ToList();
        }
        // 取得使用者身分
        public List<Role> GetActiveUserRoles()
        {
            var roleIds = GetUserRoleIds();
            return _context.Roles.Where(r => r.IsActive && roleIds.Contains(r.RoleId)).OrderBy(r => r.RoleId).ToList();
        }
        // 取得已啟用的權限
        public List<Permission> GetActivePermissions()
        {
            return _context.Permissions.Where(p => p.IsActive).ToList();
        }
        // 取得平台方已啟用的權限
        public List<Permission> GetActiveStaffPermissions()
        {
            return _context.Permissions.Where(p => p.IsActive && p.PermissionCode.StartsWith("A")).ToList();
        }
        // 取得使用者已啟用的權限
        public List<Permission> GetActiveUserPermissions()
        {
            return _context.Permissions.Where(p => p.IsActive && p.PermissionCode.StartsWith("U")).ToList();
        }

        private List<CRolePermissionViewModel> GetPermissionMatrix(List<Role> roles, List<Permission> permissions)
        {
            var matrixList = new List<CRolePermissionViewModel>();
            var roleIds = roles.Select(r => r.RoleId).ToList();
            var permissionIds = permissions.Select(p => p.PermissionId).ToList();
            var rolePermissions = _context.RolePermissions
                .Where(rp => roleIds.Contains(rp.RoleId) && permissionIds.Contains(rp.PermissionId))
                .ToDictionary(rp => (rp.RoleId, rp.PermissionId), rp => rp.IsActive);
            foreach (var p in permissions)
            {
                foreach (var r in roles)
                {
                    bool isActive = rolePermissions.TryGetValue((r.RoleId, p.PermissionId), out bool active) && active;
                    matrixList.Add(new CRolePermissionViewModel
                    {
                        PermissionId = p.PermissionId,
                        PermissionCode = p.PermissionCode,
                        PermissionName = p.PermissionName,
                        Description = p.Description,
                        RoleId = r.RoleId,
                        RoleName = r.RoleName,
                        IsActive = isActive
                    });
                }
            }
            return matrixList;
        }
        // 取得平台方權限矩陣
        public List<CRolePermissionViewModel> GetStaffPermissionMatrix()
        {
            var roles = GetActiveStaffRoles();
            var permissions = GetActiveStaffPermissions();
            return GetPermissionMatrix(roles, permissions);
        }
        // 取得使用者權限矩陣
        public List<CRolePermissionViewModel> GetUserPermissionMatrix()
        {
            var roles = GetActiveUserRoles();
            var permissions = GetActiveUserPermissions();
            return GetPermissionMatrix(roles, permissions);
        }
        // 修改單筆角色權限
        public void UpdateRolePermission(CUpdateRolePermissionViewModel vm)
        {
            var rolePermission = _context.RolePermissions.FirstOrDefault(rp => rp.PermissionId == vm.PermissionId && rp.RoleId == vm.RoleId);
            if (rolePermission == null)
            {
                rolePermission = new RolePermission
                {
                    PermissionId = vm.PermissionId,
                    RoleId = vm.RoleId,
                    IsActive = vm.IsActive,
                };
                _context.RolePermissions.Add(rolePermission);
            }
            rolePermission.IsActive = vm.IsActive;
        }
        // 修改多筆角色權限
        public void UpdateRolePermissions(List<CUpdateRolePermissionViewModel> vmList)
        {   // 有幾筆'待修改資料'就執行幾次'修改單筆角色權限'
            foreach (var vm in vmList)
            {
                UpdateRolePermission(vm);
            }
            _context.SaveChanges();
        }
        // 檢查指定身分是否有指定權限
        public bool HasPermission(int roleId, string permissionCode)
        {
            return (
                from rp  in _context.RolePermissions
                join r in _context.Roles on  rp.RoleId equals r.RoleId
                join p in _context.Permissions on rp.PermissionId equals p.PermissionId
                where 
                    rp.RoleId == roleId &&
                    rp.IsActive &&
                    r.IsActive &&
                    p.IsActive &&
                    p.PermissionCode == permissionCode
                select rp).Any();
        }
        // 判斷目前登入者的身分是否可以修改指定身分的權限
        public bool CanModifyRole(int currentRoleId, int targetRoleId)
        {
            // 最高管理者：不能修改自己的權限
            if (currentRoleId == (int)CEnums.Role.最高管理者)
            {
                return targetRoleId != (int)CEnums.Role.最高管理者;
            }
            // 管理者：不能修改最高管理者及自己的權限
            if (currentRoleId == (int)CEnums.Role.管理者)
            {
                return targetRoleId != (int)CEnums.Role.最高管理者
                    && targetRoleId != (int)CEnums.Role.管理者;
            }
            // 其他身分一律不能修改權限
            return false;
        }

        // 符合任一權限即可 ( OR )
        public bool HasAnyPermission(int roleId, params string[] permissionCodes)
        {
            if (permissionCodes == null ||
                permissionCodes.Length == 0 ||
                permissionCodes.Any(string.IsNullOrWhiteSpace))
            {
                return false;
            }

            return (
                from rp in _context.RolePermissions
                join r in _context.Roles on rp.RoleId equals r.RoleId
                join p in _context.Permissions on rp.PermissionId equals p.PermissionId
                where 
                    rp.RoleId == roleId &&
                    rp.IsActive &&
                    r.IsActive &&
                    p.IsActive &&
                    permissionCodes.Contains(p.PermissionCode)
                select rp
            ).Any();
        }

        // 必須符合全部權限 ( AND )
        public bool HasAllPermissions(int roleId, params string[] permissionCodes)
        {
            if (permissionCodes == null ||
                permissionCodes.Length == 0 ||
                permissionCodes.Any(string.IsNullOrWhiteSpace))
            {
                return false;
            }

            var codes = permissionCodes.Distinct().ToArray();

            int matchedCount = (
                from rp in _context.RolePermissions
                join r in _context.Roles on rp.RoleId equals r.RoleId
                join p in _context.Permissions on rp.PermissionId equals p.PermissionId
                where
                    rp.RoleId == roleId &&
                    rp.IsActive &&
                    r.IsActive &&
                    p.IsActive &&
                    codes.Contains(p.PermissionCode)
                select p.PermissionCode
            ).Distinct().Count();

            return matchedCount == codes.Length;
        }
    }
}
