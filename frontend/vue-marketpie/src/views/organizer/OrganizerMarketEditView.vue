<script setup>
import { watch, computed, reactive, ref, onMounted } from "vue";
import { onBeforeRouteLeave, onBeforeRouteUpdate, useRoute, useRouter } from "vue-router";
import BaseModal from "@/components/BaseModal.vue";
import { formatDateTime } from "@/utils/dateUtils";
import { getCategories } from "@/services/categoryService";
import { groupCategories } from "@/data/categoryGroups";
import {
  getOrganizerMarketById,
  updateMarketDraft,
  deleteMarketDraft,
  submitMarket,
  updateMarketBooths,
  updateMarketBoothLayout
} from "@/services/organizerMarketService";
import { uploadOrganizerImage } from "@/services/uploadService";


const route = useRoute();
const marketId = computed(() => Number(route.params.id));
const router = useRouter();

const isBoothOnly = computed(() => {
  return [1, 3].includes(market.value.reviewStatus);
});
const visibleTabs = computed(() => {
  if (isBoothOnly.value) {
    return tabs.filter(tab => tab.key === "booth");
  }

  return tabs;
});

const pageTitle = computed(() => {
  return market.value.reviewStatus === 0 ? "建立市集" : "編輯市集";
});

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


const market = ref({
  marketId: marketId.value,
  marketNo: "",
  reviewStatus: 0,
  reviewNote: "",

  marketName: "",
  description: "",
  posterUrl: "",
  contactEmail: "",

  startDate: "",
  endDate: "",
  schedules: [],

  city: "",
  district: "",
  address: "",

  categoryIds: [],

  applicationStartDate: "",
  applicationEndDate: "",

  boothFee: null,
  boothLimit: null,
  boothWidth: null,
  boothDepth: null,
  boothLayoutUrl: "",

  recruitmentRequirements: "",
  boothNumbers: [],
});



// 審核未通過的市集不可進入編輯頁
// if (market.value.reviewStatus === 4) {
//     router.replace({
//         name: "organizer-market-detail",
//         params: {
//             id: marketId
//         }
//     });
// }

// Object.assign(form, {
//     marketName: market.value.marketName,
//     posterUrl: market.value.posterUrl,
//     description: market.value.description,
//     contactEmail: market.value.contactEmail,
//     categoryIds: [...market.value.categoryIds],

//     startDate: market.value.startDate,
//     endDate: market.value.endDate,

//     city: market.value.city,
//     district: market.value.district,
//     address: market.value.address,

//     applicationStartDate: market.value.applicationStartDate,
//     applicationEndDate: market.value.applicationEndDate,

//     boothFee: market.value.boothFee,
//     boothLimit: market.value.boothLimit,
//     boothWidth: market.value.boothWidth,
//     boothDepth: market.value.boothDepth,
//     boothLayoutUrl: market.value.boothLayoutUrl,

//     recruitmentRequirements:
//         market.value.recruitmentRequirements,
// });

const boothLayoutPreviewUrl = ref(market.value.boothLayoutUrl);

const boothLayoutFile = ref(null);
const boothLayoutError = ref("");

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

  boothLayoutPreviewUrl.value = URL.createObjectURL(file);
}

const booths = ref([]);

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

const activeTab = ref(
  //Detail點擊攤位配置設定，直接跳booth tab
  route.query.tab === "booth" || market.value.reviewStatus === 3
    ? "booth"
    : "basic",
);

// ====================
// 招募類別
// ====================

const categories = ref([]);
const categoriesLoading = ref(false);
const categoriesError = ref("");

const categoryGroups = computed(() => groupCategories(categories.value));

function getSelectedCategoryCount(group) {
  return group.categories.filter((category) =>
    form.categoryIds.includes(category.categoryId),
  ).length;
}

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

const posterPreviewUrl = ref(market.value.posterUrl);

const posterFile = ref(null);
const posterError = ref("");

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

  posterFile.value = file;
  posterPreviewUrl.value = URL.createObjectURL(file);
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

  // Edit 頁載入既有市集時，同時載入原本縣市的行政區
  if (form.city) {
    await loadDistricts(form.city);
  }
}

loadCities();

async function loadDistricts(cityName) {
  districts.value = [];

  const selectedCity = cities.value.find((city) => city.name === cityName);

  if (!selectedCity) return;

  const response = await fetch(
    `https://api.nlsc.gov.tw/other/ListTown/${selectedCity.code}`,
  );

  const xmlText = await response.text();
  const parser = new DOMParser();

  const xml = parser.parseFromString(xmlText, "text/xml");

  const items = xml.querySelectorAll("townItem");

  districts.value = Array.from(items).map((item) => ({
    code: item.querySelector("towncode").textContent,
    name: item.querySelector("townname").textContent,
  }));
}

async function handleCityChange() {
  form.district = "";
  await loadDistricts(form.city);
}

