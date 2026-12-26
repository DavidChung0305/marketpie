
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.Controllers
{
    public class SuperController : Controller
    {
        // 用來檢查登入狀態與帳號狀態
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var cpService = HttpContext.RequestServices.GetRequiredService<CCurrentPersonService>();

            // 檢查後台是否登入
            if (!cpService.IsLoggedIn(CEnums.LoginType.Admin))
            {
                TempData["Message"] = "請先登入";
                TempData["MessageType"] = "Error";

                context.Result = RedirectToAction("Login", "Account");
                return;
            }

            // 查詢目前登入帳號的狀態
            CEnums.AccountStatus? status = cpService.GetCurrentAccountStatus(CEnums.LoginType.Admin);

            // 正常帳號可以繼續使用後台
            if (status == CEnums.AccountStatus.正常)
            {
                base.OnActionExecuting(context);
                return;
            }

            // 非正常帳號：移除後台 Session
            cpService.Logout(CEnums.LoginType.Admin);

            TempData["MessageType"] = "AccountStatus";

            switch (status)
            {
                case CEnums.AccountStatus.停權:
                    TempData["Message"] = "您的帳號已被停權，若有疑問請聯繫平台管理人員";
                    break;

                case CEnums.AccountStatus.封鎖:
                    TempData["Message"] = "您的帳號因多次登入失敗而被封鎖，請透過忘記密碼功能解除封鎖";
                    break;

                case CEnums.AccountStatus.停用:
                    TempData["Message"] = "您的帳號已停用，無法繼續使用後台，若有疑問請聯繫平台管理人員";
                    break;

                default:
                    TempData["Message"] = "帳號資料異常，請重新登入";
                    break;
            }

            context.Result = RedirectToAction("Login", "Account");
        }
    }
}
