<script setup>
import { watch, computed, reactive, ref } from "vue";
import { useRouter, onBeforeRouteLeave } from "vue-router";
import {
  createMarketDraft,
  updateMarketDraft,
  submitMarket,
} from "@/services/organizerMarketService";
import { uploadOrganizerImage } from "@/services/uploadService";
import BaseModal from "@/components/BaseModal.vue";
import { getCategories } from "@/services/categoryService";
import { groupCategories } from "@/data/categoryGroups";

const router = useRouter();

const isSavingDraft = ref(false);
const draftSaveError = ref("");
const allowNavigation = ref(false);
const isSubmitting = ref(false);
const submitError = ref("");
const createdMarketId = ref(null);

// ====================
// 儲存 / 送審錯誤 Modal
// ====================

const showErrorModal = ref(false);
const errorModalTitle = ref("");
const errorModalMessage = ref("");

function showError(title, message) {
  errorModalTitle.value = title;
  errorModalMessage.value = message;
  showErrorModal.value = true;
}

function closeErrorModal() {
  showErrorModal.value = false;
}

const form = reactive({
  marketName: "",
  posterUrl: "",
  description: "",
  contactEmail: "",
  categoryIds: [],

  startDate: "",
  endDate: "",
  city: "",
  district: "",
  address: "",

  applicationStartDate: "",
  applicationEndDate: "",
  boothFee: null,
  boothLimit: null,
  boothWidth: null,
  boothDepth: null,
  recruitmentRequirements: "",

  boothLayoutUrl: "",
});

// ====================
// 表單 Tab
// ====================

const activeTab = ref("basic");

const tabs = [
  {
    key: "basic",
    label: "基本資料",
    icon: "fa-regular fa-file-lines",
  },
  {
    key: "recruitment",
    label: "招商設定",
    icon: "fa-solid fa-store",
  },
  {
    key: "booth",
    label: "攤位配置",
    icon: "fa-solid fa-table-cells-large",
  },
];

// ====================
// 招募類別
// ====================

const categories = ref([]);
const categoriesLoading = ref(false);
const categoriesError = ref("");

const categoryGroups = computed(() => groupCategories(categories.value));


async function loadCategories() {
  categoriesLoading.value = true;
  categoriesError.value = "";

  try {
    categories.value = await getCategories();
  } catch {
    categoriesError.value = "招募類別載入失敗，請稍後再試。";
  } finally {
    categoriesLoading.value = false;
  }
}

loadCategories();

// ====================
// 每日活動時間
// ====================
const schedules = ref([]);
function createDateRange(startDate, endDate) {
  if (!startDate || !endDate || startDate > endDate) {
    return [];
  }

  const dates = [];

  const current = new Date(`${startDate}T00:00:00`);
  const end = new Date(`${endDate}T00:00:00`);

  while (current <= end) {
    const year = current.getFullYear();
    const month = String(current.getMonth() + 1).padStart(2, "0");
    const day = String(current.getDate()).padStart(2, "0");

    dates.push(`${year}-${month}-${day}`);

    current.setDate(current.getDate() + 1);
  }

  return dates;
}

function syncSchedules() {
  const oldSchedules = new Map(
    schedules.value.map((item) => [item.scheduleDate, item]),
  );

  schedules.value = createDateRange(form.startDate, form.endDate).map(
    (date) => {
      const old = oldSchedules.get(date);

      return {
        scheduleDate: date,
        startTime: old?.startTime ?? "",
        endTime: old?.endTime ?? "",
        startTimeTouched: old?.startTimeTouched ?? false,
        endTimeTouched: old?.endTimeTouched ?? false,
      };
    },
  );
}

watch(
  () => [form.startDate, form.endDate],
  () => {
    syncSchedules();
  },
);

// ====================
// 圖片
// ====================

const posterPreviewUrl = ref("/test-images/market-poster-placeholder.png");

const posterFile = ref(null);
const posterError = ref("");

const boothLayoutPreviewUrl = ref("");
const boothLayoutFile = ref(null);
const boothLayoutError = ref("");

function handlePosterChange(event) {
  const file = event.target.files[0];

  if (!file) return;

  posterError.value = "";

  const allowedTypes = ["image/jpeg", "image/png", "image/webp"];

  if (!allowedTypes.includes(file.type)) {
    posterError.value = "海報僅支援 JPG、JPEG、PNG、WebP 格式";

    event.target.value = "";
    return;
  }

  const maxSize = 5 * 1024 * 1024;

  if (file.size > maxSize) {
    posterError.value = "海報檔案大小不可超過 5MB";

    event.target.value = "";
    return;
  }

  // 圖片驗證成功後
  posterFile.value = file;

  // 清除舊的圖片網址，讓儲存時重新上傳新圖片
  form.posterUrl = "";

  // 更新畫面預覽
  posterPreviewUrl.value = URL.createObjectURL(file);
}

function handleBoothLayoutChange(event) {
  const file = event.target.files[0];

  if (!file) return;

  boothLayoutError.value = "";

  const allowedTypes = ["image/jpeg", "image/png", "image/webp"];

  if (!allowedTypes.includes(file.type)) {
    boothLayoutError.value = "配置圖僅支援 JPG、JPEG、PNG、WebP 格式";

    event.target.value = "";
    return;
  }

  const maxSize = 5 * 1024 * 1024;

  if (file.size > maxSize) {
    boothLayoutError.value = "配置圖檔案大小不可超過 5MB";

    event.target.value = "";
    return;
  }

  boothLayoutFile.value = file;
  //清除舊的圖片網址，讓儲存時重新上傳新圖片
  form.boothLayoutUrl = "";
  boothLayoutPreviewUrl.value =
    URL.createObjectURL(file);
}

// ====================
// 攤位編號設定
// ====================

const booths = ref([]);

// 單筆新增
const newBoothNumber = ref("");
const boothNumberError = ref("");

// 批次建立
const boothBatch = reactive({
  prefix: "A",
  startNumber: 1,
  count: 10,
});

const boothBatchError = ref("");

function normalizeBoothNumber(value) {
  return value.trim().toUpperCase();
}

function addBooth() {
  boothNumberError.value = "";

  const boothNumber = normalizeBoothNumber(newBoothNumber.value);

  if (!boothNumber) {
    boothNumberError.value = "請輸入攤位編號";
    return;
  }

  if (booths.value.some(x => x.boothNumber === boothNumber)) {
    boothNumberError.value = `攤位 ${boothNumber} 已經存在`;
    return;
  }

  // 招募名額尚未設定時，不允許新增攤位
  if (!Number.isInteger(form.boothLimit) || form.boothLimit < 1) {
    boothNumberError.value = "請先設定有效的招募名額";
    return;
  }

  // 攤位數量不可超過招募名額
  if (booths.value.length >= form.boothLimit) {
    boothNumberError.value =
      `攤位數量不可超過招募名額 ${form.boothLimit} 攤`;
    return;
  }

  booths.value.push({
    boothNumber,
  });

  newBoothNumber.value = "";
}

