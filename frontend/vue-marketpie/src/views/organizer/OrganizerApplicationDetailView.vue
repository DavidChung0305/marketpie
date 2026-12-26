<script setup>
import { computed, ref, watch } from "vue";
import { useRoute } from "vue-router";
import {
  getOrganizerApplicationById,
  getOrganizerApplicationDocuments,
  markOrganizerApplicationAsRead,
  reviewOrganizerApplication,
} from "@/services/organizerApplicationService";

import BaseModal from "@/components/BaseModal.vue";
import { formatDate, formatDateTime, formatDateRange } from "@/utils/dateUtils";
import { ApiError } from "@/services/http";

const route = useRoute();

// ========================================
// 報名資料
// ========================================
const application = ref(null);

const isLoading = ref(false);
const loadError = ref("");

async function loadApplication() {
  const id = Number(route.params.id);

  application.value = null;
  loadError.value = "";

  if (!Number.isSafeInteger(id) || id <= 0) {
    loadError.value = "無效的報名編號";
    return;
  }

  isLoading.value = true;

  try {
    // 取得報名詳情
    application.value = await getOrganizerApplicationById(id);
    // 取得這筆報名的應附文件
    await loadApplicationDocuments(id);

    // 尚未閱讀才標記已讀
    if (application.value && !application.value.isRead) {
      try {
        await markOrganizerApplicationAsRead(id);
        application.value.isRead = true;
      } catch (error) {
        console.error("標記已讀失敗：", error);
      }
    }
  } catch (error) {
    console.error("取得報名詳情失敗：", error);
    loadError.value = "無法取得報名資料，請稍後再試";
  } finally {
    isLoading.value = false;
  }
}

// 進入頁面或切換報名 ID 時重新載入
watch(
  () => route.params.id,
  () => loadApplication(),
  { immediate: true }
);


// ========================================
// 審核狀態
// ========================================

const selectedReviewStatus = ref("");
const reviewNote = ref("");

const applicationStatusMap = {
  0: "待審核",
  1: "審核通過",
  2: "未通過審核",
  3: "逾時未繳費",
};

const applicationStatusClassMap = {
  0: "bg-[#f3e8d8] text-[#8b684d]",
  1: "bg-[#edf1e7] text-[#626952]",
  2: "bg-[#f8e7e3] text-[#a94f3d]",
  3: "bg-[#f8e7e3] text-[#a94f3d]",
};

const displayApplicationStatus = computed(() => {
  const item = application.value;

  if (!item) return "—";

  if (item.reviewStatus === 1) {
    if (item.paymentStatus === 1) return "已付款";
    if (item.paymentStatus === 2) return "已退款";
    return "待繳費";
  }

  return applicationStatusMap[item.reviewStatus] ?? "狀態待確認";
});

const displayApplicationStatusClass = computed(() => {
  const item = application.value;

  if (!item) return "bg-[#f3e8d8] text-[#8b684d]";

  if (item.reviewStatus === 1) {
    if (item.paymentStatus === 1) {
      return "bg-[#edf1e7] text-[#626952]";
    }

    if (item.paymentStatus === 2) {
      return "bg-[#f8e7e3] text-[#a94f3d]";
    }

    return "bg-[#f3e8d8] text-[#8b684d]";
  }

  return applicationStatusClassMap[item.reviewStatus]
    ?? "bg-[#f3e8d8] text-[#8b684d]";
});

const reviewStatusOptions = [
  {
    label: "不通過",
    value: 2,
  },
  {
    label: "通過",
    value: 1,
  },
];

const reviewResultMap = {
  1: "審核通過",
  2: "審核不通過",
};

const applicationReviewResult = computed(() => {
  const status = application.value?.reviewStatus;

  switch (status) {
    case 0:
      return "尚未審核";
    case 1:
    case 3:
      return "審核通過";
    case 2:
      return "審核不通過";
    default:
      return "狀態待確認";
  }
});

// ========================================
// 審核 Modal
// ========================================

const showReviewConfirm = ref(false);
const showReviewSuccess = ref(false);
const showReviewAlert = ref(false);
const reviewAlertMessage = ref("");
const isReviewSubmitting = ref(false);

