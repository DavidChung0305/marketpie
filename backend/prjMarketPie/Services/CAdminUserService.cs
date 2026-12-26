using prjMarketPie.Helpers;

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.Models;
using prjMarketPie.ViewModels;

namespace prjMarketPie.Services
{
    public class CAdminUserService
    {   // 負責前台會員帳號查詢、停權及解除停權
        private readonly MarketpiedbContext _context;
        private readonly CCurrentPersonService _cpService;

        public CAdminUserService(
            MarketpiedbContext context,
            CCurrentPersonService cpService)
        {
            _context = context;
            _cpService = cpService;
        }

        // 取得前台使用者身分下拉選單
        public List<SelectListItem> GetUserRolesList()
        {
            return _context.Roles
                .AsNoTracking()
                .Where(r =>
                    r.RoleId == 5 ||
                    r.RoleId == 6 ||
                    r.RoleId == 7)
                .Select(r => new SelectListItem
                {
                    Value = r.RoleId.ToString(),
                    Text = r.RoleName
                }).ToList();
        }

        // 取得前台使用者清單
        public List<CUserListViewModel> GetUserList()
        {
            List<CUserListViewModel> userList = new();

            // 主辦方資料
            var organizers =
                from o in _context.Organizers.AsNoTracking()
                join a in _context.Accounts.AsNoTracking()
                    on o.AccountId equals a.AccountId
                select new
                {
                    o.OrganizerId,
                    o.AccountId,
                    o.RoleId,
                    a.AccountEmail,
                    o.OrganizerName,
                    o.ContactName,
                    o.ContactPhone,
                    o.TaxId,
                    a.Status,
                    o.CreatedTime
                };

            foreach (var o in organizers)
            {
                userList.Add(new CUserListViewModel
                {
                    UserId = o.OrganizerId,
                    AccountId = o.AccountId,
                    RoleName = ((CEnums.Role)o.RoleId).ToString(),
                    AccountEmail = o.AccountEmail,
                    Name = o.OrganizerName,
                    ContactName = o.ContactName,
                    ContactPhone = o.ContactPhone,
                    TaxId = MaskTaxId(o.TaxId),
                    StatusName = ((CEnums.AccountStatus)o.Status).ToString(),
                    CreatedTime = o.CreatedTime
                });
            }

            // 攤商資料
            var vendors =
                from v in _context.Vendors.AsNoTracking()
                join a in _context.Accounts.AsNoTracking()
                    on v.AccountId equals a.AccountId
                select new
                {
                    v.VendorId,
                    v.AccountId,
                    v.RoleId,
                    a.AccountEmail,
                    v.VendorName,
                    v.ContactName,
                    v.ContactPhone,
                    v.TaxId,
                    a.Status,
                    v.CreatedTime
                };

            foreach (var v in vendors)
            {
                userList.Add(new CUserListViewModel
                {
                    UserId = v.VendorId,
                    AccountId = v.AccountId,
                    RoleName = ((CEnums.Role)v.RoleId).ToString(),
                    AccountEmail = v.AccountEmail,
                    Name = v.VendorName,
                    ContactName = v.ContactName,
                    ContactPhone = v.ContactPhone,
                    TaxId = MaskTaxId(v.TaxId),
                    StatusName = ((CEnums.AccountStatus)v.Status).ToString(),
                    CreatedTime = v.CreatedTime
                });
            }

            // 一般會員資料
            var members =
                from m in _context.Members.AsNoTracking()
                join a in _context.Accounts.AsNoTracking()
                    on m.AccountId equals a.AccountId
                select new
                {
                    m.MemberId,
                    m.AccountId,
                    m.RoleId,
                    a.AccountEmail,
                    m.Name,
                    m.Phone,
                    a.Status,
                    m.CreatedTime
                };

            foreach (var m in members)
            {
                userList.Add(new CUserListViewModel
                {
                    UserId = m.MemberId,
                    AccountId = m.AccountId,
                    RoleName = ((CEnums.Role)m.RoleId).ToString(),
                    AccountEmail = m.AccountEmail,
                    Name = m.Name,
                    ContactName = null,
                    ContactPhone = m.Phone,
                    TaxId = null,
                    StatusName = ((CEnums.AccountStatus)m.Status).ToString(),
                    CreatedTime = m.CreatedTime
                });
            }

            return userList
                .OrderByDescending(u => u.CreatedTime)
                .ToList();
        }

