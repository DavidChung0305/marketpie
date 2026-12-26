import { http, ApiError } from "./http";

// 使用者登入
export function userLogin(email, password) {
  return http("/api/ApiAccount/UserLogIn", {
    method: "POST",
    body: {
      accountEmail: email,
      password: password,
    },
  });
}
// 取得目前登入者基本資訊
export async function getCurrentUser() {
  try {
    return await http("/api/ApiAccount/GetCurrentUser");
  } catch (error) {
    if (error instanceof ApiError && error.status === 401) {
      return null;
    }
    throw error;
  }
}
// 登出
export function logout() {
  return http("/api/ApiAccount/LogOut", {
    method: "POST",
  });
}
// 主辦方註冊
export function organizerRegister(registerData) {
  return http("/api/ApiAccount/OrganizerRegister", {
    method: "POST",
    body: registerData,
  });
}
// 取得主辦方個資
export function getOrganizerProfile() {
  return http("/api/ApiAccount/OrganizerProfile");
}
// 修改主辦方個資
export function updateOrganizerProfile(profileData) {
  return http("/api/ApiAccount/OrganizerProfile", {
    method: "PUT",
    body: profileData,
  });
}
// 取得攤商類型
export function getCategories() {
  return http("/api/CategoryApi/GetCategories");
}
// 攤商註冊
export function vendorRegister(registerData) {
  return http("/api/ApiAccount/VendorRegister", {
    method: "POST",
    body: registerData,
  });
}
// 一般會員註冊
export function memberRegister(registerData) {
  return http("/api/ApiAccount/MemberRegister", {
    method: "POST",
    body: registerData,
  });
}
// 取得一般會員個資
export function getMemberProfile() {
  return http("/api/ApiAccount/MemberProfile");
}
// 修改一般會員個資
export function updateMemberProfile(profileData) {
  return http("/api/ApiAccount/MemberProfile", {
    method: "PUT",
    body: profileData,
  });
}
// 忘記密碼：寄送密碼重設信件
export async function forgotPassword(accountEmail) {
  return await http("/api/ApiAccount/ForgotPassword", {
    method: "POST",
    body: {
      accountEmail: accountEmail,
    },
  });
} 
// 重設密碼：使用 Token 設定新密碼
export function resetPassword(token, newPassword, confirmPassword) {
  return http("/api/ApiAccount/ResetPassword", {
    method: "POST",
    body: {
      token: token,
      newPassword: newPassword,
      confirmPassword: confirmPassword,
    },
  });
}
// 驗證註冊 Email OTP，成功後正式建立帳號
export function verifyRegisterOtp(accountEmail, otp) {
  return http("/api/ApiAccount/VerifyRegisterOtp", {
    method: "POST",
    body: {
      accountEmail: accountEmail,
      otp: otp,
    },
  });
}
// 重新寄送註冊 Email OTP
export function resendRegisterOtp(accountEmail) {
  return http("/api/ApiAccount/ResendRegisterOtp", {
    method: "POST",
    body: {
      accountEmail: accountEmail,
    },
  });
}
