using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using prjMarketPie.DTO;
using prjMarketPie.Filters;
using prjMarketPie.Models;
using prjMarketPie.Services;
using prjMarketPie.Services.Exceptions;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace prjMarketPie.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiAccountController : ControllerBase
    {
        private readonly CAccountService _accountService;
        private readonly CPasswordService _passwordService;
        private readonly CRegisterService _registerService;
        private readonly CCurrentPersonService _cpService;
        private readonly CUserProfileService _upService;
        private readonly CLoginService _loginService;
        private readonly IConfiguration _configuration;
        private readonly CEmailOtpService _otpService;
        private readonly ILogger<ApiAccountController> _logger;
        public ApiAccountController(
            CAccountService accountService, 
            CPasswordService passwordService,
            CRegisterService registerService,
            CCurrentPersonService cpService,
            CUserProfileService upService,
            CLoginService loginService, 
            IConfiguration configuration, 
            CEmailOtpService otpService,
            ILogger<ApiAccountController> logger)
        { 
            _accountService = accountService;
            _passwordService = passwordService;
            _registerService = registerService;
            _cpService = cpService;
            _upService = upService;
            _loginService = loginService;
            _configuration = configuration;
            _otpService = otpService;
            _logger = logger;
        }

        // 前端登入驗證Api
        // Post: ApiAccount/UserLogIn
        [HttpPost("UserLogIn")]
        public async Task<IActionResult> UserLogIn(CLoginDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new CLoginResultDTO
                {
                    Success = false,
                    Message = "登入失敗，請重新輸入"
                });
            }
            var result = await _loginService.LoginAsync(dto.AccountEmail, dto.Password, CEnums.LoginType.User);
            var response = new CLoginResultDTO
            {
                Success = result.Success,
                Message = result.Message,
                FailedLoginCount = result.FailedLoginCount,
                RemainingAttempts = result.RemainingAttempts
            };
            if (!result.Success)
                return Unauthorized(response);
            return Ok(response);
        }

        // 註冊成為主辦方Api
        // Post: ApiAccount/OrganizerRegister
        [HttpPost("OrganizerRegister")]
        public async Task<IActionResult> OrganizerRegister(COrganizerRegisterDTO dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);
            dto.AccountEmail = dto.AccountEmail.Trim().ToLowerInvariant();
            if (_registerService.IsEmailRegistered(dto.AccountEmail))
                return BadRequest(new { success = false, message = "此 Email 已註冊" });
            if (_registerService.IsTaxIdRegistered(dto.TaxId!))
                return BadRequest(new { success = false, message = "此統一編號已被使用" });
            string passwordHash = _passwordService.HashPassword(dto.Password);
            var registrationData = new
            {
                dto.AccountEmail,
                dto.OrganizerName,
                dto.ContactName,
                dto.ContactPhone,
                dto.TaxId
            };
            try
            {
                await _otpService.SendRegisterOtpAsync(
                    dto.AccountEmail,
                    "Organizer",
                    JsonSerializer.Serialize(registrationData),
                    passwordHash);
                return Ok(new
                {
                    success = true,
                    message = "驗證碼已寄送，請於5分鐘內完成驗證"
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (CEmailSendException ex)
            {
                _logger.LogError(ex, "註冊驗證信寄送失敗");
                return StatusCode(503, new
                {
                    success = false,
                    errorCode = "EMAIL_SEND_FAILED",
                    message = "驗證信暫時無法寄送，請稍後再試"
                });
            }
        }

        // 取得目前登入的主辦方個資
        // Get: ApiAccount/OrganizerProfile
        [HttpGet("OrganizerProfile")]
        [ServiceFilter(typeof(FrontLoginFilter))]
        public async Task<IActionResult> OrganizerProfile()
        {
            int accountId = _cpService.GetAccountId(CEnums.LoginType.User)!.Value;
            COrganizerProfileDTO? dto = await _upService.GetOrganizerProfileAsync(accountId);
            if (dto == null)
            { 
                return NotFound(new
                { 
                    success = false,
                    message = "找不到主辦方資料"
                });
            }
            return Ok(dto);
        }

        // 修改目前登入的主辦方個資
        // Put: ApiAccount/OrganizerProfile
        [HttpPut("OrganizerProfile")]
        [ServiceFilter(typeof(FrontLoginFilter))]
        [RequestSizeLimit(ImageUploadService.MaxFileSize * 2)]
        public async Task<IActionResult> UpdateOrganizerProfile([FromForm] COrganizerProfileUpdateDTO dto)
        {
            int accountId = _cpService.GetAccountId(CEnums.LoginType.User)!.Value;
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);
            try
            {   // 取得目前登入者的資料
                bool result = await _upService.UpdateOrganizerProfileAsync(accountId, dto);
                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "找不到主辦方資料"
                    });
                }
                return Ok(new
                {
                    success = true,
                    message = "資料修改成功"
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message,
                });
            }
        }

        // 註冊成為攤商Api
        // Post: ApiAccount/VendorRegister
        [HttpPost("VendorRegister")]
        public async Task<IActionResult> VendorRegister(CVendorRegisterDTO dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);
            dto.AccountEmail = dto.AccountEmail.Trim().ToLowerInvariant();
            if (_registerService.IsEmailRegistered(dto.AccountEmail))
                return BadRequest(new { success = false, message = "此 Email 已註冊" });
            if (dto.TaxId!.Length == 8 &&
                _registerService.IsTaxIdRegistered(dto.TaxId))
                return BadRequest(new { success = false, message = "此統一編號已被使用" });
            string passwordHash = _passwordService.HashPassword(dto.Password);
            var registrationData = new
            {
                dto.AccountEmail,
                dto.VendorName,
                dto.CategoryId,
                dto.ContactName,
                dto.ContactPhone,
                dto.TaxId
            };
            try
            {
                await _otpService.SendRegisterOtpAsync(
                    dto.AccountEmail,
                    "Vendor",
                    JsonSerializer.Serialize(registrationData),
                    passwordHash);
                return Ok(new
                {
                    success = true,
                    message = "驗證碼已寄送，請於5分鐘內完成驗證"
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new 
                { 
                    success = false, 
                    message = ex.Message 
                });
            }
            catch (CEmailSendException ex)
            {
                _logger.LogError(ex, "註冊驗證信寄送失敗");
                return StatusCode(503, new
                {
                    success = false,
                    errorCode = "EMAIL_SEND_FAILED",
                    message = "驗證信暫時無法寄送，請稍後再試"
                });
            }
        }

        // 取得目前登入的攤商個資
        // Get: ApiAccount/VendorProfile
        [HttpGet("VendorProfile")]
        [ServiceFilter(typeof(FrontLoginFilter))]
        public async Task<IActionResult> VendorProfile()
        {
            int accountId = _cpService.GetAccountId(CEnums.LoginType.User)!.Value;
            CVendorProfileDTO? dto = await _upService.GetVendorProfileAsync(accountId);
            if (dto == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "找不到攤商資料"
                });
            }
            return Ok(dto);
        }

        // 修改目前登入的攤商個資
        // Put: ApiAccount/VendorProfile
        [HttpPut("VendorProfile")]
        [ServiceFilter(typeof(FrontLoginFilter))]
        [RequestSizeLimit(ImageUploadService.MaxFileSize * 2)]
        public async Task<IActionResult> UpdateVendorProfile([FromForm] CVendorProfileUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);
            int accountId = _cpService.GetAccountId(CEnums.LoginType.User)!.Value;
            try
            {
                bool result = await _upService.UpdateVendorProfileAsync(accountId, dto);
                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "找不到攤商資料"
                    });
                }
                return Ok(new
                {
                    success = true,
                    message = "資料修改成功"
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // 註冊成為一般會員Api
        // Post: ApiAccount/MemberRegister
        [HttpPost("MemberRegister")]
        public async Task<IActionResult> MemberRegister(CMemberRegisterDTO dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);
            dto.AccountEmail = dto.AccountEmail.Trim().ToLowerInvariant();
            if (_registerService.IsEmailRegistered(dto.AccountEmail))
                return BadRequest(new { success = false, message = "此 Email 已註冊" });
            string passwordHash = _passwordService.HashPassword(dto.Password);
            var registrationData = new
            {
                dto.AccountEmail,
                dto.Name,
                dto.Phone
            };
            try
            {
                await _otpService.SendRegisterOtpAsync(
                    dto.AccountEmail,
                    "Member",
                    JsonSerializer.Serialize(registrationData),
                    passwordHash);
                return Ok(new
                {
                    success = true,
                    message = "驗證碼已寄送，請於5分鐘內完成驗證"
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                { 
                    success = false, 
                    message = ex.Message 
                });
            }
            catch (CEmailSendException ex)
            {
                _logger.LogError(ex, "註冊驗證信寄送失敗");
                return StatusCode(503, new
                {
                    success = false,
                    errorCode = "EMAIL_SEND_FAILED",
                    message = "驗證信暫時無法寄送，請稍後再試"
                });
            }
        }

        // 取得目前登入的一般會員個資
        // Get: ApiAccount/MemberProfile
        [HttpGet("MemberProfile")]
        [ServiceFilter(typeof(FrontLoginFilter))]
        public async Task<IActionResult> MemberProfile()
        {
            int accountId = _cpService.GetAccountId(CEnums.LoginType.User)!.Value;
            CMemberProfileDTO? dto = await _upService.GetMemberProfileAsync(accountId);
            if (dto == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "找不到會員資料"
                });
            }
            return Ok(dto);
        }

        // 修改目前登入的一般會員個資
        // Put: ApiAccount/MemberProfile
        [HttpPut("MemberProfile")]
        [ServiceFilter(typeof(FrontLoginFilter))]
        [RequestSizeLimit(ImageUploadService.MaxFileSize * 2)]
        public async Task<IActionResult> UpdateMemberProfile([FromForm] CMemberProfileUpdateDTO dto)
        {
            int accountId = _cpService.GetAccountId(CEnums.LoginType.User)!.Value;
            bool result = await _upService.UpdateMemberProfileAsync(accountId, dto);
            if (!result)
            {
                return NotFound(new
                {
                    success = false,
                    message = "找不到會員資料"
                });
            }
            return Ok(new
            {
                success = true,
                message = "資料修改成功"
            });
        }

        // 驗證註冊帳號 OTP，成功後正式建立帳號
        // Post: ApiAccount/VerifyRegisterOtp
        [HttpPost("VerifyRegisterOtp")]
        public async Task<IActionResult> VerifyRegisterOtp(CVerifyRegisterOtpDTO dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);
            string email = dto.AccountEmail.Trim().ToLowerInvariant();
            try
            {
                CRegisterOtpResultDTO result =
                    await _otpService.VerifyAndRegisterAsync(
                        email,
                        dto.Otp,
                        (roleType, registrationJson, passwordHash) =>
                        {   // OTP 正確後，再次確認 Email 是否已被註冊
                            if (_registerService.IsEmailRegistered(email))
                            {
                                throw new CRegistrationConflictException(
                                    "EMAIL_ALREADY_USED",
                                    "此 Email 已被其他帳號使用，請返回註冊頁面修改");
                            }
                            switch (roleType)
                            {
                                case "Organizer":
                                    {
                                        COrganizerRegisterDTO? registerDto =
                                        JsonSerializer.Deserialize<COrganizerRegisterDTO>(registrationJson);
                                        if (registerDto == null)
                                        {
                                            throw new InvalidOperationException("註冊資料異常，請重新註冊");
                                        }
                                        // 再次確認統一編號是否重複
                                        if (_registerService.IsTaxIdRegistered(registerDto.TaxId!))
                                        {
                                            throw new CRegistrationConflictException(
                                                "TAX_ID_ALREADY_USED",
                                                "此統一編號已被其他帳號使用，請返回註冊頁面修改");
                                        }
                                        _registerService.RegisterOrganizer(registerDto, passwordHash);
                                        break;
                                    }
                                case "Vendor":
                                    {
                                        CVendorRegisterDTO? registerDto =
                                        JsonSerializer.Deserialize<CVendorRegisterDTO>(registrationJson);
                                        if (registerDto == null)
                                        {
                                            throw new InvalidOperationException("註冊資料異常，請重新註冊");
                                        }
                                        string taxId = registerDto.TaxId?.Trim() ?? "";
                                        // 統一編號才檢查重複，身分證不檢查重複
                                        bool isTaxId = Regex.IsMatch(taxId, @"^[0-9]{8}$");
                                        bool isNationalId = Regex.IsMatch(taxId, @"^[A-Za-z][1289][0-9]{8}$");
                                        if (!isTaxId && !isNationalId)
                                        {
                                            throw new InvalidOperationException("統一編號或身分證格式不正確，請重新填寫");
                                        }
                                        if (isTaxId && _registerService.IsTaxIdRegistered(taxId))
                                        {
                                            throw new CRegistrationConflictException(
                                                "TAX_ID_ALREADY_USED",
                                                "此統一編號已被其他帳號使用，請返回註冊頁面修改");
                                        }
                                        _registerService.RegisterVendor(registerDto, passwordHash);
                                        break;
                                    }
                                case "Member":
                                    {
                                        CMemberRegisterDTO? registerDto =
                                        JsonSerializer.Deserialize<CMemberRegisterDTO>(registrationJson);
                                        if (registerDto == null)
                                        {
                                            throw new InvalidOperationException("註冊資料異常，請重新註冊");
                                        }
                                        _registerService.RegisterMember(registerDto, passwordHash);
                                        break;
                                    }
                                default:
                                    throw new InvalidOperationException("註冊身分異常，請重新註冊");
                            }
                            return Task.CompletedTask;
                        });
                // OTP 驗證失敗
                if (!result.Success)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = result.Message,
                        remainingAttempts = result.RemainingAttempts
                    });
                }
                // OTP 驗證成功，帳號註冊完成
                return Ok(new
                {
                    success = true,
                    message = result.Message
                });
            }
            catch (CRegistrationConflictException ex)
            {   // Email 或統一編號已被使用
                return Conflict(new
                {
                    success = false,
                    errorCode = ex.ErrorCode,
                    message = ex.Message,
                    returnToRegister = true
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // 重新寄送註冊 Email OTP 驗證碼
        // Post: ApiAccount/ResendRegisterOtp
        [HttpPost("ResendRegisterOtp")]
        public async Task<IActionResult> ResendRegisterOtp(CResendRegisterOtpDTO dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);
            string email = dto.AccountEmail.Trim().ToLowerInvariant();
            // 避免已註冊的帳號繼續申請註冊驗證碼
            if (_registerService.IsEmailRegistered(email))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "此 Email 已註冊"
                });
            }
            try
            {
                await _otpService.ResendRegisterOtpAsync(email);
                return Ok(new
                {
                    success = true,
                    message = "新的驗證碼已寄送，請於5分鐘內完成驗證"
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (CEmailSendException ex)
            {
                _logger.LogError(ex, "註冊驗證信寄送失敗");
                return StatusCode(503, new
                {
                    success = false,
                    errorCode = "EMAIL_SEND_FAILED",
                    message = "驗證信暫時無法寄送，請稍後再試"
                });
            }
        }

        // 取得目前登入者資料Api
        // Get: ApiAccount/GetCurrentUser
        [HttpGet("GetCurrentUser")]
        [ServiceFilter(typeof(FrontLoginFilter))]
        public IActionResult GetCurrentUser()
        {
            return Ok(new
            {
                success = true,
                accountId = _cpService.GetAccountId(CEnums.LoginType.User),
                roleId = _cpService.GetRoleId(CEnums.LoginType.User),
                roleName = _cpService.GetRoleName(CEnums.LoginType.User),
                personName = _cpService.GetPersonName(CEnums.LoginType.User)
            });
        }

        // 修改目前登入帳號的密碼
        // Put: ApiAccount/ChangePassword
        [HttpPut("ChangePassword")]
        [ServiceFilter(typeof(FrontLoginFilter))]
        public async Task<IActionResult> ChangePassword(CChangePasswordDTO dto)
        {
            int accountId = _cpService.GetAccountId(CEnums.LoginType.User)!.Value;
            string message = await _accountService.ChangePasswordAsync(accountId, dto);
            if (!string.IsNullOrEmpty(message))
            {
                return BadRequest(new
                { 
                    success = false,
                    message = message
                });
            }
            return Ok(new
            {
                success = true,
                message = "密碼修改成功"
            });
        }

        // 重設密碼
        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(CResetPasswordDTO dto)
        { 
            string message = await _accountService.ResetPasswordAsync(dto, CEnums.LoginType.User);
            if (!string.IsNullOrEmpty(message))
            {
                return BadRequest(new
                {
                    success = false,
                    message = message
                });
            }
            return Ok(new
            {
                success = true,
                message = "密碼重設成功，請使用新密碼登入"
            });
        }

        // 忘記密碼
        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword(CForgotPasswordDTO dto)
        {   // Gmail 應用程式密碼尚未設定時，暫停寄信功能
            if (string.IsNullOrWhiteSpace(_configuration["EmailSettings:AppPassword"]))
            {
                return StatusCode(503, new
                {
                    success = false,
                    message = "密碼重設信件服務目前尚未開放，請稍後再試"
                });
            }
            await _accountService.ForgotPasswordAsync(dto, CEnums.LoginType.User);
            // 不論 Email 是否存在，都回傳相同訊息
            return Ok(new
            {
                success = true,
                message = "寄送密碼重設信件"
            });
        }

        // 登出Api
        // Post: ApiAccount/LogOut
        [HttpPost("LogOut")]
        public IActionResult LogOut()
        { 
            _cpService.Logout(CEnums.LoginType.User);
            return Ok(new
            {
                success = true,
                message = "登出成功"
            });
        }
    }
}