        // 根據 AccountId 取得前台使用者
        public CUserFormViewModel? GetUserByAccountId(int accountId)
        {
            var userAccount = _context.Accounts
                .AsNoTracking()
                .FirstOrDefault(a => a.AccountId == accountId);

            if (userAccount == null)
                return null;

            CUserFormViewModel vm = new();

            vm.AccountWrap.account = userAccount;
            vm.StatusName = ((CEnums.AccountStatus)userAccount.Status).ToString();

            // 主辦方
            var organizer = _context.Organizers
                .AsNoTracking()
                .FirstOrDefault(o => o.AccountId == accountId);

            if (organizer != null)
            {
                vm.OrganizerWrap.organizer = organizer;
                vm.RoleName = ((CEnums.Role)organizer.RoleId).ToString();

                vm.Name = organizer.OrganizerName;
                vm.ContactName = organizer.ContactName;
                vm.ContactPhone = organizer.ContactPhone;
                vm.TaxId = MaskTaxId(organizer.TaxId);

                return vm;
            }

            // 攤商
            var vendor = _context.Vendors
                .AsNoTracking()
                .FirstOrDefault(v => v.AccountId == accountId);

            if (vendor != null)
            {
                vm.VendorWrap.vendor = vendor;
                vm.RoleName = ((CEnums.Role)vendor.RoleId).ToString();

                vm.Name = vendor.VendorName;
                vm.ContactName = vendor.ContactName;
                vm.ContactPhone = vendor.ContactPhone;
                vm.TaxId = MaskTaxId(vendor.TaxId);

                return vm;
            }

            // 一般會員
            var member = _context.Members
                .AsNoTracking()
                .FirstOrDefault(m => m.AccountId == accountId);

            if (member != null)
            {
                vm.MemberWrap.member = member;
                vm.RoleName = ((CEnums.Role)member.RoleId).ToString();

                vm.Name = member.Name;
                vm.ContactName = null;
                vm.ContactPhone = member.Phone;
                vm.TaxId = null;

                return vm;
            }

            // 有帳號，但不屬於前台三種身分
            return null;
        }

        // 查詢前台使用者
        public List<CUserListViewModel> SearchUsers(string? keyword, DateTime? startDate, DateTime? endDate)
        {
            if (startDate.HasValue &&
                endDate.HasValue &&
                startDate.Value.Date > endDate.Value.Date)
            {
                throw new ArgumentException("開始日期不可晚於結束日期");
            }

            List<CUserListViewModel> usersList = GetUserList();

            keyword = keyword?.Trim();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                usersList = usersList
                    .Where(u =>
                        u.AccountEmail.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase) ||
                        u.RoleName.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase) ||
                        u.Name.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase) ||
                        (u.ContactName?.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (u.ContactPhone?.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (u.TaxId?.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase) ?? false) ||
                        u.StatusName.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (startDate.HasValue)
            {
                usersList = usersList
                    .Where(u => u.CreatedTime.Date >= startDate.Value.Date)
                    .ToList();
            }

            if (endDate.HasValue)
            {
                usersList = usersList
                    .Where(u => u.CreatedTime.Date <= endDate.Value.Date)
                    .ToList();
            }

            return usersList;
        }

        // 身分證遮蔽，統一編號維持完整顯示
        private string MaskTaxId(string? taxId)
        {
            if (string.IsNullOrWhiteSpace(taxId))
                return "-";

            taxId = taxId.Trim();

            // 統一編號：8 碼數字
            if (System.Text.RegularExpressions.Regex.IsMatch(taxId, @"^\d{8}$"))
            {
                return taxId;
            }

            // 身分證：英文字母 + 9 碼數字
            if (System.Text.RegularExpressions.Regex.IsMatch(taxId, @"^[A-Za-z][0-9]{9}$"))
            {
                return taxId.Substring(0, 2)
                    + new string('*', taxId.Length - 4)
                    + taxId.Substring(taxId.Length - 2);
            }

            // 不符合格式的資料不直接顯示
            return "********";
        }

