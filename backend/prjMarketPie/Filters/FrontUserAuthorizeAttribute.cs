using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using prjMarketPie.Models;

namespace prjMarketPie.API.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class FrontUserAuthorizeAttribute : Attribute, IAuthorizationFilter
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
            if (roleId !=(int)CEnums.Role.一般會員&&
                roleId!=(int)CEnums.Role.攤商&&
                roleId != (int)CEnums.Role.主辦方)
            {
                context.Result = Problem(StatusCodes.Status403Forbidden, "無存取權限");
            }
        }
        private static ObjectResult Problem(int status,string title)
        {
            return new ObjectResult(new ProblemDetails { Status = status, Title = title })
            {
                StatusCode = status,
            };
        }
    }
}
