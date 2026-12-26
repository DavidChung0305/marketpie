
<script setup>
import { computed, ref, onMounted, onUnmounted } from "vue";
import CustomerFloatingButton from "@/components/CustomerFloatingButton.vue";
import BaseModal from "@/components/BaseModal.vue";
import { useUiStore } from "@/stores/ui";

const ui = useUiStore();

// ========================================
// 登入相關提示（由 Pinia 統一管理）
// ========================================

// 已登入者再次進入登入頁
const showLoggedInModal = computed(
  () => ui.authNotice === "already-logged-in"
);

// 未登入者進入需要登入的頁面
const showLoginRequiredModal = computed(
  () => ui.authNotice === "login-required"
);

// 關閉已登入提示
function closeLoggedInModal() {
  ui.closeAuthNotice();
}

// 關閉未登入提示
function closeLoginRequiredModal() {
  ui.closeAuthNotice();
}

// ========================================
// 登出結果提示
// ========================================

const showLogoutModal = ref(false);
const logoutSuccess = ref(false);
const logoutMessage = ref("");

// 接收 Header.vue 發送的登出結果
function openLogoutModal(event) {
  logoutSuccess.value = event.detail?.success === true;

  logoutMessage.value =
    event.detail?.message ??
    (logoutSuccess.value
      ? "您已成功登出市集派。"
      : "登出時發生錯誤，請重新整理頁面確認登入狀態。");

  showLogoutModal.value = true;
}

// 關閉登出結果視窗
function closeLogoutModal() {
  showLogoutModal.value = false;
}

// ========================================
// 事件監聽
// ========================================

onMounted(() => {
  window.addEventListener("logout-result", openLogoutModal);
});

onUnmounted(() => {
  window.removeEventListener("logout-result", openLogoutModal);
});
</script>

<template>
  <RouterView />

  <CustomerFloatingButton />

  <!-- =====================================
       已登入提示視窗
       ===================================== -->
  <BaseModal
    :show="showLoggedInModal"
    @close="closeLoggedInModal"
  >
    <div class="p-2 text-center">
      <h2 class="text-xl font-semibold text-[#3f3b34]">
        您已登入
      </h2>

      <p class="mt-4 text-sm text-[#756f62]">
        您目前已登入市集派，無須再次登入。
      </p>

      <div class="mt-8 flex justify-center">
        <button
          type="button"
          class="rounded-lg bg-[#c86132] px-6 py-3 text-white hover:bg-[#a94f30]"
          @click="closeLoggedInModal"
        >
          確定
        </button>
      </div>
    </div>
  </BaseModal>

  <!-- =====================================
       未登入提示視窗
       ===================================== -->
  <BaseModal
    :show="showLoginRequiredModal"
    @close="closeLoginRequiredModal"
  >
    <div class="p-2 text-center">
      <h2 class="text-xl font-semibold text-[#3f3b34]">
        請先登入
      </h2>

      <p class="mt-4 text-sm text-[#756f62]">
        此頁面需要登入後才能使用，請先登入市集派。
      </p>

      <div class="mt-8 flex justify-center">
        <button
          type="button"
          class="rounded-lg bg-[#c86132] px-6 py-3 text-white hover:bg-[#a94f30]"
          @click="closeLoginRequiredModal"
        >
          確定
        </button>
      </div>
    </div>
  </BaseModal>

  <!-- =====================================
       登出結果視窗
       ===================================== -->
  <BaseModal
    :show="showLogoutModal"
    @close="closeLogoutModal"
  >
    <div class="p-2 text-center">
      <h2 class="text-xl font-semibold text-[#3f3b34]">
        {{ logoutSuccess ? "登出成功" : "登出失敗" }}
      </h2>

      <p class="mt-4 text-sm text-[#756f62]">
        {{ logoutMessage }}
      </p>

      <div class="mt-8 flex justify-center">
        <button
          type="button"
          class="rounded-lg bg-[#c86132] px-6 py-3 text-white hover:bg-[#a94f30]"
          @click="closeLogoutModal"
        >
          確定
        </button>
      </div>
    </div>
  </BaseModal>
</template>

<style scoped></style>
