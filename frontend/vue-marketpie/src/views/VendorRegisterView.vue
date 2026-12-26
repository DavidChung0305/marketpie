
<script setup>
import { ref, computed, onMounted, onUnmounted } from "vue";
import { useRouter } from "vue-router";
import {
  vendorRegister,
  getCategories,
} from "@/services/accountService";
import {
  ChevronDownIcon,
  EyeIcon,
  EyeSlashIcon,
} from "@heroicons/vue/24/outline";

const router = useRouter();

// 攤商類型
const categories = ref([]);
const categoryId = ref(null);
const isCategoryOpen = ref(false);
const categoryDropdown = ref(null);
const isCategoriesLoading = ref(false);
const categoryLoadError = ref("");

// 表單資料
const accountEmail = ref("");
const password = ref("");
const confirmPassword = ref("");
const vendorName = ref("");
const contactName = ref("");
const contactPhone = ref("");

// 統編／身分證
const taxIdType = ref("taxId");
const taxId = ref("");
const showTaxId = ref(false);

// 畫面狀態
const showPassword = ref(false);
const showConfirmPassword = ref(false);
const isSubmitted = ref(false);
const isLoading = ref(false);
const errorMessage = ref("");

// 關閉攤商類型下拉選單
function closeCategoryOnClickOutside(event) {
  if (
    isCategoryOpen.value &&
    categoryDropdown.value &&
    !categoryDropdown.value.contains(event.target)
  ) {
    isCategoryOpen.value = false;
  }
}

function closeCategoryOnScroll() {
  isCategoryOpen.value = false;
}

// 取得攤商類型
async function loadCategories() {
  isCategoriesLoading.value = true;
  categoryLoadError.value = "";

  try {
    const result = await getCategories();

    categories.value = Array.isArray(result)
      ? result
      : Array.isArray(result?.data)
        ? result.data
        : [];

    if (categories.value.length === 0) {
      categoryLoadError.value = "目前沒有可選擇的攤商類型";
    }
  } catch (error) {
    console.error("攤商類型讀取失敗：", error);
    categoryLoadError.value =
      "攤商類型讀取失敗，請重新整理頁面";
  } finally {
    isCategoriesLoading.value = false;
  }
}

onMounted(() => {
  loadCategories();

  window.addEventListener("scroll", closeCategoryOnScroll);
  document.addEventListener("click", closeCategoryOnClickOutside);
});

onUnmounted(() => {
  window.removeEventListener("scroll", closeCategoryOnScroll);
  document.removeEventListener("click", closeCategoryOnClickOutside);
});

// 選擇的攤商類型名稱
const selectedCategoryName = computed(() => {
  const selected = categories.value.find(
    (category) =>
      String(category.categoryId) === String(categoryId.value)
  );

  return selected?.categoryName || "選擇攤商類型";
});

// 攤商類型驗證
const checkCategoryId = computed(() => {
  if (categoryId.value === null || categoryId.value === "") {
    return isSubmitted.value ? "請選擇攤商類型" : "";
  }

  return "";
});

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

