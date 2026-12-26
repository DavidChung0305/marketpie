using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace prjMarketPie.Models
{
    public class CCategoryWrap
    {
        private Category _category;

        public Category Category
        {
            get { return _category; }
            set { _category = value; }
        }

        public CCategoryWrap()
        {
            _category = new Category();
        }

        [Key]
        public int CategoryId { get { return _category.CategoryId; } set { _category.CategoryId = value; } }

        [Required(ErrorMessage = "請輸入分類名稱")]
        [DisplayName("分類名稱")]
        [StringLength(50, ErrorMessage = "分類名稱不可超過50個字")]
        [RegularExpression(@"^[一-龥a-zA-Z0-9\s\-_（）()，。！？、·]+$",
            ErrorMessage = "分類名稱不得包含 < > \" ' & ; / \\ {{ }} 等特殊符號")]
        public string CategoryName { get { return _category.CategoryName; } set { _category.CategoryName = value; } }

        [Required(ErrorMessage = "請輸入分類描述")]
        [DisplayName("分類描述")]
        [RegularExpression(@"^[一-龥a-zA-Z0-9\s\-_,.!?:;（）()【】，。！？、·…—\r\n]+$",
            ErrorMessage = "分類描述不得包含 < > \" ' & / \\ {{ }} 等特殊符號")]
        public string? Description { get { return _category.Description; } set { _category.Description = value; } }

        [DisplayName("分類啟用")]
        public bool IsActive { get { return _category.IsActive; } set { _category.IsActive = value; } }

        [DisplayName("建立時間")]
        public DateTime CreatedTime { get { return _category.CreatedTime; } set { _category.CreatedTime = value; } }

        // 由 Controller 依登入者帶入，不由表單輸入
        [DisplayName("建立人員")]
        public int? CreatedStaffId { get { return _category.CreatedStaffId; } set { _category.CreatedStaffId = value ?? 0; } }

    }
}
