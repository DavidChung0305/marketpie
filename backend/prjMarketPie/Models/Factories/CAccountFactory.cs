using prjMarketPie.Models.Wraps;
using prjMarketPie.ViewModels;

namespace prjMarketPie.Models.Factories
{
    public class CAccountFactory
    {
        //private readonly MarketpiedbContext _context;
        //public CAccountFactory(MarketpiedbContext context)
        //{ 
        //    _context = context;
        //}
        // 查帳號
        //public Account? GetAccountByEmail(string email)
        //{
        //    return _context.Accounts.FirstOrDefault(a => a.AccountEmail == email);
        //}
        // 把 AccountStatus 轉成對應的 StatusName
        //public string GetStatusName(int status)
        //{
        //    CEnums.AccountStatus accountStatus = (CEnums.AccountStatus)status;
        //    return accountStatus.ToString();
        //}
        //// 把 RoleId 轉成對應的 RoleName
        //public string GetRoleName(int roleId)
        //{ 
        //    CEnums.Role role = (CEnums.Role)roleId;
        //    return role.ToString();
        //}
        // 檢查 Email 是否已註冊
        //public bool IsEmailRegistered(string email)
        //{
        //    bool result = _context.Accounts.Any(a => a.AccountEmail == email);
        //    return result;
        //}
        //// 創建帳號
        //public Account CreateAccount(CAccountWrap accountWrap, DateTime now)
        //{
        //    Account account = accountWrap.account;

        //    account.Status = (int)CEnums.AccountStatus.正常;
        //    account.CreatedTime = now;

        //    _context.Accounts.Add(account);
        //    _context.SaveChanges();

        //    return account;
        //}
        // 檢查帳密與狀態
        //public string CheckLogin(CLoginViewModel vm, Account? account)
        //{
        //    if (account == null)
        //    {
        //        return "帳號或密碼有誤";
        //    }
        //    if (account.Password != vm.Password)
        //    {
        //        return "帳號或密碼有誤";
        //    }
        //    if (account.Status == (int)CEnums.AccountStatus.停權)
        //    {
        //        return "此帳號已被停權，若有疑問請聯繫客服";
        //    }
        //    if (account.Status == (int)CEnums.AccountStatus.封鎖)
        //    {
        //        return "此帳號已被封鎖，若要登入請按'忘記密碼";
        //    }
        //    if (account.Status == (int)CEnums.AccountStatus.停用)
        //    {
        //        return "此帳號已停用，若有疑問請聯繫客服";
        //    }
        //    return "";
        //}
        // 取得登入者基本資訊
        //public CLoginPersonViewModel? GetLoginPerson(int accountId)
        //{ 
        //    Account? account = _context.Accounts.FirstOrDefault(a => a.AccountId == accountId);
        //    if (account == null)
        //        return null;
        //    CLoginPersonViewModel vm = new CLoginPersonViewModel();
        //    vm.AccountId = account.AccountId;
        //    vm.AccountEmail = account.AccountEmail;
        //    vm.Status = account.Status;
        //    vm.StatusName = GetStatusName(account.Status);
        //    SetLoginPersonRole(vm, account.AccountId);
        //    return vm;
        //}
        // 取得登入者身分
        //public void SetLoginPersonRole(CLoginPersonViewModel vm, int accountId)
        //{
        //    // Staff
        //    Staff? staff = _context.Staffs.FirstOrDefault(a => a.AccountId == accountId);
        //    if (staff != null)
        //    { 
        //        vm.RoleId = staff.RoleId;
        //        vm.RoleName = GetRoleName(staff.RoleId);
        //        vm.PersonName = staff.StaffName;
        //        return;
        //    }
        //    // Organizer
        //   Organizer? organizer = _context.Organizers.FirstOrDefault(a => a.AccountId == accountId);
        //    if (organizer != null)
        //    {
        //        vm.RoleId = organizer.RoleId;
        //        vm.RoleName = GetRoleName(organizer.RoleId);
        //        vm.PersonName = organizer.OrganizerName;
        //        return;
        //    }
        //    // Vendor
        //    Vendor? vendor = _context.Vendors.FirstOrDefault(a => a.AccountId == accountId);
        //    if (vendor != null)
        //    {
        //        vm.RoleId = vendor.RoleId;
        //        vm.RoleName = GetRoleName(vendor.RoleId);
        //        vm.PersonName = vendor.VendorName;
        //        return;
        //    }
        //    Member? member = _context.Members.FirstOrDefault(a => a.AccountId == accountId);
        //    if (member != null)
        //    {
        //        vm.RoleId = member.RoleId;
        //        vm.RoleName = GetRoleName(member.RoleId);
        //        vm.PersonName = member.Name;
        //        return;
        //    }
        //}
        // 修改帳號狀態
        //public bool UpdateStatus(int accountId, string statusName)
        //{ 
        //    Account? account = _context.Accounts.FirstOrDefault(a => a.AccountId == accountId);
        //    if (account == null)
        //        return false;
        //    if (statusName == "正常")
        //    {
        //        account.Status = (int)CEnums.AccountStatus.正常;
        //    }
        //    else if (statusName == "停權")
        //    {
        //        account.Status = (int)CEnums.AccountStatus.停權;
        //    }
        //    else if (statusName == "停用")
        //    {
        //        account.Status = (int)CEnums.AccountStatus.停用;
        //    }
        //    else
        //        return false;
        //    _context.SaveChanges();
        //    return true;
        //}
    }
}