function generateBooths() {
  boothBatchError.value = "";

  const prefix = boothBatch.prefix.trim().toUpperCase();
  const startNumber = Number(boothBatch.startNumber);
  const count = Number(boothBatch.count);

  if (!prefix) {
    boothBatchError.value = "請輸入攤位前綴";
    return;
  }

  if (!Number.isInteger(startNumber) || startNumber < 1) {
    boothBatchError.value = "起始編號需為 1 以上的整數";
    return;
  }

  if (!Number.isInteger(count) || count < 1) {
    boothBatchError.value = "產生數量需為 1 以上的整數";
    return;
  }

  if (count > 100) {
    boothBatchError.value = "一次最多產生 100 個攤位";
    return;
  }

  // 招募名額尚未設定
  if (!Number.isInteger(form.boothLimit) || form.boothLimit < 1) {
    boothBatchError.value = "請先設定有效的招募名額";
    return;
  }

  // 批次建立後不可超過招募名額
  if (booths.value.length + count > form.boothLimit) {
    const remaining = Math.max(
      0,
      form.boothLimit - booths.value.length
    );

    boothBatchError.value =
      `超過招募名額，目前還可以新增 ${remaining} 個攤位`;
    return;
  }

  const generated = [];

  for (let i = 0; i < count; i++) {
    const number = startNumber + i;

    const boothNumber = `${prefix}${String(number).padStart(2, "0")}`;

    generated.push(boothNumber);
  }

  const duplicated = generated.filter((boothNumber) =>
    booths.value.some((x) => x.boothNumber === boothNumber),
  );

  if (duplicated.length > 0) {
    boothBatchError.value = `以下攤位已存在：${duplicated.join("、")}`;
    return;
  }

  booths.value.push(
    ...generated.map((boothNumber) => ({
      boothNumber,
    })),
  );
}

function removeBooth(boothNumber) {
  booths.value = booths.value.filter((x) => x.boothNumber !== boothNumber);
}

// ====================
// 縣市 / 行政區
// ====================

const cities = ref([]);
const districts = ref([]);

async function loadCities() {
  const response = await fetch("https://api.nlsc.gov.tw/other/ListCounty");

  const xmlText = await response.text();

  const parser = new DOMParser();
  const xml = parser.parseFromString(xmlText, "text/xml");

  const items = xml.querySelectorAll("countyItem");

  cities.value = Array.from(items).map((item) => {
    return {
      code: item.querySelector("countycode").textContent,
      name: item.querySelector("countyname").textContent,
    };
  });
}

loadCities();

async function handleCityChange() {
  form.district = "";
  districts.value = [];

  const selectedCity = cities.value.find((city) => city.name === form.city);

  if (!selectedCity) return;

  const response = await fetch(
    `https://api.nlsc.gov.tw/other/ListTown/${selectedCity.code}`,
  );

  const xmlText = await response.text();

  const parser = new DOMParser();
  const xml = parser.parseFromString(xmlText, "text/xml");

  const items = xml.querySelectorAll("townItem");

  districts.value = Array.from(items).map((item) => {
    return {
      code: item.querySelector("towncode").textContent,
      name: item.querySelector("townname").textContent,
    };
  });

}

// ====================
// 離開頁面 / 草稿
// ====================

const showLeaveModal = ref(false);
const pendingNavigation = ref(null);
const showDraftAlertModal = ref(false);

onBeforeRouteLeave((to, from, next) => {
  if (allowNavigation.value || !hasFormData()) {
    next();
    return;
  }

  showLeaveModal.value = true;
  pendingNavigation.value = next;
});

function continueEditing() {
  showLeaveModal.value = false;

  if (pendingNavigation.value) {
    pendingNavigation.value(false);
    pendingNavigation.value = null;
  }
}

function leaveWithoutSaving() {
  showLeaveModal.value = false;

  if (pendingNavigation.value) {
    const next = pendingNavigation.value;

    pendingNavigation.value = null;
    next();
  }
}

function validateDraft() {
  if (!form.marketName.trim()) {
    showError(
      "草稿資料尚未完成",
      "請先填寫市集名稱，再儲存草稿。"
    );
    return false;
  }

  return true;
}

function buildDraftPayload() {
  return {
    // 基本資料
    marketName: form.marketName.trim(),
    description: form.description?.trim() || null,
    posterUrl: form.posterUrl || null,
    contactEmail: form.contactEmail?.trim() || null,

    // 活動資訊
    startDate: form.startDate || null,
    endDate: form.endDate || null,
    city: form.city || null,
    district: form.district || null,
    address: form.address?.trim() || null,

    // 招募資訊
    categoryIds: [...form.categoryIds],
    applicationStartDate: form.applicationStartDate || null,
    applicationEndDate: form.applicationEndDate || null,
    boothFee: form.boothFee === "" ? null : form.boothFee,
    boothLimit: form.boothLimit === "" ? null : form.boothLimit,
    boothWidth: form.boothWidth === "" ? null : form.boothWidth,
    boothDepth: form.boothDepth === "" ? null : form.boothDepth,
    recruitmentRequirements:
      form.recruitmentRequirements?.trim() || null,

    // 每日活動時間
    schedules: schedules.value
      .filter(schedule =>
        schedule.startTime && schedule.endTime
      )
      .map(schedule => ({
        scheduleDate: schedule.scheduleDate,
        startTime: schedule.startTime,
        endTime: schedule.endTime,
      })),

    // 攤位配置
    boothLayoutUrl: form.boothLayoutUrl || null,
    boothNumbers: booths.value.map(
      booth => booth.boothNumber
    ),
  };
}

async function uploadMarketImages() {
  // 上傳市集海報
  if (posterFile.value && !form.posterUrl) {
    const result = await uploadOrganizerImage(posterFile.value);
    form.posterUrl = result.url;
  }

  // 上傳攤位配置圖
  if (boothLayoutFile.value && !form.boothLayoutUrl) {
    const result = await uploadOrganizerImage(boothLayoutFile.value);
    form.boothLayoutUrl = result.url;
  }
}


// 將常見的 API 錯誤格式轉成可閱讀的訊息，避免 errors 為物件時 .join() 出錯
function getMarketApiErrorMessage(error, fallback) {
  const data = error?.data;
  const errors = data?.errors;

  if (Array.isArray(errors)) {
    const messages = errors.map(item => String(item)).filter(Boolean);
    if (messages.length) return messages.join("、");
  } else if (errors && typeof errors === "object") {
    const messages = Object.values(errors)
      .flatMap(value => Array.isArray(value) ? value : [value])
      .filter(value => value != null && String(value).trim() !== "")
      .map(value => String(value));
    if (messages.length) return messages.join("、");
  } else if (typeof errors === "string" && errors.trim()) {
    return errors;
  }

  if (typeof data?.message === "string" && data.message.trim()) {
    return data.message;
  }
  if (typeof data === "string" && data.trim()) return data;
  if (typeof error?.message === "string" && error.message.trim()) {
    return error.message;
  }
  return fallback;
}

