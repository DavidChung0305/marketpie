import { computed, ref } from "vue";
import { defineStore } from "pinia";
import * as accountService from "@/services/accountService";
import { useVendorStore } from "./vendor";
import { useMemberNotificationStore } from "./memberNotification";

// 對應後端 CEnums.Role
const ROLE_ORGANIZER = 5;
const ROLE_VENDOR = 6;
const ROLE_MEMBER = 7;

export const useAuthStore = defineStore("auth", () => {
  // 目前登入者基本資訊；未登入為 null
  const profile = ref(null);
  // 是否已經問過後端目前登入者（router 守門只在第一次進站時問）
  const checked = ref(false);
  // 是否已登入
  const isLoggedIn = computed(() => profile.value !== null);
  // 身分判斷
  const isOrganizer = computed(() => profile.value?.roleId === ROLE_ORGANIZER);
  const isVendor = computed(() => profile.value?.roleId === ROLE_VENDOR);
  const isMember = computed(() => profile.value?.roleId === ROLE_MEMBER);

  async function fetchMe() {
    try {
      const data = await accountService.getCurrentUser();
      //AI新增
      if (data == null) {
        profile.value = null;
        return null;
      }
      //AI新增到這
      profile.value = {
        accountId: data.accountId,
        roleId: data.roleId,
        roleName: data.roleName,
        name: data.personName,
      };
      return profile.value;
    } catch (err) {
      // 401 = 未登入，不算錯誤；其他錯誤（後端沒開）也先當作未登入，不擋住整個網站
      if (err.status !== 401) console.error("登入者資料讀取失敗", err);
      profile.value = null;
      return null;
    } finally {
      checked.value = true;
    }
  }

  // 登入
  async function login(email, password) {
    $resetUserData();
    await accountService.userLogin(email, password);
    return await fetchMe();
  }

  // 登出
  async function logout() {
    try {
      await accountService.logout();
    } finally {
      $reset();
    }
  }

  // 清空含個人資料的 store（攤位、會員通知），避免下一個登入的人看到上一個人的資料
  function $resetUserData() {
    useVendorStore().$reset();
    useMemberNotificationStore().$reset();
  }

  // 清除前端登入狀態
  function $reset() {
    profile.value = null;
    $resetUserData();
  }

  return { 
    profile, 
    checked, 
    isLoggedIn,
    isOrganizer,
    isVendor,
    isMember,
    fetchMe,
     login, 
     logout, 
     $reset 
  };
});