// ====================
// 離開頁面 / 草稿
// ====================

const showLeaveModal = ref(false);
const pendingNavigation = ref(null);

const initialFormSnapshot = ref("")
const initialBoothLayoutUrl = ref("");

function createFormSnapshot() {
  return JSON.stringify({
    ...form,

    // 配置圖另外追蹤
    boothLayoutUrl: undefined,

    schedules: schedules.value.map(schedule => ({
      scheduleDate: schedule.scheduleDate,
      startTime: schedule.startTime,
      endTime: schedule.endTime,
    })),
  });
}

function resetUnsavedChanges() {
  initialFormSnapshot.value = createFormSnapshot();

  initialBoothSnapshot.value = JSON.stringify(booths.value);
  initialBoothLayoutUrl.value = form.boothLayoutUrl;

  posterFile.value = null;
  boothLayoutFile.value = null;
}

initialFormSnapshot.value = createFormSnapshot();

const hasUnsavedChanges = computed(() => {
  return (
    createFormSnapshot() !== initialFormSnapshot.value ||
    JSON.stringify(booths.value) !== initialBoothSnapshot.value ||
    form.boothLayoutUrl !== initialBoothLayoutUrl.value ||
    posterFile.value !== null ||
    boothLayoutFile.value !== null
  );
});

onBeforeRouteLeave((to, from, next) => {
  // 刪除成功後，不需要提醒未儲存
  if (skipLeaveWarning.value || !hasUnsavedChanges.value) {
    next();
    return;
  }

  showLeaveModal.value = true;
  pendingNavigation.value = next;
});

onBeforeRouteUpdate((to, from, next) => {
  if (to.params.id === from.params.id) {
    next();
    return;
  }

  if (skipLeaveWarning.value || !hasUnsavedChanges.value) {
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
    (posterFile.value !== null || form.posterUrl !== "") &&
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
    form.applicationStartDate <= form.applicationEndDate &&
    form.applicationEndDate <= form.startDate &&
    Number.isFinite(form.boothFee) &&
    form.boothFee >= 0 &&
    Number.isInteger(form.boothLimit) &&
    form.boothLimit >= 1 &&
    Number.isFinite(form.boothWidth) &&
    form.boothWidth > 0 &&
    Number.isFinite(form.boothDepth) &&
    form.boothDepth > 0 &&
    form.recruitmentRequirements.trim() !== ""
  );
});

function submitEdit() {
  // 待審核、審核通過：只儲存攤位設定
  if (isBoothOnly.value) {
    showSubmitConfirmModal.value = true;
    return;
  }

  // 草稿、退回修改：驗證完整市集資料
  submitAttempted.value = true;

  if (!isFormValid.value) {
    showSubmitError(
      "市集資料尚未完成",
      "尚有必填欄位未填寫，或部分欄位格式不正確。請檢查基本資料、活動資訊及招商設定後，再次送出審核。"
    );
    return;
  }

  // 檢查攤位數量是否超過招募名額
  if (booths.value.length > Number(form.boothLimit)) {
    showSubmitError(
      "攤位數量超過招募名額",
      "已建立的攤位數量不可超過招募名額，請調整攤位數量後再送出審核。"
    );
    return;
  }

  // 驗證通過，顯示原本的送審確認 Modal
  showSubmitConfirmModal.value = true;
}