// 第一次建立；之後都更新同一筆草稿，避免重複建立或送出舊資料
async function persistCurrentDraft() {
  await uploadMarketImages();
  const payload = buildDraftPayload();

  if (createdMarketId.value != null) {
    await updateMarketDraft(createdMarketId.value, payload);
    return createdMarketId.value;
  }

  const result = await createMarketDraft(payload);
  const marketId = result?.marketId;
  if (!Number.isInteger(Number(marketId)) || Number(marketId) <= 0) {
    throw new Error("草稿建立回應缺少有效的 MarketId，請先到我的市集確認是否已建立，避免重複送出");
  }

  createdMarketId.value = Number(marketId);
  return createdMarketId.value;
}

async function saveDraft() {
  // 草稿與送審不能同時執行
  if (isSavingDraft.value || isSubmitting.value) return;

  draftSaveError.value = "";

  if (!form.marketName.trim()) {
    showError(
      "草稿資料尚未完成",
      "請先填寫市集名稱，再儲存草稿。"
    );
    return;
  }

  isSavingDraft.value = true;
  try {
    const marketId = await persistCurrentDraft();
    allowNavigation.value = true;
    await router.replace({
      name: "organizer-markets",
      // params: { id: marketId },
    });
  } catch (error) {
    console.error("儲存草稿失敗：", error);

    const message = getMarketApiErrorMessage(
      error,
      "儲存草稿失敗，請稍後重試"
    );

    showError("草稿儲存失敗", message);
  } finally {
    isSavingDraft.value = false;
  }
}

async function saveDraftAndLeave() {
  if (isSavingDraft.value || isSubmitting.value) return;

  if (!validateDraft()) return;

  showLeaveModal.value = false;

  // 取消原本等待中的離開動作
  if (pendingNavigation.value) {
    pendingNavigation.value(false);
    pendingNavigation.value = null;
  }

  // 真正建立草稿，成功後由 saveDraft 跳轉 Edit
  await saveDraft();
}

function hasFormData() {
  return (
    form.marketName.trim() !== "" ||
    form.description.trim() !== "" ||
    form.contactEmail.trim() !== "" ||
    form.startDate !== "" ||
    form.endDate !== "" ||
    form.city !== "" ||
    form.district !== "" ||
    form.address.trim() !== "" ||
    form.applicationStartDate !== "" ||
    form.applicationEndDate !== "" ||
    form.boothFee !== null ||
    form.boothLimit !== null ||
    form.boothWidth !== null ||
    form.boothDepth !== null ||
    schedules.value.some(
      (schedule) => schedule.startTime !== "" || schedule.endTime !== "",
    ) ||
    form.recruitmentRequirements.trim() !== "" ||
    form.categoryIds.length > 0 ||
    posterFile.value !== null ||
    boothLayoutFile.value !== null
  );
}

// ====================
// 表單驗證
// ====================

// touched 只處理「有填，但是格式 / 邏輯錯誤」
// 必填錯誤則由 submitAttempted 控制
const touched = reactive({
  contactEmail: false,
  startDate: false,
  endDate: false,
  applicationStartDate: false,
  applicationEndDate: false,
  boothFee: false,
  boothLimit: false,
  boothWidth: false,
  boothDepth: false,
});

const submitAttempted = ref(false);
const showSubmitConfirmModal = ref(false);

function isValidEmail(email) {
  const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

  return emailRegex.test(email);
}

const isFormValid = computed(() => {
  const schedulesValid =
    schedules.value.length > 0 &&
    schedules.value.every(
      (schedule) =>
        schedule.startTime &&
        schedule.endTime &&
        schedule.startTime < schedule.endTime,
    );

  return (
    // 基本資料
    form.marketName.trim() !== "" &&
    posterFile.value !== null &&
    form.description.trim() !== "" &&
    isValidEmail(form.contactEmail) &&

    // 活動資訊
    form.startDate !== "" &&
    form.endDate !== "" &&
    form.startDate <= form.endDate &&
    schedulesValid &&
    form.city !== "" &&
    form.district !== "" &&
    form.address.trim() !== "" &&

    // 招募資訊
    form.categoryIds.length > 0 &&
    form.applicationStartDate !== "" &&
    form.applicationEndDate !== "" &&
    form.applicationStartDate <=
    form.applicationEndDate &&
    form.applicationEndDate <= form.startDate &&
    Number.isFinite(form.boothFee) &&
    form.boothFee >= 0 &&
    Number.isInteger(form.boothLimit) &&
    form.boothLimit >= 1 &&
    booths.value.length <= form.boothLimit &&

    Number.isFinite(form.boothWidth) &&
    form.boothWidth > 0 &&
    Number.isFinite(form.boothDepth) &&
    form.boothDepth > 0 &&
    form.recruitmentRequirements.trim() !== ""
  );
});

function submitReview() {
  submitAttempted.value = true;

  if (!isFormValid.value) {
    showError(
      "市集資料尚未完成",
      "尚有必填欄位未填寫，或部分欄位格式不正確。請檢查基本資料、活動資訊及招商設定後，再次送出審核。"
    );
    return;
  }

  showSubmitConfirmModal.value = true;
}

async function confirmSubmitReview() {
  if (isSubmitting.value || isSavingDraft.value) return;

  // 按下確認後再次驗證，避免確認視窗開啟期間資料被修改
  submitAttempted.value = true;
  if (!isFormValid.value) {
    showSubmitConfirmModal.value = false;

    showError(
      "市集資料尚未完成",
      "尚有必填欄位未填寫，或部分欄位格式不正確，請再次確認。"
    );

    return;
  }

  isSubmitting.value = true;
  submitError.value = "";

  try {
    // 無論首次或重試，都先把目前畫面內容儲存到同一筆草稿
    const marketId = await persistCurrentDraft();

    // 草稿儲存成功後才送審；失敗時保留 ID 供下次重試
    await submitMarket(marketId);

    allowNavigation.value = true;
    showSubmitConfirmModal.value = false;
    await router.replace({
      name: "organizer-markets",
    });
  } catch (error) {
    console.error("送出審核失敗：", error);

    const message = getMarketApiErrorMessage(
      error,
      "送出審核失敗，請稍後再試"
    );

    const title = message.includes("刊登額度不足")
      ? "刊登額度不足"
      : "市集送審失敗";

    showSubmitConfirmModal.value = false;
    showError(title, message);

  } finally {
    isSubmitting.value = false;
  }
}
</script>

