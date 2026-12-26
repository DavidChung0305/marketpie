<script setup>
import { nextTick, onMounted, onUnmounted, ref, toRaw } from "vue";
import {
  getMemberProfile,
  updateMemberProfile,
} from "@/services/accountService";
import { getImageUrl } from "@/services/http";
import { CameraIcon } from "@heroicons/vue/24/outline";
import BaseModal from "@/components/BaseModal.vue";

const profile = ref(null);
const loading = ref(true);
const errorMessage = ref("");
const memberNameError = ref("");
const nickNameError = ref("");
const phoneError = ref("");
// 是否進入編輯模式
const isEditing = ref(false);
// 是否正在儲存(可避免重複按儲存)
const saving = ref(false);
// 儲存修改前的資料(取消編輯用)
const originalProfile = ref(null);
// 使用者選擇的新頭像圖片
const logoFile = ref(null);
const allowType = ["image/jpeg", "image/png", "image/webp"];
// 頭像預覽網址
const logoPreview = ref("");
const logoError = ref("");
const logoProcessing = ref(false);
const showSuccessModal = ref(false);
const showErrorModal = ref(false);
const saveErrorMessage = ref("");
// 選擇頭像圖片
async function handleLogoChange(event) {
  const file = event.target.files?.[0];
  if (!file) return;
  logoProcessing.value = true;
  logoError.value = "";
  // 清除上一次選擇的圖片
  logoFile.value = null;
  if (logoPreview.value) {
    URL.revokeObjectURL(logoPreview.value);
    logoPreview.value = "";
  }
  // 驗證圖片格式
  if (!allowType.includes(file.type)) {
    logoError.value = "只接受 JPG、PNG、WEBP 格式的圖片";
    event.target.value = "";
    logoProcessing.value = false;
    return;
  }
  // 驗證圖片大小(5MB)
  if (file.size > 5 * 1024 * 1024) {
    logoError.value = "圖片大小不可超過 5MB";
    event.target.value = "";
    logoProcessing.value = false;
    return;
  }
  logoFile.value = file;
  logoPreview.value = URL.createObjectURL(file);
  await nextTick();
  logoProcessing.value = false;
}

onMounted(async () => {
  try {
    profile.value = await getMemberProfile();
    // 保留原始資料，取消修改時可以還原
    originalProfile.value = structuredClone(toRaw(profile.value));
  } catch (error) {
    errorMessage.value = error.message;
  } finally {
    loading.value = false;
  }
});

onUnmounted(() => {
  if (logoPreview.value) {
    URL.revokeObjectURL(logoPreview.value);
  }
});

function validateMemberName() {
  const name = profile.value?.name?.trim() ?? "";
  if (!name) {
    return "姓名不可為空";
  }
  if (name.length < 2 || name.length > 50) {
    return "姓名限制2~50個字元";
  }
  return "";
}

function validateNickName() {
  const name = profile.value?.nickName?.trim() ?? "";
  if (name.length > 50) {
    return "暱稱最多50個字元";
  }
  return "";
}

function validatePhone() {
  const mobile = profile.value?.phone?.trim() ?? "";
  if (!mobile) {
    return "手機不可為空";
  }
  const mobileRegex = /^09[0-9]{8}$/;
  if (!mobileRegex.test(mobile)) {
    return "請輸入正確的手機格式";
  }
  return "";
}

// 進入編輯模式
function startEdit() {
  memberNameError.value = "";
  nickNameError.value = "";
  phoneError.value = "";
  isEditing.value = true;
}

// 取消編輯
function cancelEdit() {
  memberNameError.value = "";
  nickNameError.value = "";
  phoneError.value = "";
  profile.value = structuredClone(toRaw(originalProfile.value));
  if (logoPreview.value) {
    URL.revokeObjectURL(logoPreview.value);
  }
  logoFile.value = null;
  logoPreview.value = "";
  logoError.value = "";
  isEditing.value = false;
}