async function confirmSubmitEdit() {
  showSubmitConfirmModal.value = false;

  switch (market.value.reviewStatus) {

    // 草稿 → 送出審核
    case 0: {
      if (submittingMarket.value) return;

      submitMarketError.value = "";

      // 送審前先檢查資料是否完整
      if (!isFormValid.value) {
        submitAttempted.value = true;

        showSubmitError(
          "市集資料尚未完成",
          "尚有必填欄位未填寫，或部分欄位格式不正確，請再次確認。"
        );
        return;
      }

      // 檢查攤位數量是否超過招募名額
      if (
        form.boothLimit != null &&
        form.boothLimit !== "" &&
        booths.value.length > Number(form.boothLimit)
      ) {
        showSubmitError(
          "攤位數量超過招募名額",
          "已建立的攤位數量不可超過招募名額，請調整後再送出審核。"
        );
        return;
      }

      submittingMarket.value = true;

      try {
        // 1. 上傳新選擇的圖片
        await uploadMarketImages();

        // 2. 儲存最新草稿資料
        await updateMarketDraft(
          marketId.value,
          buildDraftPayload()
        );

        // 3. 正式送出審核
        await submitMarket(marketId.value);

        // 4. 更新本地狀態，避免離開頁面時出現未儲存警告
        market.value.reviewStatus = 1;
        resetUnsavedChanges();
        initialBoothSnapshot.value = JSON.stringify(booths.value);

        // 5. 返回我的市集
        await router.push({
          name: "organizer-markets",
        });
      } catch (error) {
        console.error("送出市集審核失敗：", error);

        handleSubmitError(error);
      } finally {
        submittingMarket.value = false;
      }
      break;
    }

    // 退回修改 → 重新送審
    case 2: {
      if (submittingMarket.value) return;

      submitMarketError.value = "";

      // 1. 檢查必填資料
      if (!isFormValid.value) {
        submitMarketError.value = "請先完成所有必填欄位";
        return;
      }

      // 2. 檢查攤位數量
      if (
        form.boothLimit != null &&
        form.boothLimit !== "" &&
        booths.value.length > Number(form.boothLimit)
      ) {
        submitMarketError.value =
          "已建立的攤位數量不可超過招募名額";
        return;
      }

      submittingMarket.value = true;

      try {
        // 3. 上傳新圖片
        await uploadMarketImages();

        // 4. 儲存最新修改
        await updateMarketDraft(
          marketId.value,
          buildDraftPayload()
        );

        // 5. 重新送出審核
        await submitMarket(marketId.value);

        // 6. 更新前端狀態
        market.value.reviewStatus = 1;
        market.value.reviewNote = null;

        resetUnsavedChanges();
        initialBoothSnapshot.value =
          JSON.stringify(booths.value);

        // 7. 返回我的市集
        await router.push({
          name: "organizer-markets",
        });

      } catch (error) {
        console.error("重新送審失敗：", error);

        handleSubmitError(error, "重新送審失敗，請稍後再試");
      } finally {
        submittingMarket.value = false;
      }

      break;
    }

    // 待審核、審核通過 → 只更新攤位設定
    case 1:
    case 3: {
      if (submittingMarket.value) return;

      submittingMarket.value = true;
      submitMarketError.value = "";

      try {
        const saved = await saveBoothSettings();

        if (!saved) {
          submitMarketError.value =
            boothNumberError.value || "儲存攤位設定失敗";
          return;
        }

        await router.push({
          name: "organizer-market-detail",
          params: { id: marketId.value },
          query: { tab: "booth" }
        });
      } catch (error) {
        submitMarketError.value =
          error?.message || "儲存攤位設定失敗";
      } finally {
        submittingMarket.value = false;
      }

      break;
    }
  }
}

// ====================
// 攤位編號設定
// ====================

