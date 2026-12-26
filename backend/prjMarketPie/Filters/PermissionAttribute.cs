using Microsoft.AspNetCore.Mvc;

namespace prjMarketPie.Filters
{
    // 標記 Action 需要的權限代碼
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class PermissionAttribute : TypeFilterAttribute
    {
        // 預設 OR 模式，可支援原本單一權限的寫法
        public PermissionAttribute(params string[] permissionCodes) : this(PermissionMode.Any, permissionCodes)
        {

        }

        // 可指定 OR 或 AND 模式
        public PermissionAttribute(PermissionMode mode, params string[] permissionCodes) : base(typeof(PermissionFilter))
        {
            Arguments = new object[] 
            { 
                permissionCodes,
                mode
            };
        }
    }
}
