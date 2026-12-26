using Microsoft.AspNetCore.Mvc;
using prjMarketPie.Models;
using prjMarketPie.ViewModels;
using prjMarketPie.Services;
using prjMarketPie.Filters;

namespace prjMarketPie.Controllers
{
    public class AdminRolePermissionController : SuperController
    {
        private readonly CRolePermissionService _rpService;
        private readonly CCurrentPersonService _cpService;
        public AdminRolePermissionController(CRolePermissionService rpService, CCurrentPersonService cpService)
        { 
            _rpService = rpService;
            _cpService = cpService;
        }
        // 身分權限管理頁面
        [HttpGet]
        [Permission("A0002R")]
        public IActionResult Index()
        {
            var staffMatrix = _rpService.GetStaffPermissionMatrix();
            var userMatrix = _rpService.GetUserPermissionMatrix();
            ViewBag.UserMatrix = userMatrix;
            // 取得目前後台登入者的身分
            int? roleId = _cpService.GetRoleId(CEnums.LoginType.Admin);
            // 判斷是否擁有修改權限矩陣的權限
            ViewBag.CurrentRoleId = roleId;
            ViewBag.CanEditPermission = roleId.HasValue && _rpService.HasPermission(roleId.Value, "A0002U") &&
                (
                    roleId.Value == (int)CEnums.Role.最高管理者 ||
                    roleId.Value == (int)CEnums.Role.管理者
                );
            return View(staffMatrix);
        }

        // 取得員工權限矩陣
        [HttpGet]
        [Permission("A0002R")]
        public IActionResult GetStaffPermissionMatrix()
        {
            var matrixList = _rpService.GetStaffPermissionMatrix();
            return Ok(matrixList);
        }

        // 取得使用者權限矩陣
        [HttpGet]
        [Permission("A0002R")]
        public IActionResult GetUserPermissionMatrix()
        {
            var matrixList = _rpService.GetUserPermissionMatrix();
            return Ok(matrixList);
        }

        // 儲存變更的權限
        [HttpPost]
        [Permission("A0002U")]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateRolePermissionMatrix([FromBody] List<CUpdateRolePermissionViewModel> vmList)
        {   // FromBody:去 HTTP Request 的 tbody 裡面拿 Vue 傳來的資料
            // 取得目前後台登入者的身分
            int? currentRoleId = _cpService.GetRoleId(CEnums.LoginType.Admin);
            if (!currentRoleId.HasValue)
                return Unauthorized();
            // 確認有需要修改的權限
            if (vmList == null || vmList.Count == 0)
                return BadRequest("沒有需要修改的權限資料");
            // 檢查是否包含不允許修改權限的身分
            bool hasForbiddenRole = vmList.Any(vm => !_rpService.CanModifyRole(currentRoleId.Value, vm.RoleId));
            if (hasForbiddenRole)
                return StatusCode(403, "無法修改此身分的權限");
            // 通過檢查才儲存
            _rpService.UpdateRolePermissions(vmList);
            return Ok();
        }
    }
}
