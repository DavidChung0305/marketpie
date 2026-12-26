namespace prjMarketPie.DTO
{
    public class OrganizerMarketBoothsUpdateDTO
    {
        // 主辦方目前設定的全部攤位編號
        public List<string> BoothNumbers { get; set; } = new();

    }

    // 更新攤位配置圖
    public class OrganizerMarketBoothLayoutUpdateDTO
    {
        public string? BoothLayoutUrl { get; set; }
    }
}
