
<script setup>
import { ref, computed, onMounted, onUnmounted } from "vue";
import { useRouter } from "vue-router";
import {
  verifyRegisterOtp,
  resendRegisterOtp,
} from "@/services/accountService";
import {
  EnvelopeIcon,
  CheckCircleIcon,
} from "@heroicons/vue/24/outline";

const router = useRouter();

const OTP_STORAGE_KEY = "registerOtp";
const OTP_VALID_SECONDS = 5 * 60;
const RESEND_COOLDOWN_SECONDS = 60;

// 驗證資訊
const registration = ref(null);
const otp = ref("");
const now = ref(Date.now());

// 操作狀態
const isVerifying = ref(false);
const isResending = ref(false);
const isSuccess = ref(false);
const errorMessage = ref("");
const successMessage = ref("");
const remainingAttempts = ref(null);
const requireNewRegistration = ref(false);

let timer = null;

// 讀取前一頁暫存的驗證資訊
function loadRegistration() {
  try {
    const stored = sessionStorage.getItem(OTP_STORAGE_KEY);

    if (!stored) {
      return;
    }

    const parsed = JSON.parse(stored);

    if (
      typeof parsed.accountEmail !== "string" ||
      !parsed.accountEmail ||
      !Number.isFinite(parsed.sentAt)
    ) {
      return;
    }

    registration.value = {
      accountEmail: parsed.accountEmail,
      roleType: parsed.roleType,
      returnPath: parsed.returnPath,
      sentAt: parsed.sentAt,
    };
  } catch (error) {
    console.error("讀取註冊驗證資訊失敗：", error);
  }
}

// 註冊身分名稱
const roleName = computed(() => {
  switch (registration.value?.roleType) {
    case "Organizer":
      return "主辦方";
    case "Vendor":
      return "攤商";
    case "Member":
      return "一般會員";
    default:
      return "會員";
  }
});

// 原本的註冊頁面
const registerPath = computed(() => {
  switch (registration.value?.roleType) {
    case "Organizer":
      return "/register/organizer";
    case "Vendor":
      return "/register/vendor";
    case "Member":
      return "/register/member";
    default:
      return "/register";
  }
});

// OTP 剩餘有效秒數
const remainingSeconds = computed(() => {
  if (!registration.value) return 0;

  const elapsed = Math.floor(
    (now.value - registration.value.sentAt) / 1000
  );

  return Math.max(0, OTP_VALID_SECONDS - elapsed);
});

// 重寄冷卻秒數
const resendRemainingSeconds = computed(() => {
  if (!registration.value) return 0;

  const elapsed = Math.floor(
    (now.value - registration.value.sentAt) / 1000
  );

  return Math.max(0, RESEND_COOLDOWN_SECONDS - elapsed);
});

// 顯示 MM:SS
const formattedRemainingTime = computed(() => {
  const minutes = Math.floor(remainingSeconds.value / 60);
  const seconds = remainingSeconds.value % 60;

  return `${String(minutes).padStart(2, "0")}:${String(seconds).padStart(2, "0")}`;
});

// 是否過期（僅作為前端提示，仍以後端為準）
const isExpired = computed(() => remainingSeconds.value === 0);

// OTP 格式驗證
const isOtpValid = computed(() => /^\d{6}$/.test(otp.value));

// 是否可以送出
const canVerify = computed(() => {
  return (
    Boolean(registration.value) &&
    isOtpValid.value &&
    !isVerifying.value &&
    !isResending.value &&
    !isSuccess.value &&
    !requireNewRegistration.value &&
    !isExpired.value
  );
});

// 是否可以重寄
const canResend = computed(() => {
  return (
    Boolean(registration.value) &&
    resendRemainingSeconds.value === 0 &&
    !isVerifying.value &&
    !isResending.value &&
    !isSuccess.value &&
    !requireNewRegistration.value
  );
});

// 限制只能輸入 6 位數字
function normalizeOtp() {
  otp.value = otp.value.replace(/\D/g, "").slice(0, 6);
}

// 驗證 OTP
async function verifyOtp() {
  if (!canVerify.value) return;

  errorMessage.value = "";
  successMessage.value = "";
  isVerifying.value = true;

  try {
    const result = await verifyRegisterOtp(
      registration.value.accountEmail,
      otp.value
    );

    if (result?.success === false) {
      errorMessage.value =
        result.message || "驗證失敗，請重新輸入";
      return;
    }

    isSuccess.value = true;
    successMessage.value =
      result?.message || `${roleName.value}帳號註冊成功`;

    sessionStorage.removeItem(OTP_STORAGE_KEY);
  } catch (error) {
    console.error("註冊 OTP 驗證失敗：", error);

    const status = error.status;
    const response = error.data || error.response || {};

    errorMessage.value =
      response.message ||
      error.message ||
      "驗證失敗，請稍後再試";

    if (typeof response.remainingAttempts === "number") {
      remainingAttempts.value = response.remainingAttempts;
    }

    // Email 或統編已被使用
    if (
      status === 409 ||
      response.errorCode === "EMAIL_ALREADY_USED" ||
      response.errorCode === "TAX_ID_ALREADY_USED"
    ) {
      requireNewRegistration.value = true;
    }

    // 驗證碼失效或錯誤次數耗盡
    if (
      response.remainingAttempts === 0 ||
      response.errorCode === "OTP_EXPIRED" ||
      response.errorCode === "OTP_NOT_FOUND"
    ) {
      requireNewRegistration.value = true;
    }
  } finally {
    isVerifying.value = false;
  }
}

