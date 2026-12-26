using prjMarketPie.Helpers;

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.Models;
using prjMarketPie.ViewModels;

namespace prjMarketPie.Services
{
    public class CAdminStaffService
    {
        private readonly MarketpiedbContext _context;
        private readonly CPasswordService _pService;
        private readonly CRolePermissionService _rpService;

        public CAdminStaffService(
            MarketpiedbContext context,
            CPasswordService pService,
            CRolePermissionService rpService)
        {
            _context = context;
            _pService = pService;
            _rpService = rpService;
        }

        // 取得平台人員身分清單
        public List<SelectListItem> GetStaffRolesList()
        {
            int[] staffRoleIds =
            {
                (int)CEnums.Role.最高管理者,
                (int)CEnums.Role.管理者,
                (int)CEnums.Role.客服,
                (int)CEnums.Role.一般員工
            };

            return _context.Roles
                .Where(r => staffRoleIds.Contains(r.RoleId))
                .OrderBy(r => r.RoleId)
                .Select(r => new SelectListItem
                {
                    Value = r.RoleId.ToString(),
                    Text = r.RoleName
                }).ToList();
        }

        // 取得平台人員清單
        public List<CStaffListViewModel> GetStaffList()
        {
            var staffs =
                from s in _context.Staffs.AsNoTracking()
                join a in _context.Accounts.AsNoTracking() on s.AccountId equals a.AccountId
                join r in _context.Roles.AsNoTracking() on s.RoleId equals r.RoleId
                select new
                {
                    s.StaffId,
                    r.RoleName,
                    a.AccountEmail,
                    s.StaffName,
                    s.Phone,
                    s.Birth,
                    a.Status,
                    s.CreatedTime
                };

            return staffs.AsEnumerable().Select(s => new CStaffListViewModel
                {
                    StaffId = s.StaffId,
                    RoleName = s.RoleName,
                    AccountEmail = s.AccountEmail,
                    StaffName = s.StaffName,
                    Phone = s.Phone,
                    Birth = s.Birth,
                    StatusName = ((CEnums.AccountStatus)s.Status).ToString(),
                    CreatedTime = s.CreatedTime
                }).ToList();
        }

        public int? GetStaffAccountId(int staffId)
        {
            return _context.Staffs
                .AsNoTracking()
                .Where(s => s.StaffId == staffId)
                .Select(s => (int?)s.AccountId)
                .FirstOrDefault();
        }

        // 查詢平台人員
        public List<CStaffListViewModel> SearchStaffs(
            string? keyword,
            string? dateType,
            DateTime? startDate,
            DateTime? endDate)
        {
            var staffsList = GetStaffList();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                staffsList = staffsList.Where(s =>
                    s.AccountEmail.Contains(keyword) ||
                    s.RoleName.Contains(keyword) ||
                    s.StaffName.Contains(keyword) ||
                    s.Phone.Contains(keyword) ||
                    s.StatusName.Contains(keyword)
                ).ToList();
            }

            dateType ??= "入職日";

            if (dateType == "入職日")
            {
                if (startDate.HasValue)
                {
                    staffsList = staffsList
                        .Where(s => s.CreatedTime.Date >= startDate.Value.Date)
                        .ToList();
                }

                if (endDate.HasValue)
                {
                    staffsList = staffsList
                        .Where(s => s.CreatedTime.Date <= endDate.Value.Date)
                        .ToList();
                }
            }
            else if (dateType == "生日")
            {
                if (startDate.HasValue)
                {
                    staffsList = staffsList
                        .Where(s => s.Birth >= DateOnly.FromDateTime(startDate.Value))
                        .ToList();
                }

                if (endDate.HasValue)
                {
                    staffsList = staffsList
                        .Where(s => s.Birth <= DateOnly.FromDateTime(endDate.Value))
                        .ToList();
                }
            }

            return staffsList;
        }

        // 新增人員頁面初始資料
        public CStaffFormViewModel GetCreateViewModel()
        {
            return new CStaffFormViewModel
            {
                RoleList = GetStaffRolesList(),
                Birth = new DateOnly(1911, 1, 1)
            };
        }

        // 檢查是否為有效的平台人員身分
        public bool IsValidStaffRole(int roleId)
        {
            return _context.Roles.Any(r =>
                r.RoleId == roleId &&
                (
                    r.RoleId == (int)CEnums.Role.最高管理者 ||
                    r.RoleId == (int)CEnums.Role.管理者 ||
                    r.RoleId == (int)CEnums.Role.客服 ||
                    r.RoleId == (int)CEnums.Role.一般員工
                ));
        }

        // 檢查是否為員工管理允許的帳號狀態
        public bool IsValidStaffStatus(int status)
        {
            return status == (int)CEnums.AccountStatus.正常 ||
                   status == (int)CEnums.AccountStatus.停用;
        }

        // 新增平台人員帳號
        public Account CreateStaffAccount(CStaffFormViewModel vm, DateTime now)
        {
            Account account = new Account
            {
                AccountEmail = vm.AccountEmail,
                Password = _pService.HashPassword(vm.Password),
                Status = (int)CEnums.AccountStatus.正常,
                CreatedTime = now,
                MustChangePassword = true
            };

            _context.Accounts.Add(account);

            return account;
        }

