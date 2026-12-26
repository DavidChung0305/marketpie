using Microsoft.EntityFrameworkCore;
using prjMarketPie.Models;
using prjMarketPie.ViewModels;
using static prjMarketPie.Models.CEnums;

namespace prjMarketPie.Services
{
    public class CCurrentPersonService
    {   // 此 Service 用來處理：目前登入者、Session
        // 讀取 HTTP 發送甚麼請求過來
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly MarketpiedbContext _context;
        public CCurrentPersonService(IHttpContextAccessor contextAccessor,MarketpiedbContext context)
        {
            _contextAccessor = contextAccessor;
            _context = context;
        }
        private ISession session => _contextAccessor.HttpContext!.Session;
        // 從 Session 取得帳號 ID
        public int? GetAccountId(CEnums.LoginType loginType)
        {
            if (loginType == CEnums.LoginType.Admin)
            {
                return session.GetInt32(CDictionary.SK_ADMIN_LOGINED_ACCOUNT_ID);
            }
            return session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID);
        }
        // 從後台 Session 的帳號 ID 取得平台人員 ID (查無則回傳 null)
        public int? GetLoginStaffId()
        {
            int? accountId = GetAccountId(CEnums.LoginType.Admin);
            if (accountId == null)
                return null;
            return _context.Staffs
                .Where(s => s.AccountId == accountId)
                .Select(s => (int?)s.StaffId)
                .FirstOrDefault();
        }
        // 從 Session 取得身分 ID
        public int? GetRoleId(CEnums.LoginType loginType)
        {
            if (loginType == CEnums.LoginType.Admin)
            {
                return session.GetInt32(CDictionary.SK_ADMIN_LOGINED_ROLE_ID);
            }
            return session.GetInt32(CDictionary.SK_USER_LOGINED_ROLE_ID);
        }
        // 從 Session 取得身分名稱
        public string? GetRoleName(CEnums.LoginType loginType)
        {
            if (loginType == CEnums.LoginType.Admin)
            {
                return session.GetString(CDictionary.SK_ADMIN_LOGINED_ROLE_NAME);
            }
            return session.GetString(CDictionary.SK_USER_LOGINED_ROLE_NAME);
        }
        // 從 Session 取得使用者名稱
        public string? GetPersonName(CEnums.LoginType loginType)
        {
            if (loginType == CEnums.LoginType.Admin)
            {
                return session.GetString(CDictionary.SK_ADMIN_LOGINED_ACCOUNT_NAME);
            }
            return session.GetString(CDictionary.SK_USER_LOGINED_ACCOUNT_NAME);
        }
        // 更新目前登入者的 Session_Name
        public void UpdatePersonName(CEnums.LoginType loginType, string name)
        {
            if (loginType == CEnums.LoginType.Admin)
            {
                session.SetString(CDictionary.SK_ADMIN_LOGINED_ACCOUNT_NAME, name);
            }
            else
            {
                session.SetString(CDictionary.SK_USER_LOGINED_ACCOUNT_NAME, name);
            }
        }
        // 把 AccountStatus 轉成對應的 StatusName
        public string GetStatusNameByStatus(int status)
        {
            CEnums.AccountStatus accountStatus = (CEnums.AccountStatus)status;
            return accountStatus.ToString();
        }
        // 把 RoleId 轉成對應的 RoleName
        public string GetRoleNameByRoleId(int roleId)
        {
            CEnums.Role role = (CEnums.Role)roleId;
            return role.ToString();
        }
        // 檢查是否已登入並把結果 存到 Session
        public bool IsLoggedIn(CEnums.LoginType loginType)
        { 
            return GetAccountId(loginType).HasValue;
        }
        // 把目前登入者的資料 存到 Session
        public void SetLogin(CEnums.LoginType loginType ,CLoginPersonViewModel vm)
        {
            if (loginType == CEnums.LoginType.Admin)
            {
                session.SetInt32(CDictionary.SK_ADMIN_LOGINED_ACCOUNT_ID, vm.AccountId);
                session.SetInt32(CDictionary.SK_ADMIN_LOGINED_ROLE_ID, vm.RoleId);
                session.SetString(CDictionary.SK_ADMIN_LOGINED_ROLE_NAME, vm.RoleName);
                session.SetString(CDictionary.SK_ADMIN_LOGINED_ACCOUNT_NAME, vm.PersonName);
            }
            else
            {
                session.SetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID, vm.AccountId);
                session.SetInt32(CDictionary.SK_USER_LOGINED_ROLE_ID, vm.RoleId);
                session.SetString(CDictionary.SK_USER_LOGINED_ROLE_NAME, vm.RoleName);
                session.SetString(CDictionary.SK_USER_LOGINED_ACCOUNT_NAME, vm.PersonName);
            }
        }
        // 登出 (清除登入者的 Session 資料)
        public void Logout(CEnums.LoginType loginType)
        {
            if (loginType == CEnums.LoginType.Admin)
            {
                session.Remove(CDictionary.SK_ADMIN_LOGINED_ACCOUNT_ID);
                session.Remove(CDictionary.SK_ADMIN_LOGINED_ROLE_ID);
                session.Remove(CDictionary.SK_ADMIN_LOGINED_ROLE_NAME);
                session.Remove(CDictionary.SK_ADMIN_LOGINED_ACCOUNT_NAME);
            }
            else
            {
                session.Remove(CDictionary.SK_USER_LOGINED_ACCOUNT_ID);
                session.Remove(CDictionary.SK_USER_LOGINED_ROLE_ID);
                session.Remove(CDictionary.SK_USER_LOGINED_ROLE_NAME);
                session.Remove(CDictionary.SK_USER_LOGINED_ACCOUNT_NAME);
            }
        }
        // 取得登入者基本資訊
        public CLoginPersonViewModel? GetLoginPerson(int accountId)
        {
            Account? account = _context.Accounts.AsNoTracking().FirstOrDefault(a => a.AccountId == accountId);

            if (account == null)
                return null;

            CLoginPersonViewModel vm = new CLoginPersonViewModel
            {
                AccountId = account.AccountId,
                AccountEmail = account.AccountEmail,
                Status = account.Status,
                StatusName = GetStatusNameByStatus(account.Status),
            };

            SetLoginPersonRole(vm, account.AccountId);
            return vm;
        }
        // 取得登入者身分
        public void SetLoginPersonRole(CLoginPersonViewModel vm, int accountId)
        {
            // Staff
            Staff? staff = _context.Staffs.AsNoTracking().FirstOrDefault(a => a.AccountId == accountId);
            if (staff != null)
            {
                vm.RoleId = staff.RoleId;
                vm.RoleName = GetRoleNameByRoleId(staff.RoleId);
                vm.PersonName = staff.StaffName;
                return;
            }
            // Organizer
            Organizer? organizer = _context.Organizers.AsNoTracking().FirstOrDefault(a => a.AccountId == accountId);
            if (organizer != null)
            {
                vm.RoleId = organizer.RoleId;
                vm.RoleName = GetRoleNameByRoleId(organizer.RoleId);
                vm.PersonName = organizer.OrganizerName;
                return;
            }
            // Vendor
            Vendor? vendor = _context.Vendors.AsNoTracking().FirstOrDefault(a => a.AccountId == accountId);
            if (vendor != null)
            {
                vm.RoleId = vendor.RoleId;
                vm.RoleName = GetRoleNameByRoleId(vendor.RoleId);
                vm.PersonName = vendor.VendorName;
                return;
            }
            Member? member = _context.Members.AsNoTracking().FirstOrDefault(a => a.AccountId == accountId);
            if (member != null)
            {
                vm.RoleId = member.RoleId;
                vm.RoleName = GetRoleNameByRoleId(member.RoleId);
                vm.PersonName = member.Name;
                return;
            }
        }
        // 檢查目前登入的後台帳號是否仍為正常狀態
        public CEnums.AccountStatus? GetCurrentAccountStatus(CEnums.LoginType loginType)
        {
            int? accountId = GetAccountId(loginType);
            if (accountId == null)
                return null;
            if (loginType == CEnums.LoginType.Admin) // 後台登入者必需是平台人員
            {
                bool isStaff = _context.Staffs.Any(s => s.AccountId == accountId.Value);
                if (!isStaff)
                    return null;
            }
            else // 前台登入者必需是主辦方、攤商或一般會員
            {
                bool isUser = 
                    _context.Organizers.Any(o => o.AccountId == accountId.Value) ||
                    _context.Vendors.Any(v => v.AccountId == accountId.Value) ||
                    _context.Members.Any(m => m.AccountId == accountId.Value);
                if (!isUser)
                    return null;
            }
            int? status = _context.Accounts
                .Where(a => a.AccountId == accountId.Value)
                .Select(a => (int?)a.Status)
                .FirstOrDefault();
            if (status == null || !Enum.IsDefined(typeof(CEnums.AccountStatus), status.Value))
                return null;
            return (CEnums.AccountStatus)status.Value;
        }
    }
}
