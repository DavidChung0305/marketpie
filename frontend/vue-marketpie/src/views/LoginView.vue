
<script setup>
import { ref, computed, watch } from "vue";
import { useRouter } from "vue-router";
import { useAuthStore } from "@/stores/auth";
import { EyeIcon, EyeSlashIcon } from "@heroicons/vue/24/outline";
import BaseModal from "@/components/BaseModal.vue";

const router = useRouter();
const auth = useAuthStore();

// 登入表單
const email = ref("");
const password = ref("");

// 展示帳號：密碼公開給面試官操作（後端 appsettings.json 的 DemoAccounts 不會封鎖它們）
const demoAccounts = [
  { role: "攤商", email: "demo.vendor@example.com", password: "Demo-Market-5688" },
  { role: "主辦方", email: "organizer01@test.com", password: "Demo-Market-5688" },
  { role: "會員", email: "member1.test@marketpie.local", password: "Demo-Market-5688" },
];

// 帶入展示帳號：只填欄位，登入還是由使用者按
function fillDemoAccount(account) {
  email.value = account.email;
  password.value = account.password;
}

// 表單狀態
const isSubmitted = ref(false);
const isLoading = ref(false);
const showPassword = ref(false);

// 登入封鎖狀態
const maxFailedLoginCount = 5;
const isAccountLocked = ref(false);

// 共用彈跳視窗
const showModal = ref(false);
const modalTitle = ref("");
const modalMessage = ref("");
const isLoginSuccess = ref(false);

// Email 即時驗證
const checkEmail = computed(() => {
  const value = email.value.trim();

  if (!value) {
    return isSubmitted.value ? "必填欄位不可為空" : "";
  }

  if (value.length > 100) {
    return "Email不可超過100個字元";
  }

  const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

  if (!emailRegex.test(value)) {
    return "Email格式不正確";
  }

  return "";
});

// 密碼只檢查必填，不限制登入密碼格式
const checkPassword = computed(() => {
  if (!password.value) {
    return isSubmitted.value ? "必填欄位不可為空" : "";
  }

  return "";
});

// 只有帳號被封鎖時，才在表單顯示固定提示
const lockedMessage = computed(() => {
  if (!isAccountLocked.value) {
    return "";
  }

  return "帳號已因連續輸入錯誤密碼而遭封鎖，請使用忘記密碼功能重設密碼。";
});

// 切換登入 Email 時，清除上一個帳號的封鎖提示
watch(email, () => {
  isAccountLocked.value = false;
});

// 開啟共用視窗
function openModal(title, message, success = false) {
  modalTitle.value = title;
  modalMessage.value = message;
  isLoginSuccess.value = success;
  showModal.value = true;
}

// 關閉共用視窗
async function closeModal() {
  if (isLoginSuccess.value) {
    // 成功登入後才進行身分導向
    await redirectAfterLogin();
    return;
  }

  showModal.value = false;
}

// 登入成功後一律導向所屬身分首頁
async function redirectAfterLogin() {
  if (auth.isOrganizer) {
    await router.replace({ name: "organizer-dashboard" });
    return;
  }

  if (auth.isVendor) {
    await router.replace({ name: "vendor-dashboard" });
    return;
  }

  if (auth.isMember) {
    await router.replace({ name: "member-profile" });
    return;
  }

  // 預設返回網站首頁
  await router.replace({ name: "home" });
}