// 單筆新增
const newBoothNumber = ref("");
const boothNumberError = ref("");
const savingBoothSettings = ref(false);
const boothSaveSuccess = ref("");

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

  if (booths.value.some((x) => x.boothNumber === boothNumber)) {
    boothNumberError.value = `攤位 ${boothNumber} 已經存在`;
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

async function saveBoothSettings() {
  if (
    savingBoothSettings.value ||
    marketLoading.value ||
    market.value.boothAssignmentStartedAt != null
  ) {
    return false;
  }

  boothNumberError.value = "";
  boothSaveSuccess.value = "";

  // 1. 驗證攤位編號

  const boothNumbers = booths.value.map(booth =>
    booth.boothNumber.trim()
  );

  if (boothNumbers.some(number => !number)) {
    boothNumberError.value = "攤位編號不可空白";
    return false;
  }

  const normalizedNumbers = boothNumbers.map(number =>
    number.toUpperCase()
  );

  if (new Set(normalizedNumbers).size !== normalizedNumbers.length) {
    boothNumberError.value = "攤位編號不可重複";
    return false;
  }

  if (
    booths.value.length > 0 &&
    (
      !Number.isInteger(Number(form.boothLimit)) ||
      Number(form.boothLimit) <= 0
    )
  ) {
    boothNumberError.value = "請先設定有效的招募名額";
    return false;
  }

  if (booths.value.length > Number(form.boothLimit)) {
    boothNumberError.value = "攤位數量不可超過招募名額";
    return false;
  }

  savingBoothSettings.value = true;

  let boothsSaved = false;
  let saveStep = "booths";

  try {
    // 1. 攤位編號有變動時才更新
    if (JSON.stringify(booths.value) !== initialBoothSnapshot.value) {
      saveStep = "booths";

      await updateMarketBooths(marketId.value, boothNumbers);

      boothsSaved = true;
      initialBoothSnapshot.value = JSON.stringify(booths.value);
    }

    // 2. 有新配置圖才上傳
    if (boothLayoutFile.value) {
      saveStep = "upload";

      const result = await uploadOrganizerImage(
        boothLayoutFile.value
      );

      if (!result?.url) {
        throw new Error("未取得圖片網址");
      }

      form.boothLayoutUrl = result.url;
      boothLayoutPreviewUrl.value = result.url;
      boothLayoutFile.value = null;
    }

    // 3. 配置圖網址有變動時才更新資料庫
    if (form.boothLayoutUrl !== initialBoothLayoutUrl.value) {
      saveStep = "layout";

      await updateMarketBoothLayout(
        marketId.value,
        form.boothLayoutUrl
      );

      initialBoothLayoutUrl.value = form.boothLayoutUrl;
    }

    boothSaveSuccess.value = "攤位設定儲存成功";
    return true;

  } catch (error) {
    console.error("儲存攤位設定失敗：", error);

    const message = error?.message || "請稍後再試";

    const stepMessages = {
      booths: "攤位編號更新失敗",
      upload: "攤位配置圖上傳失敗",
      layout: "攤位配置圖資料更新失敗"
    };

    const prefix = boothsSaved
      ? "攤位編號已儲存成功，但"
      : "";

    boothNumberError.value =
      `${prefix}${stepMessages[saveStep]}：${message}`;

    return false;
  } finally {
    savingBoothSettings.value = false;
  }
}


const initialBoothSnapshot = ref(
  JSON.stringify(booths.value)
);

const marketLoading = ref(true);
const marketLoadError = ref("");

function toDateInput(value) {
  return value ? String(value).slice(0, 10) : "";
}

function toTimeInput(value) {
  return value ? String(value).slice(0, 5) : "";
}

async function loadMarket() {
  marketLoading.value = true;
  marketLoadError.value = "";

  try {
    const data = await getOrganizerMarketById(marketId.value);
    console.log("Edit 市集 API 回傳資料：", data);
    console.log("攤位編號資料：", data.boothNumbers);

    // 審核未通過，或已開始安排攤位，不允許進入編輯頁
    if (
      data.reviewStatus === 4 ||
      data.boothAssignmentStartedAt != null
    ) {
      await router.replace({
        name: "organizer-market-detail",
        params: { id: marketId.value },
      });
      return;
    }

    market.value = data;

    // 待審核、審核通過：編輯頁只顯示攤位配置
    if ([1, 3].includes(data.reviewStatus)) {
      activeTab.value = "booth";
    }

    Object.assign(form, {
      marketName: data.marketName ?? "",
      posterUrl: data.posterUrl ?? "",
      description: data.description ?? "",
      contactEmail: data.contactEmail ?? "",

      categoryIds: [...(data.categoryIds ?? [])],

      startDate: toDateInput(data.startDate),
      endDate: toDateInput(data.endDate),

      city: data.city ?? "",
      district: data.district ?? "",
      address: data.address ?? "",

      applicationStartDate: toDateInput(data.applicationStartDate),
      applicationEndDate: toDateInput(data.applicationEndDate),

      boothFee: data.boothFee ?? null,
      boothLimit: data.boothLimit ?? null,
      boothWidth: data.boothWidth ?? null,
      boothDepth: data.boothDepth ?? null,

      recruitmentRequirements:
        data.recruitmentRequirements ?? "",

      boothLayoutUrl: data.boothLayoutUrl ?? "",
    });

    schedules.value = (data.schedules ?? []).map(item => ({
      scheduleDate: toDateInput(item.scheduleDate),
      startTime: toTimeInput(item.startTime),
      endTime: toTimeInput(item.endTime),
      startTimeTouched: false,
      endTimeTouched: false,
    }));

    // 確保活動日期內的每一天都有可編輯的時間欄位
    syncSchedules();

    // 載入攤位詳細資訊，保留攤商分配狀態
    booths.value = (data.booths ?? []).map(booth => ({
      marketBoothId: booth.marketBoothId,
      boothNumber: booth.boothNumber,
      vendorApplicationId: booth.vendorApplicationId,
      vendorName: booth.vendorName,
    }));

    posterPreviewUrl.value = form.posterUrl;
    boothLayoutPreviewUrl.value = form.boothLayoutUrl;

    // 載入既有縣市的行政區
    if (cities.value.length > 0 && form.city) {
      await loadDistricts(form.city);
    }

    // API 初始化完成後，將目前資料視為「尚未修改」
    resetUnsavedChanges();
    initialBoothSnapshot.value = JSON.stringify(booths.value);

  } catch (error) {
    console.error("載入市集失敗：", error);
    marketLoadError.value =
      error?.message || "載入市集失敗，請稍後再試。";
  } finally {
    marketLoading.value = false;
  }
}

watch(
  () => route.params.id,
  () => {
    loadMarket();
  },
  { immediate: true }
);

async function uploadMarketImages() {
  // 上傳市集海報
  if (posterFile.value) {
    const result = await uploadOrganizerImage(posterFile.value);

    if (!result?.url) {
      throw new Error("市集海報上傳失敗，未取得圖片網址");
    }

    form.posterUrl = result.url;
    posterPreviewUrl.value = result.url;

    // 圖片已成功上傳，避免重複上傳
    posterFile.value = null;
  }

  // 上傳攤位配置圖
  if (boothLayoutFile.value) {
    const result = await uploadOrganizerImage(boothLayoutFile.value);

    if (!result?.url) {
      throw new Error("攤位配置圖上傳失敗，未取得圖片網址");
    }

    form.boothLayoutUrl = result.url;
    boothLayoutPreviewUrl.value = result.url;

    // 圖片已成功上傳，避免重複上傳
    boothLayoutFile.value = null;
  }
}

function buildDraftPayload() {
  return {
    marketName: form.marketName.trim(),
    description: form.description?.trim() || null,
    posterUrl: form.posterUrl || null,
    contactEmail: form.contactEmail?.trim() || null,

    categoryIds: [...form.categoryIds],

    startDate: form.startDate || null,
    endDate: form.endDate || null,

    city: form.city || null,
    district: form.district || null,
    address: form.address?.trim() || null,

    applicationStartDate: form.applicationStartDate || null,
    applicationEndDate: form.applicationEndDate || null,

    boothFee:
      form.boothFee === "" ? null : form.boothFee,

    boothLimit:
      form.boothLimit === "" ? null : form.boothLimit,

    boothWidth:
      form.boothWidth === "" ? null : form.boothWidth,

    boothDepth:
      form.boothDepth === "" ? null : form.boothDepth,

    recruitmentRequirements:
      form.recruitmentRequirements?.trim() || null,

    schedules: schedules.value
      .filter(schedule =>
        schedule.startTime && schedule.endTime
      )
      .map(schedule => ({
        scheduleDate: schedule.scheduleDate,
        startTime: schedule.startTime,
        endTime: schedule.endTime,
      })),

    boothLayoutUrl: form.boothLayoutUrl || null,

    boothNumbers: booths.value.map(
      booth => booth.boothNumber.trim()
    ),
  };
}

const savingDraft = ref(false);
const saveDraftError = ref("");
const saveDraftSuccess = ref("");

// ====================
// 刪除市集草稿
// ====================

const showDeleteDraftModal = ref(false);
const deletingDraft = ref(false);
const deleteDraftError = ref("");
const skipLeaveWarning = ref(false);

function openDeleteDraftModal() {
  if (marketLoading.value || market.value.reviewStatus !== 0) return;

  deleteDraftError.value = "";
  showDeleteDraftModal.value = true;
}

function closeDeleteDraftModal() {
  if (deletingDraft.value) return;

  showDeleteDraftModal.value = false;
  deleteDraftError.value = "";
}

async function confirmDeleteDraft() {
  if (deletingDraft.value || market.value.reviewStatus !== 0) return;

  deletingDraft.value = true;
  deleteDraftError.value = "";

  try {
    await deleteMarketDraft(marketId.value);

    // 刪除成功後，允許直接離開
    skipLeaveWarning.value = true;
    showDeleteDraftModal.value = false;

    await router.replace({
      name: "organizer-markets",
    });
  } catch (error) {
    skipLeaveWarning.value = false;
    console.error("刪除草稿失敗：", error);

    deleteDraftError.value =
      error?.message || "刪除草稿失敗，請稍後再試";
  } finally {
    deletingDraft.value = false;
  }
}

const submittingMarket = ref(false);
const submitMarketError = ref("");

// 送審錯誤提示 Modal
const showSubmitErrorModal = ref(false);
const submitErrorTitle = ref("");
const submitErrorMessage = ref("");

function showSubmitError(title, message) {
  submitErrorTitle.value = title;
  submitErrorMessage.value = message;
  showSubmitErrorModal.value = true;
}

function closeSubmitErrorModal() {
  showSubmitErrorModal.value = false;
}

function handleSubmitError(error, defaultMessage = "市集送審失敗，請稍後再試") {
  const message =
    error?.data?.message ||
    error?.message ||
    defaultMessage;

  let title = "市集送審失敗";

  if (message.includes("刊登額度不足")) {
    title = "刊登額度不足";
  } else if (
    message.includes("必填") ||
    message.includes("資料不完整")
  ) {
    title = "市集資料尚未完成";
  } else if (
    message.includes("日期") ||
    message.includes("時間")
  ) {
    title = "市集日期或時間設定有誤";
  }

  showSubmitError(title, message);
}

async function saveDraft() {
  if (savingDraft.value || marketLoading.value) return;

  saveDraftError.value = "";
  saveDraftSuccess.value = "";

  if (![0, 2].includes(market.value.reviewStatus)) {
    saveDraftError.value = "只有草稿或退回修改狀態的市集可以儲存";
    return;
  }

  if (!form.marketName.trim()) {
    showSubmitError(
      "草稿資料尚未完成",
      "請先填寫市集名稱，再儲存草稿。"
    );
    return;
  }

  savingDraft.value = true;

  try {
    // 先上傳新選擇的圖片，取得圖片網址
    await uploadMarketImages();

    // 再將圖片網址及其他表單資料更新至資料庫
    await updateMarketDraft(
      marketId.value,
      buildDraftPayload()
    );

    resetUnsavedChanges();
    initialBoothSnapshot.value = JSON.stringify(booths.value);

    saveDraftSuccess.value =
      market.value.reviewStatus === 2
        ? "市集修改已儲存，尚未重新送審"
        : "草稿儲存成功";
  } catch (error) {
    console.error("儲存草稿失敗：", error);

    showSubmitError(
      "草稿儲存失敗",
      error?.data?.message ||
      error?.message ||
      "草稿儲存失敗，請稍後再試"
    );
  } finally {
    savingDraft.value = false;
  }
}


const hasBoothUnsavedChanges = computed(() => {
  return (
    JSON.stringify(booths.value) !== initialBoothSnapshot.value ||
    form.boothLayoutUrl !== initialBoothLayoutUrl.value ||
    boothLayoutFile.value !== null
  );
});

// ====================
// 依審核狀態顯示操作文字
// ====================

const submitButtonText = computed(() => {
  switch (market.value.reviewStatus) {
    case 0:
      return "送出審核";

    case 1:
      return "儲存攤位設定";

    case 2:
      return "重新送審";

    case 3:
      return "儲存攤位設定";

    case 4:
      return "審核未通過";

    default:
      return "儲存";
  }
});

const submitModalTitle = computed(() => {
  switch (market.value.reviewStatus) {
    case 0:
      return "確定送出審核？";

    case 1:
      return "確定儲存攤位設定？";

    case 2:
      return "確定重新送審？";

    case 3:
      return "確定儲存攤位設定？";

    default:
      return "確定儲存？";
  }
});

const submitModalDescription = computed(() => {
  switch (market.value.reviewStatus) {
    case 0:
      return "送出後，市集資料將交由平台人員進行審核。";

    case 1:
      return "儲存後將更新攤位編號與配置圖，市集仍維持待審核狀態。";

    case 2:
      return "修改後的市集資料將重新交由平台人員進行審核。";

    case 3:
      return "儲存後將更新本場市集的攤位配置與攤位編號。";

    default:
      return "";
  }
});

const confirmButtonText = computed(() => {
  switch (market.value.reviewStatus) {
    case 0:
      return "確定送出";

    case 1:
      return "確定儲存";

    case 2:
      return "確定重新送出";

    case 3:
      return "確定儲存";

    default:
      return "確定";
  }
});

//刪除攤位編號規則
function removeBooth(booth) {
  boothNumberError.value = "";

  if (booth.vendorApplicationId != null) {
    boothNumberError.value = `攤位 ${booth.boothNumber} 已分配給攤商，無法刪除`;
    return;
  }

  booths.value = booths.value.filter((x) => x !== booth);
}
</script>

<template>
  <section class="m-4 sm:m-6 max-w-7xl">
    <!--頁面標題-->
    <div>
      <div class="flex items-center gap-2 text-[12px] text-[#908878]">
        <RouterLink :to="{ name: 'organizer-dashboard' }"
          class="no-underline transition hover:text-[#626952] hover:no-underline">
          主辦專區
        </RouterLink>

        <span>/</span>

        <RouterLink :to="{ name: 'organizer-markets' }"
          class="no-underline transition hover:text-[#626952] hover:no-underline">
          我的市集
        </RouterLink>

        <span>/</span>

        <RouterLink :to="{
          name: 'organizer-market-edit',
          params: { id: market.marketId },
        }" class="no-underline transition hover:text-[#626952] hover:no-underline">
          {{ pageTitle }}
        </RouterLink>
      </div>

      <h1 class="mt-1 text-[24px] lg:text-[28px] font-semibold text-[#3f3b34]">
        {{ pageTitle }}
      </h1>

      <p class="mt-0 text-[13px] text-[#756f62]">
        {{ market.marketNo }}｜{{ market.marketName }}
      </p>
    </div>

    <!-- 退回修改：平台審核意見與補件期限 -->
    <div v-if="market.reviewStatus === 2" class="mt-6 rounded-[7px] border border-[#e8c8bd] bg-[#fff5f1] p-4 sm:p-5">
      <p class="text-[14px] font-semibold text-[#9a4f3d]">
        ⚠️ 平台審核意見
      </p>

      <p class="mt-2 whitespace-pre-line text-[14px] leading-7 text-[#625c50]">
        {{ market.reviewNote || "平台尚未提供審核意見" }}
      </p>

      <!-- 補件截止時間 -->
      <div class="mt-4 border-t border-[#e8c8bd] pt-3">
        <p class="text-[13px] font-semibold text-[#9a4f3d]">
          <i class="fa-regular fa-clock mr-1"></i>
          補件截止時間：
          {{
            market.correctionDeadline
              ? formatDateTime(market.correctionDeadline)
              : "尚未設定"
          }}
        </p>
      </div>

      <p class="mt-3 text-[12px] text-[#908878]">
        請於補件截止時間前完成修改並重新送出審核，逾期將無法重新送審。
      </p>
    </div>

    <!-- 平台退回修改原因 -->
    <!-- <div v-if="market.reviewStatus === 2" class="mb-6 rounded-xl border border-amber-200 bg-amber-50 p-5">
            <div class="flex items-start gap-3">
                <span class="text-xl">⚠️</span>

                <div class="flex-1">
                    <h3 class="mb-2 text-base font-semibold text-amber-900">
                        市集審核退回修改
                    </h3>

                    <p class="mb-2 text-sm text-amber-800">
                        平台人員已審核您的市集，請依照以下原因修改資料，
                        完成後重新送出審核。
                    </p>

                    <div class="rounded-lg border border-amber-200 bg-white p-4">
                        <p class="mb-1 text-xs font-semibold text-amber-700">
                            平台退回原因
                        </p>

                        <p class="whitespace-pre-wrap text-sm leading-relaxed text-gray-800">
                            {{ market.reviewNote || "平台尚未提供退回原因" }}
                        </p>
                    </div>
                </div>
            </div>
        </div> -->

    <!-- Tab -->
    <div class="mt-6 border-b border-[#ded6c8]">
      <div class="flex gap-1 overflow-x-auto overflow-y-hidden">
        <button v-for="tab in visibleTabs" :key="tab.key" type="button"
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

          <p v-if="submitAttempted && !posterFile && !form.posterUrl" class="mt-1 text-[12px] text-red-600">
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

                <span class="mb-3 rounded-full bg-[#eef0e8]
                                   px-2.5 py-0.5
                                   text-[11px] font-medium
                                   text-[#626952]">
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
                  title="刪除攤位" @click="removeBooth(booth)">
                  <i class="fa-solid fa-xmark text-[10px]"></i>
                </button>
              </div>
            </div>
          </div>
        </div>

        <!-- 儲存攤位設定 -->
        <div v-if="[1, 3].includes(market.reviewStatus)" class="mt-6 flex justify-end border-t border-[#eee7dc] pt-5">
          <p v-if="boothSaveSuccess" class="text-[13px] text-[#626952]">
            {{ boothSaveSuccess }}
          </p>
          <button type="button"
            class="inline-flex min-h-10 items-center justify-center gap-2 rounded-md px-5 py-2 text-[14px] font-medium text-white transition hover:opacity-90"
            :class="hasBoothUnsavedChanges
              ? 'border-[var(--orange)] bg-[var(--orange)] text-white hover:opacity-90'
              : 'border-[#cfc6b5] bg-[#f5f1e8] text-[#625c50] hover:bg-[var(--orange)]'
              " :disabled="savingBoothSettings || marketLoading" @click="saveBoothSettings">
            <i class="fa-regular fa-floppy-disk"></i>
            {{ savingBoothSettings ? "儲存中..." : "儲存攤位設定" }}
          </button>
        </div>
      </div>
    </div>

    <!-- 頁面操作 -->
    <div class="mt-6">
      <div class="flex flex-wrap items-center justify-between gap-3">

        <!-- 只有草稿可以刪除 -->
        <button v-if="market.reviewStatus === 0 && !marketLoading" type="button" class="rounded-md border border-[#c77c72] bg-white px-5 py-2.5
             text-[14px] font-medium text-[#a45148]
             transition hover:bg-[#fff1ee]" @click="openDeleteDraftModal">
          <i class="fa-regular fa-trash-can mr-1"></i>
          刪除草稿
        </button>

        <div v-else></div>

        <div v-if="[0, 2].includes(market.reviewStatus)" class="flex flex-wrap items-center justify-end gap-3">
          <p v-if="saveDraftError" class="mb-3 text-[13px] text-red-600">
            {{ saveDraftError }}
          </p>

          <p v-if="saveDraftSuccess" class="mb-3 text-[13px] text-[#626952]">
            {{ saveDraftSuccess }}
          </p>

          <RouterLink :to="market.reviewStatus === 0
            ? { name: 'organizer-markets' }
            : {
              name: 'organizer-market-detail',
              params: { id: market.marketId }
            }
            " class="rounded-md border border-[#cfc6b5]
         bg-white px-5 py-2.5 text-[14px]
         text-[#625c50] transition
         hover:bg-[#f5f1e8]">
            {{
              market.reviewStatus === 0
                ? "返回我的市集"
                : "返回詳情"
            }}
          </RouterLink>
          <button v-if="[0, 2].includes(market.reviewStatus)" type="button" :disabled="savingDraft || marketLoading"
            class="rounded-md border border-[#626952]
           bg-white px-5 py-2.5 text-[14px]
           font-medium text-[#626952]
           transition hover:bg-[#f4f5ef]
           disabled:cursor-not-allowed disabled:opacity-50" @click="saveDraft">
            {{
              savingDraft
                ? "儲存中..."
                : market.reviewStatus === 2
                  ? "儲存修改"
                  : "儲存草稿"
            }}
          </button>



          <p v-if="submitMarketError" role="alert" class="self-center text-[13px] text-red-600">
            {{ submitMarketError }}
          </p>
          <button type="button" class="rounded-md bg-[var(--orange)]
                   px-5 py-2.5 text-[14px]
                   font-medium text-white
                   transition hover:opacity-90" @click="submitEdit">
            {{ submitButtonText }}
          </button>
        </div>
      </div>
    </div>
  </section>

  <!-- 離開頁面確認 -->
  <BaseModal :show="showLeaveModal" @close="continueEditing">
    <div class="p-6">
      <h2 class="text-lg font-semibold">尚未儲存變更</h2>

      <p class="mt-2 text-[13px] text-[#756f62]">
        目前的修改尚未儲存，離開後這些變更將會遺失。
      </p>

      <div class="mt-6 flex justify-end gap-3">
        <button type="button" class="rounded-md border border-[#d8d0be] px-4 py-2 text-[13px]" @click="continueEditing">
          繼續編輯
        </button>

        <button type="button" class="rounded-md bg-[var(--orange)] px-4 py-2 text-[13px] text-white"
          @click="leaveWithoutSaving">
          不儲存並離開
        </button>
      </div>
    </div>
  </BaseModal>

  <!-- 送出審核確認 -->
  <BaseModal :show="showSubmitConfirmModal" @close="showSubmitConfirmModal = false">
    <div class="p-6">
      <h2 class="text-lg font-semibold">
        {{ submitModalTitle }}
      </h2>

      <p class="mt-2 text-[13px] text-[#756f62]">
        {{ submitModalDescription }}
      </p>

      <p v-if="market.reviewStatus === 2" class="mt-2 text-[13px] text-[#908878]">
        重新送出後，審核狀態將變更為待審核。
      </p>

      <div class="mt-6 flex justify-end gap-3">
        <button type="button" class="rounded-md border border-[#d8d0be] px-4 py-2 text-[13px]"
          @click="showSubmitConfirmModal = false">
          取消
        </button>

        <button type="button" class="rounded-md bg-[var(--orange)]
           px-4 py-2 text-[13px] text-white" @click="confirmSubmitEdit">
          {{ confirmButtonText }}
        </button>
        <p v-if="submitMarketError" class="mb-3 text-sm text-red-600">
          {{ submitMarketError }}
        </p>
      </div>
    </div>
  </BaseModal>

  <!-- 刪除草稿確認 -->
  <BaseModal :show="showDeleteDraftModal" @close="closeDeleteDraftModal">
    <div class="p-6">
      <h2 class="text-lg font-semibold text-[#a45148]">
        確定刪除這筆市集草稿？
      </h2>

      <p class="mt-3 text-[14px] text-[#625c50]">
        市集名稱：{{ market.marketName }}
      </p>

      <p class="mt-2 text-[13px] leading-6 text-[#756f62]">
        刪除後，這筆市集草稿及相關設定將無法復原。
        如果只是想暫時離開，可以選擇「返回我的市集」。
      </p>

      <p v-if="deleteDraftError" role="alert" class="mt-3 text-[13px] text-red-600">
        {{ deleteDraftError }}
      </p>

      <div class="mt-6 flex justify-end gap-3">
        <button type="button" :disabled="deletingDraft" class="rounded-md border border-[#d8d0be] px-4 py-2
               text-[13px] disabled:opacity-50" @click="closeDeleteDraftModal">
          保留草稿
        </button>

        <button type="button" :disabled="deletingDraft" class="rounded-md bg-[#a45148] px-4 py-2
               text-[13px] font-medium text-white
               transition hover:opacity-90 disabled:cursor-not-allowed
               disabled:opacity-50" @click="confirmDeleteDraft">
          {{ deletingDraft ? "刪除中..." : "確定刪除" }}
        </button>
      </div>
    </div>
  </BaseModal>
  <!-- 送審錯誤提示 -->
  <BaseModal :show="showSubmitErrorModal" @close="closeSubmitErrorModal">
    <div class="p-6">
      <div class="flex items-center gap-3">
        <div class="flex h-10 w-10 shrink-0 items-center justify-center
               rounded-full bg-[#fff1ee] text-[#a45148]">
          <i class="fa-solid fa-circle-exclamation text-[18px]"></i>
        </div>

        <h2 class="text-lg font-semibold text-[#3f3b34]">
          {{ submitErrorTitle }}
        </h2>
      </div>

      <p class="mt-4 text-[14px] leading-7 text-[#625c50]">
        {{ submitErrorMessage }}
      </p>

      <div class="mt-6 flex justify-end">
        <button type="button" class="rounded-md bg-[var(--orange)]
               px-5 py-2 text-[13px] font-medium
               text-white transition hover:opacity-90" @click="closeSubmitErrorModal">
          我知道了
        </button>
      </div>
    </div>
  </BaseModal>

</template>

<style scoped></style>
