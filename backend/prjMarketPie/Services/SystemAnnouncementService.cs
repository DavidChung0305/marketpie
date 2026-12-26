using prjMarketPie.Helpers;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    public class SystemAnnouncementService
    {
        private readonly MarketpiedbContext _context;

        public SystemAnnouncementService(MarketpiedbContext context)
        {
            _context = context;
        }

        // ======================= 前台查詢 =======================
        public async Task<List<FrontAnnouncementDTO>> GetActiveAnnouncementsAsync()
        {
            var now = TaiwanTime.Now;

            // 嚴格篩選：未刪除、已啟用、且處於有效活動期間內
            var query = await _context.SystemAnnouncements
                .AsNoTracking()
                .Where(a => !a.IsDeleted && a.IsActive)
                .Where(a => (a.StartDate == null || a.StartDate <= now) &&
                            (a.EndDate == null || a.EndDate >= now))
                .OrderBy(a => a.SortOrder)
                .ThenByDescending(a => a.CreatedTime)
                .ToListAsync();

            return query.Select(a => new FrontAnnouncementDTO
            {
                Id = a.AnnouncementId,
                Content = a.Content,
                TargetType = a.TargetType,
                TargetPath = ResolveTargetPath(a.TargetType, a.TargetId)
            }).ToList();
        }

        // 安全組裝站內跳轉路徑（防止任意跳轉）
        private static string? ResolveTargetPath(string targetType, int? targetId)
        {
            if (targetId == null || targetId <= 0) return null;

            return targetType switch
            {
                "Market" => $"/market/{targetId}",
                "Brand" => $"/brands/{targetId}",
                _ => null
            };
        }

        // ======================= 後台管理 =======================
        public async Task<List<SystemAnnouncement>> GetAllAdminAnnouncementsAsync()
        {
            return await _context.SystemAnnouncements
                .AsNoTracking()
                .Where(a => !a.IsDeleted)
                .OrderBy(a => a.SortOrder)
                .ThenByDescending(a => a.CreatedTime)
                .ToListAsync();
        }

        public async Task<bool> CreateAnnouncementAsync(AdminAnnouncementCreateVM vm, int? staffId)
        {
            // 防呆驗證：若選了市集或攤商，確認 ID 是否存在
            if (vm.TargetType == "Market" && vm.TargetId.HasValue)
            {
                bool exists = await _context.Markets.AnyAsync(m => m.MarketId == vm.TargetId.Value);
                if (!exists) return false;
            }
            else if (vm.TargetType == "Brand" && vm.TargetId.HasValue)
            {
                bool exists = await _context.Vendors.AnyAsync(v => v.VendorId == vm.TargetId.Value);
                if (!exists) return false;
            }
            else if (vm.TargetType == "None")
            {
                vm.TargetId = null;
            }

            var entity = new SystemAnnouncement
            {
                Content = vm.Content.Trim(),
                TargetType = vm.TargetType,
                TargetId = vm.TargetId,
                StartDate = vm.StartDate,
                EndDate = vm.EndDate,
                SortOrder = vm.SortOrder,
                IsActive = vm.IsActive,
                IsDeleted = false,
                CreatedTime = TaiwanTime.Now,
                CreatedStaffId = staffId
            };

            _context.SystemAnnouncements.Add(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        // 軟刪除
        public async Task<bool> SoftDeleteAsync(int id)
        {
            var item = await _context.SystemAnnouncements.FindAsync(id);
            if (item == null) return false;

            item.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }

        // 一鍵切換啟用/停用
        public async Task<bool?> ToggleActiveAsync(int id)
        {
            var item = await _context.SystemAnnouncements.FindAsync(id);
            if (item == null || item.IsDeleted) return null;

            item.IsActive = !item.IsActive;
            await _context.SaveChangesAsync();
            return item.IsActive;
        }

        // 取得供後台選單挑選的市集清單
        public async Task<List<SelectOptionDTO>> GetMarketOptionsAsync()
        {
            return await _context.Markets
                .AsNoTracking()
                .Where(m => m.ReviewStatus == 3 && m.Status == 1 && m.EndDate >= TaiwanTime.Now)
                .OrderByDescending(m => m.StartDate)
                .Take(50)
                .Select(m => new SelectOptionDTO { Id = m.MarketId, Name = m.MarketName })
                .ToListAsync();
        }

        // 取得供後台選單挑選的攤商品牌清單
        public async Task<List<SelectOptionDTO>> GetBrandOptionsAsync()
        {
            return await _context.Vendors
                .AsNoTracking()
                // 嚴格篩選：帳號正常、基本資料與Logo完整、至少有分類、且上傳滿 3 張照片
                .Where(v =>
                    _context.Accounts.Any(a => a.AccountId == v.AccountId && a.Status == (int)CEnums.AccountStatus.正常)
                    && !string.IsNullOrWhiteSpace(v.VendorName)
                    && !string.IsNullOrWhiteSpace(v.ContactName)
                    && !string.IsNullOrWhiteSpace(v.ContactPhone)
                    && !string.IsNullOrWhiteSpace(v.Description)
                    && !string.IsNullOrWhiteSpace(v.LogoImage)
                    && _context.VendorCategories.Any(c => c.VendorId == v.VendorId)
                    && _context.VendorImages.Count(i => i.VendorId == v.VendorId) >= 3
                )
                .OrderBy(v => v.VendorName)
                .Take(50)
                .Select(v => new SelectOptionDTO { Id = v.VendorId, Name = v.VendorName })
                .ToListAsync();
        }
    }
}