using prjMarketPie.Helpers;
using prjMarketPie.DTO;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    public class CRegisterService
    {
        private readonly MarketpiedbContext _context;
        private readonly CPasswordService _pService;
        public CRegisterService(MarketpiedbContext context, CPasswordService pService)
        {
            _context = context;
            _pService = pService;
        }
        // 檢查 Email 是否已註冊
        public bool IsEmailRegistered(string email)
        {
            bool result = _context.Accounts.Any(a => a.AccountEmail == email);
            return result;
        }

        // 檢查 TaxId 是否已使用
        public bool IsTaxIdRegistered(string taxId)
        {
            return _context.Organizers.Any(o => o.TaxId == taxId) || _context.Vendors.Any(v => v.TaxId == taxId);
        }

        // 建立帳號
        public Account CreateAccount(string email, string password, DateTime now, bool passwordAlreadyHashed = false)
        {
            Account account = new Account();
            account.AccountEmail = email.Trim();
            account.Password = passwordAlreadyHashed ? password : _pService.HashPassword(password);
            account.Status = (int)CEnums.AccountStatus.正常;
            account.CreatedTime = now;
            account.MustChangePassword = false; // 註冊不用強制修改密碼
            _context.Accounts.Add(account);
            return account;
        }

        // 建立主辦方資料
        public Organizer CreateOrganizer(COrganizerRegisterDTO dto, Account account, DateTime now)
        {
            Organizer organizer = new Organizer();

            organizer.AccountId = account.AccountId;
            organizer.RoleId = (int)CEnums.Role.主辦方;
            organizer.Email = dto.AccountEmail;
            organizer.OrganizerName = dto.OrganizerName;
            organizer.ContactName = dto.ContactName;
            organizer.ContactPhone = dto.ContactPhone;
            organizer.TaxId = dto.TaxId;
            organizer.CreatedTime = now;

            _context.Organizers.Add(organizer);
            return organizer;
        }

        // 註冊成為主辦方
        public void RegisterOrganizer(COrganizerRegisterDTO dto, string? passwordHash = null)
        {   // Transaction：此方法在多個操作(這裡指的是 SaveChanges)時可確保資料不會只新增一半
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                DateTime now = TaiwanTime.Now;
                // 建立帳號
                Account account = passwordHash == null
                    ? CreateAccount(dto.AccountEmail, dto.Password, now)
                    : CreateAccount(dto.AccountEmail, passwordHash, now, passwordAlreadyHashed: true);
                _context.SaveChanges();
                // 建立主辦方
                CreateOrganizer(dto, account, now);
                _context.SaveChanges();
                transaction.Commit(); // Commit：操作全部成功，確認儲存
            }
            catch
            {
                transaction.Rollback(); // Rollback：操作只要有一個失敗，全部不儲存
                throw;
            }
        }

        // 建立攤商資料
        public Vendor CreateVendor(CVendorRegisterDTO dto, Account account, DateTime now)
        {
            Vendor vendor = new Vendor();

            vendor.AccountId = account.AccountId;
            vendor.RoleId = (int)CEnums.Role.攤商;
            vendor.Email = dto.AccountEmail;
            vendor.VendorName = dto.VendorName;
            //主要類別
            vendor.CategoryId = dto.CategoryId!.Value;
            vendor.ContactName = dto.ContactName;
            vendor.ContactPhone = dto.ContactPhone;
            vendor.TaxId = dto.TaxId;
            vendor.CreatedTime = now;

            _context.Vendors.Add(vendor);
            return vendor;
        }

        // 建立攤商類別資料
        public void CreateVendorCategory(Vendor vendor, int categoryId, DateTime now)
        {
            VendorCategory vendorCategory = new VendorCategory();

            vendorCategory.VendorId = vendor.VendorId;
            vendorCategory.CategoryId = categoryId;
            vendorCategory.CreatedTime = now;

            _context.VendorCategories.Add(vendorCategory);
        }

        // 註冊成為攤商
        public void RegisterVendor(CVendorRegisterDTO dto, string? passwordHash = null)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                DateTime now = TaiwanTime.Now;
                Account account = passwordHash == null
                    ? CreateAccount(dto.AccountEmail, dto.Password, now)
                    : CreateAccount(dto.AccountEmail, passwordHash, now, passwordAlreadyHashed: true);
                _context.SaveChanges();
                // 建立攤商
                Vendor vendor = CreateVendor(dto, account, now);
                _context.SaveChanges();
                // 建立攤商的第一個類別標籤
                CreateVendorCategory(vendor, dto.CategoryId!.Value, now);
                _context.SaveChanges();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // 建立一般會員資料
        public Member CreateMember(CMemberRegisterDTO dto, Account account, DateTime now)
        {
            Member member = new Member();

            member.AccountId = account.AccountId;
            member.RoleId = (int)CEnums.Role.一般會員;
            member.Name = dto.Name;
            member.Phone = dto.Phone;
            member.CreatedTime = now;

            _context.Members.Add(member);
            return member;
        }

        // 註冊成為一般會員
        public void RegisterMember(CMemberRegisterDTO dto, string? passwordHash = null)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                DateTime now = TaiwanTime.Now;
                // 建立帳號
                Account account = passwordHash == null
                    ? CreateAccount(dto.AccountEmail, dto.Password, now)
                    : CreateAccount(dto.AccountEmail, passwordHash, now, passwordAlreadyHashed: true);
                _context.SaveChanges();
                // 建立一般會員
                CreateMember(dto, account, now);
                _context.SaveChanges();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