<template>
  <section class="m-4 sm:m-6 max-w-7xl">
    <div>
      <div class="flex items-center gap-2 text-[12px] text-[#908878]">
        <RouterLink :to="{ name: 'organizer-dashboard' }" class="transition hover:text-[#626952] hover:no-underline">
          主辦專區
        </RouterLink>

        <span>/</span>

        <RouterLink :to="{ name: 'organizer-markets' }" class="transition hover:text-[#626952] hover:no-underline">
          我的市集
        </RouterLink>
        <span>/</span>

        <RouterLink :to="{ name: 'organizer-markets-create' }"
          class="transition hover:text-[#626952] hover:no-underline">
          建立市集
        </RouterLink>
      </div>

      <h1 class="mt-1 text-[24px] lg:text-[28px] font-semibold text-[#3f3b34]">
        建立市集
      </h1>

      <p class="mt-0 text-[13px] text-[#756f62]">
        填寫市集名稱，即可儲存草稿稍後繼續編輯。
      </p>
    </div>

    <!-- Tab -->
    <div class="mt-6 border-b border-[#ded6c8]">
      <div class="flex gap-1 overflow-x-auto overflow-y-hidden">
        <button v-for="tab in tabs" :key="tab.key" type="button"
          class="relative flex shrink-0 items-center gap-2 px-5 py-3 text-[14px] font-medium transition" :class="activeTab === tab.key
            ? 'text-[#626952]'
            : 'text-[#968e80] hover:text-[#626952]'
            " @click="activeTab = tab.key">
          <i :class="tab.icon"></i>

          {{ tab.label }}

          <span v-if="activeTab === tab.key"
            class="absolute bottom-[-1px] left-0 h-[2px] w-full rounded-full bg-[#626952]"></span>
        </button>
      </div>
    </div>

    <!-- Tab 1：基本資料-->
    <div v-show="activeTab === 'basic'">
      <!-- 基本資料 -->
      <div class="mt-6 rounded-[7px] border border-[#e5e0d5] bg-[#fffdf8] p-4 sm:p-6">
        <div>
          <div class="flex border-b border-[#e2dacd]">
            <h2 class="shrink-0 text-lg font-semibold">基本資料</h2>

            <p class="mx-3 mt-1 text-[12px] text-[#908878]">
              填寫市集名稱、介紹與聯絡資訊。
            </p>
          </div>

          <!-- 市集海報 -->
          <div class="mt-6">
            <label class="text-[13px] font-medium">
              市集海報
              <span class="text-red-500">*</span>
            </label>

            <div class="mt-2 w-40 overflow-hidden rounded-md border border-[#d8d0be]">
              <img :src="posterPreviewUrl" alt="市集海報預覽" class="aspect-[3/4] w-full object-cover" />
            </div>

            <p class="mt-1 text-[12px] text-[#908878]">
              上圖為海報預覽，支援 JPG、JPEG、PNG、WebP，檔案大小上限 5MB。
            </p>
          </div>

          <input type="file" accept="image/jpeg,image/png,image/webp" class="mt-3 block text-[12px]"
            @change="handlePosterChange" />

          <p v-if="posterError" class="mt-2 text-[12px] text-red-600">
            {{ posterError }}
          </p>

          <p v-if="submitAttempted && !posterFile" class="mt-1 text-[12px] text-red-600">
            請上傳市集海報
          </p>

          <!-- 市集名稱 -->
          <div class="mt-6">
            <label for="marketName" class="text-[13px] font-medium">
              市集名稱
              <span class="text-red-500">*</span>
            </label>

            <input id="marketName" v-model="form.marketName" type="text" placeholder="請輸入市集名稱"
              class="mt-2 w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[14px] outline-none transition focus:border-[var(--orange)]" />

            <p v-if="submitAttempted && !form.marketName.trim()" class="mt-1 text-[12px] text-red-600">
              請輸入市集名稱
            </p>
          </div>

          <!-- 市集介紹 -->
          <div class="mt-5">
            <label for="description" class="text-[13px] font-medium">
              市集介紹
              <span class="text-red-500">*</span>
            </label>

            <textarea id="description" v-model="form.description" rows="5" placeholder="介紹市集特色、活動內容等"
              class="mt-2 w-full resize-none rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[14px] outline-none transition focus:border-[var(--orange)]"></textarea>

            <p v-if="submitAttempted && !form.description.trim()" class="mt-1 text-[12px] text-red-600">
              請輸入市集介紹
            </p>
          </div>

          <!-- 聯絡 Email -->
          <div class="mt-5">
            <label for="contactEmail" class="text-[13px] font-medium">
              聯絡 Email
              <span class="text-red-500">*</span>
            </label>

            <input id="contactEmail" v-model="form.contactEmail" type="email" placeholder="example@email.com"
              class="mt-2 w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[14px] outline-none transition focus:border-[var(--orange)]"
              @blur="touched.contactEmail = true" />

            <p v-if="submitAttempted && !form.contactEmail.trim()" class="mt-1 text-[12px] text-red-600">
              請輸入聯絡 Email
            </p>

            <p v-else-if="
              touched.contactEmail &&
              form.contactEmail &&
              !isValidEmail(form.contactEmail)
            " class="mt-1 text-[12px] text-red-600">
              請輸入正確的 Email 格式
            </p>
          </div>
        </div>
      </div>

      <!-- 活動資訊 -->
      <div class="mt-6 rounded-[7px] border border-[#e5e0d5] bg-[#fffdf8] p-4 sm:p-6">
        <div class="flex border-b border-[#e2dacd]">
          <h2 class="shrink-0 text-lg font-semibold">活動資訊</h2>

          <p class="mx-3 mt-1 text-[12px] text-[#908878]">
            設定市集舉辦日期與活動地點。
          </p>
        </div>

        <!-- 活動日期 -->
        <div class="mt-6">
          <label class="text-[13px] font-medium">
            活動日期
            <span class="text-red-500">*</span>
          </label>

          <div class="mt-2 grid gap-2 sm:max-w-2xl sm:grid-cols-[1fr_auto_1fr] sm:items-center sm:gap-3">
            <input v-model="form.startDate" type="date"
              class="w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[14px] outline-none transition focus:border-[var(--orange)]"
              @blur="touched.startDate = true" />

            <span class="shrink-0 text-[13px] text-[#908878]"> 至 </span>

            <input v-model="form.endDate" type="date"
              class="w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[14px] outline-none transition focus:border-[var(--orange)]"
              @blur="touched.endDate = true" />
          </div>

          <p v-if="submitAttempted && !form.startDate" class="mt-1 text-[12px] text-red-600">
            請選擇活動開始日期
          </p>

          <p v-if="submitAttempted && !form.endDate" class="mt-1 text-[12px] text-red-600">
            請選擇活動結束日期
          </p>

          <p v-if="
            (touched.startDate || touched.endDate) &&
            form.startDate &&
            form.endDate &&
            form.startDate > form.endDate
          " class="mt-1 text-[12px] text-red-600">
            活動結束日期不可早於開始日期
          </p>
        </div>

        <!-- 每日活動時間 -->
        <div v-if="
          form.startDate && form.endDate && form.startDate <= form.endDate
        " class="mt-5">
          <label class="text-[13px] font-medium">
            每日活動時間
            <span class="text-red-500">*</span>
          </label>

          <p class="mt-1 text-[12px] text-[#908878]">
            每個活動日可設定不同的開始與結束時間。
          </p>

          <div class="mt-3 max-w-2xl space-y-3">
            <div v-for="schedule in schedules" :key="schedule.scheduleDate"
              class="rounded-md border border-[#e5e0d5] bg-white p-3">
              <div class="grid gap-2 sm:grid-cols-[120px_1fr_auto_1fr] sm:items-center sm:gap-3">
                <span class="text-[13px] font-medium text-[#625c50]">
                  {{ schedule.scheduleDate }}
                </span>

                <input v-model="schedule.startTime" type="time"
                  class="w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[14px] outline-none transition focus:border-[var(--orange)]"
                  @blur="schedule.startTimeTouched = true" />

                <span class="text-[13px] text-[#908878]"> 至 </span>

                <input v-model="schedule.endTime" type="time"
                  class="w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[14px] outline-none transition focus:border-[var(--orange)]"
                  @blur="schedule.endTimeTouched = true" />
              </div>

              <!-- 每一天自己的錯誤訊息 -->
              <div class="mt-1 grid gap-1 sm:grid-cols-2">
                <p v-if="
                  (submitAttempted || schedule.startTimeTouched) &&
                  !schedule.startTime
                " class="text-[12px] text-red-600">
                  請選擇開始時間
                </p>

                <p v-if="
                  (submitAttempted || schedule.endTimeTouched) &&
                  !schedule.endTime
                " class="text-[12px] text-red-600">
                  請選擇結束時間
                </p>
              </div>

              <p v-if="
                (submitAttempted ||
                  schedule.startTimeTouched ||
                  schedule.endTimeTouched) &&
                schedule.startTime &&
                schedule.endTime &&
                schedule.startTime >= schedule.endTime
              " class="mt-1 text-[12px] text-red-600">
                結束時間必須晚於開始時間
              </p>
            </div>
          </div>
        </div>

        <div class="mt-5 grid gap-5 sm:max-w-2xl sm:grid-cols-2">
          <!-- 縣市 -->
          <div>
            <label for="city" class="text-[13px] font-medium">
              縣市
              <span class="text-red-500">*</span>
            </label>

            <select id="city" v-model="form.city"
              class="mt-2 w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[14px] outline-none transition focus:border-[var(--orange)]"
              @change="handleCityChange">
              <option value="">請選擇縣市</option>

              <option v-for="city in cities" :key="city.code" :value="city.name">
                {{ city.name }}
              </option>
            </select>

            <p v-if="submitAttempted && !form.city" class="mt-1 text-[12px] text-red-600">
              請選擇縣市
            </p>
          </div>

          <!-- 行政區 -->
          <div>
            <label for="district" class="text-[13px] font-medium">
              行政區
              <span class="text-red-500">*</span>
            </label>

            <select id="district" v-model="form.district" :disabled="!form.city"
              class="mt-2 w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[14px] outline-none transition focus:border-[var(--orange)] disabled:cursor-not-allowed disabled:bg-[#f3f0e9] disabled:text-[#aaa395]">
              <option value="">請選擇行政區</option>

              <option v-for="district in districts" :key="district.code" :value="district.name">
                {{ district.name }}
              </option>
            </select>

            <p v-if="submitAttempted && !form.district" class="mt-1 text-[12px] text-red-600">
              請選擇行政區
            </p>
          </div>
        </div>

        <!-- 詳細地址 -->
        <div class="mt-5">
          <label for="address" class="text-[13px] font-medium">
            活動地點(可填詳細地址)
            <span class="text-red-500">*</span>
          </label>

          <input id="address" v-model="form.address" type="text" placeholder="請輸入活動地點或詳細地址"
            class="mt-2 w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[14px] outline-none transition focus:border-[var(--orange)]" />

          <p v-if="submitAttempted && !form.address.trim()" class="mt-1 text-[12px] text-red-600">
            請輸入活動詳細地點(地址 或 地標)
          </p>
        </div>
      </div>
    </div>
    <!-- Tab 2：招募資訊-->
    <div v-show="activeTab === 'recruitment'">
      <!-- 招募資訊 -->
      <div class="mt-6 rounded-[7px] border border-[#e5e0d5] bg-[#fffdf8] p-4 sm:p-6">
        <div class="flex border-b border-[#e2dacd]">
          <h2 class="shrink-0 text-lg font-semibold">招募資訊</h2>

          <p class="mx-3 mt-1 text-[12px] text-[#908878]">
            設定攤商報名期間與招募條件。
          </p>
        </div>

        <!-- 招募類別 -->
        <fieldset class="relative mt-4 min-w-0 rounded-[7px] border border-[#e5e0d5]">
          <legend class="text-[13px] font-medium">
            招募類別
            <span class="text-red-500">*</span>
            <span class="ml-1 font-normal text-[#908878]"> （可複選） </span>
          </legend>

          <!-- 已選數量 -->
          <span
            class="absolute right-4 top-5 -translate-y-1/2 rounded-full bg-[#eef0e8] px-3 py-1 text-[12px] font-medium text-[#626952]"
            aria-live="polite">
            已選 {{ form.categoryIds.length }} 項
          </span>

          <!-- 載入中 -->
          <p v-if="categoriesLoading" class="mt-4 text-[13px] text-[#908878]" role="status">
            招募類別載入中…
          </p>

          <!-- 載入失敗 -->
          <div v-else-if="categoriesError" class="mt-4 rounded-md border border-red-200 bg-red-50 p-4" role="alert">
            <p class="text-[13px] text-red-600">
              {{ categoriesError }}
            </p>

            <button type="button"
              class="mt-2 rounded-md border border-[#d8d0be] bg-white px-3 py-1.5 text-[12px] text-[#625c50] hover:bg-[#f5f1e8]"
              @click="loadCategories">
              重新載入
            </button>
          </div>

          <!-- 沒有可用分類 -->
          <p v-else-if="categories.length === 0"
            class="mt-4 rounded-md border border-dashed border-[#d8d0be] bg-[#faf8f3] p-4 text-[13px] text-[#908878]"
            role="status">
            目前沒有可用的招募類別，請稍後再試。
          </p>

          <!-- 分組分類 -->
          <div v-else class="mt-4 space-y-3">
            <div v-for="group in categoryGroups" :key="group.name" class="min-w-0">
              <!-- 分組名稱 -->
              <div class="mb-1.5 flex items-center gap-2">
                <p class="text-[11px] font-medium text-[#908878]">
                  {{ group.name }}
                </p>
              </div>

              <!-- 類別 Chip -->
              <div class="flex flex-wrap gap-2">
                <label v-for="category in group.categories" :key="category.categoryId"
                  class="relative cursor-pointer rounded-full border px-3 py-1.5 text-[12px] transition focus-within:ring-2 focus-within:ring-[#9da58d] focus-within:ring-offset-1"
                  :class="form.categoryIds.includes(category.categoryId)
                    ? 'border-[#626952] bg-[#626952] text-white'
                    : 'border-[#d8d0be] bg-white text-[#625c50] hover:border-[#9da58d] hover:bg-[#faf8f3]'
                    ">
                  <input v-model="form.categoryIds" type="checkbox" :value="category.categoryId" class="sr-only"
                    :aria-invalid="submitAttempted && form.categoryIds.length === 0
                      ? 'true'
                      : undefined
                      " :aria-describedby="submitAttempted && form.categoryIds.length === 0
                        ? 'recruitment-category-hint recruitment-category-error'
                        : 'recruitment-category-hint'
                        " />

                  {{ category.categoryName }}
                </label>
              </div>
            </div>
          </div>

          <!-- 驗證錯誤 -->
          <p v-if="
            !categoriesLoading &&
            !categoriesError &&
            categories.length > 0 &&
            submitAttempted &&
            form.categoryIds.length === 0
          " id="recruitment-category-error" class="mt-2 text-[12px] text-red-600" role="alert">
            請至少選擇一個招募類別
          </p>
        </fieldset>

        <!-- 報名日期 -->
        <div class="mt-6">
          <label class="text-[13px] font-medium">
            報名日期
            <span class="text-red-500">*</span>
          </label>

          <div class="mt-2 grid gap-2 sm:max-w-2xl sm:grid-cols-[1fr_auto_1fr] sm:items-center sm:gap-3">
            <input v-model="form.applicationStartDate" type="date"
              class="w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[14px] outline-none transition focus:border-[var(--orange)]"
              @blur="touched.applicationStartDate = true" />

            <span class="shrink-0 text-[13px] text-[#908878]"> 至 </span>

            <input v-model="form.applicationEndDate" type="date"
              class="w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[14px] outline-none transition focus:border-[var(--orange)]"
              @blur="touched.applicationEndDate = true" />
          </div>

          <p v-if="submitAttempted && !form.applicationStartDate" class="mt-1 text-[12px] text-red-600">
            請選擇報名開始日期
          </p>

          <p v-if="submitAttempted && !form.applicationEndDate" class="mt-1 text-[12px] text-red-600">
            請選擇報名結束日期
          </p>

          <p v-if="
            (touched.applicationStartDate || touched.applicationEndDate) &&
            form.applicationStartDate &&
            form.applicationEndDate &&
            form.applicationStartDate > form.applicationEndDate
          " class="mt-1 text-[12px] text-red-600">
            報名結束日期不可早於開始日期
          </p>

          <p v-if="
            touched.applicationEndDate &&
            form.applicationEndDate &&
            form.startDate &&
            form.applicationEndDate > form.startDate
          " class="mt-1 text-[12px] text-red-600">
            報名截止日期不可晚於活動開始日期
          </p>
        </div>

        <div class="mt-5 grid gap-5 sm:max-w-2xl sm:grid-cols-2">
          <!-- 攤位費 -->
          <div>
            <label for="boothFee" class="text-[13px] font-medium">
              攤位費
              <span class="text-red-500">*</span>
            </label>

            <div class="mt-2 flex items-center gap-2">
              <input id="boothFee" v-model.number="form.boothFee" type="number" min="0" step="1" placeholder="請輸入攤位費"
                class="w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[14px] outline-none transition focus:border-[var(--orange)]"
                @blur="touched.boothFee = true" />

              <span class="shrink-0 text-[13px] text-[#756f62]"> 元 </span>
            </div>

            <p v-if="
              submitAttempted &&
              (form.boothFee === null || form.boothFee === '')
            " class="mt-1 text-[12px] text-red-600">
              請輸入攤位費
            </p>

            <p v-else-if="
              touched.boothFee && form.boothFee !== null && form.boothFee < 0
            " class="mt-1 text-[12px] text-red-600">
              攤位費不可小於 0
            </p>
          </div>

          <!-- 招募名額 -->
          <div>
            <label for="boothLimit" class="text-[13px] font-medium">
              招募名額
              <span class="text-red-500">*</span>
            </label>

            <div class="mt-2 flex items-center gap-2">
              <input id="boothLimit" v-model.number="form.boothLimit" type="number" min="1" step="1"
                placeholder="請輸入招募名額"
                class="w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[14px] outline-none transition focus:border-[var(--orange)]"
                @blur="touched.boothLimit = true" />

              <span class="shrink-0 text-[13px] text-[#756f62]"> 攤 </span>
            </div>

            <p v-if="
              submitAttempted &&
              (form.boothLimit === null || form.boothLimit === '')
            " class="mt-1 text-[12px] text-red-600">
              請輸入招募名額
            </p>

            <p v-else-if="
              touched.boothLimit &&
              form.boothLimit !== null &&
              form.boothLimit !== '' &&
              (!Number.isInteger(form.boothLimit) || form.boothLimit < 1)
            " class="mt-1 text-[12px] text-red-600">
              招募名額請輸入 1 以上的整數
            </p>
            <p v-if="
              Number.isInteger(form.boothLimit) &&
              booths.length > form.boothLimit
            " class="mt-1 text-[12px] text-red-600">
              已建立 {{ booths.length }} 個攤位編號，
              但招募名額僅有 {{ form.boothLimit }} 攤，
              超出 {{ booths.length - form.boothLimit }} 個。
              請增加招募名額或刪除多餘的攤位編號。
            </p>
          </div>
        </div>

        <!-- 攤位大小 -->
        <div class="mt-5">
          <label class="text-[13px] font-medium">
            攤位大小
            <span class="text-red-500">*</span>
          </label>

          <div class="mt-2 grid max-w-md grid-cols-[1fr_auto_1fr] items-center gap-3">
            <!-- 寬 -->
            <div class="relative">
              <input v-model.number="form.boothWidth" type="number" min="0" step="0.01" placeholder="面寬"
                class="w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 pr-12 text-[14px] outline-none transition focus:border-[var(--orange)]"
                @blur="touched.boothWidth = true" />

              <span class="absolute right-3 top-1/2 -translate-y-1/2 text-[12px] text-[#908878]">
                公尺
              </span>
            </div>

            <span class="text-[#908878]"> × </span>

            <!-- 深 -->
            <div class="relative">
              <input v-model.number="form.boothDepth" type="number" min="0" step="0.01" placeholder="深度"
                class="w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 pr-12 text-[14px] outline-none transition focus:border-[var(--orange)]"
                @blur="touched.boothDepth = true" />

              <span class="absolute right-3 top-1/2 -translate-y-1/2 text-[12px] text-[#908878]">
                公尺
              </span>
            </div>
          </div>

          <p class="mt-1 text-[12px] text-[#908878]">
            請填寫單一攤位的寬度與深度。
          </p>

          <p v-if="
            submitAttempted &&
            (form.boothWidth === null || form.boothWidth === '')
          " class="mt-1 text-[12px] text-red-600">
            請輸入攤位面寬
          </p>

          <p v-else-if="
            touched.boothWidth &&
            form.boothWidth !== null &&
            form.boothWidth !== '' &&
            form.boothWidth <= 0
          " class="mt-1 text-[12px] text-red-600">
            攤位面寬必須大於 0
          </p>

          <p v-if="
            submitAttempted &&
            (form.boothDepth === null || form.boothDepth === '')
          " class="mt-1 text-[12px] text-red-600">
            請輸入攤位深度
          </p>

          <p v-else-if="
            touched.boothDepth &&
            form.boothDepth !== null &&
            form.boothDepth !== '' &&
            form.boothDepth <= 0
          " class="mt-1 text-[12px] text-red-600">
            攤位深度必須大於 0
          </p>
        </div>

        <!-- 招募條件 -->
        <div class="mt-5">
          <label for="recruitmentRequirements" class="text-[13px] font-medium">
            招募條件
            <span class="text-red-500">*</span>
          </label>

          <textarea id="recruitmentRequirements" v-model="form.recruitmentRequirements" rows="5"
            placeholder="請填寫攤商品項限制、設備需求或其他招募條件"
            class="mt-2 w-full resize-none rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[14px] outline-none transition focus:border-[var(--orange)]"></textarea>

          <p class="mt-1 text-[12px] text-[#908878]">
            例如：招募手作、餐飲類攤商，餐飲攤商請自備延長線及相關設備。
          </p>

          <p v-if="submitAttempted && !form.recruitmentRequirements.trim()" class="mt-1 text-[12px] text-red-600">
            請輸入招募條件
          </p>
        </div>
      </div>
    </div>

    <!-- Tab 3：攤位配置 -->
    <div v-show="activeTab === 'booth'">
      <div class="mt-6 rounded-[7px] border border-[#e5e0d5] bg-[#fffdf8] p-4 sm:p-6">
        <!-- 標題 -->
        <div class="flex border-b border-[#e2dacd]">
          <h2 class="shrink-0 text-lg font-semibold">攤位配置</h2>

          <p class="mx-3 mt-1 text-[12px] text-[#908878]">
            上傳配置圖並建立本場市集可分配的攤位編號。
          </p>
        </div>

        <!-- =========================
             攤位配置圖
        ========================== -->
        <div class="mt-6">
          <label class="text-[13px] font-medium"> 攤位配置圖 </label>

          <p class="mt-1 text-[12px] text-[#908878]">
            配置圖將作為安排攤位時的位置對照，可於攤商報名結束後補上。
          </p>

          <div v-if="boothLayoutPreviewUrl"
            class="mt-3 max-w-xl overflow-hidden rounded-md border border-[#d8d0be] bg-white p-2">
            <img :src="boothLayoutPreviewUrl" alt="攤位配置圖預覽" class="max-h-96 w-full object-contain" />
          </div>

          <input type="file" accept="image/jpeg,image/png,image/webp" class="mt-3 block text-[12px]"
            @change="handleBoothLayoutChange" />

          <p class="mt-2 text-[12px] text-[#908878]">
            支援 JPG、JPEG、PNG、WebP，檔案大小上限 5MB。
          </p>

          <p v-if="boothLayoutError" class="mt-2 text-[12px] text-red-600">
            {{ boothLayoutError }}
          </p>
        </div>

        <div class="my-7 border-t border-[#eee7dc]"></div>

        <!-- =========================
             攤位編號設定
        ========================== -->
        <div>
          <div>
            <h3 class="text-[14px] font-semibold text-[#625c50]">
              攤位編號設定
            </h3>

            <p class="mt-1 text-[12px] text-[#908878]">
              先建立本場市集所有可使用的攤位，之後安排攤商時只能從這些攤位中選擇。
            </p>
          </div>

          <!-- 批次建立 -->
          <div class="mt-4 rounded-lg border border-[#e5e0d5] bg-[#faf8f3] px-4 py-0">
            <div class="flex items-center gap-2">
              <i class="fa-solid fa-wand-magic-sparkles text-[13px] text-[#7b8468]"></i>

              <h4 class="text-[13px] font-semibold text-[#625c50]">
                快速建立攤位
              </h4>
            </div>

            <div class="mt-4 grid gap-4 sm:grid-cols-[1fr_1fr_1fr_auto] sm:items-end">
              <!-- 前綴 -->
              <div>
                <label class="text-[12px] font-medium text-[#625c50]">
                  前綴
                </label>

                <input v-model="boothBatch.prefix" type="text" maxlength="5" placeholder="例如 A"
                  class="mt-1.5 w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2 text-[13px] uppercase outline-none transition focus:border-[var(--orange)]" />
              </div>

              <!-- 起始編號 -->
              <div>
                <label class="text-[12px] font-medium text-[#625c50]">
                  起始編號
                </label>

                <input v-model.number="boothBatch.startNumber" type="number" min="1" step="1"
                  class="mt-1.5 w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2 text-[13px] outline-none transition focus:border-[var(--orange)]" />
              </div>

              <!-- 數量 -->
              <div>
                <label class="text-[12px] font-medium text-[#625c50]">
                  數量
                </label>

                <input v-model.number="boothBatch.count" type="number" min="1" max="100" step="1"
                  class="mt-1.5 w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2 text-[13px] outline-none transition focus:border-[var(--orange)]" />
              </div>

              <button type="button"
                class="rounded-md bg-[#626952] px-4 py-2 text-[13px] font-medium text-white transition hover:opacity-90"
                @click="generateBooths">
                批次建立
              </button>
            </div>

            <!-- 預覽提示 -->
            <p class="mt-3 text-[12px] text-[#908878]">
              例如：前綴 A、起始編號 1、數量 10， 將建立 A01 ～ A10。
            </p>

            <p v-if="boothBatchError" class="mt-2 text-[12px] text-red-600">
              {{ boothBatchError }}
            </p>
          </div>

          <!-- 單筆新增 -->
          <div class="mt-5">
            <label class="text-[13px] font-medium"> 單筆新增 </label>

            <div class="mt-2 flex max-w-md gap-2">
              <input v-model="newBoothNumber" type="text" placeholder="例如 C01"
                class="min-w-0 flex-1 rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[13px] uppercase outline-none transition focus:border-[var(--orange)]"
                @keyup.enter="addBooth" />

              <button type="button"
                class="shrink-0 rounded-md border border-[#9da58d] bg-white px-4 py-2 text-[13px] font-medium text-[#626952] transition hover:bg-[#f4f5ef]"
                @click="addBooth">
                <i class="fa-solid fa-plus mr-1"></i>
                新增
              </button>
            </div>

            <p v-if="boothNumberError" class="mt-1 text-[12px] text-red-600">
              {{ boothNumberError }}
            </p>
          </div>

          <!-- =========================
                 已建立攤位
            ========================== -->
          <div class="mt-7">
            <div class="flex items-center justify-between">
              <div class="flex items-center gap-2">
                <h3 class="text-[14px] font-semibold text-[#625c50]">
                  已建立攤位
                </h3>

                <span class="rounded-full bg-[#eef0e8] px-2.5 py-0.5 text-[11px] font-medium text-[#626952]">
                  {{ booths.length }} 個
                </span>
              </div>
            </div>

            <!-- 沒有攤位 -->
            <div v-if="booths.length === 0"
              class="mt-3 rounded-md border border-dashed border-[#d8d0be] bg-[#faf8f3] px-4 py-8 text-center">
              <i class="fa-solid fa-table-cells-large text-[24px] text-[#b1aa9d]"></i>

              <p class="mt-2 text-[13px] text-[#756f62]">尚未建立攤位</p>

              <p class="mt-1 text-[12px] text-[#aaa294]">
                可以使用上方批次建立，快速產生 A01、A02、A03 等攤位。
              </p>
            </div>

            <!-- 攤位列表 -->
            <div v-else class="mt-3 flex flex-wrap gap-2">
              <div v-for="booth in booths" :key="booth.boothNumber"
                class="group flex items-center gap-2 rounded-md border border-[#d8d0be] bg-white px-3 py-2">
                <i class="fa-solid fa-location-dot text-[11px] text-[#8a9279]"></i>

                <span class="text-[13px] font-medium text-[#625c50]">
                  {{ booth.boothNumber }}
                </span>

                <button type="button"
                  class="ml-1 flex h-5 w-5 items-center justify-center rounded-full text-[#aaa294] transition hover:bg-[#f3e8e4] hover:text-[#b56858]"
                  title="刪除攤位" @click="removeBooth(booth.boothNumber)">
                  <i class="fa-solid fa-xmark text-[10px]"></i>
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 頁面操作 -->
    <div class="mt-6">

      <div class="flex justify-end gap-3">
        <button type="button" class="rounded-md border
                           border-[#cfc6b5] bg-white
                           px-5 py-2.5 text-[14px]
                           text-[#625c50] transition
                           hover:bg-[#f5f1e8]" @click="saveDraft" :disabled="isSavingDraft || isSubmitting">
          {{ isSavingDraft ? "儲存中..." : "儲存草稿" }}
        </button>
        <p v-if="draftSaveError" class="mt-2 text-[13px] text-red-600">
          {{ draftSaveError }}
        </p>

        <button type="button" class="rounded-md bg-[var(--orange)]
                           px-5 py-2.5 text-[14px]
                           font-medium text-white
                           transition hover:opacity-90" @click="submitReview"
          :disabled="isSubmitting || isSavingDraft">
          {{ isSubmitting ? "送出中..." : "送出審核" }}
        </button>
        <p v-if="submitError" class="mt-2 text-[13px] text-red-600">
          {{ submitError }}
        </p>
      </div>
    </div>
  </section>

  <!-- 離開頁面確認 -->
  <BaseModal :show="showLeaveModal" @close="continueEditing">
    <div class="p-6">
      <h2 class="text-lg font-semibold">尚未儲存變更</h2>

      <p class="mt-2 text-[13px] text-[#756f62]">
        離開前是否要將目前填寫的內容儲存為草稿？
      </p>

      <div class="mt-6 flex justify-end gap-3">
        <button type="button" class="rounded-md border border-[#d8d0be] px-4 py-2 text-[13px]" @click="continueEditing">
          繼續編輯
        </button>

        <button type="button" class="rounded-md border border-[#d8d0be] px-4 py-2 text-[13px]"
          @click="leaveWithoutSaving">
          不儲存並離開
        </button>

        <button type="button" class="rounded-md bg-[var(--orange)] px-4 py-2 text-[13px] text-white"
          @click="saveDraftAndLeave">
          儲存草稿
        </button>
      </div>
    </div>
  </BaseModal>
  <!-- 沒填市集名稱無法儲存草稿 -->
  <BaseModal :show="showDraftAlertModal" @close="showDraftAlertModal = false">
    <div class="p-6">
      <h2 class="text-lg font-semibold">無法儲存草稿</h2>

      <p class="mt-2 text-[13px] text-[#756f62]">
        請先輸入市集名稱，才能儲存為草稿。
      </p>

      <div class="mt-6 flex justify-end">
        <button type="button" class="rounded-md bg-[var(--orange)] px-4 py-2 text-[13px] text-white"
          @click="showDraftAlertModal = false">
          我知道了
        </button>
      </div>
    </div>
  </BaseModal>

  <!-- 送出審核確認 -->
  <BaseModal :show="showSubmitConfirmModal" @close="showSubmitConfirmModal = false">
    <div class="p-6">
      <h2 class="text-lg font-semibold">確定送出審核？</h2>

      <p class="mt-2 text-[13px] text-[#756f62]">
        送出後，市集資料將交由平台人員進行審核。
      </p>

      <p class="mt-2 text-[13px] text-[#908878]">
        審核期間請留意審核結果與退回修改通知。
      </p>

      <div class="mt-6 flex justify-end gap-3">
        <button type="button" class="rounded-md border border-[#d8d0be] px-4 py-2 text-[13px]"
          @click="showSubmitConfirmModal = false">
          取消
        </button>

        <button type="button" class="rounded-md bg-[var(--orange)]
                       px-4 py-2 text-[13px] text-white" @click="confirmSubmitReview"
          :disabled="isSubmitting || isSavingDraft">
          {{ isSubmitting ? "送出中..." : "確定送出" }}
        </button>
      </div>
    </div>
  </BaseModal>

  <!-- 儲存 / 送審錯誤提示 -->
  <BaseModal :show="showErrorModal" @close="closeErrorModal">
    <div class="p-6">
      <div class="flex items-center gap-3">
        <div class="flex h-10 w-10 shrink-0 items-center justify-center
               rounded-full bg-[#fff1ee] text-[#a45148]">
          <i class="fa-solid fa-circle-exclamation text-[18px]"></i>
        </div>

        <h2 class="text-lg font-semibold text-[#3f3b34]">
          {{ errorModalTitle }}
        </h2>
      </div>

      <p class="mt-4 text-[14px] leading-7 text-[#625c50]">
        {{ errorModalMessage }}
      </p>

      <div class="mt-6 flex justify-end">
        <button type="button" class="rounded-md bg-[var(--orange)]
               px-5 py-2 text-[13px] font-medium
               text-white transition hover:opacity-90" @click="closeErrorModal">
          我知道了
        </button>
      </div>
    </div>
  </BaseModal>
</template>

<style scoped></style>
