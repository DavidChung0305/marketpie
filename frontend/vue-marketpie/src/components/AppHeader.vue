<script setup>
import { computed, ref, watch } from "vue";
import { useRoute, useRouter } from "vue-router";
import { storeToRefs } from "pinia";
import Icon from "@/components/AppIcon.vue";
import AppBrand from "@/components/AppBrand.vue";
import { useMarketStore } from "@/stores/market";
import { useUiStore } from "@/stores/ui";
import { useAuthStore } from "@/stores/auth";
import { useVendorStore } from "@/stores/vendor";


import MemberNotificationPopover from "@/components/MemberNotificationPopover.vue";
import { useMemberNotificationStore } from "@/stores/memberNotification";


const showNotifications = ref(false);

function toggleNotifications() {
  showNotifications.value = !showNotifications.value;
}

const route = useRoute();
const router = useRouter();
const menu = ref(false);
const page = computed(() => route.name);
const { favorites } = storeToRefs(useMarketStore());
// 登入者由 router 守門在進站時向後端取得
const auth = useAuthStore();
const { profile, isLoggedIn, isOrganizer, isVendor, isMember } =
  storeToRefs(auth);
// 攤商顯示品牌名稱（和 VendorSidebar 一致），修改攤位後 store 更新就會跟著變
const vendor = useVendorStore();
const { stall } = storeToRefs(vendor);
watch(isVendor, (value) => value && vendor.fetchStall().catch(() => { }), {
  immediate: true,
});
const displayName = computed(
  () => (isVendor.value && stall.value?.brand) || profile.value?.name,
);
// 帳號按鈕在手機版只剩圖示，用提示說明點了會到哪裡
const accountTitle = computed(() => {
  if (isOrganizer.value) return `${displayName.value}：前往主辦後台`;
  if (isVendor.value) return `${displayName.value}：前往攤商後台`;
  if (isMember.value) return `${displayName.value}：前往會員中心`;
  return displayName.value;
});
const memberNotification=useMemberNotificationStore();
// 只要有登入，換人登入時重新讀取小鈴鐺
watch(
  ()=>profile.value?.accountId,
  (accountId)=>accountId&&memberNotification.fetchNotifications(),{immediate:true},
);
const bellHasUnread = computed(()=>memberNotification.hasUnread);
const { notify } = useUiStore();
watch(
  () => route.fullPath,
  () => {
    menu.value = false;
    showNotifications.value = false; //換頁時關閉Popover
  },
);
function account() {
  if (!isLoggedIn.value) {
    router.push("/login");
    return;
  }
  if (isOrganizer.value) {
    router.push({ name: "organizer-dashboard" });
    return;
  }
  if (isVendor.value) {
    router.push({ name: "vendor-dashboard" });
    return;
  }
  // 一般會員尚無專屬後台，先導向會員中心
  if (isMember.value) {
    router.push({ name: "member-profile" });
    return;
  }
  router.push("/");
}
// 登出後保留在網站首頁
async function handleLogout() {
  let success = false;
  try {
    await auth.logout();
    success = true;
  } catch (error) {
    console.error("登出失敗", error);
  }
  // 不論登出 API 結果，先返回網站首頁
  await router.replace({ name: "home" });
  // 交由 App.vue 顯示共用視窗
  window.dispatchEvent(
    new CustomEvent("logout-result", {
      detail: {
        success,
        message: success
          ? "登出成功。"
          : "登出時發生錯誤，請重新整理頁面確認登入狀態。",
      },
    })
  );
}
</script>

