
<script setup>
import { computed, ref } from "vue";
import { useRoute, useRouter } from "vue-router";
import { EyeIcon, EyeSlashIcon } from "@heroicons/vue/24/outline";
import BaseModal from "@/components/BaseModal.vue";
import { resetPassword } from "@/services/accountService";

const route = useRoute();
const router = useRouter();

// 從 Email 連結取得 Token
const token = computed(() => {
  const value = route.query.token;
  return typeof value === "string" ? value : "";
});

const newPassword = ref("");
const confirmPassword = ref("");

const showPassword = ref(false);
const showConfirmPassword = ref(false);

const submitted = ref(false);
const loading = ref(false);
const resetSucceeded = ref(false);

// 提示視窗
const showModal = ref(false);
const modalTitle = ref("");
const modalMessage = ref("");

// 密碼規則：8～20 碼英數
const passwordPattern = /^[A-Za-z0-9]{8,20}$/;

const passwordError = computed(() => {
  if (!submitted.value && !newPassword.value) return "";

  if (!newPassword.value) {
    return "請輸入新密碼";
  }

  if (!passwordPattern.test(newPassword.value)) {
    return "密碼需為 8～20 碼英文字母與數字";
  }

  return "";
});

const confirmPasswordError = computed(() => {
  if (!submitted.value && !confirmPassword.value) return "";

  if (!confirmPassword.value) {
    return "請再次輸入新密碼";
  }

  if (confirmPassword.value !== newPassword.value) {
    return "兩次輸入的密碼不一致";
  }

  return "";
});

function openModal(title, message) {
  modalTitle.value = title;
  modalMessage.value = message;
  showModal.value = true;
}

async function closeModal() {
  showModal.value = false;

  if (resetSucceeded.value) {
    await router.replace({ name: "login" });
  }
}

async function submitResetPassword() {
  if (loading.value || showModal.value || resetSucceeded.value) return;

  submitted.value = true;

  if (!token.value) {
    openModal(
      "連結無效",
      "此重設密碼連結缺少驗證資訊，請重新申請密碼重設信件。"
    );
    return;
  }

  if (passwordError.value || confirmPasswordError.value) {
    return;
  }

  loading.value = true;

  try {
    await resetPassword(
      token.value,
      newPassword.value,
      confirmPassword.value
    );

    resetSucceeded.value = true;
    newPassword.value = "";
    confirmPassword.value = "";

    openModal(
      "密碼重設成功",
      "您的密碼已更新，請使用新密碼重新登入。"
    );
  } catch (error) {
    console.error("重設密碼失敗", error);

    openModal(
      "密碼重設失敗",
      error?.message || "重設密碼時發生錯誤，請稍後再試。"
    );
  } finally {
    loading.value = false;
  }
}
</script>

