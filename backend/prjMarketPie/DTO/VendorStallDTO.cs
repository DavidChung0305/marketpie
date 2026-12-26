namespace prjMarketPie.DTO
{
    // GET / PUT /api/vendor/stall 回傳給前台的攤位資料
    public class VendorStallDTO
    {
        public int VendorId { get; set; }

        public string Brand { get; set; } = null!;

        public string Owner { get; set; } = null!;

        public string Phone { get; set; } = null!;

        // 帳號 Email，前台唯讀
        public string Email { get; set; } = null!;

        public string? Description { get; set; }

        public string? Logo { get; set; }

        public List<int> CategoryIds { get; set; } = new();

        // 攤位照片網址，依 SortOrder 排序
        public List<string> Photos { get; set; } = new();

        public List<VendorProductDTO> Products { get; set; } = new();
    }

    public class VendorProductDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public decimal Price { get; set; }

        public string? Description { get; set; }

        public string Picture { get; set; } = null!;
    }
}
