using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using prjMarketPie.Models;

namespace prjMarketPie.API.Filters
{
    // 前台 API 用的登入檢查：沿用後台登入寫入的 Session
    // 和 SuperController 不同，未登入時回 401 JSON，而不是轉址到登入頁
    // 用 Authorization filter，才會在 [ApiController] 自動驗證資料之前先擋下未登入的請求
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class MemberAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            ISession session = context.HttpContext.Session;
            if (session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID) == null)
            {
                context.Result = Problem(StatusCodes.Status401Unauthorized, "請先登入");
                return;
            }
            if (session.GetInt32(CDictionary.SK_USER_LOGINED_ROLE_ID) != (int)CEnums.Role.一般會員)
            {
                context.Result = Problem(StatusCodes.Status403Forbidden, "僅限一般會員使用");
            }
        }

        private static ObjectResult Problem(int status, string title)
        {
            return new ObjectResult(new ProblemDetails { Status = status, Title = title })
            {
                StatusCode = status
            };
        }
    }
}