// 重新寄送 OTP
async function resendOtp() {
  if (!canResend.value) return;

  errorMessage.value = "";
  successMessage.value = "";
  isResending.value = true;

  try {
    const result = await resendRegisterOtp(
      registration.value.accountEmail
    );

    if (result?.success === false) {
      errorMessage.value =
        result.message || "驗證碼重新寄送失敗";
      return;
    }

    // 寄送成功後重設倒數
    const sentAt = Date.now();

    registration.value = {
      ...registration.value,
      sentAt,
    };

    sessionStorage.setItem(
      OTP_STORAGE_KEY,
      JSON.stringify(registration.value)
    );

    now.value = sentAt;
    otp.value = "";
    remainingAttempts.value = null;

    successMessage.value =
      result?.message || "新的驗證碼已寄送";
  } catch (error) {
    console.error("重新寄送 OTP 失敗：", error);

    const response = error.data || error.response || {};

    errorMessage.value =
      response.message ||
      error.message ||
      "重新寄送失敗，請稍後再試";

    if (
      response.errorCode === "OTP_EXPIRED" ||
      response.errorCode === "OTP_NOT_FOUND"
    ) {
      requireNewRegistration.value = true;
    }
  } finally {
    isResending.value = false;
  }
}

// 返回原本的註冊頁
function backToRegister() {
  sessionStorage.removeItem(OTP_STORAGE_KEY);
  router.push(registerPath.value);
}

// 前往登入頁
function goToLogin() {
  router.push({ name: "login" });
}

onMounted(() => {
  loadRegistration();

  timer = window.setInterval(() => {
    now.value = Date.now();
  }, 1000);
});

onUnmounted(() => {
  if (timer !== null) {
    window.clearInterval(timer);
  }
});
</script>

