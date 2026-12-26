
<script setup>
import { ref, computed } from "vue";
import { useRouter } from "vue-router";
import { forgotPassword } from "@/services/accountService";
import BaseModal from "@/components/BaseModal.vue";

const router = useRouter();

// Email
const accountEmail = ref("");
const isSubmitted = ref(false);

// 寄送狀態
const isLoading = ref(false);

// 共用彈跳視窗
const showModal = ref(false);
const modalTitle = ref("");
const modalMessage = ref("");
const isSuccess = ref(false);

// Email 即時驗證
const checkEmail = computed(() => {
  const email = accountEmail.value.trim();

  if (!email) {
    return isSubmitted.value ? "必填欄位不可為空" : "";
  }

  if (email.length > 100) {
    return "Email不可超過100個字元";
  }

  const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

  if (!emailRegex.test(email)) {
    return "Email格式不正確";
  }

  return "";
});

// 開啟共用視窗
function openModal(title, message, success = false) {
  modalTitle.value = title;
  modalMessage.value = message;
  isSuccess.value = success;
  showModal.value = true;
}

// 關閉共用視窗
function closeModal() {
  showModal.value = false;
}

// 返回登入頁面
function backToLogin() {
  closeModal();
  router.push("/login");
}

// 寄送重設密碼信件
async function handleSubmit() {
  if (isLoading.value) return;

  isSubmitted.value = true;

  // 前端欄位驗證
  if (checkEmail.value) return;

  isLoading.value = true;

  try {
    await forgotPassword(accountEmail.value.trim());

    openModal(
      "申請完成",
      "密碼重設信件已寄出，請檢查收件匣及垃圾郵件。",
      true
    );
  } catch (error) {
    const message =
      error?.status === 503
        ? "密碼重設信件服務目前尚未開放，請稍後再試"
        : "目前無法寄送密碼重設信件，請稍後再試";

    openModal("寄送失敗", message);
  } finally {
    isLoading.value = false;
  }
}
</script>

<template>
  <main
    class="min-h-[calc(100vh-100px)] bg-[#f7f4ed] flex items-center justify-center px-4 py-12"
  >
    <div
      class="w-full max-w-md bg-white rounded-xl shadow-sm border border-[#ddd6c8] p-8"
    >
      <!-- 標題 -->
      <div class="text-center mb-8">
        <p class="text-xs tracking-[0.25em] text-[#a14b2a] mb-3">
          Welcome MarketPie
        </p>

        <h1 class="text-3xl font-semibold text-[#29291e]">
          忘記密碼
        </h1>

        <!-- 電腦版一行、手機版兩行 -->
        <p class="mt-3 text-sm text-[#6b675f] leading-6">
          <span class="hidden sm:inline">
            輸入註冊時的 Email，我們將寄送密碼重設連結。
          </span>
          <span class="sm:hidden">
            輸入註冊時的 Email，<br />
            我們將寄送密碼重設連結。
          </span>
        </p>
      </div>

      <!-- 忘記密碼表單 -->
      <form
        novalidate
        @submit.prevent="handleSubmit"
        class="space-y-5"
      >
        <!-- Email -->
        <div>
          <label
            for="accountEmail"
            class="block text-sm text-[#29291e] mb-2"
          >
            電子郵件
            <span class="text-red-500">*</span>
          </label>

          <input
            id="accountEmail"
            v-model.trim="accountEmail"
            type="email"
            autocomplete="email"
            placeholder="請輸入註冊時的 Email"
            :disabled="isLoading"
            :aria-invalid="!!checkEmail"
            aria-describedby="emailError"
            class="w-full rounded-md border border-[#cdae97] bg-white px-4 py-3 text-sm outline-none focus:ring-2 focus:ring-[#a14b2a]/20 focus:border-[#a14b2a] disabled:opacity-50"
          />

          <!-- 即時錯誤訊息，保留固定高度 -->
          <p
            id="emailError"
            class="min-h-5 mt-1 text-sm text-red-500"
          >
            {{ checkEmail }}
          </p>
        </div>

        <!-- 寄送按鈕 -->
        <button
          type="submit"
          :disabled="isLoading"
          class="w-full rounded-md bg-[#b64018] py-3 text-sm font-medium text-white transition hover:bg-[#963513] disabled:opacity-50 disabled:cursor-not-allowed"
        >
          {{ isLoading ? "寄送中..." : "寄送重設密碼信件" }}
        </button>
      </form>

      <!-- 返回登入 -->
      <div class="mt-7 text-center text-sm text-[#6b675f]">
        已經想起密碼了？
        <RouterLink
          to="/login"
          class="ml-1 text-[#a14b2a] hover:underline"
        >
          返回登入
        </RouterLink>
      </div>
    </div>

    <!-- 共用彈跳視窗 -->
    <BaseModal
      :show="showModal"
      @close="closeModal"
    >
      <div class="text-center">
        <h2 class="mb-4 text-xl font-semibold text-[#29291e]">
          {{ modalTitle }}
        </h2>

        <p class="mb-6 text-sm leading-7 text-[#6b675f]">
          {{ modalMessage }}
        </p>

        <!-- 申請成功 -->
        <div
          v-if="isSuccess"
          class="flex justify-center gap-3"
        >
          <button
            type="button"
            class="rounded-md border border-[#cdae97] px-6 py-3 text-sm font-medium text-[#6b675f] transition hover:bg-[#f7f4ed]"
            @click="closeModal"
          >
            留在此頁
          </button>

          <button
            type="button"
            class="rounded-md bg-[#b64018] px-6 py-3 text-sm font-medium text-white transition hover:bg-[#963513]"
            @click="backToLogin"
          >
            返回登入
          </button>
        </div>

        <!-- 寄送失敗 -->
        <button
          v-else
          type="button"
          class="rounded-md bg-[#b64018] px-8 py-3 text-sm font-medium text-white transition hover:bg-[#963513]"
          @click="closeModal"
        >
          確定
        </button>
      </div>
    </BaseModal>
  </main>
</template>
