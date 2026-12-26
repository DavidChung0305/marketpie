
<script setup>
import { ref, computed } from "vue";
import { useRouter } from "vue-router";
import { organizerRegister } from "@/services/accountService";
import { EyeIcon, EyeSlashIcon } from "@heroicons/vue/24/outline";

const router = useRouter();

// 表單資料
const accountEmail = ref("");
const password = ref("");
const confirmPassword = ref("");
const organizerName = ref("");
const contactName = ref("");
const contactPhone = ref("");
const taxId = ref("");

// 畫面狀態
const showPassword = ref(false);
const showConfirmPassword = ref(false);
const isSubmitted = ref(false);
const isLoading = ref(false);
const errorMessage = ref("");

// Email 驗證
const checkEmail = computed(() => {
  const email = accountEmail.value.trim();

  if (!email) {
    return isSubmitted.value ? "必填欄位不可為空" : "";
  }

  if (email.length > 100) {
    return "Email 不可超過 100 個字元";
  }

  const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

  if (!emailRegex.test(email)) {
    return "Email 格式不正確";
  }

  return "";
});

// 密碼格式驗證
const checkPasswordFormat = computed(() => {
  const value = password.value;

  if (!value) {
    return isSubmitted.value ? "必填欄位不可為空" : "";
  }

  if (value.length < 8 || value.length > 20) {
    return "密碼長度限制 8～20 個字元";
  }

  if (!/^(?=.*[A-Za-z])(?=.*[0-9]).+$/.test(value)) {
    return "密碼需包含英文字母與數字";
  }

  return "";
});

// 確認密碼驗證
const checkPassword = computed(() => {
  if (!confirmPassword.value) {
    return isSubmitted.value ? "必填欄位不可為空" : "";
  }

  if (password.value !== confirmPassword.value) {
    return "兩次輸入的密碼不一致";
  }

  return "";
});

// 主辦方／公司名稱驗證
const checkOrganizerName = computed(() => {
  const value = organizerName.value.trim();

  if (!value) {
    return isSubmitted.value ? "必填欄位不可為空" : "";
  }

  if (value.length < 2 || value.length > 50) {
    return "名稱需為 2～50 個字元";
  }

  return "";
});

// 聯絡人姓名驗證
const checkContactName = computed(() => {
  const value = contactName.value.trim();

  if (!value) {
    return isSubmitted.value ? "必填欄位不可為空" : "";
  }

  if (value.length < 2 || value.length > 50) {
    return "聯絡人姓名需為 2～50 個字元";
  }

  return "";
});

// 聯絡電話驗證
const checkContactPhone = computed(() => {
  const value = contactPhone.value.trim();

  if (!value) {
    return isSubmitted.value ? "必填欄位不可為空" : "";
  }

  const phoneRegex = /^(09[0-9]{8}|0[2-8]-?[0-9]{7,8})$/;

  if (!phoneRegex.test(value)) {
    return "聯絡電話格式不正確";
  }

  return "";
});

// 統一編號驗證
const checkTaxId = computed(() => {
  const value = taxId.value.trim();

  if (!value) {
    return isSubmitted.value ? "必填欄位不可為空" : "";
  }

  if (!/^[0-9]{8}$/.test(value)) {
    return "統一編號需為 8 位數字";
  }

  return "";
});

// 是否有欄位驗證錯誤
const hasValidationError = computed(() => {
  return Boolean(
    checkEmail.value ||
    checkPasswordFormat.value ||
    checkPassword.value ||
    checkOrganizerName.value ||
    checkContactName.value ||
    checkContactPhone.value ||
    checkTaxId.value
  );
});

