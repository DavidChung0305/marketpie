using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.Filters
{
    public class FrontLoginFilter : IAsyncActionFilter
    {
        private readonly CCurrentPersonService _cpService;
        public FrontLoginFilter(CCurrentPersonService cpService)
        {
            _cpService = cpService;
        }
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // 檢查前台是否登入
            if (!_cpService.IsLoggedIn(CEnums.LoginType.User))
            {
                context.Result = new UnauthorizedObjectResult(new
                {
                    success = false,
                    message = "尚未登入"
                });
                return;
            }
            // 取得帳號最新狀態
            CEnums.AccountStatus? status = _cpService.GetCurrentAccountStatus(CEnums.LoginType.User);
            // 正常帳號允許繼續執行
            if (status == CEnums.AccountStatus.正常)
            {
                await next();
                return;
            }
            // 非正常帳號清除前台 Session
            _cpService.Logout(CEnums.LoginType.User);
            string message;
            switch (status)
            {
                case CEnums.AccountStatus.停權:
                    message = "此帳號已遭停權，若有疑問請聯繫客服";
                    break;
                case CEnums.AccountStatus.封鎖:
                    message = "此帳號已封鎖，請透過忘記密碼功能解除封鎖";
                    break;
                case CEnums.AccountStatus.停用:
                    message = "此帳號已停用，無法繼續使用";
                    break;
                default:
                    message = "帳號資料異常，請重新登入";
                    break;
            }
            context.Result = new UnauthorizedObjectResult(new
            {
                success = false,
                message = message
            });
        }
    }
}