// 儲存修改
async function saveProfile() {
  // 避免重複按下儲存
  if (saving.value || logoProcessing.value) return;
  await nextTick();
  // 驗證
  memberNameError.value = validateMemberName();
  nickNameError.value = validateNickName();
  phoneError.value = validatePhone();
  // 只要有欄位驗證失敗就不儲存
  if (
    memberNameError.value ||
    nickNameError.value ||
    phoneError.value ||
    logoError.value
  ) {
    return;
  }
  // 開始儲存
  saving.value = true;
  errorMessage.value = "";
  try {
    // 整理要送到後端的資料
    const formData = new FormData();
    formData.append("Name", profile.value.name);
    formData.append("NickName", profile.value.nickName ?? "");
    formData.append("Phone", profile.value.phone);
    formData.append("ProfileImage", profile.value.profileImage ?? "");
    // 有選擇新頭像才一起上傳
    if (logoFile.value) {
      formData.append("ProfileFile", logoFile.value);
    }
    await updateMemberProfile(formData);
    // 重新讀取資料庫最新資料
    profile.value = await getMemberProfile();
    originalProfile.value = structuredClone(toRaw(profile.value));
    // 通知Sidebar更新會員名稱與頭像
    window.dispatchEvent(new Event("member-profile-updated"));
    // 清除已經儲存的圖片預覽
    if (logoPreview.value) {
      URL.revokeObjectURL(logoPreview.value);
    }
    logoFile.value = null;
    logoPreview.value = "";
    logoError.value = "";
    isEditing.value = false;
    showSuccessModal.value = true;
  } catch (error) {
    saveErrorMessage.value = error.message || "儲存失敗，請稍後再試。";
    showErrorModal.value = true;
  } finally {
    saving.value = false;
  }
}
</script>
<template>
  <div class="w-full max-w-xl mx-auto px-4 sm:px-6 py-6 md:py-10">
    <!-- 頁面標題 -->
    <h1 class="text-2xl md:text-3xl font-bold text-gray-800 mb-8">
      會員個人資料
    </h1>
    <p v-if="loading" class="text-gray-500">資料載入中...</p>
    <!-- 錯誤訊息 -->
    <p v-else-if="errorMessage" class="text-red-500">
      {{ errorMessage }}
    </p>
    <div v-else-if="profile" class="space-y-6">
      <!-- 頭像 + 姓名 + 帳號 -->
      <div class="flex flex-col items-center gap-6">
        <!-- 頭像 -->
        <div class="shrink-0">
          <div class="relative w-40 h-40 md:w-44 md:h-44">
            <!-- 頭像圖片 -->
            <div
              class="w-full h-full rounded-full overflow-hidden border-2 border-gray-200 bg-gray-100 flex items-center justify-center"
            >
              <img
                v-if="logoPreview || profile.profileImage"
                :src="logoPreview || getImageUrl(profile.profileImage)"
                alt="會員頭像"
                class="w-full h-full object-cover"
              />
              <span v-else class="text-base text-gray-400"> 會員頭像 </span>
            </div>
            <!-- 右下角相機按鈕 -->
            <div v-if="isEditing" class="absolute bottom-0 right-0">
              <label
                class="flex items-center justify-center w-11 h-11 rounded-full cursor-pointer bg-[#A94F30] text-white border-4 border-white shadow-md hover:bg-[#8C3F29]"
                title="更換頭像"
              >
                <CameraIcon class="w-5 h-5" />
                <input
                  type="file"
                  accept=".jpg,.jpeg,.png,.webp"
                  class="hidden"
                  @change="handleLogoChange"
                />
              </label>
            </div>
          </div>
          <!-- 圖片驗證錯誤 -->
          <p v-if="logoError" class="mt-2 text-sm text-red-500 text-center">
            {{ logoError }}
          </p>
        </div>
        <!-- 姓名 + 帳號 -->
        <div class="w-full min-w-0 space-y-5">
          <!-- 姓名 -->
          <div>
            <label class="block mb-2 text-base font-medium text-gray-700">
              姓名
            </label>
            <input
              v-model="profile.name"
              :disabled="!isEditing"
              @blur="isEditing && (memberNameError = validateMemberName())"
              class="w-full border border-gray-300 rounded-lg px-4 py-3 text-base text-gray-800 disabled:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-orange-200"
            />
            <div class="h-2 mt-1">
              <p v-if="memberNameError" class="mt-1 text-sm text-red-500">
                {{ memberNameError }}
              </p>
            </div>
          </div>
          <!-- 帳號：不可修改 -->
          <div>
            <label class="block mb-2 text-base font-medium text-gray-700">
              帳號
            </label>
            <input
              :value="profile.accountEmail"
              disabled
              class="w-full border border-gray-200 rounded-lg px-4 py-3 text-base text-gray-600 bg-gray-100"
            />
          </div>
        </div>
      </div>
      <!-- 暱稱 -->
      <div>
        <label class="block mb-2 text-base font-medium text-gray-700">
          暱稱
        </label>
        <input
          v-model="profile.nickName"
          :disabled="!isEditing"
          @blur="isEditing && (nickNameError = validateNickName())"
          class="w-full border border-gray-300 rounded-lg px-4 py-3 text-base text-gray-800 disabled:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-orange-200"
        />
        <div class="h-2 mt-1">
          <p v-if="nickNameError" class="text-red-500 text-sm">
            {{ nickNameError }}
          </p>
        </div>
      </div>
      <!-- 手機 -->
      <div>
        <label class="block mb-2 text-base font-medium text-gray-700">
          手機
        </label>
        <input
          v-model="profile.phone"
          :disabled="!isEditing"
          @blur="isEditing && (phoneError = validatePhone())"
          type="tel"
          class="w-full border border-gray-300 rounded-lg px-4 py-3 text-base text-gray-800 disabled:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-orange-200"
        />
        <div class="h-2 mt-1">
          <p v-if="phoneError" class="text-red-500 text-sm">
            {{ phoneError }}
          </p>
        </div>
      </div>
      <!-- 操作按鈕 -->
      <div class="flex flex-wrap gap-3 pt-4">
        <!-- 編輯 -->
        <button
          v-if="!isEditing"
          @click="startEdit"
          class="w-full sm:w-auto px-7 py-3 bg-[#A94F30] hover:bg-[#8F4026] text-white font-medium rounded-lg transition-colors"
        >
          編輯資料
        </button>
        <!-- 儲存 + 取消 -->
        <template v-else>
          <button
            @click="saveProfile"
            :disabled="saving || logoProcessing"
            class="flex-1 sm:flex-none px-7 py-3 bg-[#A94F30] hover:bg-[#8F4026] text-white font-medium rounded-lg transition-colors disabled:opacity-50"
          >
            {{
              saving
                ? "儲存中..."
                : logoProcessing
                  ? "圖片處理中..."
                  : "儲存變更"
            }}
          </button>
          <button
            @click="cancelEdit"
            :disabled="saving || logoProcessing"
            class="flex-1 sm:flex-none px-7 py-3 border border-gray-300 bg-white hover:bg-gray-50 text-gray-700 font-medium rounded-lg transition-colors disabled:opacity-50"
          >
            取消變更
          </button>
        </template>
      </div>
    </div>
  </div>
  <!-- 修改成功視窗 -->
  <BaseModal :show="showSuccessModal" @close="showSuccessModal = false">
    <h2 class="text-xl font-semibold text-[#3f3b34]">修改成功</h2>
    <p class="mt-4 text-sm text-[#756f62]">您的個人資料已成功更新。</p>
    <div class="mt-8 flex justify-end">
      <button
        type="button"
        @click="showSuccessModal = false"
        class="px-6 py-3 rounded-lg bg-[#A94F30] text-white hover:bg-[#8F4026]"
      >
        確定
      </button>
    </div>
  </BaseModal>
  <!-- 修改失敗視窗 -->
  <BaseModal :show="showErrorModal" @close="showErrorModal = false">
    <h2 class="text-xl font-semibold text-[#3f3b34]">修改失敗</h2>
    <p class="mt-4 text-sm text-[#756f62]">
      {{ saveErrorMessage }}
    </p>
    <div class="mt-8 flex justify-end">
      <button
        type="button"
        @click="showErrorModal = false"
        class="px-6 py-3 rounded-lg bg-[#A94F30] text-white hover:bg-[#8F4026]"
      >
        確定
      </button>
    </div>
  </BaseModal>
</template>
<style scoped></style>