// 攤商／公司名稱驗證
const checkVendorName = computed(() => {
  const value = vendorName.value.trim();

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

// 統編／身分證驗證
const checkTaxId = computed(() => {
  const value = taxId.value.trim();

  if (!value) {
    return isSubmitted.value ? "必填欄位不可為空" : "";
  }

  if (taxIdType.value === "taxId") {
    if (!/^[0-9]{8}$/.test(value)) {
      return "統一編號需為 8 位數字";
    }
  } else if (taxIdType.value === "id") {
    if (!/^[A-Za-z][1289][0-9]{8}$/.test(value)) {
      return "負責人身分證格式錯誤";
    }
  }

  return "";
});

// 切換統編／身分證
function changeTaxIdType() {
  taxId.value = "";
  showTaxId.value = false;
}

// 是否有欄位驗證錯誤
const hasValidationError = computed(() => {
  return Boolean(
    checkEmail.value ||
    checkPasswordFormat.value ||
    checkPassword.value ||
    checkVendorName.value ||
    checkCategoryId.value ||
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

    // 統一編號維持原值，身分證轉為大寫
    const identityNumber =
      taxIdType.value === "id"
        ? taxId.value.trim().toUpperCase()
        : taxId.value.trim();

    // 後端暫存攤商資料並寄送 Email OTP
    const result = await vendorRegister({
      accountEmail: email,
      password: password.value,
      confirmPassword: confirmPassword.value,
      vendorName: vendorName.value.trim(),
      categoryId: categoryId.value,
      contactName: contactName.value.trim(),
      contactPhone: contactPhone.value.trim(),
      taxId: identityNumber,
    });

    if (result?.success === false) {
      errorMessage.value =
        result.message || "驗證信寄送失敗";
      return;
    }

    // 清除前一次的 OTP 資訊
    sessionStorage.removeItem("registerOtp");

    // 僅暫存 OTP 驗證頁需要的資訊
    // 不儲存密碼、統編或身分證
    sessionStorage.setItem(
      "registerOtp",
      JSON.stringify({
        accountEmail: email,
        roleType: "Vendor",
        returnPath: "/register/vendor",
        sentAt: Date.now(),
      })
    );

    // 寄送成功後前往共用驗證頁
    await router.push({
      name: "register-verify-email",
    });
  } catch (error) {
    console.error("攤商註冊驗證信寄送失敗：", error);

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
          攤商註冊
        </h1>

        <p class="mt-3 text-sm text-[#6b675f]">
          建立帳號，參加心儀的市集活動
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
            for="vendor-email"
            class="block text-sm text-[#29291e] mb-2"
          >
            帳號（Email）
            <span class="text-red-500">*</span>
          </label>

          <input
            id="vendor-email"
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
            for="vendor-password"
            class="block text-sm text-[#29291e] mb-2"
          >
            密碼
            <span class="text-red-500">*</span>
          </label>

          <div class="relative">
            <input
              id="vendor-password"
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
            for="vendor-confirm-password"
            class="block text-sm text-[#29291e] mb-2"
          >
            確認密碼
            <span class="text-red-500">*</span>
          </label>

          <div class="relative">
            <input
              id="vendor-confirm-password"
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

        <!-- 攤商／公司名稱 -->
        <div>
          <label
            for="vendor-name"
            class="block text-sm text-[#29291e] mb-2"
          >
            攤商／公司名稱
            <span class="text-red-500">*</span>
          </label>

          <input
            id="vendor-name"
            v-model.trim="vendorName"
            type="text"
            placeholder="請輸入攤商／公司名稱"
            :disabled="isLoading"
            class="w-full rounded-md border border-[#cdae97] bg-white px-4 py-3 text-sm outline-none focus:ring-2 focus:ring-[#a14b2a]/20 focus:border-[#a14b2a] disabled:opacity-60"
          />

          <p class="min-h-5 mt-1 text-sm text-red-500">
            {{ checkVendorName }}
          </p>
        </div>

        <!-- 攤商類型 -->
        <div>
          <label class="block text-sm text-[#29291e] mb-2">
            攤商類型
            <span class="text-red-500">*</span>
          </label>

          <div ref="categoryDropdown" class="relative">
            <button
              type="button"
              :disabled="isLoading || isCategoriesLoading || categories.length === 0"
              :aria-expanded="isCategoryOpen"
              @click="isCategoryOpen = !isCategoryOpen"
              class="w-full rounded-md border border-[#cdae97] bg-white px-4 py-3 pr-12 text-left text-sm outline-none focus:ring-2 focus:ring-[#a14b2a]/20 disabled:opacity-60"
            >
              {{
                isCategoriesLoading
                  ? "攤商類型載入中..."
                  : selectedCategoryName
              }}
            </button>

            <ChevronDownIcon
              class="pointer-events-none absolute right-4 top-1/2 h-5 w-5 -translate-y-1/2 text-[#cdae97]"
            />

            <div
              v-if="isCategoryOpen"
              class="absolute left-0 top-full z-50 mt-1 w-full max-h-60 overflow-y-auto rounded-md border border-[#cdae97] bg-white shadow-lg"
            >
              <button
                v-for="category in categories"
                :key="category.categoryId"
                type="button"
                @click="
                  categoryId = category.categoryId;
                  isCategoryOpen = false;
                "
                class="block w-full px-4 py-3 text-left text-sm hover:bg-[#f7f4ed]"
              >
                {{ category.categoryName }}
              </button>
            </div>
          </div>

          <p
            v-if="categoryLoadError"
            class="mt-1 text-sm text-red-500"
          >
            {{ categoryLoadError }}
          </p>

          <p class="min-h-5 mt-1 text-sm text-red-500">
            {{ checkCategoryId }}
          </p>
        </div>

        <!-- 聯絡人 -->
        <div>
          <label
            for="vendor-contact-name"
            class="block text-sm text-[#29291e] mb-2"
          >
            聯絡人
            <span class="text-red-500">*</span>
          </label>

          <input
            id="vendor-contact-name"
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
            for="vendor-contact-phone"
            class="block text-sm text-[#29291e] mb-2"
          >
            聯絡電話
            <span class="text-red-500">*</span>
          </label>

          <input
            id="vendor-contact-phone"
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

        <!-- 統一編號／負責人身分證 -->
        <div>
          <label class="block text-sm text-[#29291e] mb-2">
            統一編號／負責人身分證
            <span class="text-red-500">*</span>
          </label>

          <div class="flex gap-6 mt-2 mb-3">
            <label class="flex items-center gap-2 cursor-pointer">
              <input
                v-model="taxIdType"
                type="radio"
                value="taxId"
                :disabled="isLoading"
                @change="changeTaxIdType"
                class="accent-[#b64018]"
              />
              <span class="text-sm text-[#29291e]">
                統一編號
              </span>
            </label>

            <label class="flex items-center gap-2 cursor-pointer">
              <input
                v-model="taxIdType"
                type="radio"
                value="id"
                :disabled="isLoading"
                @change="changeTaxIdType"
                class="accent-[#b64018]"
              />
              <span class="text-sm text-[#29291e]">
                負責人身分證
              </span>
            </label>
          </div>

          <div class="relative">
            <input
              v-model.trim="taxId"
              :type="
                taxIdType === 'id' && !showTaxId
                  ? 'password'
                  : 'text'
              "
              :maxlength="taxIdType === 'taxId' ? 8 : 10"
              :placeholder="
                taxIdType === 'taxId'
                  ? '請輸入 8 位數統一編號'
                  : '請輸入負責人身分證'
              "
              :disabled="isLoading"
              class="w-full rounded-md border border-[#cdae97] bg-white px-4 py-3 pr-12 text-sm outline-none focus:ring-2 focus:ring-[#a14b2a]/20 focus:border-[#a14b2a] disabled:opacity-60"
            />

            <button
              v-if="taxIdType === 'id'"
              type="button"
              :disabled="isLoading"
              :aria-label="showTaxId ? '隱藏身分證' : '顯示身分證'"
              @click="showTaxId = !showTaxId"
              class="absolute right-4 top-1/2 -translate-y-1/2 text-[#a58c7a] hover:text-[#a14b2a]"
            >
              <EyeSlashIcon
                v-if="showTaxId"
                class="w-5 h-5"
              />
              <EyeIcon v-else class="w-5 h-5" />
            </button>
          </div>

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
          驗證成功後，才會正式建立攤商帳號。
        </p>

        <!-- 寄送驗證碼 -->
        <button
          type="submit"
          :disabled="isLoading || isCategoriesLoading"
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
