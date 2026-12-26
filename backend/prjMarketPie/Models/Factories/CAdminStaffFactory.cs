using Microsoft.AspNetCore.Mvc.Rendering;
using prjMarketPie.ViewModels;

namespace prjMarketPie.Models.Factories
{
    public class CAdminStaffFactory
    {
        //private readonly MarketpiedbContext _context;
        //private readonly CAccountFactory _accountFactory;
        //public CAdminStaffFactory(MarketpiedbContext context)
        //{
        //    _context = context;
        //    _accountFactory = new CAccountFactory(context);
        //}
        // 用下拉式選單表列身分
        //public List<SelectListItem> GetStaffRolesList()
        //{
        //    var roles = _context.Roles.Where
        //        (r =>
        //            r.RoleName == "最高管理者" ||
        //            r.RoleName == "管理者" ||
        //            r.RoleName == "客服" ||
        //            r.RoleName == "一般員工"
        //        );
        //    var items = roles.Select(r => new SelectListItem
        //    {
        //        Value = r.RoleId.ToString(),
        //        Text = r.RoleName,
        //    });
        //    return items.ToList();
        //}
        // Staff 清單
        //public List<CStaffListViewModel> GetStaffList()
        //{
        //    var staffs = from s in _context.Staffs
        //                join a in _context.Accounts
        //                on s.AccountId equals a.AccountId
        //                select new
        //                {
        //                    s.StaffId,
        //                    s.RoleId,
        //                    a.AccountEmail,
        //                    s.StaffName,
        //                    s.Phone,
        //                    s.Birth,
        //                    a.Status,
        //                    s.CreatedTime
        //                };
        //    List<CStaffListViewModel> staffList = new List<CStaffListViewModel>();
        //    foreach (var s in staffs)
        //    { 
        //        CStaffListViewModel vm = new CStaffListViewModel();
        //        vm.StaffId = s.StaffId;
        //        vm.RoleName = _accountFactory.GetRoleName(s.RoleId);
        //        vm.AccountEmail = s.AccountEmail;
        //        vm.StaffName = s.StaffName;
        //        vm.Phone = s.Phone;
        //        vm.Birth = s.Birth;
        //        vm.StatusName = _accountFactory.GetStatusName(s.Status);
        //        vm.CreatedTime = s.CreatedTime;

        //        staffList.Add(vm);
        //    }
        //    return staffList;
        //}
        //public List<CStaffListViewModel> SearchStaffs(string? keyword, string? dateType, DateTime? startDate, DateTime? endDate)
        //{
        //    List<CStaffListViewModel> staffsList = GetStaffList();
        //    if (!string.IsNullOrEmpty(keyword))
        //    {
        //        staffsList = staffsList.Where(s => s.AccountEmail.Contains(keyword)
        //        || s.RoleName.Contains(keyword)
        //        || s.StaffName.Contains(keyword)
        //        || s.Phone.Contains(keyword)
        //        || s.StatusName.Contains(keyword)
        //        ).ToList();
        //    }
        //    if (dateType == "入職日")
        //    { // 以'入職日'搜尋
        //        if (startDate != null)
        //        { staffsList = staffsList.Where(s => s.CreatedTime.Date >= startDate.Value.Date).ToList(); }
        //        if (endDate != null)
        //        { staffsList = staffsList.Where(s => s.CreatedTime.Date <= endDate.Value.Date).ToList(); }
        //    }
        //    else if (dateType == "生日")
        //    { // 以'生日'搜尋
        //        // Birth 的型別 DateOnly 與 DateTime 不同，需先轉成相同的 DateOnly 格式
        //        if (startDate != null)
        //        { staffsList = staffsList.Where(s => s.Birth >= DateOnly.FromDateTime(startDate.Value)).ToList(); }
        //        if (endDate != null)
        //        { staffsList = staffsList.Where(s => s.Birth <= DateOnly.FromDateTime(endDate.Value)).ToList(); }
        //    }
        //    return staffsList;
        //}
        // 用 id 查單一 Staff 的資料(允許回傳null)
        //public CStaffFormViewModel? GetStaffById(int? id)
        //{ 
        //    var data = from s in _context.Staffs
        //               join a in _context.Accounts
        //               on s.AccountId equals a.AccountId
        //               where s.StaffId == id
        //               select new
        //               {
        //                   s.StaffId,
        //                   a.AccountEmail,
        //                   s.StaffName,
        //                   s.RoleId,
        //                   s.Phone,
        //                   s.Birth,
        //                   a.Status,
        //                   s.CreatedTime
        //               };
        //    var staff = data.FirstOrDefault();
        //    // 查不到 Staff 回傳 null
        //    if (staff == null)
        //        return null;
        //    CStaffFormViewModel vm = new CStaffFormViewModel();
        //    vm.StaffId = staff.StaffId;
        //    vm.AccountEmail = staff.AccountEmail;
        //    vm.StaffName = staff.StaffName;
        //    vm.RoleId = staff.RoleId;
        //    vm.Phone = staff.Phone;
        //    vm.Birth = staff.Birth;
        //    vm.RoleList = GetStaffRolesList();
        //    vm.Status = staff.Status;
        //    vm.StatusName = _accountFactory.GetStatusName(staff.Status);
        //    vm.CreatedTime = staff.CreatedTime;
        //    return vm;
        //}
        // 修改 Staff 資訊
        //public bool UpdateStaff(CStaffFormViewModel vm)
        //{ 
        //    Staff? staff = _context.Staffs.FirstOrDefault(s => s.StaffId == vm.StaffId);
        //    //找不到員工，回傳false
        //    if (staff == null) 
        //        return false;
        //    staff.RoleId = vm.RoleId;
        //    staff.StaffName = vm.StaffName;
        //    staff.Phone = vm.Phone;
        //    staff.Birth = vm.Birth;
        //    bool result = _accountFactory.UpdateStatus(staff.AccountId, vm.StatusName);
        //    if (result == false)
        //        return false;
        //    _context.SaveChanges();
        //    return true;
        //}
    }
}