function showAlert(message) {
  reviewAlertMessage.value = message;
  showReviewAlert.value = true;
}

function submitReview() {
  if (selectedReviewStatus.value === "") {
    showAlert("請選擇審核結果");
    return;
  }

  if (selectedReviewStatus.value === 2 && reviewNote.value.trim() === "") {
    showAlert("不通過時請填寫審核意見");
    return;
  }

  showReviewConfirm.value = true;
}

// ========================================
// 確認審核
// ========================================
function getReviewErrorMessage(error) {
  if (!(error instanceof ApiError)) {
    return "網路連線失敗，請確認網路狀態後再試";
  }

  switch (error.status) {
    case 400:
      return error.data?.message ||
        error.data?.title ||
        "審核資料不正確，請檢查後再試";

    case 401:
      return "登入已失效，請重新登入";

    case 403:
      return "沒有主辦方操作權限";

    case 404:
      return "找不到此報名資料";

    case 409:
      return error.data?.message ||
        "報名狀態衝突，請重新整理後再試";

    default:
      return "審核失敗，請稍後再試";
  }
}
async function confirmReview() {
  if (!application.value || isReviewSubmitting.value) return;

  isReviewSubmitting.value = true;

  try {
    const id = application.value.id;

    await reviewOrganizerApplication(id, {
      reviewStatus: selectedReviewStatus.value,
      reviewNote: reviewNote.value.trim(),
    });

    // 重新取得後端最新資料
    await loadApplication();

    showReviewConfirm.value = false;
    showReviewSuccess.value = true;

  } catch (error) {
    console.error("審核攤商失敗：", error);

    showReviewConfirm.value = false;
    showAlert(getReviewErrorMessage(error));

  } finally {
    isReviewSubmitting.value = false;
  }
}

// ========================================
// 付款資訊
// ========================================

const paymentText = computed(() => {
  const item = application.value;

  if (!item) return "—";

  switch (item.paymentStatus) {
    case 0:
      return "未付款";
    case 1:
      return "已付款";
    case 2:
      return "已退款";
    default:
      return "-";
  }
});

const paymentStatusClass = computed(() => {
  const status = application.value?.paymentStatus;

  switch (status) {
    case 1:
      return "text-[#626952]";
    case 2:
      return "text-[#a94f3d]";
    default:
      return "text-[#8b684d]";
  }
});

// ========================================
// 攤位資訊
// Detail 只顯示結果
// 實際安排移到 OrganizerBoothAssignmentView
// ========================================

const boothText = computed(() => {
  const item = application.value;

  if (!item) return "—";

  if (item.boothNumber) {
    return item.boothNumber;
  }

  if (item.reviewStatus === 1 && item.paymentStatus === 1) {
    return "尚未公布";
  }

  return "尚未安排";
});

// ========================================
// 金額格式
// ========================================

function formatMoney(value) {
  if (value === null || value === undefined || value === "") {
    return "尚未提供";
  }

  const number = Number(value);

  return Number.isFinite(number)
    ? `NT$ ${number.toLocaleString("zh-TW")}`
    : "尚未提供";
}

// ========================================
// 攤商品牌資料
// ========================================

// 使用報名當下的攤商快照
const applicationSnapshot = computed(
  () => application.value?.snapshot ?? null,
);

const vendorPhotos = computed(
  () => applicationSnapshot.value?.photos ?? [],
);

const vendorProducts = computed(
  () => applicationSnapshot.value?.products ?? [],
);

const snapshotBrand = computed(
  () => applicationSnapshot.value?.brand ?? application.value?.vendorName ?? "—",
);

const snapshotOwner = computed(
  () => applicationSnapshot.value?.owner ?? application.value?.contactName ?? "—",
);

const snapshotPhone = computed(
  () => applicationSnapshot.value?.phone ?? application.value?.contactPhone ?? "—",
);

const snapshotEmail = computed(
  () => applicationSnapshot.value?.email ?? application.value?.email ?? "—",
);