// 寄送註冊 Email OTP
async function register() {
  if (isLoading.value) return;

  isSubmitted.value = true;
  errorMessage.value = "";

  if (hasValidationError.value) {
    return;
  }

  isLoading.value = true;

  try {
    const email = accountEmail.value.trim().toLowerCase();

    // 後端暫存主辦方註冊資料並寄送 OTP
    const result = await organizerRegister({
      accountEmail: email,
      password: password.value,
      confirmPassword: confirmPassword.value,
      organizerName: organizerName.value.trim(),
      contactName: contactName.value.trim(),
      contactPhone: contactPhone.value.trim(),
      taxId: taxId.value.trim(),
    });

    if (result?.success === false) {
      errorMessage.value =
        result.message || "驗證信寄送失敗";
      return;
    }

    // 清除前一次驗證資訊
    sessionStorage.removeItem("registerOtp");

    // 暫存驗證頁所需資訊，不儲存密碼
    sessionStorage.setItem(
      "registerOtp",
      JSON.stringify({
        accountEmail: email,
        roleType: "Organizer",
        returnPath: "/register/organizer",
        sentAt: Date.now(),
      })
    );

    // 寄送成功後進入共用 OTP 驗證頁
    await router.push({
      name: "register-verify-email",
    });
  } catch (error) {
    console.error("主辦方註冊驗證信寄送失敗：", error);

    errorMessage.value =
      error.message || "驗證信暫時無法寄送，請稍後再試";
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
      class="w-full max-w-xl bg-white rounded-xl shadow-sm border border-[#ddd6c8] p-8"
    >
      <!-- 標題 -->
      <div class="text-center mb-8">
        <p class="text-sm tracking-[0.25em] text-[#a14b2a] mb-3">
          Join MarketPie
        </p>

        <h1 class="text-3xl font-semibold text-[#29291e]">
          主辦方註冊
        </h1>

        <p class="mt-3 text-sm text-[#6b675f]">
          建立帳號，開始建立市集活動
        </p>

        <!-- 註冊流程 -->
        <div class="mt-6 flex items-center justify-center gap-3 text-xs">
          <span
            class="rounded-full bg-[#b64018] px-3 py-1.5 text-white"
          >
            1. 填寫資料
          </span>

          <span class="text-[#cdae97]">→</span>

          <span
            class="rounded-full bg-[#f7f4ed] px-3 py-1.5 text-[#6b675f]"
          >
            2. Email 驗證
          </span>
        </div>
      </div>

      <!-- 註冊表單 -->
      <form
        @submit.prevent="register"
        class="space-y-5"
        novalidate
      >
        <!-- Email -->
        <div>
          <label
            for="organizer-email"
            class="block text-sm text-[#29291e] mb-2"
          >
            帳號（Email）
            <span class="text-red-500">*</span>
          </label>

          <input
            id="organizer-email"
            v-model.trim="accountEmail"
            type="email"
            autocomplete="email"
            maxlength="101"
            placeholder="請輸入 Email"
            :disabled="isLoading"
            class="w-full rounded-md border border-[#cdae97] bg-white px-4 py-3 text-sm outline-none focus:ring-2 focus:ring-[#a14b2a]/20 focus:border-[#a14b2a] disabled:opacity-60"
          />

          <p class="min-h-5 mt-1 text-sm text-red-500">
            {{ checkEmail }}
          </p>
        </div>

        <!-- 密碼 -->
        <div>
          <label
            for="organizer-password"
            class="block text-sm text-[#29291e] mb-2"
          >
            密碼
            <span class="text-red-500">*</span>
          </label>

          <div class="relative">
            <input
              id="organizer-password"
              v-model="password"
              :type="showPassword ? 'text' : 'password'"
              autocomplete="new-password"
              placeholder="請輸入 8～20 碼英數密碼"
              :disabled="isLoading"
              class="w-full rounded-md border border-[#cdae97] bg-white px-4 py-3 pr-12 text-sm outline-none focus:ring-2 focus:ring-[#a14b2a]/20 focus:border-[#a14b2a] disabled:opacity-60"
            />

            <button
              type="button"
              :disabled="isLoading"
              :aria-label="showPassword ? '隱藏密碼' : '顯示密碼'"
              @click="showPassword = !showPassword"
              class="absolute right-4 top-1/2 -translate-y-1/2 text-[#a58c7a] hover:text-[#a14b2a]"
            >
              <EyeSlashIcon
                v-if="showPassword"
                class="w-5 h-5"
              />
              <EyeIcon v-else class="w-5 h-5" />
            </button>
          </div>

          <p class="min-h-5 mt-1 text-sm text-red-500">
            {{ checkPasswordFormat }}
          </p>
        </div>

        <!-- 確認密碼 -->
        <div>
          <label
            for="organizer-confirm-password"
            class="block text-sm text-[#29291e] mb-2"
          >
            確認密碼
            <span class="text-red-500">*</span>
          </label>

          <div class="relative">
            <input
              id="organizer-confirm-password"
              v-model="confirmPassword"
              :type="showConfirmPassword ? 'text' : 'password'"
              autocomplete="new-password"
              placeholder="請再次輸入密碼"
              :disabled="isLoading"
              class="w-full rounded-md border border-[#cdae97] bg-white px-4 py-3 pr-12 text-sm outline-none focus:ring-2 focus:ring-[#a14b2a]/20 focus:border-[#a14b2a] disabled:opacity-60"
            />

            <button
              type="button"
              :disabled="isLoading"
              :aria-label="
                showConfirmPassword
                  ? '隱藏確認密碼'
                  : '顯示確認密碼'
              "
              @click="showConfirmPassword = !showConfirmPassword"
              class="absolute right-4 top-1/2 -translate-y-1/2 text-[#a58c7a] hover:text-[#a14b2a]"
            >
              <EyeSlashIcon
                v-if="showConfirmPassword"
                class="w-5 h-5"
              />
              <EyeIcon v-else class="w-5 h-5" />
            </button>
          </div>

          <p class="min-h-5 mt-1 text-sm text-red-500">
            {{ checkPassword }}
          </p>
        </div>

        <!-- 主辦方／公司名稱 -->
        <div>
          <label
            for="organizer-name"
            class="block text-sm text-[#29291e] mb-2"
          >
            主辦方／公司名稱
            <span class="text-red-500">*</span>
          </label>

          <input
            id="organizer-name"
            v-model.trim="organizerName"
            type="text"
            placeholder="請輸入主辦方／公司名稱"
            :disabled="isLoading"
            class="w-full rounded-md border border-[#cdae97] bg-white px-4 py-3 text-sm outline-none focus:ring-2 focus:ring-[#a14b2a]/20 focus:border-[#a14b2a] disabled:opacity-60"
          />

          <p class="min-h-5 mt-1 text-sm text-red-500">
            {{ checkOrganizerName }}
          </p>
        </div>

        <!-- 聯絡人 -->
        <div>
          <label
            for="organizer-contact-name"
            class="block text-sm text-[#29291e] mb-2"
          >
            聯絡人
            <span class="text-red-500">*</span>
          </label>

          <input
            id="organizer-contact-name"
            v-model.trim="contactName"
            type="text"
            autocomplete="name"
            placeholder="請輸入聯絡人姓名"
            :disabled="isLoading"
            class="w-full rounded-md border border-[#cdae97] bg-white px-4 py-3 text-sm outline-none focus:ring-2 focus:ring-[#a14b2a]/20 focus:border-[#a14b2a] disabled:opacity-60"
          />

          <p class="min-h-5 mt-1 text-sm text-red-500">
            {{ checkContactName }}
          </p>
        </div>

        <!-- 聯絡電話 -->
        <div>
          <label
            for="organizer-contact-phone"
            class="block text-sm text-[#29291e] mb-2"
          >
            聯絡電話
            <span class="text-red-500">*</span>
          </label>

          <input
            id="organizer-contact-phone"
            v-model.trim="contactPhone"
            type="tel"
            autocomplete="tel"
            placeholder="範例：0912345678"
            :disabled="isLoading"
            class="w-full rounded-md border border-[#cdae97] bg-white px-4 py-3 text-sm outline-none focus:ring-2 focus:ring-[#a14b2a]/20 focus:border-[#a14b2a] disabled:opacity-60"
          />

          <p class="min-h-5 mt-1 text-sm text-red-500">
            {{ checkContactPhone }}
          </p>
        </div>

        <!-- 統一編號 -->
        <div>
          <label
            for="organizer-tax-id"
            class="block text-sm text-[#29291e] mb-2"
          >
            統一編號
            <span class="text-red-500">*</span>
          </label>

          <input
            id="organizer-tax-id"
            v-model.trim="taxId"
            type="text"
            inputmode="numeric"
            maxlength="8"
            placeholder="請輸入 8 位數統一編號"
            :disabled="isLoading"
            class="w-full rounded-md border border-[#cdae97] bg-white px-4 py-3 text-sm outline-none focus:ring-2 focus:ring-[#a14b2a]/20 focus:border-[#a14b2a] disabled:opacity-60"
          />

          <p class="min-h-5 mt-1 text-sm text-red-500">
            {{ checkTaxId }}
          </p>
        </div>

        <!-- API 錯誤訊息 -->
        <p
          v-if="errorMessage"
          role="alert"
          class="rounded-md border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700 text-center"
        >
          {{ errorMessage }}
        </p>

        <!-- Email 驗證提示 -->
        <p class="text-xs text-[#6b675f] text-center leading-6">
          點擊下方按鈕後，我們會寄送 6 位數驗證碼至您的 Email。
          <br />
          驗證成功後，才會正式建立主辦方帳號。
        </p>

        <!-- 寄送驗證碼 -->
        <button
          type="submit"
          :disabled="isLoading"
          class="w-full rounded-md bg-[#b64018] py-3 text-sm font-medium text-white transition hover:bg-[#963513] disabled:opacity-50 disabled:cursor-not-allowed"
        >
          {{
            isLoading
              ? "驗證信寄送中..."
              : "寄送 Email 驗證碼"
          }}
        </button>
      </form>

      <!-- 其他導覽 -->
      <div class="mt-6 grid grid-cols-3 gap-3">
        <RouterLink
          to="/register"
          class="flex items-center justify-center rounded-md border border-[#cdae97] px-3 py-2.5 text-center text-sm text-[#6b675f] transition hover:bg-[#f7f4ed]"
        >
          選擇其他身分
        </RouterLink>

        <RouterLink
          to="/"
          class="flex items-center justify-center rounded-md border border-[#cdae97] px-3 py-2.5 text-center text-sm text-[#6b675f] transition hover:bg-[#f7f4ed]"
        >
          取消註冊
        </RouterLink>

        <RouterLink
          to="/login"
          class="flex items-center justify-center rounded-md border border-[#cdae97] px-3 py-2.5 text-center text-sm text-[#6b675f] transition hover:bg-[#f7f4ed]"
        >
          回到登入頁面
        </RouterLink>
      </div>
    </div>
  </main>
</template>
