using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using prjMarketPie.Models;

namespace prjMarketPie.Filters
{
    // 主辦方前台 API 用的登入檢查，寫法和 VendorAuthorizeAttribute 相同，只放行主辦方
    // f2 的主辦方 API 也用這個，不另寫一份
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class OrganizerAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            ISession session = context.HttpContext.Session;
            if (session.GetInt32(CDictionary.SK_USER_LOGINED_ACCOUNT_ID) == null)
            {
                context.Result = Problem(StatusCodes.Status401Unauthorized, "請先登入");
                return;
            }
            if (session.GetInt32(CDictionary.SK_USER_LOGINED_ROLE_ID) != (int)CEnums.Role.主辦方)
            {
                context.Result = Problem(StatusCodes.Status403Forbidden, "僅限主辦方使用");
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
