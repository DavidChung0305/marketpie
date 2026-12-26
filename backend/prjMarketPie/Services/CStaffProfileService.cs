using prjMarketPie.Models;
using prjMarketPie.ViewModels;

namespace prjMarketPie.Services
{
    public class CStaffProfileService
    {
        private readonly MarketpiedbContext _context;
        private readonly CCurrentPersonService _cpService;
        public CStaffProfileService(MarketpiedbContext context, CCurrentPersonService cpService)
        {
            _context = context;
            _cpService = cpService;
        }
        // 取得目前登入的平台員工個資
        public CStaffProfileViewModel? GetMyProfile()
        {
            int? accountId = _cpService.GetAccountId(CEnums.LoginType.Admin);
            if (!accountId.HasValue)
                return null;
            var profile = 
                (from s in _context.Staffs
                 join a in _context.Accounts on s.AccountId equals a.AccountId
                 where s.AccountId == accountId.Value
                 select new
                 { 
                    s.StaffId,
                    a.AccountEmail,
                    s.StaffName,
                    s.Phone,
                    s.Birth,
                    s.RoleId,
                    a.Status,
                    s.CreatedTime
                 }).FirstOrDefault();
            if (profile == null) 
                return null;
            return new CStaffProfileViewModel
            {
                StaffId = profile.StaffId,
                AccountEmail = profile.AccountEmail,
                StaffName = profile.StaffName,
                Phone = profile.Phone,
                Birth = profile.Birth,
                RoleName = _cpService.GetRoleNameByRoleId(profile.RoleId),
                StatusName = _cpService.GetStatusNameByStatus(profile.Status),
                CreatedTime = profile.CreatedTime,
            };
        }
        // 修改目前登入的平台員工個資
        public bool UpdateMyProfile(CStaffProfileUpdateViewModel vm)
        {
            int? accountId = _cpService.GetAccountId(CEnums.LoginType.Admin);
            if (!accountId.HasValue)
                return false;
            Staff? staff = _context.Staffs.FirstOrDefault(s => s.AccountId == accountId.Value);
            if (staff == null) 
                return false;
            staff.StaffName = vm.StaffName.Trim();
            staff.Phone = vm.Phone.Trim();
            staff.Birth = vm.Birth!.Value;
            _context.SaveChanges();
            return true;
        }
    }
}
