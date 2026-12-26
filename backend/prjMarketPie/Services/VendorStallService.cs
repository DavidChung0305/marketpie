using prjMarketPie.Helpers;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Models;

namespace prjMarketPie.Services
{
    // 攤商自己的攤位資料：基本資料、分類、攤位照片、商品
    public class VendorStallService
    {
        private readonly MarketpiedbContext _context;
        private readonly ImageUploadService _imageService;

        public VendorStallService(MarketpiedbContext context, ImageUploadService imageService)
        {
            _context = context;
            _imageService = imageService;
        }

        public Task<Vendor?> GetVendorByAccountIdAsync(int accountId)
        {
            return _context.Vendors.FirstOrDefaultAsync(v => v.AccountId == accountId);
        }

        public async Task<VendorStallDTO> GetStallAsync(Vendor vendor)
        {
            VendorStallDTO dto = new VendorStallDTO
            {
                VendorId = vendor.VendorId,
                Brand = vendor.VendorName,
                Owner = vendor.ContactName,
                Phone = vendor.ContactPhone,
                Email = vendor.Email,
                Description = vendor.Description,
                Logo = vendor.LogoImage
            };
            dto.CategoryIds = await _context.VendorCategories
                .Where(c => c.VendorId == vendor.VendorId)
                .OrderBy(c => c.CategoryId)
                .Select(c => c.CategoryId)
                .ToListAsync();
            dto.Photos = await _context.VendorImages
                .Where(i => i.VendorId == vendor.VendorId)
                .OrderBy(i => i.SortOrder)
                .Select(i => i.ImageUrl)
                .ToListAsync();
            dto.Products = await _context.VendorProducts
                .Where(p => p.VendorId == vendor.VendorId)
                .OrderBy(p => p.ProductId)
                .Select(p => new VendorProductDTO
                {
                    Id = p.ProductId,
                    Name = p.ProductName,
                    Price = p.UnitPrice,
                    Description = p.ProductDescription,
                    Picture = p.ProductPicture
                })
                .ToListAsync();
            return dto;
        }

        // 整包更新：分類、照片、商品都以這次送來的清單為準，沒出現的就刪除
        // 回傳欄位錯誤；沒有錯誤時回傳空的 Dictionary
        public async Task<Dictionary<string, string[]>> UpdateStallAsync(Vendor vendor, VendorStallUpdateDTO dto)
        {
            Dictionary<string, string[]> errors = new Dictionary<string, string[]>();
            int vendorId = vendor.VendorId;

            List<VendorCategory> oldCategories = await _context.VendorCategories
                .Where(c => c.VendorId == vendorId).ToListAsync();
            List<VendorImage> oldImages = await _context.VendorImages
                .Where(i => i.VendorId == vendorId).ToListAsync();
            List<VendorProduct> oldProducts = await _context.VendorProducts
                .Where(p => p.VendorId == vendorId).ToListAsync();

            // 原本存在 DB 的圖片網址：沒更換時允許原樣送回
            HashSet<string> oldUrls = new HashSet<string>(
                oldImages.Select(i => i.ImageUrl)
                    .Concat(oldProducts.Select(p => p.ProductPicture)));
            if (!string.IsNullOrEmpty(vendor.LogoImage))
                oldUrls.Add(vendor.LogoImage);

            // 分類必須存在且啟用
            List<int> categoryIds = dto.CategoryIds.Distinct().ToList();
            int activeCount = await _context.Categories
                .CountAsync(c => categoryIds.Contains(c.CategoryId) && c.IsActive);
            if (activeCount != categoryIds.Count)
                errors["categoryIds"] = new[] { "攤商分類不存在或已停用" };

            // 圖片只能是這個攤商上傳的，或原本就存在的
            string ownPrefix = ImageUploadService.GetVendorUrlPrefix(vendorId);
            bool IsAllowedUrl(string url) => url.StartsWith(ownPrefix) || oldUrls.Contains(url);

            if (!IsAllowedUrl(dto.Logo))
                errors["logo"] = new[] { "請透過上傳功能上傳攤商大頭照" };
            for (int i = 0; i < dto.Photos.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(dto.Photos[i]) || dto.Photos[i].Length > 255 || !IsAllowedUrl(dto.Photos[i]))
                    errors[$"photos[{i}]"] = new[] { "攤位照片網址無效，請重新上傳" };
            }

            // 商品 Id 必須是自己的商品，且不能重複
            HashSet<int> ownProductIds = oldProducts.Select(p => p.ProductId).ToHashSet();
            HashSet<int> seenIds = new HashSet<int>();
            for (int i = 0; i < dto.Products.Count; i++)
            {
                VendorProductUpdateDTO p = dto.Products[i];
                if (p.Id.HasValue && !ownProductIds.Contains(p.Id.Value))
                    errors[$"products[{i}].id"] = new[] { "商品不存在" };
                else if (p.Id.HasValue && !seenIds.Add(p.Id.Value))
                    errors[$"products[{i}].id"] = new[] { "商品重複" };
                if (!IsAllowedUrl(p.Picture))
                    errors[$"products[{i}].picture"] = new[] { "請透過上傳功能上傳商品圖片" };
            }

            if (errors.Count > 0)
                return errors;

            DateTime now = TaiwanTime.Now;

            // 基本資料
            vendor.VendorName = dto.Brand.Trim();
            vendor.ContactName = dto.Owner.Trim();
            vendor.ContactPhone = dto.Phone;
            vendor.Description = dto.Description.Trim();
            vendor.LogoImage = dto.Logo;

            // 分類
            _context.VendorCategories.RemoveRange(
                oldCategories.Where(c => !categoryIds.Contains(c.CategoryId)));
            foreach (int categoryId in categoryIds.Where(id => !oldCategories.Any(c => c.CategoryId == id)))
            {
                _context.VendorCategories.Add(new VendorCategory
                {
                    VendorId = vendorId,
                    CategoryId = categoryId,
                    CreatedTime = now
                });
            }

            // 攤位照片：依送來的順序重建
            _context.VendorImages.RemoveRange(oldImages);
            for (int i = 0; i < dto.Photos.Count; i++)
            {
                _context.VendorImages.Add(new VendorImage
                {
                    VendorId = vendorId,
                    ImageUrl = dto.Photos[i],
                    SortOrder = i + 1,
                    CreatedTime = now
                });
            }

            // 商品：有 Id 更新、沒 Id 新增、沒出現的刪除
            List<int> keepIds = dto.Products.Where(p => p.Id.HasValue).Select(p => p.Id!.Value).ToList();
            _context.VendorProducts.RemoveRange(oldProducts.Where(p => !keepIds.Contains(p.ProductId)));
            foreach (VendorProductUpdateDTO p in dto.Products)
            {
                VendorProduct? product = p.Id.HasValue
                    ? oldProducts.First(o => o.ProductId == p.Id.Value)
                    : null;
                if (product == null)
                {
                    product = new VendorProduct { VendorId = vendorId, CreatedTime = now };
                    _context.VendorProducts.Add(product);
                }
                product.ProductName = p.Name.Trim();
                product.UnitPrice = p.Price;
                product.ProductDescription = p.Description.Trim();
                product.ProductPicture = p.Picture;
            }

            await _context.SaveChangesAsync();

            // 寫入成功後，刪掉不再使用的舊圖片檔
            HashSet<string> newUrls = new HashSet<string>(
                dto.Photos.Concat(dto.Products.Select(p => p.Picture)).Append(dto.Logo));
            foreach (string url in oldUrls.Where(u => !newUrls.Contains(u)))
                _imageService.Delete(url, vendorId);

            return errors;
        }
    }
}