<template>
  <div
    class="min-h-[calc(100vh-100px)] bg-[#f7f4ed] px-4 py-12 flex items-center justify-center"
  >
    <div
      class="w-full max-w-md rounded-2xl bg-white p-8 shadow-sm sm:p-10"
    >
      <div class="mb-8 text-center">
        <h1 class="text-2xl font-semibold text-[#3f3b34]">
          重設密碼
        </h1>

        <p class="mt-3 text-sm text-[#756f62]">
          請設定新的登入密碼
        </p>
      </div>

      <!-- 缺少 Token -->
      <div v-if="!token" class="text-center">
        <p class="text-sm leading-7 text-red-500">
          此重設密碼連結無效或不完整。
          請重新申請密碼重設信件。
        </p>

        <RouterLink
          :to="{ name: 'forgot-password' }"
          class="mt-6 inline-block rounded-lg bg-[#b64018] px-6 py-3 text-sm font-medium text-white hover:bg-[#983615]"
        >
          重新申請
        </RouterLink>
      </div>

      <!-- 重設密碼表單 -->
      <form
        v-else
        class="space-y-4"
        novalidate
        @submit.prevent="submitResetPassword"
      >
        <!-- 新密碼 -->
        <div>
          <label
            for="newPassword"
            class="block text-sm font-medium text-[#3f3b34]"
          >
            新密碼
          </label>

          <div class="relative mt-2">
            <input
              id="newPassword"
              v-model="newPassword"
              :type="showPassword ? 'text' : 'password'"
              autocomplete="new-password"
              maxlength="20"
              placeholder="請輸入 8～20 碼英數密碼"
              :disabled="loading || resetSucceeded"
              class="w-full rounded-lg border border-[#cdae97] bg-white px-4 py-3 pr-12 text-sm text-[#3f3b34] outline-none focus:border-[#b64018]"
            />

            <button
              type="button"
              class="absolute inset-y-0 right-3 flex items-center text-[#756f62]"
              :aria-label="showPassword ? '隱藏密碼' : '顯示密碼'"
              @click="showPassword = !showPassword"
            >
              <EyeSlashIcon v-if="showPassword" class="h-5 w-5" />
              <EyeIcon v-else class="h-5 w-5" />
            </button>
          </div>

          <p class="mt-1 min-h-5 text-sm text-red-500">
            {{ passwordError }}
          </p>
        </div>

        <!-- 確認新密碼 -->
        <div>
          <label
            for="confirmPassword"
            class="block text-sm font-medium text-[#3f3b34]"
          >
            確認新密碼
          </label>

          <div class="relative mt-2">
            <input
              id="confirmPassword"
              v-model="confirmPassword"
              :type="showConfirmPassword ? 'text' : 'password'"
              autocomplete="new-password"
              maxlength="20"
              placeholder="請再次輸入新密碼"
              :disabled="loading || resetSucceeded"
              class="w-full rounded-lg border border-[#cdae97] bg-white px-4 py-3 pr-12 text-sm text-[#3f3b34] outline-none focus:border-[#b64018]"
            />

            <button
              type="button"
              class="absolute inset-y-0 right-3 flex items-center text-[#756f62]"
              :aria-label="
                showConfirmPassword ? '隱藏確認密碼' : '顯示確認密碼'
              "
              @click="showConfirmPassword = !showConfirmPassword"
            >
              <EyeSlashIcon
                v-if="showConfirmPassword"
                class="h-5 w-5"
              />
              <EyeIcon v-else class="h-5 w-5" />
            </button>
          </div>

          <p class="mt-1 min-h-5 text-sm text-red-500">
            {{ confirmPasswordError }}
          </p>
        </div>

        <button
          type="submit"
          :disabled="loading || resetSucceeded"
          class="w-full rounded-lg bg-[#b64018] py-3 text-sm font-semibold text-white transition hover:bg-[#983615] disabled:cursor-not-allowed disabled:opacity-60"
        >
          {{
            loading
              ? "重設中..."
              : resetSucceeded
                ? "重設完成"
                : "確認重設密碼"
          }}
        </button>

        <div class="text-center">
          <RouterLink
            :to="{ name: 'login' }"
            class="text-sm text-[#b64018] hover:underline"
          >
            返回登入
          </RouterLink>
        </div>
      </form>
    </div>

    <!-- 重設結果提示 -->
    <BaseModal :show="showModal" @close="closeModal">
      <div class="p-2 text-center">
        <h2 class="text-xl font-semibold text-[#3f3b34]">
          {{ modalTitle }}
        </h2>

        <p class="mt-4 text-sm leading-7 text-[#756f62]">
          {{ modalMessage }}
        </p>

        <div class="mt-8 flex justify-center">
          <button
            type="button"
            class="rounded-lg bg-[#c86132] px-6 py-3 text-white hover:bg-[#a94f30]"
            @click="closeModal"
          >
            確定
          </button>
        </div>
      </div>
    </BaseModal>
  </div>
</template>