        // 停權帳號
        public async Task SuspendUserAsync(int accountId, string? reason)
        {
            reason = reason?.Trim();

            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("請輸入停權原因");

            if (reason.Length > 500)
                throw new ArgumentException("停權原因不可超過500字");

            // 取得目前登入的平台人員
            int staffId = _cpService.GetLoginStaffId() ?? 0;

            if (staffId <= 0)
            {
                throw new UnauthorizedAccessException("無法取得目前登入的平台人員");
            }

            // 確認操作對象是前台使用者
            bool isFrontendUser =
                await _context.Organizers.AnyAsync(o => o.AccountId == accountId) ||
                await _context.Vendors.AnyAsync(v => v.AccountId == accountId) ||
                await _context.Members.AnyAsync(m => m.AccountId == accountId);

            if (!isFrontendUser)
                throw new ArgumentException("找不到此使用者");

            await using var transaction = await _context.Database.BeginTransactionAsync();

            var account = await _context.Accounts.FindAsync(accountId);

            if (account == null)
                throw new ArgumentException("找不到此帳號");

            // 只有正常帳號可以停權
            if (account.Status != (int)CEnums.AccountStatus.正常)
            {
                throw new ArgumentException("只有正常狀態的帳號可以停權");
            }

            // 避免重複建立有效停權紀錄
            bool hasActiveSuspension =
                await _context.AccountSuspensions.AnyAsync(s => s.AccountId == accountId && s.IsActive);

            if (hasActiveSuspension)
            {
                throw new InvalidOperationException("此帳號已有有效中的停權紀錄");
            }

            DateTime now = TaiwanTime.Now;

            account.Status = (int)CEnums.AccountStatus.停權;

            AccountSuspension suspension = new()
            {
                AccountId = accountId,
                StaffId = staffId,
                Reason = reason,
                StartTime = now,
                EndTime = null,
                IsActive = true,
                CreatedTime = now
            };

            _context.AccountSuspensions.Add(suspension);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        // 解除停權
        public async Task UnsuspendUserAsync(int accountId)
        {   // 確認目前登入的是平台人員
            int staffId = _cpService.GetLoginStaffId() ?? 0;

            if (staffId <= 0)
            {
                throw new UnauthorizedAccessException("無法取得目前登入的平台人員");
            }

            // 確認操作對象是前台使用者
            bool isFrontendUser =
                await _context.Organizers.AnyAsync(o => o.AccountId == accountId) ||
                await _context.Vendors.AnyAsync(v => v.AccountId == accountId) ||
                await _context.Members.AnyAsync(m => m.AccountId == accountId);

            if (!isFrontendUser)
                throw new ArgumentException("找不到此使用者");

            await using var transaction = await _context.Database.BeginTransactionAsync();

            var account = await _context.Accounts.FindAsync(accountId);

            if (account == null)
                throw new ArgumentException("找不到此帳號");

            if (account.Status != (int)CEnums.AccountStatus.停權)
            {
                throw new InvalidOperationException("此帳號目前不是停權狀態");
            }

            // 取得有效停權紀錄
            var suspension =
                await _context.AccountSuspensions.FirstOrDefaultAsync(s => s.AccountId == accountId && s.IsActive);

            if (suspension == null)
            {
                throw new InvalidOperationException("此帳號沒有有效的停權紀錄");
            }

            DateTime now = TaiwanTime.Now;

            // 恢復帳號狀態
            account.Status = (int)CEnums.AccountStatus.正常;

            // 保留歷史紀錄，只結束本次停權
            suspension.EndTime = now;
            suspension.IsActive = false;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }



        // 查詢所有停權紀錄
        public List<CAccountSuspensionListViewModel> GetSuspensionHistory(
            string? keyword,
            DateTime? startDate,
            DateTime? endDate,
            bool? isActive)
        {
            // 驗證日期區間
            if (startDate.HasValue &&
                endDate.HasValue &&
                startDate.Value.Date > endDate.Value.Date)
            {
                throw new ArgumentException("開始日期不可晚於結束日期");
            }

            // 整理關鍵字
            keyword = keyword?.Trim();

            // 停權紀錄、帳號、平台人員關聯
            var query =
                from suspension in _context.AccountSuspensions.AsNoTracking()
                join account in _context.Accounts.AsNoTracking() on suspension.AccountId equals account.AccountId
                join staff in _context.Staffs.AsNoTracking() on suspension.StaffId equals staff.StaffId
                select new
                {
                    suspension.SuspensionId,
                    suspension.AccountId,
                    account.AccountEmail,
                    suspension.StaffId,
                    staff.StaffName,
                    suspension.Reason,
                    suspension.StartTime,
                    suspension.EndTime,
                    suspension.IsActive
                };

            // 停權開始日期查詢
            if (startDate.HasValue)
            {
                DateTime start = startDate.Value.Date;
                query = query.Where(s => s.StartTime >= start);
            }

            if (endDate.HasValue)
            {
                DateTime endExclusive = endDate.Value.Date.AddDays(1);

                query = query.Where(s => s.StartTime < endExclusive);
            }

            // 停權狀態篩選
            if (isActive.HasValue)
            {
                query = query.Where(s => s.IsActive == isActive.Value);
            }

            // 依停權開始時間由新到舊排列
            var records = query
                .OrderByDescending(s => s.StartTime)
                .ThenByDescending(s => s.SuspensionId)
                .ToList();

            // 取得前台會員資訊
            var users = GetUserList()
                .GroupBy(u => u.AccountId)
                .ToDictionary(
                    g => g.Key,
                    g => g.First()
                );

            // 組合停權紀錄 ViewModel
            List<CAccountSuspensionListViewModel> result = new();

            foreach (var record in records)
            {
                users.TryGetValue(record.AccountId, out var user
                );

                result.Add(new CAccountSuspensionListViewModel
                {
                    SuspensionId = record.SuspensionId,
                    AccountId = record.AccountId,
                    AccountEmail = record.AccountEmail,
                    UserName = user?.Name ?? "-",
                    RoleName = user?.RoleName ?? "-",
                    StaffId = record.StaffId,
                    StaffName = record.StaffName,
                    Reason = record.Reason,
                    StartTime = record.StartTime,
                    EndTime = record.EndTime,
                    IsActive = record.IsActive
                });
            }

            // 關鍵字查詢：
            // Email、會員名稱、身分、處理人員、停權原因
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                result = result
                    .Where(s =>
                        s.AccountEmail.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase) ||

                        s.UserName.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase) ||

                        s.RoleName.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase) ||

                        s.StaffName.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase) ||

                        s.Reason.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase)
                    ).ToList();
            }

            return result;
        }


    }
}
