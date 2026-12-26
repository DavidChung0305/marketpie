
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using prjMarketPie.Models;
using prjMarketPie.Services;

namespace prjMarketPie.Filters
{
    public class PermissionFilter : IAuthorizationFilter
    {
        private readonly CCurrentPersonService _cpService;
        private readonly CRolePermissionService _rpService;
        private readonly string[] _permissionCodes;
        private readonly PermissionMode _mode;

        public PermissionFilter(
            CCurrentPersonService cpService,
            CRolePermissionService rpService,
            string[] permissionCodes,
            PermissionMode mode)
        {
            _cpService = cpService;
            _rpService = rpService;
            _permissionCodes = permissionCodes;
            _mode = mode;
        }

        public void OnAuthorization(AuthorizationFilterContext filterContext)
        {
            // 沒有設定權限代碼，拒絕存取
            if (_permissionCodes == null ||
                _permissionCodes.Length == 0 ||
                _permissionCodes.Any(string.IsNullOrWhiteSpace))
            {
                SetForbiddenResult(filterContext);
                return;
            }

            // 避免同一組權限混用 Admin 與 User 代碼
            bool allAdmin = _permissionCodes.All(code => code.StartsWith("A", StringComparison.OrdinalIgnoreCase));

            bool allUser = _permissionCodes.All(code => code.StartsWith("U", StringComparison.OrdinalIgnoreCase));

            if (!allAdmin && !allUser)
            {
                SetForbiddenResult(filterContext);
                return;
            }

            // 判斷發送請求的是 Admin 還是 User
            CEnums.LoginType loginType = allAdmin
                ? CEnums.LoginType.Admin
                : CEnums.LoginType.User;

            // 從 Session 取得登入者的 AccountId
            int? accountId = _cpService.GetAccountId(loginType);

            // 尚未登入，回傳 401
            if (!accountId.HasValue)
            {
                filterContext.Result = new UnauthorizedResult();
                return;
            }

            // 從資料庫取得目前登入者最新的身分
            var currentPerson = _cpService.GetLoginPerson(accountId.Value);

            // 找不到對應的登入者，拒絕存取
            if (currentPerson == null)
            {
                filterContext.Result = new UnauthorizedResult();
                return;
            }

            int roleId = currentPerson.RoleId;

            // 根據模式檢查是否擁有指定權限
            bool hasPermission = false;

            switch (_mode)
            {
                // OR：只要擁有其中一個權限即可
                case PermissionMode.Any:
                    hasPermission = _rpService.HasAnyPermission(roleId, _permissionCodes);
                    break;

                // AND：必須擁有全部權限
                case PermissionMode.All:
                    hasPermission = _rpService.HasAllPermissions(roleId, _permissionCodes);
                    break;

                default:
                    hasPermission = false;
                    break;
            }

            if (!hasPermission)
            {
                SetForbiddenResult(filterContext);
            }
        }

        // 已登入但沒有權限，回傳 403
        private static void SetForbiddenResult(
            AuthorizationFilterContext filterContext)
        {
            bool isAjax = filterContext.HttpContext.Request.Headers.ContainsKey("X-Requested-With");

            bool isJson =
                filterContext.HttpContext.Request.Headers.Accept.Any(x => x != null && x.Contains("application/json"));

            if (isAjax || isJson)
            {
                filterContext.Result = new StatusCodeResult(403);
            }
            else
            {
                filterContext.Result = new ViewResult
                {
                    ViewName = "~/Views/Shared/Forbidden.cshtml",
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }
        }
    }
}
