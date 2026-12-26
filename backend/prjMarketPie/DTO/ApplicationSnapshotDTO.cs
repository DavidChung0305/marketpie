namespace prjMarketPie.DTO
{
    // 送出報名當下的攤位資料與文件（GET /api/applications/{id} 的 snapshot）
    // 主辦方審核以這份為準，攤商之後修改攤位資料或文件不會影響已送出的報名
    public class ApplicationSnapshotDTO
    {
        public string Brand { get; set; } = null!;

        public string Owner { get; set; } = null!;

        public string Phone { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string? Description { get; set; }

        public string? Web { get; set; }

        public string? Logo { get; set; }

        public List<string> Photos { get; set; } = new();

        public List<ApplicationSnapshotProductDTO> Products { get; set; } = new();

        // 這次報名分類應附的文件與送出當下的狀態；FileUrl 依讀取的人（攤商／主辦方）產生
        public List<DocumentStatusDTO> Documents { get; set; } = new();

        public DateTime SnapshotTime { get; set; }

        // true：快照功能上線前送出的報名，內容是補建當時的攤位資料，不是送出當下的
        public bool Backfilled { get; set; }
    }

    public class ApplicationSnapshotProductDTO
    {
        public string Name { get; set; } = null!;

        public decimal Price { get; set; }

        public string? Description { get; set; }

        public string Picture { get; set; } = null!;
    }
}