<template>
  <main
    class="min-h-[calc(100vh-100px)] bg-[#f7f4ed] flex items-center justify-center px-4 py-12"
  >
    <div
      class="w-full max-w-xl rounded-xl border border-[#ddd6c8] bg-white p-8 shadow-sm"
    >
      <!-- 沒有驗證資訊 -->
      <div v-if="!registration" class="text-center py-8">
        <EnvelopeIcon
          class="mx-auto mb-5 h-14 w-14 text-[#a14b2a]"
        />

        <h1 class="text-2xl font-semibold text-[#29291e]">
          找不到待驗證的註冊資料
        </h1>

        <p class="mt-4 text-sm leading-7 text-[#6b675f]">
          請先填寫註冊資料並寄送驗證信，
          再進入 Email 驗證頁面。
        </p>

        <button
          type="button"
          @click="router.push('/register')"
          class="mt-8 w-full rounded-md bg-[#b64018] py-3 text-sm font-medium text-white hover:bg-[#963513]"
        >
          返回註冊頁
        </button>
      </div>

      <!-- 驗證成功 -->
      <div v-else-if="isSuccess" class="text-center py-8">
        <CheckCircleIcon
          class="mx-auto mb-5 h-16 w-16 text-green-600"
        />

        <p class="mb-3 text-sm tracking-[0.2em] text-[#a14b2a]">
          Welcome to MarketPie
        </p>

        <h1 class="text-3xl font-semibold text-[#29291e]">
          註冊成功！
        </h1>

        <p class="mt-4 text-sm leading-7 text-[#6b675f]">
          {{ successMessage }}
          <br />
          您的 {{ roleName }}帳號已建立完成。
        </p>

        <button
          type="button"
          @click="goToLogin"
          class="mt-8 w-full rounded-md bg-[#b64018] py-3 text-sm font-medium text-white hover:bg-[#963513]"
        >
          前往登入
        </button>
      </div>

      <!-- OTP 驗證 -->
      <div v-else>
        <div class="text-center mb-8">
          <EnvelopeIcon
            class="mx-auto mb-5 h-12 w-12 text-[#a14b2a]"
          />

          <p class="mb-3 text-sm tracking-[0.25em] text-[#a14b2a]">
            Verify Your Email
          </p>

          <h1 class="text-3xl font-semibold text-[#29291e]">
            電子郵件驗證
          </h1>

          <p class="mt-3 text-sm text-[#6b675f]">
            完成驗證後，即可建立{{ roleName }}帳號
          </p>

          <!-- 註冊進度 -->
          <div
            class="mt-6 flex items-center justify-center gap-3 text-xs"
          >
            <span
              class="rounded-full bg-[#f7f4ed] px-3 py-1.5 text-[#6b675f]"
            >
              1. 填寫資料
            </span>

            <span class="text-[#cdae97]">→</span>

            <span
              class="rounded-full bg-[#b64018] px-3 py-1.5 text-white"
            >
              2. Email 驗證
            </span>
          </div>
        </div>

        <!-- 收件 Email -->
        <div
          class="mb-6 rounded-lg border border-[#e8dfd3] bg-[#faf8f3] px-4 py-4 text-center"
        >
          <p class="text-xs text-[#6b675f]">
            驗證碼已寄送至
          </p>

          <p class="mt-2 break-all text-sm font-semibold text-[#29291e]">
            {{ registration.accountEmail }}
          </p>
        </div>

        <!-- 必須重新註冊 -->
        <div v-if="requireNewRegistration" class="space-y-5">
          <p
            role="alert"
            class="rounded-md border border-red-200 bg-red-50 px-4 py-4 text-sm leading-6 text-red-700"
          >
            {{ errorMessage || "目前無法繼續驗證，請重新填寫註冊資料。" }}
          </p>

          <button
            type="button"
            @click="backToRegister"
            class="w-full rounded-md bg-[#b64018] py-3 text-sm font-medium text-white hover:bg-[#963513]"
          >
            返回{{ roleName }}註冊頁
          </button>
        </div>

        <!-- 正常驗證 -->
        <template v-else>
          <form @submit.prevent="verifyOtp" class="space-y-5">
            <div>
              <label
                for="register-otp"
                class="mb-2 block text-sm text-[#29291e]"
              >
                6 位數驗證碼
                <span class="text-red-500">*</span>
              </label>

              <input
                id="register-otp"
                v-model="otp"
                type="text"
                inputmode="numeric"
                autocomplete="one-time-code"
                maxlength="6"
                placeholder="請輸入 6 位數驗證碼"
                :disabled="isVerifying || isResending || isExpired"
                @input="normalizeOtp"
                class="w-full rounded-md border border-[#cdae97] bg-white px-4 py-3 text-center text-xl tracking-[0.35em] outline-none focus:border-[#a14b2a] focus:ring-2 focus:ring-[#a14b2a]/20 disabled:opacity-60"
              />

              <p class="mt-2 text-xs text-[#6b675f]">
                驗證碼有效期限為 5 分鐘，最多可輸入錯誤 5 次。
              </p>
            </div>

            <!-- 倒數 -->
            <div
              class="flex items-center justify-between rounded-md bg-[#f7f4ed] px-4 py-3 text-sm"
            >
              <span class="text-[#6b675f]">
                驗證碼剩餘時間
              </span>

              <span
                class="font-semibold tabular-nums"
                :class="
                  isExpired
                    ? 'text-red-600'
                    : 'text-[#a14b2a]'
                "
              >
                {{
                  isExpired
                    ? "已過期"
                    : formattedRemainingTime
                }}
              </span>
            </div>

            <p
              v-if="remainingAttempts !== null"
              class="text-center text-sm text-[#a14b2a]"
            >
              剩餘驗證機會：{{ remainingAttempts }} 次
            </p>

            <p
              v-if="errorMessage"
              role="alert"
              class="rounded-md border border-red-200 bg-red-50 px-4 py-3 text-center text-sm text-red-700"
            >
              {{ errorMessage }}
            </p>

            <p
              v-if="successMessage"
              role="status"
              class="rounded-md border border-green-200 bg-green-50 px-4 py-3 text-center text-sm text-green-700"
            >
              {{ successMessage }}
            </p>

            <button
              type="submit"
              :disabled="!canVerify"
              class="w-full rounded-md bg-[#b64018] py-3 text-sm font-medium text-white transition hover:bg-[#963513] disabled:cursor-not-allowed disabled:opacity-50"
            >
              {{
                isVerifying
                  ? "驗證中..."
                  : "驗證並建立帳號"
              }}
            </button>
          </form>

          <!-- 重寄驗證碼 -->
          <div class="mt-6 text-center">
            <p class="text-sm text-[#6b675f]">
              沒有收到驗證信嗎？
            </p>

            <button
              type="button"
              :disabled="!canResend"
              @click="resendOtp"
              class="mt-2 text-sm font-medium text-[#a14b2a] hover:underline disabled:cursor-not-allowed disabled:text-[#a89f94] disabled:no-underline"
            >
              {{
                isResending
                  ? "重新寄送中..."
                  : resendRemainingSeconds > 0
                    ? `請於 ${resendRemainingSeconds} 秒後重新寄送`
                    : "重新寄送驗證碼"
              }}
            </button>
          </div>

          <p
            v-if="isExpired"
            class="mt-5 text-center text-sm text-red-600"
          >
            驗證碼已超過 5 分鐘，請嘗試重新寄送。
            若後端已清除註冊資料，請返回註冊頁重新申請。
          </p>

          <div class="mt-8 border-t border-[#e8dfd3] pt-5">
            <button
              type="button"
              @click="backToRegister"
              class="w-full rounded-md border border-[#cdae97] px-4 py-3 text-sm text-[#6b675f] transition hover:bg-[#f7f4ed]"
            >
              返回{{ roleName }}註冊頁
            </button>
          </div>
        </template>
      </div>
    </div>
  </main>
</template>
