using Microsoft.AspNetCore.Mvc.Rendering;
using prjMarketPie.ViewModels;

namespace prjMarketPie.Models.Factories
{
    public class CAdminUserFactory
    {
        //private readonly MarketpiedbContext _context;
        //private readonly CAccountFactory _accountFactory;
        //public CAdminUserFactory(MarketpiedbContext context)
        //{ 
        //    _context = context;
        //    _accountFactory = new CAccountFactory(context);
        //}
        // 用下拉式選單表列身分
        //public List<SelectListItem> GetUserRolesList()
        //{
        //    var roles = _context.Roles.Where
        //        (r =>
        //            r.RoleName == "主辦方" ||
        //            r.RoleName == "攤商" ||
        //            r.RoleName == "一般會員"
        //        );
        //    var items = roles.Select(r => new SelectListItem
        //    {
        //        Value = r.RoleId.ToString(),
        //        Text = r.RoleName,
        //    });
        //    return items.ToList();
        //}
        //public List<CUserListViewModel> GetUserList()
        //{ // 把主辦方、攤商、一般會員的資料都放到 UserList
        //    List<CUserListViewModel> userList = new List<CUserListViewModel>();
        //    // 主辦方資料
        //    var organizers = from o in _context.Organizers
        //                     join a in _context.Accounts
        //                     on o.AccountId equals a.AccountId
        //                     select new
        //                     {
        //                         o.OrganizerId,
        //                         o.AccountId,
        //                         o.RoleId,
        //                         a.AccountEmail,
        //                         o.OrganizerName,
        //                         o.ContactName,
        //                         o.ContactPhone,
        //                         o.TaxId,
        //                         a.Status,
        //                         o.CreatedTime
        //                     };
        //    foreach (var o in organizers)
        //    {
        //        CUserListViewModel vm = new CUserListViewModel();
        //        vm.UserId = o.OrganizerId;
        //        vm.AccountId = o.AccountId;
        //        vm.RoleName = _accountFactory.GetRoleName(o.RoleId);
        //        vm.AccountEmail = o.AccountEmail;
        //        vm.Name = o.OrganizerName;
        //        vm.ContactName = o.ContactName;
        //        vm.ContactPhone = o.ContactPhone;
        //        vm.TaxId = o.TaxId;
        //        vm.StatusName = _accountFactory.GetStatusName(o.Status);
        //        vm.CreatedTime = o.CreatedTime;
        //        userList.Add(vm);
        //    }
        //    // 攤商資料
        //    var vendors = from v in _context.Vendors
        //                  join a in _context.Accounts
        //                  on v.AccountId equals a.AccountId
        //                  select new
        //                  {
        //                      v.VendorId,
        //                      v.AccountId,
        //                      v.RoleId,
        //                      a.AccountEmail,
        //                      v.VendorName,
        //                      v.ContactName,
        //                      v.ContactPhone,
        //                      v.TaxId,
        //                      a.Status,
        //                      v.CreatedTime
        //                  };
        //    foreach (var v in vendors)
        //    {
        //        CUserListViewModel vm = new CUserListViewModel();
        //        vm.UserId = v.VendorId;
        //        vm.AccountId = v.AccountId;
        //        vm.RoleName = _accountFactory.GetRoleName(v.RoleId);
        //        vm.AccountEmail = v.AccountEmail;
        //        vm.Name = v.VendorName;
        //        vm.ContactName = v.ContactName;
        //        vm.ContactPhone = v.ContactPhone;
        //        vm.TaxId = v.TaxId;
        //        vm.StatusName = _accountFactory.GetStatusName(v.Status);
        //        vm.CreatedTime = v.CreatedTime;
        //        userList.Add(vm);
        //    }
        //    // 一般會員資料
        //    var members = from m in _context.Members
        //                  join a in _context.Accounts
        //                  on m.AccountId equals a.AccountId
        //                  select new
        //                  {
        //                      m.MemberId,
        //                      m.AccountId,
        //                      m.RoleId,
        //                      a.AccountEmail,
        //                      m.Name,
        //                      m.Phone,
        //                      a.Status,
        //                      m.CreatedTime
        //                  };
        //    foreach (var m in members)
        //    {
        //        CUserListViewModel vm = new CUserListViewModel();
        //        vm.UserId = m.MemberId;
        //        vm.AccountId = m.AccountId;
        //        vm.RoleName = _accountFactory.GetRoleName(m.RoleId);
        //        vm.AccountEmail = m.AccountEmail;
        //        vm.Name = m.Name;
        //        vm.ContactName = null;
        //        vm.ContactPhone = m.Phone;
        //        vm.TaxId = null;
        //        vm.StatusName = _accountFactory.GetStatusName(m.Status);
        //        vm.CreatedTime = m.CreatedTime;
        //        userList.Add(vm);
        //    }
        //    return userList;
        //}
        //public CUserFormViewModel? GetUserByAccountId(int accountId)
        //{ 
        //    var userAccount = _context.Accounts.FirstOrDefault(a => a.AccountId == accountId);
        //    if (userAccount == null)
        //        return null;
        //    CUserFormViewModel vm = new CUserFormViewModel();
        //    // account 是 CAccountWrap 裡面的，查到的 AccountId、Email、Status、CreatedTime 都會直接放到 userAccount
        //    vm.AccountWrap.account = userAccount;
        //    vm.StatusName = _accountFactory.GetStatusName(userAccount.Status);
        //    // 主辦方
        //    var userOrganizer = _context.Organizers.FirstOrDefault(o => o.AccountId == accountId);
        //    if (userOrganizer != null)
        //    { 
        //        vm.OrganizerWrap.organizer = userOrganizer;
        //        vm.RoleName = _accountFactory.GetRoleName(userOrganizer.RoleId);
        //        vm.Name = userOrganizer.OrganizerName;
        //        vm.ContactName = userOrganizer.ContactName;
        //        vm.ContactPhone = userOrganizer.ContactPhone;
        //        vm.TaxId = userOrganizer.TaxId;
        //        return vm;
        //    }
        //    // 攤商
        //    var userVendor = _context.Vendors.FirstOrDefault(v => v.AccountId == accountId);
        //    if (userVendor != null)
        //    { 
        //        vm.VendorWrap.vendor = userVendor;
        //        vm.RoleName = _accountFactory.GetRoleName(userVendor.RoleId);
        //        vm.Name = userVendor.VendorName;
        //        vm.ContactName = userVendor.ContactName;
        //        vm.ContactPhone = userVendor.ContactPhone;
        //        vm.TaxId= userVendor.TaxId;
        //        return vm;
        //    }
        //    // 一般會員
        //    var userMember = _context.Members.FirstOrDefault( m => m.AccountId == accountId);
        //    if (userMember != null)
        //    {
        //        vm.MemberWrap.member = userMember;
        //        vm.RoleName = _accountFactory.GetRoleName(userMember.RoleId);
        //        vm.Name = userMember.Name;
        //        vm.ContactName = null;
        //        vm.ContactPhone = userMember.Phone;
        //        vm.TaxId = null;
        //        return vm;
        //    }
        //    // 這裡的 null 是指：雖然有這個 AccountId ，但對應的身分不屬於主辦方、攤商及一般會員
        //    return null;
        //}
        //public List<CUserListViewModel> SearchUsers(string? keyword, DateTime? startDate, DateTime? endDate)
        //{
        //    List<CUserListViewModel> usersList = GetUserList(); 
        //    if (!string.IsNullOrEmpty(keyword))
        //    {
        //        usersList = usersList.Where(u => u.AccountEmail.Contains(keyword)
        //        || u.RoleName.Contains(keyword)
        //        || u.Name.Contains(keyword)
        //        || (u.ContactName != null && u.ContactName.Contains(keyword))
        //        || (u.ContactPhone != null && u.ContactPhone.Contains(keyword))
        //        || (u.TaxId != null && u.TaxId.Contains(keyword))
        //        || u.StatusName.Contains(keyword)
        //        ).ToList();
        //    }
        //    // 只填此時間 => 從指定時間往後搜尋
        //    if (startDate != null)
        //    { // 可允許 null，所以要先.Value確認是否為 null
        //        usersList = usersList.Where(u => u.CreatedTime.Date >= startDate.Value.Date).ToList();
        //    }
        //    // 只填此時間 => 從指定時間往前搜尋
        //    if (endDate != null)
        //    {
        //        usersList = usersList.Where(u => u.CreatedTime.Date <= endDate.Value.Date).ToList();
        //    }
        //    return usersList;
        //}
    }
}