<template>
  <div
    class="top-strip h-[31px] flex items-center justify-center bg-[#edeedf] text-[#626952] text-[10px] tracking-[2px] gap-[25px] mobile:text-[9px] mobile:tracking-[1.5px] mobile:h-[27px]">
    讓每一份熱愛，都有相遇的地方。<span class="text-[9px] tracking-[1.8px] mobile:hidden">
      A LITTLE MARKET, A LOT OF JOY.</span>
  </div>
  <header
    class="site-header bg-[rgba(250,_248,_242,_0.97)] [border-bottom:1px_solid_var(--line)] relative z-20 sticky top-0">
    <div
      class="header-inner max-w-330 w-[calc(100%_-_80px)] m-auto h-[91px] flex items-center justify-between gap-6 compact:w-[calc(100%_-_48px)] compact:gap-[15px] mobile:w-[calc(100%_-_32px)] mobile:h-[73px]">
      <AppBrand />
      <nav
        class="flex gap-[29px] items-center h-full compact:gap-5 tablet:gap-4 mobile:hidden mobile:h-auto mobile:absolute mobile:top-[73px] mobile:left-0 mobile:right-0 mobile:bg-cream mobile:[border-bottom:1px_solid_var(--line)] mobile:[box-shadow:0_12px_20px_#5040200a] mobile:py-3 mobile:px-4.5"
        :class="{ expanded: menu }" aria-label="主要導覽">
        <RouterLink
          class="text-[13px] h-full flex items-center relative tablet:text-[11px] mobile:text-[13px] mobile:py-3 mobile:px-2"
          to="/" :class="{ active: page === 'home' }">首頁</RouterLink>
        <RouterLink
          class="text-[13px] h-full flex items-center relative tablet:text-[11px] mobile:text-[13px] mobile:py-3 mobile:px-2"
          to="/explore" :class="{ active: ['explore', 'market'].includes(page) }">探索市集</RouterLink>
        <RouterLink
          class="text-[13px] h-full flex items-center relative tablet:text-[11px] mobile:text-[13px] mobile:py-3 mobile:px-2"
          to="/brands" :class="{ active: ['brands', 'brand-detail'].includes(page) }">特色品牌</RouterLink>
        <RouterLink
          class="text-[13px] h-full flex items-center relative tablet:text-[11px] mobile:text-[13px] mobile:py-3 mobile:px-2"
          to="/organizer" :class="{ active: page === 'organizer' }">主辦專區</RouterLink>
        <RouterLink
          class="text-[13px] h-full flex items-center relative tablet:text-[11px] mobile:text-[13px] mobile:py-3 mobile:px-2"
          to="/about" :class="{ active: page === 'about' }">關於市集派</RouterLink>
      </nav>
      <div class="header-actions flex items-center gap-[23px] compact:gap-[15px] mobile:gap-[13px]">
        <!--鈴鐺按鈕---->
        <div class="relative mobile:static flex items-center">
          <button type="button"
            class="nav-bell relative flex items-center justify-content p-1 cursor-pointer text-[#4a463e] hover:text-[#c86132] transition"
            aria-label="查看通知" @click.stop="toggleNotifications">
            <Icon name="bell" :size="20" />
            <!--未讀指示-->
            <span v-if="bellHasUnread" class="absolute top-[2px] right-[2px] w-2 h-2 bg-[#c86132] rounded-full"></span>
          </button>

          <!--展開的氣泡視窗：全部角色統一使用真實通知-->
          <MemberNotificationPopover v-if="showNotifications && isLoggedIn" @close="showNotifications = false" />
        </div>

        <!-- 主辦方不能收藏；/favorites 會依身分轉到會員中心或攤商後台 -->
        <RouterLink v-if="!isOrganizer" class="nav-heart relative" to="/favorites" aria-label="我的收藏">
          <Icon name="heart" /><span v-if="favorites.length"
            class="count-dot absolute top-[-10px] right-[-10px] bg-brand text-white rounded-[20px] text-[9px] min-w-4 text-center">{{
              favorites.length }}</span>
        </RouterLink>
        <!-- 已登入 -->
        <div v-if="profile" class="flex items-center gap-3 mobile:gap-2">
          <!-- 使用者名稱＋身分標籤；點了進入各身分的後台 -->
          <button
            class="login-button flex gap-2 items-center [border:1px_solid_#cdae97] rounded-[5px] py-1.5 pl-3 pr-1.5 text-[12px] max-w-55 tablet:text-[11px] tablet:pl-2.5 mobile:text-[0px] mobile:p-[7px]"
            :title="accountTitle" :aria-label="accountTitle" @click="account()">
            <Icon class="shrink-0 mobile:w-[19px] mobile:h-[19px]" name="user" :size="17" />
            <span class="min-w-0 truncate">{{ displayName }}</span>
            <span v-if="profile.roleName" class="role-badge mobile:hidden">
              {{ profile.roleName }}
            </span>
          </button>
          <!-- 登出 -->
          <button type="button" class="logout-btn text-[12px] text-[#8d8574] tablet:text-[11px]" @click="handleLogout">
            登出
          </button>
        </div>
        <!-- 未登入 -->
        <button v-if="!profile"
          class="login-button flex gap-2 items-center [border:1px_solid_#cdae97] rounded-[5px] py-2 px-3.5 text-[12px] tablet:text-[11px] tablet:py-2 tablet:px-2.5 mobile:text-[0px] mobile:p-[7px]"
          @click="account()">
          <Icon class="mobile:w-[19px] mobile:h-[19px]" name="user" :size="17" />
          登入 / 註冊
        </button>
        <button class="mobile-toggle hidden mobile:block mobile:p-[3px]" @click="menu = !menu" :aria-expanded="menu"
          aria-label="切換導覽選單">
          <Icon :name="menu ? 'close' : 'menu'" />
        </button>
      </div>
    </div>
  </header>
</template>

<style scoped>
.site-header nav a:hover,
.site-header nav a.active {
  color: var(--orange);
}

.site-header nav a.active:after {
  content: "";
  position: absolute;
  width: 15px;
  height: 3px;
  bottom: 20px;
  border-radius: 3px;
  background: var(--orange);
  left: calc(50% - 7px);
}

.login-button:hover {
  background: #f0e4d6;
}

/* 身分標籤：和後台側欄選中項目同色系 */
.role-badge {
  flex-shrink: 0;
  padding: 2px 8px;
  border-radius: 999px;
  background: #f3e8d8;
  color: var(--orange);
  font-size: 10px;
  font-weight: 600;
  letter-spacing: 1px;
}

.logout-btn:hover {
  color: var(--orange);
}

@media (max-width: 640px) {
  .site-header nav.expanded {
    display: flex;
    flex-direction: column;
    align-items: stretch;
    gap: 0;
  }

  .site-header nav a.active:after {
    display: none;
  }
}
</style>