// 登入
async function login() {
  // 防止重複送出或彈窗顯示期間再次登入
  if (isLoading.value || showModal.value) return;

  isSubmitted.value = true;
  email.value = email.value.trim();

  // 前端欄位驗證
  if (checkEmail.value || checkPassword.value) {
    return;
  }

  isLoading.value = true;

  try {
    await auth.login(email.value, password.value);

    // 登入成功，清除封鎖提示
    isAccountLocked.value = false;

    openModal(
      "登入成功",
      `歡迎回來 ${auth.profile?.name ?? ""}`,
      true
    );
  } catch (error) {
    // 從後端取得實際連續錯誤次數
    const count = error?.data?.failedLoginCount;

    // 後端可能在帳號已封鎖時不再回傳錯誤次數
    const errorMessage = error?.message ?? "";

    const lockedByCount =
      Number.isInteger(count) &&
      count >= maxFailedLoginCount;

    const lockedByMessage =
      errorMessage.includes("封鎖");

    // 只有確認帳號遭封鎖時，才顯示表單提示
    if (lockedByCount || lockedByMessage) {
      isAccountLocked.value = true;
    }

    const message =
      [400, 401, 403].includes(error?.status) && error?.message
        ? error.message
        : "系統忙碌，請稍後再試";

    // 所有登入失敗仍使用共用彈跳視窗
    openModal("登入失敗", message);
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
          登入
        </h1>

        <p class="mt-3 text-sm text-[#6b675f]">
          登入帳號，繼續探索有興趣的市集
        </p>
      </div>

       <!-- 展示帳號 -->
      <div class="mb-6 rounded-md border border-dashed border-[#cdae97] bg-[#f7f4ed] p-4">
        <p class="mb-3 text-sm font-medium text-[#29291e]">
          展示帳號（點「帶入」自動填寫）
        </p>

        <ul class="space-y-2">
          <li
            v-for="account in demoAccounts"
            :key="account.email"
            class="flex items-center justify-between gap-3 text-sm"
          >
            <span class="break-all text-[#6b675f]">
              {{ account.role }}：{{ account.email }} / {{ account.password }}
            </span>
            <button
              type="button"
              :disabled="isLoading"
              class="shrink-0 rounded-md border border-[#a14b2a] px-3 py-1 text-xs text-[#a14b2a] hover:bg-[#a14b2a] hover:text-white disabled:opacity-50"
              @click="fillDemoAccount(account)"
            >
              帶入
            </button>
          </li>
        </ul>
      </div>

      <!-- 登入表單 -->
      <form
        novalidate
        @submit.prevent="login"
        class="space-y-3"
      >
        <!-- Email -->
        <div>
          <label
            for="loginEmail"
            class="block text-sm text-[#29291e] mb-2"
          >
            帳號
            <span class="text-red-500">*</span>
          </label>

          <input
            id="loginEmail"
            v-model.trim="email"
            type="email"
            autocomplete="email"
            placeholder="請輸入Email"
            :disabled="isLoading"
            :aria-invalid="!!checkEmail"
            aria-describedby="loginEmailError"
            class="w-full rounded-md border border-[#cdae97] bg-white px-4 py-3 text-sm outline-none focus:ring-2 focus:ring-[#a14b2a]/20 focus:border-[#a14b2a] disabled:opacity-50"
          />

          <!-- Email 即時錯誤訊息 -->
          <p
            id="loginEmailError"
            class="min-h-5 mt-1 text-sm text-red-500"
          >
            {{ checkEmail }}
          </p>
        </div>

        <!-- 密碼 -->
        <div>
          <label
            for="loginPassword"
            class="block text-sm text-[#29291e] mb-2"
          >
            密碼
            <span class="text-red-500">*</span>
          </label>

          <div class="relative">
            <input
              id="loginPassword"
              v-model="password"
              :type="showPassword ? 'text' : 'password'"
              autocomplete="current-password"
              placeholder="請輸入密碼"
              :disabled="isLoading"
              :aria-invalid="!!checkPassword"
              aria-describedby="loginPasswordError"
              class="w-full rounded-md border border-[#cdae97] bg-white px-4 py-3 pr-12 text-sm outline-none focus:ring-2 focus:ring-[#a14b2a]/20 focus:border-[#a14b2a] disabled:opacity-50"
            />

            <!-- 顯示／隱藏密碼 -->
            <button
              type="button"
              :disabled="isLoading"
              :aria-label="showPassword ? '隱藏密碼' : '顯示密碼'"
              class="absolute right-4 top-1/2 -translate-y-1/2 text-[#cdae97] disabled:opacity-50"
              @click="showPassword = !showPassword"
            >
              <EyeSlashIcon
                v-if="showPassword"
                class="w-5 h-5"
              />
              <EyeIcon
                v-else
                class="w-5 h-5"
              />
            </button>
          </div>

          <!-- 密碼必填提示 -->
          <p
            id="loginPasswordError"
            class="min-h-5 mt-1 text-sm text-red-500"
          >
            {{ checkPassword }}
          </p>
        </div>

        <!-- 只有帳號封鎖時才顯示提示 -->
        <p
          v-if="lockedMessage"
          role="alert"
          class="text-center text-sm text-red-600"
        >
          {{ lockedMessage }}
        </p>

        <!-- 登入按鈕 -->
        <button
          type="submit"
          :disabled="isLoading"
          class="w-full rounded-md bg-[#b64018] py-3 text-sm font-medium text-white transition hover:bg-[#963513] disabled:opacity-50 disabled:cursor-not-allowed"
        >
          {{ isLoading ? "登入中..." : "登入" }}
        </button>
      </form>

      <!-- 忘記密碼與註冊帳號 -->
      <div
        class="mt-7 flex flex-wrap items-center justify-center gap-x-8 gap-y-2 text-sm text-[#6b675f]"
      >
        <RouterLink
          to="/forgot-password"
          class="text-[#a14b2a] hover:underline"
        >
          忘記密碼？
        </RouterLink>

        <div>
          還沒有帳號?
          <RouterLink
            to="/register"
            class="ml-1 text-[#a14b2a] hover:underline"
          >
            註冊帳號
          </RouterLink>
        </div>
      </div>
    </div>

    <!-- 登入結果共用視窗 -->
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

        <button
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
