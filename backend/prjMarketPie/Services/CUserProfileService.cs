using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    public class CUserProfileService
    {
        private readonly MarketpiedbContext _context;
        private readonly ImageUploadService _iuService;
        private readonly ILogger<CUserProfileService> _logger;
        public CUserProfileService(
            MarketpiedbContext context,
            ImageUploadService iuService,
            ILogger<CUserProfileService> logger )
        {
            _context = context;
            _iuService = iuService;
            _logger = logger;
        }

        // 取得主辦方個資
        public async Task<COrganizerProfileDTO?> GetOrganizerProfileAsync(int accountId)
        {
            Organizer? organizer = await _context.Organizers.FirstOrDefaultAsync(o => o.AccountId == accountId);
            if (organizer == null)
                return null;
            Account? account = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountId == accountId);
            if (account == null)
                return null;
            COrganizerProfileDTO dto = new COrganizerProfileDTO();
            dto.AccountEmail = account.AccountEmail;
            dto.OrganizerName = organizer.OrganizerName;
            dto.ContactName = organizer.ContactName;
            dto.ContactPhone = organizer.ContactPhone;
            dto.Description = organizer.Description;
            dto.LogoImage = organizer.LogoImage;
            dto.OrganizerWeb = organizer.OrganizerWeb;
            dto.TaxId = organizer.TaxId;

            return dto;
        }
        // 修改主辦方個資
        public async Task<bool> UpdateOrganizerProfileAsync(int accountId, COrganizerProfileUpdateDTO dto)
        {
            Organizer? organizer = await _context.Organizers.FirstOrDefaultAsync(o => o.AccountId == accountId);
            if (organizer == null)
                return false;
            // 舊 Logo 的網址
            string? oldLogoUrl = organizer.LogoImage;
            // 有選擇新 Logo 才上傳
            string? newLogoUrl = null;
            if (dto.LogoFile != null)
            {
                newLogoUrl = await _iuService.SaveImageAsync(dto.LogoFile, "organizers", organizer.OrganizerId);
            }

            organizer.OrganizerName = dto.OrganizerName;
            organizer.ContactName = dto.ContactName;
            organizer.ContactPhone = dto.ContactPhone;
            organizer.Description = dto.Description;
            organizer.OrganizerWeb = dto.OrganizerWeb;

            // 只有上傳新圖片才更新 LogoImage
            if (newLogoUrl != null)
            {
                organizer.LogoImage = newLogoUrl;
            }
            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                // 資料庫更新失敗，清除剛上傳的新圖片
                if (newLogoUrl != null)
                {
                    _iuService.DeleteImage(newLogoUrl, "organizers", organizer.OrganizerId);
                }
                throw;
            }
            if (newLogoUrl != null && !string.IsNullOrEmpty(oldLogoUrl))
            {
                try
                {
                    _iuService.DeleteImage(oldLogoUrl, "organizers", organizer.OrganizerId);
                }
                catch (IOException ex)
                {
                    _logger.LogWarning(ex, "主辦方舊 Logo 刪除失敗");
                }
                catch (UnauthorizedAccessException ex)
                {
                    _logger.LogWarning(ex, "主辦方舊 Logo 刪除權限不足");
                }
            }
            return true;
        }
        // 取得攤商個資
        public async Task<CVendorProfileDTO?> GetVendorProfileAsync(int accountId)
        {
            Vendor? vendor = await _context.Vendors.FirstOrDefaultAsync(v => v.AccountId == accountId);
            if (vendor == null)
                return null;
            Account? account = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountId == accountId);
            if (account == null)
                return null;
            CVendorProfileDTO dto = new CVendorProfileDTO();
            dto.AccountEmail = account.AccountEmail;
            dto.VendorName = vendor.VendorName;
            dto.CategoryId = vendor.CategoryId;
            dto.ContactName = vendor.ContactName;
            dto.ContactPhone = vendor.ContactPhone;
            dto.Description = vendor.Description;
            dto.LogoImage = vendor.LogoImage;
            dto.VendorWeb = vendor.VendorWeb;
            dto.TaxId = vendor.TaxId;
            return dto;
        }
        // 修改攤商個資
        public async Task<bool> UpdateVendorProfileAsync(int accountId, CVendorProfileUpdateDTO dto)
        {
            Vendor? vendor = await _context.Vendors.FirstOrDefaultAsync(v => v.AccountId == accountId);
            if (vendor == null)
                return false;
            // 確認主要類別有選擇
            if (!dto.CategoryId.HasValue)
                throw new ArgumentException("請選擇攤商主要類別");
            // 保留原本 Logo 網址
            string? oldLogoUrl = vendor.LogoImage;
            string? newLogoUrl = null;
            // 有選擇新 Logo 才上傳
            if (dto.LogoFile != null)
            {
                newLogoUrl = await _iuService.SaveImageAsync(dto.LogoFile, "vendors", vendor.VendorId);
            }
            // 更新攤商基本資料
            vendor.VendorName = dto.VendorName.Trim();
            vendor.CategoryId = dto.CategoryId.Value;
            vendor.ContactName = dto.ContactName.Trim();
            vendor.ContactPhone = dto.ContactPhone.Trim();
            vendor.Description = dto.Description?.Trim();
            vendor.VendorWeb = dto.VendorWeb?.Trim();
            // 有新圖片才更新網址
            if (newLogoUrl != null)
            {
                vendor.LogoImage = newLogoUrl;
            }
            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                // 資料庫更新失敗，清除剛上傳的新圖片
                if (newLogoUrl != null)
                {
                    try
                    {
                        _iuService.DeleteImage(newLogoUrl, "vendors", vendor.VendorId);
                    }
                    catch (IOException ex)
                    {
                        _logger.LogWarning(
                            ex,
                            "攤商新 Logo 清理失敗，VendorId：{VendorId}",
                            vendor.VendorId);
                    }
                    catch (UnauthorizedAccessException ex)
                    {
                        _logger.LogWarning(
                            ex,
                            "攤商新 Logo 清理權限不足，VendorId：{VendorId}",
                            vendor.VendorId);
                    }
                }
                throw;
            }
            // 資料庫更新成功後，才刪除舊圖片
            if (newLogoUrl != null && !string.IsNullOrEmpty(oldLogoUrl))
            {
                try
                {
                    _iuService.DeleteImage(oldLogoUrl, "vendors", vendor.VendorId);
                }
                catch (IOException ex)
                {
                    _logger.LogWarning(
                        ex,
                        "攤商舊 Logo 刪除失敗，VendorId：{VendorId}",
                        vendor.VendorId);
                }
                catch (UnauthorizedAccessException ex)
                {
                    _logger.LogWarning(
                        ex,
                        "攤商舊 Logo 刪除權限不足，VendorId：{VendorId}",
                        vendor.VendorId);
                }
            }
            return true;
        }
        // 取得一般會員個資
        public async Task<CMemberProfileDTO?> GetMemberProfileAsync(int accountId)
        {
            // 取得會員資料
            Member? member = await _context.Members.FirstOrDefaultAsync(m => m.AccountId == accountId);
            if (member == null)
                return null;
            // 取得帳號資料
            Account? account = await _context.Accounts.FirstOrDefaultAsync(a => a.AccountId == accountId);
            if (account == null)
                return null;
            CMemberProfileDTO dto = new CMemberProfileDTO();
            dto.AccountEmail = account.AccountEmail;
            dto.Name = member.Name;
            dto.NickName = member.NickName;
            dto.Phone = member.Phone ?? "";
            dto.ProfileImage = member.ProfileImage;
            return dto;
        }
        // 修改一般會員個資
        public async Task<bool> UpdateMemberProfileAsync(int accountId, CMemberProfileUpdateDTO dto)
        {
            // 根據登入帳號取得會員資料
            Member? member = await _context.Members.FirstOrDefaultAsync(m => m.AccountId == accountId);
            if (member == null)
                return false;
            // 頭像網址
            string? oldImageUrl = member.ProfileImage;
            string? newImageUrl = null;
            // 有新頭像才上傳
            if (dto.ProfileFile != null)
            {
                newImageUrl = await _iuService.SaveImageAsync(dto.ProfileFile, "members", member.MemberId);
            }
            member.Name = dto.Name;
            member.NickName = dto.NickName;
            member.Phone = dto.Phone;
            // 有上傳頭像才更新網址
            if (newImageUrl != null)
            {
                member.ProfileImage = newImageUrl;
            }
            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {   // 資料更新失敗，刪除上傳的新圖片
                if (newImageUrl != null)
                {
                    _iuService.DeleteImage(newImageUrl, "members", member.MemberId);
                }
                throw;
            }
            // 資料更新成功，刪除舊圖片
            if (newImageUrl != null && !string.IsNullOrEmpty(oldImageUrl))
            {
                try
                {
                    _iuService.DeleteImage(oldImageUrl, "members", member.MemberId);
                }
                catch (IOException ex)
                {
                    _logger.LogWarning(ex, "舊頭像刪除失敗");
                }
                catch (UnauthorizedAccessException ex)
                {
                    _logger.LogWarning(ex, "舊頭像刪除權限不足");
                }
            }
            return true;
        }
    }
}