        // 建立平台員工資料
        public Staff CreateStaff(CStaffFormViewModel vm, Account account, DateTime now)
        {
            Staff staff = vm.StaffWrap.staff;

            staff.AccountId = account.AccountId;
            staff.RoleId = vm.RoleId;
            staff.CreatedTime = now;

            _context.Staffs.Add(staff);

            return staff;
        }

        // 註冊平台員工帳號
        public void StaffRegister(CStaffFormViewModel vm)
        {
            if (!IsValidStaffRole(vm.RoleId))
            {
                throw new ArgumentException("無效的平台員工身分");
            }

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                DateTime now = TaiwanTime.Now;

                Account account = CreateStaffAccount(vm, now);
                _context.SaveChanges();

                CreateStaff(vm, account, now);
                _context.SaveChanges();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // 取得單一平台人員資料
        public CStaffFormViewModel? GetStaffById(int id)
        {
            var data = (
                from s in _context.Staffs.AsNoTracking()
                join a in _context.Accounts.AsNoTracking() on s.AccountId equals a.AccountId
                where s.StaffId == id
                select new
                {
                    s.StaffId,
                    a.AccountEmail,
                    s.StaffName,
                    s.RoleId,
                    s.Phone,
                    s.Birth,
                    a.Status,
                    s.CreatedTime
                }).FirstOrDefault();

            if (data == null)
                return null;

            return new CStaffFormViewModel
            {
                StaffId = data.StaffId,
                AccountEmail = data.AccountEmail,
                StaffName = data.StaffName,
                RoleId = data.RoleId,
                Phone = data.Phone,
                Birth = data.Birth,
                Status = data.Status,
                StatusName = ((CEnums.AccountStatus)data.Status).ToString(),
                CreatedTime = data.CreatedTime,
                RoleList = GetStaffRolesList()
            };
        }

        // 修改平台人員資料
        public bool UpdateStaff(CStaffFormViewModel vm, int currentAccountId)
        {
            // 查詢目前操作的後台員工
            var currentStaff = _context.Staffs
                .AsNoTracking()
                .FirstOrDefault(s => s.AccountId == currentAccountId);

            if (currentStaff == null)
                throw new UnauthorizedAccessException("找不到登入者資料");

            // 修改平台員工資料必須具有 A0001U 權限
            if (!_rpService.HasPermission(currentStaff.RoleId, "A0001U"))
            {
                throw new UnauthorizedAccessException("沒有修改平台人員的權限");
            }

            // 目前規則：只有最高管理者可以管理其他員工
            bool isSuperAdmin = currentStaff.RoleId == (int)CEnums.Role.最高管理者;

            if (!isSuperAdmin)
            {
                throw new UnauthorizedAccessException("只有最高管理者可以修改平台人員資料");
            }

            // 檢查平台人員身分是否合法
            if (!IsValidStaffRole(vm.RoleId))
            {
                throw new ArgumentException("無效的平台人員身分");
            }

            // 帳號狀態只能是正常或停用
            if (!IsValidStaffStatus(vm.Status))
            {
                throw new ArgumentException("平台人員帳號狀態只能設定為正常或停用");
            }

            // 查詢被修改的員工
            var staff = _context.Staffs.FirstOrDefault(s => s.StaffId == vm.StaffId);

            if (staff == null)
                return false;

            var account = _context.Accounts.FirstOrDefault(a => a.AccountId == staff.AccountId);

            if (account == null)
                return false;

            // 判斷是否修改自己的資料
            bool isSelf = staff.AccountId == currentAccountId;

            // 最高管理者不能修改自己的身分
            if (isSelf && staff.RoleId != vm.RoleId)
            {
                throw new InvalidOperationException("最高管理者不能修改自己的身分");
            }

            // 最高管理者不能停用自己的帳號
            if (isSelf && vm.Status == (int)CEnums.AccountStatus.停用)
            {
                throw new InvalidOperationException("最高管理者不能停用自己的帳號");
            }

            // 停用或恢復帳號狀態，必須具有 A0001D 權限
            bool statusChanged = account.Status != vm.Status;

            if (statusChanged)
            {   // 不允許從封鎖、停權等狀態直接透過此頁切換
                if (!IsValidStaffStatus(account.Status))
                {
                    throw new InvalidOperationException("目前帳號狀態無法透過員工管理頁面修改");
                }

                if (!_rpService.HasPermission(currentStaff.RoleId, "A0001D"))
                {
                    throw new UnauthorizedAccessException("沒有停用或恢復平台員工帳號的權限");
                }
            }

            // 只有最高管理者可以修改其他員工的身分
            if (!isSelf)
            {
                staff.RoleId = vm.RoleId;
            }

            // 修改帳號狀態
            if (statusChanged)
            {
                account.Status = vm.Status;
            }

            _context.SaveChanges();

            return true;
        }
    }
}