const snapshotDescription = computed(
  () => applicationSnapshot.value?.description ?? application.value?.vendorDescription ?? "",
);

const snapshotWeb = computed(
  () => applicationSnapshot.value?.web ?? application.value?.vendorWeb ?? "",
);

//限制只能使用http:// 或 https://網站
const safeSnapshotWeb = computed(() => {
  const web = snapshotWeb.value?.trim();

  if (!web) return "";

  try {
    const url = new URL(web);

    return ["http:", "https:"].includes(url.protocol)
      ? url.href
      : "";
  } catch {
    return "";
  }
});

const snapshotLogo = computed(
  () => applicationSnapshot.value?.logo ?? application.value?.vendorLogoUrl ?? "",
);

// ========================================
// 報名分類應附文件
// 從主辦方文件 API 取得
// ========================================

const applicationDocuments = ref(null);
const documentsLoading = ref(false);
const documentsError = ref("");

async function loadApplicationDocuments(applicationId) {
  documentsLoading.value = true;
  documentsError.value = "";
  applicationDocuments.value = null;

  try {
    const documents = await getOrganizerApplicationDocuments(applicationId);

    if (!Array.isArray(documents)) {
      throw new Error("文件 API 回傳格式不正確");
    }

    applicationDocuments.value = documents;
  } catch (error) {
    console.error("取得報名文件失敗：", error);

    documentsError.value = "無法取得攤商文件，請稍後再試";
  } finally {
    documentsLoading.value = false;
  }
}

const documentStatusMap = {
  uploaded: "已上傳",
  expired: "已過期",
  missing: "未上傳",
};

const documentProblems = computed(() =>
  (applicationDocuments.value ?? []).filter(
    (item) => item.isRequired && item.status !== "uploaded",
  ),
);

// 後端目前可能回傳 /api/... 相對網址
function documentHref(fileUrl) {
  if (!fileUrl) return "";

  const base = import.meta.env.VITE_API_BASE_URL || window.location.origin;

  const url = new URL(fileUrl, base);

  return ["http:", "https:"].includes(url.protocol) ? url.href : "";
}
</script>

