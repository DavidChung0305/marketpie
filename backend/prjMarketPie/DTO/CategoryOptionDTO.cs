namespace prjMarketPie.DTO
{
    public class CategoryOptionDTO
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = "";

        // 畫面分區用：文創手作、美食餐飲、小農特產、古董二手、體驗服務、其他
        public string? CategoryGroup { get; set; }
    }
}
