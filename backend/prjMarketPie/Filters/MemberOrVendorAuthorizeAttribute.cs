using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using prjMarketPie.Models;

namespace prjMarketPie.API.Filters
{
    // 一般會員和攤商都能用的前台 API（收藏市集、小鈴鐺通知）
    // 和 MemberAuthorize 一樣：未登入回 401、其他身分回 403，都是 JSON
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class MemberOrVendorAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            ISession session = context.HttpContext.Session;
            if (session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID) == null)
            {
                context.Result = Problem(StatusCodes.Status401Unauthorized, "請先登入");
                return;
            }
            int? roleId = session.GetInt32(CDictionary.SK_USER_LOGINED_ROLE_ID);
            if (roleId != (int)CEnums.Role.一般會員 && roleId != (int)CEnums.Role.攤商)
            {
                context.Result = Problem(StatusCodes.Status403Forbidden, "僅限一般會員與攤商使用");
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