<template>
  <section class="m-6 max-w-7xl">
    <!-- ========================================
             返回
        ======================================== -->
    <RouterLink :to="{ name: 'organizer-applications' }" class="text-[15px] text-[#8d8574] hover:text-[#c86132]">
      ← 返回報名管理
    </RouterLink>

    <!-- ========================================
             報名資料
        ======================================== -->
    <div v-if="isLoading" class="mt-6 text-center text-[#8d8574]">
      報名資料載入中...
    </div>

    <div v-else-if="loadError" class="mt-6 text-center text-[#a94f3d]">
      {{ loadError }}
    </div>

    <div v-else-if="application">
      <!-- ========================================
                 頁面標題
            ======================================== -->
      <div class="mt-6 flex items-start justify-between gap-4">
        <div>
          <h1 class="text-2xl font-semibold text-[#403e37] lg:text-[28px]">
            攤商報名詳細
          </h1>

          <p class="mt-2 text-[14px] text-[#8d8574]">
            報名編號
            {{ application.applicationNo }}
          </p>
        </div>

        <span class="shrink-0 rounded-full px-3 py-1 text-[13px]" :class="displayApplicationStatusClass">
          {{ displayApplicationStatus }}
        </span>
      </div>

      <!-- ========================================
                 報名基本資料
            ======================================== -->
      <div class="mt-6 rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-6">
        <h2 class="text-xl font-semibold text-[#403e37]">報名基本資料</h2>

        <!-- ========================================
                     攤商 + 市集
                ======================================== -->
        <div class="mt-5 grid grid-cols-1 gap-8 lg:grid-cols-2">
          <!-- 報名攤商 -->
          <div>
            <p class="text-[14px] text-[#989382]">報名攤商</p>


            <!-- Logo 與品牌名稱 -->
            <div class="mt-3 flex items-center gap-4">
              <img v-if="snapshotLogo" :src="snapshotLogo" :alt="snapshotBrand"
                class="h-14 w-14 shrink-0 rounded-full border border-[#e2dacd] object-cover" />

              <div v-else
                class="flex h-14 w-14 shrink-0 items-center justify-center rounded-full bg-[#eee9df] text-lg font-semibold text-[#786d5e]">
                {{ snapshotBrand?.charAt(0) || "攤" }}
              </div>

              <h3 class="min-w-0 truncate text-[18px] font-semibold text-[#403e37]">
                {{ snapshotBrand }}
              </h3>
            </div>

            <!-- 報名類別：獨立顯示在下方 -->
            <div class="mt-5">
              <p class="text-[13px] text-[#8d8574]">報名類別</p>

              <div class="mt-2 flex flex-wrap gap-2">
                <span v-if="application.categoryName"
                  class="rounded-full border border-[#d8d0be] bg-[#f4f1e8] px-3 py-1 text-[12px] font-medium text-[#626952]">
                  {{ application.categoryName }}
                </span>

                <span v-else class="text-[13px] text-[#989382]">
                  尚未提供
                </span>
              </div>
            </div>

          </div>

          <!-- 報名市集 -->
          <div>
            <p class="text-[14px] text-[#989382]">報名市集</p>

            <h3 class="mt-3 text-[18px] font-semibold text-[#403e37]">
              {{ application.marketName }}
            </h3>

            <p class="mt-1 text-[13px] text-[#8d8574]">
              市集編號 {{ application.marketNo || "尚未提供" }}
            </p>

            <!-- 日期 -->
            <p class="mt-3 flex items-start gap-2 text-[14px] text-[#625e55]">
              <i class="fa-regular fa-calendar mt-[3px] w-4 text-center text-[#8d8574]"></i>

              <span>
                {{
                  application.marketStartDate
                    ? formatDateRange(
                      application.marketStartDate,
                      application.marketEndDate
                    )
                    : "尚未提供"
                }}
              </span>
            </p>

            <!-- 地址 -->
            <p class="mt-2 flex items-start gap-2 text-[14px] text-[#625e55]">
              <i class="fa-solid fa-location-dot mt-[3px] w-4 text-center text-[#8d8574]"></i>

              <span class="break-words">
                {{ application.marketAddress || "尚未提供" }}
              </span>
            </p>
          </div>
        </div>

        <!-- ========================================
                     商品說明
                ======================================== -->
        <div class="mt-6 border-t border-[#e2dacd] pt-5">
          <p class="text-[14px] text-[#989382]">商品說明</p>

          <p class="mt-2 whitespace-pre-line break-words text-[16px] leading-6">
            {{ application.productDescription || "尚未提供" }}
          </p>
        </div>

        <!-- ========================================
                     用電 + 特殊需求
                ======================================== -->
        <div class="mt-5 grid grid-cols-1 gap-6 lg:grid-cols-2">
          <!-- 用電需求 -->
          <div>
            <p class="text-[14px] text-[#989382]">用電需求</p>

            <p class="mt-2 text-[16px]">
              {{ application.needElectricity ? "需要" : "不需要" }}
            </p>

            <p v-if="application.needElectricity && application.electricityNote"
              class="mt-2 whitespace-pre-line text-[14px] text-[#777665]">
              {{ application.electricityNote }}
            </p>
          </div>

          <!-- 特殊需求 -->
          <div>
            <p class="text-[14px] text-[#989382]">特殊需求</p>

            <p class="mt-2 whitespace-pre-line break-words text-[16px]">
              {{ application.specialRequest || "無" }}
            </p>
          </div>
        </div>
        <div class="mt-6 border-t border-[#e2dacd] pt-4 text-[13px] text-[#8d8574]">
          <i class="fa-regular fa-clock mr-1.5"></i>
          報名時間：
          <span class="text-[#625e55]">
            {{ formatDateTime(application.createdTime) }}
          </span>
        </div>
      </div>

      <!-- ========================================
                 攤商聯絡資訊
            ======================================== -->
      <div class="mt-6 rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-6">
        <h2 class="text-xl font-semibold">攤商聯絡資訊</h2>

        <p class="mt-2 text-[14px] text-[#8d8574]">
          {{
            applicationSnapshot?.backfilled
              ? "此筆為舊報名紀錄，部分資料可能與報名當時不同。"
              : applicationSnapshot
                ? "以下為攤商報名時提供的聯絡資訊。"
                : "目前顯示攤商最新的聯絡資訊。"
          }}
        </p>

        <div class="mt-5 grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-3">
          <!-- 聯絡人 -->
          <div>
            <p class="text-[14px] text-[#989382]">聯絡人</p>

            <p class="mt-1 break-words text-[16px]">
              {{ snapshotOwner || "尚未提供" }}
            </p>
          </div>

          <!-- 聯絡電話 -->
          <div>
            <p class="text-[14px] text-[#989382]">聯絡電話</p>

            <p class="mt-1 break-words text-[16px]">
              {{ snapshotPhone || "尚未提供" }}
            </p>
          </div>

          <!-- Email -->
          <div>
            <p class="text-[14px] text-[#989382]">Email</p>

            <p class="mt-1 break-all text-[16px]">
              {{ snapshotEmail || "尚未提供" }}
            </p>
          </div>
        </div>
      </div>

      <!-- ========================================
                 品牌與攤位介紹
            ======================================== -->
      <div class="mt-6 rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-6">
        <h2 class="text-xl font-semibold">品牌與攤位介紹</h2>
        <p v-if="applicationSnapshot" class="mt-1 text-sm text-[#8d8574]">
          {{
            applicationSnapshot.backfilled
              ? "此報名資料為歷史補建快照，可能與實際報名當下不同。"
              : "以下為攤商送出報名時的資料。"
          }}
        </p>

        <!-- 品牌介紹 -->
        <div class="mt-5">
          <p class="text-[14px] text-[#989382]">品牌介紹</p>

          <p class="mt-2 whitespace-pre-line break-words text-[16px] leading-6">
            {{ snapshotDescription || "尚未提供品牌介紹" }}
          </p>
        </div>

        <!-- 品牌網站 -->
        <div v-if="snapshotWeb" class="mt-5">
          <p class="text-[14px] text-[#989382]">品牌網站</p>

          <a v-if="safeSnapshotWeb" :href="safeSnapshotWeb" target="_blank" rel="noopener noreferrer"
            class="mt-2 inline-block break-all text-[16px] text-[#c86132] hover:underline">
            {{ snapshotWeb }}
          </a>

          <p v-else class="mt-2 break-all text-[16px] text-[#625e55]">
            {{ snapshotWeb }}
          </p>
        </div>

        <!-- 攤位照片 -->
        <div class="mt-6 border-t border-[#e2dacd] pt-5">
          <p class="text-[14px] text-[#989382]">攤位照片</p>

          <div v-if="vendorPhotos.length" class="mt-3 grid grid-cols-1 gap-4 sm:grid-cols-3">
            <a v-for="(photo, index) in vendorPhotos" :key="`${index}-${photo}`" :href="photo" target="_blank"
              rel="noopener noreferrer">
              <img :src="photo" :alt="`${snapshotBrand}攤位照片 ${index + 1}`" loading="lazy"
                class="aspect-[4/3] w-full rounded-lg object-cover" />
            </a>
          </div>

          <p v-else class="mt-3 text-[16px] text-[#8d8574]">尚未提供攤位照片</p>
        </div>

        <!-- 商品資料 -->
        <div class="mt-6 border-t border-[#e2dacd] pt-5">
          <p class="text-[14px] text-[#989382]">商品資料</p>

          <div v-if="vendorProducts.length" class="mt-3 grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
            <article v-for="(product, index) in vendorProducts" :key="index"
              class="overflow-hidden rounded-lg border border-[#e2dacd]">
              <a v-if="product.picture" :href="product.picture" target="_blank" rel="noopener noreferrer">
                <img :src="product.picture" :alt="product.name" loading="lazy"
                  class="aspect-[4/3] w-full object-cover" />
              </a>

              <div class="p-4">
                <h4 class="font-semibold">
                  {{ product.name }}
                </h4>

                <p class="mt-1 text-[#c86132]">
                  {{ formatMoney(product.price) }}
                </p>

                <p class="mt-2 whitespace-pre-line break-words text-[16px]">
                  {{ product.description || "尚未提供商品介紹" }}
                </p>
              </div>
            </article>
          </div>

          <p v-else class="mt-3 text-[16px] text-[#8d8574]">尚未提供商品資料</p>
        </div>
      </div>

      <!-- ========================================
                 報名分類應附文件
            ======================================== -->
      <div class="mt-6 rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-6">
        <h2 class="text-xl font-semibold">報名分類應附文件</h2>

        <p class="mt-2 text-[14px] text-[#8d8574]">
          {{
            applicationSnapshot?.backfilled
              ? "此筆為舊報名紀錄，文件資料可能與實際報名當時不同；「已上傳」不代表已通過審核。"
              : applicationSnapshot
                ? "以下為攤商送出報名時的文件資料；「已上傳」不代表已通過審核。"
                : "目前顯示攤商最新的文件資料；「已上傳」不代表已通過審核。"
          }}
        </p>

        <!-- Loading -->
        <p v-if="documentsLoading" class="mt-4">文件載入中…</p>

        <!-- Error -->
        <p v-else-if="documentsError" role="alert" class="mt-4 text-[#a94f3d]">
          {{ documentsError }}
        </p>

        <!-- 尚未載入 -->
        <p v-else-if="applicationDocuments === null" class="mt-4 text-[16px] text-[#8d8574]">
          尚未載入文件資料
        </p>

        <!-- 無文件 -->
        <p v-else-if="applicationDocuments.length === 0" class="mt-4 text-[16px] text-[#8d8574]">
          此報名分類沒有應附文件。
        </p>

        <template v-else>
          <!-- 文件問題 -->
          <p v-if="documentProblems.length" class="mt-4 rounded-md bg-[#f8e7e3] p-3 text-[16px] text-[#a94f3d]">
            有 {{ documentProblems.length }}
            份必附文件未上傳、已過期或狀態待確認， 請於審核前確認。
          </p>

          <!-- 文件 -->
          <article v-for="doc in applicationDocuments" :key="doc.documentTypeId"
            class="mt-4 rounded-lg border border-[#e2dacd] p-4">
            <div class="flex flex-wrap items-center gap-2">
              <h3 class="font-semibold">
                {{ doc.name }}
              </h3>

              <span class="mb-3 text-[13px] text-[#8d8574]">
                {{ doc.isRequired ? "必附" : "選附" }}
              </span>

              <span class="ml-auto text-[14px]" :class="doc.status === 'uploaded'
                ? 'text-[#626952]'
                : 'text-[#a94f3d]'
                ">
                {{ documentStatusMap[doc.status] || "狀態待確認" }}
              </span>
            </div>

            <p v-if="doc.description" class="mt-2 text-[16px] text-[#8d8574]">
              {{ doc.description }}
            </p>

            <dl class="mt-3 grid grid-cols-1 gap-3 text-[16px] sm:grid-cols-3">
              <!-- 字號 -->
              <div v-if="doc.needNumber">
                <dt class="text-[#989382]">字號／保單號碼</dt>

                <dd class="m-0 mt-1 break-all">
                  {{ doc.documentNo || "尚未提供" }}
                </dd>
              </div>

              <!-- 有效期限 -->
              <div v-if="doc.needExpiry">
                <dt class="text-[#989382]">有效期限</dt>

                <dd class="m-0 mt-1">
                  {{ formatDate(doc.expiryDate) || "尚未提供" }}
                </dd>
              </div>

              <!-- 上傳日期 -->
              <div>
                <dt class="text-[#989382]">上傳日期</dt>

                <dd class="m-0 mt-1">
                  {{ formatDate(doc.uploadedTime) || "—" }}
                </dd>
              </div>
            </dl>

            <!-- 查看文件 -->
            <a v-if="documentHref(doc.fileUrl)" :href="documentHref(doc.fileUrl)" target="_blank"
              rel="noopener noreferrer" class="mt-3 inline-block break-all text-[#c86132] hover:underline">
              {{ doc.fileName || "查看文件" }}
              （{{ doc.fileType === "pdf" ? "PDF" : "圖片" }}）
            </a>

            <p v-else class="mt-3 text-[14px] text-[#8d8574]">無可查看的檔案</p>
          </article>
        </template>
      </div>

      <!-- ========================================
                 付款與攤位資訊
                 審核通過才顯示
            ======================================== -->
      <div v-if="[1, 3].includes(application.reviewStatus)"
        class="mt-6 rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-6">
        <h2 class="text-xl font-semibold">付款與攤位資訊</h2>

        <p class="mt-2 text-[14px] text-[#8d8574]">
          查看此攤商的付款狀態與最終攤位資訊。
        </p>

        <div class="mt-5 grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-4">
          <!-- 攤位費 -->
          <div>
            <p class="text-[14px] text-[#989382]">攤位費</p>

            <p class="mt-1 text-[16px]">
              {{ formatMoney(application.marketBoothFee) }}
            </p>
          </div>

          <!-- 付款狀態 -->
          <div>
            <p class="text-[14px] text-[#989382]">付款狀態</p>

            <p class="mt-1 text-[16px] font-medium" :class="paymentStatusClass">
              {{ paymentText }}
            </p>
          </div>

          <!-- 付款時間 -->
          <div>
            <p class="text-[14px] text-[#989382]">付款時間</p>

            <p class="mt-1 text-[16px]">
              {{
                application.paymentStatus === 1
                  ? (application.paidTime
                    ? formatDateTime(application.paidTime)
                    : "尚未提供")
                  : "—"
              }}
            </p>
          </div>

          <!-- 攤位編號 -->
          <div>
            <p class="text-[14px] text-[#989382]">攤位編號</p>

            <p class="mt-1 text-[16px] font-medium" :class="application.boothNumber ? 'text-[#626952]' : 'text-[#8b684d]'
              ">
              {{ boothText }}
            </p>
          </div>
        </div>
      </div>

      <!-- ========================================
                 審核區
                 尚未審核
            ======================================== -->
      <div v-if="application.reviewStatus === 0" class="mt-6 rounded-lg border border-[#e2dacd] bg-white p-6">
        <div class="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
          <h2 class="text-[20px] font-semibold">審核攤商</h2>

          <div class="flex gap-2">
            <button v-for="status in reviewStatusOptions" :key="status.value" type="button"
              class="rounded-md border px-5 py-2 text-[15px] transition" :class="selectedReviewStatus === status.value
                ? 'bg-[#c86132] text-white border-[#c86132]'
                : 'bg-[#fffdf7] text-[#777665] border-[#d8cdbd] hover:bg-[#f3e8d8]'
                " @click="selectedReviewStatus = status.value">
              {{ status.label }}
            </button>
          </div>
        </div>

        <div class="mt-4">
          <label class="text-[14px] text-[#777665]"> 審核意見 </label>

          <textarea v-model="reviewNote" rows="4" maxlength="200" placeholder="輸入審核意見..."
            class="mt-2 w-full resize-none rounded-md border border-[#d8cdbd] bg-[#fffdf7] p-3 text-[16px] outline-none focus:border-[#c86132]"></textarea>
        </div>

        <div class="mt-5 flex justify-center">
          <button type="button" class="rounded-md bg-[#c86132] px-20 py-2 text-[15px] text-white hover:opacity-90"
            @click="submitReview">
            送出
          </button>
        </div>
      </div>

      <!-- ========================================
                 審核結果
            ======================================== -->
      <div v-else class="mt-6 rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-6">
        <h2 class="text-[20px] font-semibold">審核結果</h2>

        <div class="mt-4 grid grid-cols-1 gap-6 sm:grid-cols-2">
          <div>
            <p class="text-[14px] text-[#989382]">審核結果</p>

            <p class="mt-1 text-[16px]">
              {{ applicationReviewResult }}
            </p>
          </div>

          <div>
            <p class="text-[14px] text-[#989382]">審核時間</p>

            <p class="mt-1 text-[16px]">
              {{ formatDateTime(application.reviewTime) || "尚未提供" }}
            </p>
          </div>
        </div>

        <div class="mt-5">
          <p class="text-[14px] text-[#989382]">審核意見</p>

          <p class="mt-2 whitespace-pre-line break-words text-[16px]">
            {{ application.reviewNote || "無" }}
          </p>
        </div>
      </div>
    </div>

    <!-- ========================================
             找不到資料
        ======================================== -->
    <div v-else
      class="mt-6 rounded-lg border border-dashed border-[#d8cdbd] bg-[#fffdf7] px-5 py-10 text-center text-[15px] text-[#8d8574]">
      查無此報名資料
    </div>

    <!-- ========================================
             審核提示 Modal
        ======================================== -->
    <BaseModal :show="showReviewAlert" @close="showReviewAlert = false">
      <div class="text-center">
        <h2 class="text-xl font-semibold">資料尚未完成</h2>

        <p class="mt-4 text-[16px] text-[#777665]">
          {{ reviewAlertMessage }}
        </p>

        <button type="button" class="mt-6 rounded-md bg-[#c86132] px-8 py-2 text-[15px] text-white hover:opacity-90"
          @click="showReviewAlert = false">
          返回填寫
        </button>
      </div>
    </BaseModal>

    <!-- ========================================
             審核再次確認 Modal
        ======================================== -->
    <BaseModal :show="showReviewConfirm" @close="showReviewConfirm = false">
      <h2 class="text-xl font-semibold">確認審核結果</h2>

      <p class="mt-2 text-[14px] text-[#8d8574]">請再次確認以下審核內容。</p>

      <div class="mt-6 rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-5">
        <!-- 攤商 -->
        <div>
          <p class="text-[14px] text-[#989382]">攤商</p>

          <p class="mt-1 text-[16px] font-semibold">
            {{ snapshotBrand }}
          </p>
        </div>

        <!-- 審核結果 -->
        <div class="mt-5">
          <p class="text-[14px] text-[#989382]">審核結果</p>

          <p class="mt-1 text-[16px]">
            {{ reviewResultMap[selectedReviewStatus] }}
          </p>
        </div>

        <!-- 審核意見 -->
        <div class="mt-5">
          <p class="text-[14px] text-[#989382]">審核意見</p>

          <p class="mt-1 break-words text-[16px] leading-6">
            {{ reviewNote || "無" }}
          </p>
        </div>
      </div>

      <div class="mt-6 flex justify-end gap-3">
        <button type="button"
          class="rounded-md border border-[#d8cdbd] px-5 py-2 text-[15px] text-[#777665] hover:bg-[#f3e8d8]"
          @click="showReviewConfirm = false">
          返回修改
        </button>

        <button type="button" :disabled="isReviewSubmitting"
          class="rounded-md bg-[#c86132] px-5 py-2 text-[15px] text-white hover:opacity-90 disabled:cursor-not-allowed disabled:opacity-50"
          @click="confirmReview">
          {{ isReviewSubmitting ? "審核送出中..." : "確認送出" }}
        </button>
      </div>
    </BaseModal>

    <!-- ========================================
             審核完成 Modal
        ======================================== -->
    <BaseModal :show="showReviewSuccess" @close="showReviewSuccess = false">
      <div class="text-center">
        <div class="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-[#e2e8d9] text-[#738262]">
          ✓
        </div>

        <h2 class="mt-5 text-xl font-semibold">審核完成</h2>

        <p class="mt-3 text-[16px] text-[#777665]">
          {{ snapshotBrand }}
          的報名已完成審核。
        </p>

        <div class="mt-2 text-[16px]">
          審核結果：

          <span class="font-semibold">
            {{ reviewResultMap[selectedReviewStatus] }}
          </span>
        </div>

        <button type="button" class="mt-6 rounded-md bg-[#c86132] px-8 py-2 text-[15px] text-white hover:opacity-90"
          @click="showReviewSuccess = false">
          完成
        </button>
      </div>
    </BaseModal>
  </section>
</template>

<style scoped></style>
