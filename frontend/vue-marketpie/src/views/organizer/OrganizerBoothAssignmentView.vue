<script setup>
import { computed, ref, onMounted, onUnmounted } from "vue";
import { useRoute, useRouter, onBeforeRouteLeave } from "vue-router";
import BaseModal from "@/components/BaseModal.vue";
import {
  getOrganizerBoothAssignments,
  startOrganizerBoothAssignment,
  saveOrganizerBoothAssignments,
  publishOrganizerBoothAssignments,
} from "@/services/organizerBoothAssignmentService";

const route = useRoute();
const router = useRouter();

const marketId = Number(route.params.marketId);

// ======================================================
// 攤位安排資料（由 API 取得）
// ======================================================

const market = ref({
  marketId,
  marketName: "",
  startDate: "",
  endDate: "",
  address: "",
  boothLayoutUrl: null,

  boothAssignmentStartedAt: null,
  boothAssignmentPublishedAt: null,
});

const vendors = ref([]);
const booths = ref([]);

const isLoading = ref(true);
const loadError = ref("");

// 讀取攤位安排資料
async function loadBoothAssignment() {
  isLoading.value = true;
  loadError.value = "";

  try {
    const data = await getOrganizerBoothAssignments(marketId);

    market.value = {
      marketId: data.marketId,
      marketName: data.marketName,
      startDate: data.startDate?.slice(0, 10) ?? "",
      endDate: data.endDate?.slice(0, 10) ?? "",
      address: data.address ?? "",
      boothLayoutUrl: data.boothLayoutUrl,

      boothAssignmentStartedAt: data.boothAssignmentStartedAt ?? null,
      boothAssignmentPublishedAt: data.boothAssignmentPublishedAt ?? null,
    };

    vendors.value = data.vendors ?? [];
    booths.value = data.booths ?? [];

    hasUnsavedChanges.value = false;
  } catch (error) {
    console.error("讀取攤位安排失敗：", error);

    loadError.value =
      error instanceof Error
        ? error.message
        : "讀取攤位安排失敗";

    throw error;
  } finally {
    isLoading.value = false;
  }
}


// 確認開始安排攤位
async function confirmStartAssignment() {
  if (
    !isBoothConfiguring.value ||
    isStartingAssignment.value ||
    isSaving.value
  ) {
    return;
  }

  isStartingAssignment.value = true;
  startAssignmentError.value = "";

  try {
    await startOrganizerBoothAssignment(marketId);

    // 後端成功後，重新取得資料庫的最新狀態
    await loadBoothAssignment();

    if (!isBoothAssigning.value) {
      throw new Error("無法確認攤位安排狀態，請重新整理頁面");
    }

    showStartConfirm.value = false;
  } catch (error) {
    console.error("開始安排攤位失敗：", error);

    startAssignmentError.value =
      error instanceof Error
        ? error.message
        : "開始安排攤位失敗，請稍後再試";
  } finally {
    isStartingAssignment.value = false;
  }
}

// ======================================================
// UI 狀態
// ======================================================

const keyword = ref("");

const draggedApplicationId = ref(null);
const dragOverBoothId = ref(null);

const selectedApplicationId = ref(null);

const showLayoutModal = ref(false);
const showCompleteConfirm = ref(false);
const showCompleteSuccess = ref(false);

// 開始安排攤位
const showStartConfirm = ref(false);
const isStartingAssignment = ref(false);
const startAssignmentError = ref("");

const hasUnsavedChanges = ref(false);
const isSaving = ref(false);
const isPublishing = ref(false);
const saveError = ref("");

// 是否顯示離開確認視窗
const showLeaveConfirm = ref(false);

// 儲存並離開時的狀態
const isSavingAndLeaving = ref(false);

// 暫存路由守衛的決定函式
let resolveLeave = null;

// 使用者嘗試離開頁面
onBeforeRouteLeave(() => {
  if (
    isSaving.value ||
    isSavingAndLeaving.value ||
    isPublishing.value
  ) {
    return false;
  }

  if (!hasUnsavedChanges.value) {
    return true;
  }

  showLeaveConfirm.value = true;

  return new Promise((resolve) => {
    resolveLeave = resolve;
  });
});

// 結束離開確認
function finishLeave(shouldLeave) {
  showLeaveConfirm.value = false;

  if (resolveLeave) {
    const resolve = resolveLeave;
    resolveLeave = null;
    resolve(shouldLeave);
  }
}

// 取消離開
function cancelLeave() {
  if (isSavingAndLeaving.value) return;

  finishLeave(false);
}

// 不儲存，直接離開
function discardAndLeave() {
  if (isSavingAndLeaving.value) return;

  finishLeave(true);
}

// 儲存並離開
async function saveAndLeave() {
  if (isSavingAndLeaving.value || isSaving.value) return;

  isSavingAndLeaving.value = true;

  try {
    const saved = await saveAssignments();

    if (!saved || hasUnsavedChanges.value) {
      throw new Error("攤位安排尚未成功儲存");
    }

    finishLeave(true);
  } catch (error) {
    console.error("儲存失敗：", error);
    alert("儲存失敗，請稍後再試。");
  } finally {
    isSavingAndLeaving.value = false;
  }
}

// 關閉分頁或重新整理
function handleBeforeUnload(event) {
  if (
    !hasUnsavedChanges.value &&
    !isSaving.value &&
    !isPublishing.value
  ) {
    return;
  }

  event.preventDefault();
  event.returnValue = "";
}

onMounted(() => {
  window.addEventListener("beforeunload", handleBeforeUnload);

  loadBoothAssignment().catch(() => {
    // 錯誤已由 loadBoothAssignment 設定到 loadError
  });
});

onUnmounted(() => {
  window.removeEventListener("beforeunload", handleBeforeUnload);

  // 若導航被中斷，避免 Promise 一直等待
  if (resolveLeave) {
    resolveLeave(false);
    resolveLeave = null;
  }
});

// ======================================================
// Computed
// ======================================================

// 尚未開始安排攤位
const isBoothConfiguring = computed(() =>
  !market.value.boothAssignmentStartedAt &&
  !market.value.boothAssignmentPublishedAt
);

// 已開始安排，但尚未正式公布
const isBoothAssigning = computed(() =>
  !!market.value.boothAssignmentStartedAt &&
  !market.value.boothAssignmentPublishedAt
);

// 已正式公布
const isBoothPublished = computed(() =>
  !!market.value.boothAssignmentPublishedAt
);

// 是否允許編輯攤位安排
const canEditAssignments = computed(() =>
  isBoothAssigning.value &&
  !isSaving.value &&
  !isStartingAssignment.value &&
  !isPublishing.value
);

// 已經被安排的 applicationId
const assignedApplicationIds = computed(() => {
  const validApplicationIds = new Set(
    vendors.value.map((vendor) => vendor.applicationId),
  );

  return [
    ...new Set(
      booths.value
        .map((booth) => booth.vendorApplicationId)
        .filter(
          (applicationId) =>
            applicationId != null &&
            validApplicationIds.has(applicationId),
        ),
    ),
  ];
});
// 尚未安排的攤商
const unassignedVendors = computed(() => {
  let result = vendors.value.filter(
    (vendor) => !assignedApplicationIds.value.includes(vendor.applicationId),
  );

  const q = keyword.value.trim().toLowerCase();

  if (q) {
    result = result.filter((vendor) => {
      return (
        vendor.vendorName.toLowerCase().includes(q) ||
        vendor.applicationNo.toLowerCase().includes(q) ||
        vendor.categoryName.toLowerCase().includes(q)
      );
    });
  }

  return result;
});

// 已安排數
const assignedCount = computed(() => {
  return assignedApplicationIds.value.length;
});

// 尚未安排數
const waitingCount = computed(() => {
  return Math.max(0, vendors.value.length - assignedCount.value);
});

// 可用攤位
const availableCount = computed(() => {
  return booths.value.filter((booth) => booth.vendorApplicationId == null)
    .length;
});

// 是否全部安排完成
const allAssigned = computed(() => {
  return vendors.value.length > 0 && waitingCount.value === 0;
});

// 安排進度
const progressPercent = computed(() => {
  if (!vendors.value.length) return 0;

  return Math.round((assignedCount.value / vendors.value.length) * 100);
});

// 目前點選的攤商
const selectedVendor = computed(() => {
  return vendors.value.find(
    (vendor) => vendor.applicationId === selectedApplicationId.value,
  );
});

// ======================================================
// Helper
// ======================================================

function getVendor(applicationId) {
  return vendors.value.find((vendor) => vendor.applicationId === applicationId);
}

function getVendorInitial(vendor) {
  return vendor?.vendorName?.trim()?.charAt(0) || "攤";
}

function boothVendor(booth) {
  if (booth.vendorApplicationId == null) return null;

  return getVendor(booth.vendorApplicationId);
}

// ======================================================
// 選擇攤商
// ======================================================

function selectVendor(vendor) {
  if (!canEditAssignments.value) return;

  selectedApplicationId.value =
    selectedApplicationId.value === vendor.applicationId
      ? null
      : vendor.applicationId;
}

// ======================================================
// Drag & Drop
// ======================================================

function startVendorDrag(vendor) {
  if (!canEditAssignments.value) return;
  draggedApplicationId.value = vendor.applicationId;

  selectedApplicationId.value = vendor.applicationId;
}

function endVendorDrag() {
  draggedApplicationId.value = null;
  dragOverBoothId.value = null;
}

function boothDragEnter(booth) {
  // 已有人的攤位仍可顯示 hover，
  // drop 時再決定交換
  dragOverBoothId.value = booth.marketBoothId;
}

function boothDragLeave(booth) {
  if (dragOverBoothId.value === booth.marketBoothId) {
    dragOverBoothId.value = null;
  }
}

// 把攤商放到攤位
function dropVendorToBooth(booth) {
  if (!canEditAssignments.value) return;


  const applicationId = draggedApplicationId.value;

  dragOverBoothId.value = null;

  if (!applicationId) return;

  assignVendorToBooth(applicationId, booth);
}

// ======================================================
// 點選模式
// ======================================================

function clickBooth(booth) {
  if (!canEditAssignments.value) return;

  // 有選擇攤商時
  if (selectedApplicationId.value) {
    assignVendorToBooth(selectedApplicationId.value, booth);

    return;
  }

  // 沒選攤商，但攤位有人
  // 點擊後選擇該攤商，方便移動
  if (booth.vendorApplicationId != null) {
    selectedApplicationId.value = booth.vendorApplicationId;
  }
}

// ======================================================
// 核心安排邏輯
// ======================================================

function assignVendorToBooth(applicationId, targetBooth) {
  //儲存期間禁止修改攤位
  if (!canEditAssignments.value) return;

  const vendor = getVendor(applicationId);

  if (!vendor) return;

  // 找出這個攤商目前在哪一個攤位
  const currentBooth = booths.value.find(
    (booth) => booth.vendorApplicationId === applicationId,
  );

  // 點到自己原本的位置，不處理
  if (
    currentBooth &&
    currentBooth.marketBoothId === targetBooth.marketBoothId
  ) {
    selectedApplicationId.value = null;
    draggedApplicationId.value = null;

    return;
  }

  // ==========================================
  // 目標攤位已有人
  // → 交換兩個攤商的位置
  // ==========================================

  if (targetBooth.vendorApplicationId != null) {
    const targetApplicationId = targetBooth.vendorApplicationId;

    // 如果拖進來的攤商原本也有攤位
    // → 直接交換
    if (currentBooth) {
      currentBooth.vendorApplicationId = targetApplicationId;

      targetBooth.vendorApplicationId = applicationId;
    }

    // 如果拖進來的是「待安排攤商」
    // → 原本的人退回待安排
    else {
      targetBooth.vendorApplicationId = applicationId;
    }
  }

  // ==========================================
  // 目標攤位是空的
  // ==========================================
  else {
    // 原本已有位置
    // → 清空舊位置
    if (currentBooth) {
      currentBooth.vendorApplicationId = null;
    }

    targetBooth.vendorApplicationId = applicationId;
  }

  selectedApplicationId.value = null;
  draggedApplicationId.value = null;

  hasUnsavedChanges.value = true;
}

// ======================================================
// 移除攤位安排
// ======================================================

function removeAssignment(booth) {
  //儲存期間禁止修改攤位
  if (!canEditAssignments.value) return;
  if (booth.vendorApplicationId == null) return;

  booth.vendorApplicationId = null;

  selectedApplicationId.value = null;

  hasUnsavedChanges.value = true;
}

// ======================================================
// 儲存
// ======================================================

async function saveAssignments({ forPublish = false } = {}) {
  if (
    !isBoothAssigning.value ||
    isSaving.value ||
    isStartingAssignment.value ||
    (isPublishing.value && !forPublish)
  ) {
    return false;
  }

  isSaving.value = true;
  saveError.value = "";

  const payload = booths.value.map((booth) => ({
    marketBoothId: booth.marketBoothId,
    vendorApplicationId: booth.vendorApplicationId,
  }));

  // 記錄本次送出的安排，避免儲存期間的修改被誤認為已儲存
  const submittedSnapshot = JSON.stringify(payload);

  try {
    await saveOrganizerBoothAssignments(marketId, payload);

    const currentSnapshot = JSON.stringify(
      booths.value.map((booth) => ({
        marketBoothId: booth.marketBoothId,
        vendorApplicationId: booth.vendorApplicationId,
      })),
    );

    // 只有目前畫面與本次儲存內容一致，才標示為已儲存
    hasUnsavedChanges.value =
      currentSnapshot !== submittedSnapshot;

    return true;
  } catch (error) {
    console.error("儲存攤位安排失敗：", error);

    saveError.value =
      error instanceof Error ? error.message : "儲存失敗，請稍後再試";

    hasUnsavedChanges.value = true;

    return false;
  } finally {
    isSaving.value = false;
  }
}

// ======================================================
// 完成整場攤位安排
// ======================================================

function submitCompleteAssignment() {
  //避免儲存期間重複點擊「完成攤位安排」
  if (!canEditAssignments.value) return;

  if (!allAssigned.value) {
    alert(`目前還有 ${waitingCount.value} 位攤商尚未安排攤位`);

    return;
  }

  showCompleteConfirm.value = true;
}

async function confirmCompleteAssignment() {
  if (!canEditAssignments.value || isPublishing.value) return;

  if (!allAssigned.value) {
    alert(`目前還有 ${waitingCount.value} 位攤商尚未安排攤位`);
    return;
  }

  isPublishing.value = true;

  try {
    // 1. 先儲存攤位安排
    const saved = await saveAssignments({ forPublish: true });

    if (!saved || hasUnsavedChanges.value) {
      throw new Error(
        saveError.value || "攤位安排尚未成功儲存，無法正式公布"
      );
    }

    // 2. 呼叫正式公布 API
    await publishOrganizerBoothAssignments(marketId);

    // 3. 重新載入最新資料
    await loadBoothAssignment();

    if (!isBoothPublished.value) {
      throw new Error("無法確認正式公布狀態，請重新整理頁面");
    }

    // 4. 顯示成功訊息
    showCompleteConfirm.value = false;
    showCompleteSuccess.value = true;

  } catch (error) {
    console.error("正式公布攤位失敗：", error);
    alert(error.message || "正式公布失敗，請稍後再試");
  } finally {
    isPublishing.value = false;
  }
}

// ======================================================
// 返回
// ======================================================

function goBack() {
  router.push({
    name: "organizer-applications",
    query: {
      marketId,
    },
  });
}

function goToBoothSection() {
  router.push({
    name: "organizer-market-detail",
    params: {
      id: marketId,
    },
    hash: "#booth-section",
  });
}
</script>

<template>
  <div class="min-h-screen bg-[#f7f4ed]">
    <div class="mx-auto max-w-[1500px] px-4 py-6 sm:px-6 lg:px-8">
      <!-- API 載入中 -->
      <div v-if="isLoading" class="rounded-xl border border-[#e2dacd] bg-[#fffdf7] p-10 text-center text-[#777165]">
        正在載入攤位安排資料...
      </div>

      <!-- API 讀取失敗 -->
      <div v-else-if="loadError" class="rounded-xl border border-[#e2dacd] bg-[#fffdf7] p-10 text-center">
        <p class="text-[#c86132]">{{ loadError }}</p>

        <button type="button" class="mt-4 rounded-md bg-[#626952] px-5 py-2 text-white"
          @click="loadBoothAssignment().catch(() => { })">
          重新載入
        </button>
      </div>

      <template v-else>
        <!-- ==================================================
                 Header
            =================================================== -->
        <div class="rounded-xl border border-[#e2dacd] bg-[#fffdf7] p-5 sm:p-6">
          <div class="flex flex-col gap-4 lg:flex-row lg:items-start lg:justify-between">
            <!-- 左側：市集資訊 -->
            <div class="contents lg:block">
              <div class="order-1 flex flex-wrap items-center justify-between gap-5 lg:hidden">
                <button type="button" class="text-[13px] text-[#777165] hover:text-[#c86132]" @click="goBack">
                  ← 返回報名管理
                </button>

                <button type="button" class="text-[13px] text-[#626952] hover:text-[#c86132]" @click="goToBoothSection">
                  前往查看市集 →
                </button>
              </div>

              <div class="order-2">
                <p class="text-[13px] font-medium text-[#989382]">
                  {{ market.marketName }}
                </p>

                <h1 class="mt-1 text-2xl font-semibold text-[#403e37]">
                  攤位安排
                </h1>

                <p class="mt-2 max-w-[700px] text-[14px] leading-6 text-[#777165]">
                  對照攤位配置圖，將已確認參加的攤商拖曳至對應攤位。
                  也可以先點選攤商，再點選要安排的攤位。
                </p>
              </div>
            </div>

            <!-- 右側：導覽連結 + 操作按鈕 -->
            <div class="order-3 flex flex-col gap-4 lg:shrink-0 lg:items-end">
              <!-- lg 以上才顯示的導覽連結 -->
              <div class="hidden items-center gap-5 lg:flex">
                <button type="button" class="text-[13px] text-[#777165] hover:text-[#c86132]" @click="goBack">
                  ← 返回報名管理
                </button>

                <button type="button" class="text-[13px] text-[#626952] hover:text-[#c86132]" @click="goToBoothSection">
                  前往查看市集 →
                </button>
              </div>

              <!-- 操作按鈕 -->
              <div class="flex flex-wrap gap-2 lg:justify-end">
                <button type="button"
                  class="rounded-md border border-[#d8cdbd] bg-white px-4 py-2 text-[14px] text-[#625c50] hover:bg-[#faf8f3]"
                  @click="showLayoutModal = true">
                  放大配置圖
                </button>

                <!-- 配置階段：確認開始安排 -->
                <button v-if="isBoothConfiguring" type="button"
                  class="rounded-md bg-[#c86132] px-5 py-2 text-[14px] font-medium text-white hover:opacity-90 disabled:cursor-not-allowed disabled:opacity-60"
                  :disabled="isStartingAssignment" @click="startAssignmentError = ''; showStartConfirm = true">
                  {{ isStartingAssignment ? "處理中..." : "確認開始安排攤位" }}
                </button>

                <!-- 安排階段：儲存草稿 -->
                <button v-else-if="isBoothAssigning" type="button"
                  class="rounded-md bg-[#626952] px-5 py-2 text-[14px] font-medium text-white hover:opacity-90 disabled:cursor-not-allowed disabled:opacity-60"
                  :disabled="isSaving || isStartingAssignment || isPublishing" @click="saveAssignments">
                  {{ isSaving ? "儲存中..." : "儲存安排" }}
                </button>

                <!-- 公布階段：唯讀提示 -->
                <span v-else
                  class="rounded-md border border-[#d8cdbd] bg-[#f3efe7] px-4 py-2 text-[13px] text-[#777165]">
                  {{ isBoothPublished ? "攤位安排已公布" : "攤位安排狀態異常" }}
                </span>
              </div>
            </div>
          </div>

          <!-- 市集資料 -->
          <div
            class="mt-5 grid grid-cols-1 gap-3 border-t border-[#ebe4d8] pt-4 text-[13px] sm:grid-cols-2 lg:grid-cols-3">
            <div>
              <span class="text-[#989382]"> 市集日期 </span>

              <p class="mt-1 text-[#4d4a42]">
                {{ market.startDate }}
                ～
                {{ market.endDate }}
              </p>
            </div>

            <div>
              <span class="text-[#989382]"> 市集地址 </span>

              <p class="mt-1 text-[#4d4a42]">
                {{ market.address }}
              </p>
            </div>

            <div>
              <span class="text-[#989382]"> 儲存狀態 </span>

              <div class="mt-1">
                <p class="font-medium" :class="saveError || hasUnsavedChanges
                  ? 'text-[#c86132]'
                  : 'text-[#626952]'
                  ">
                  {{
                    isSaving
                      ? "儲存中..."
                      : saveError
                        ? "儲存失敗"
                        : hasUnsavedChanges
                          ? "有尚未儲存的變更"
                          : "已儲存"
                  }}
                </p>

                <p v-if="saveError" class="mt-1 text-[12px] text-[#c86132]">
                  {{ saveError }}
                </p>
              </div>
            </div>
          </div>
        </div>

        <!-- ==================================================
                 統計
            =================================================== -->
        <div class="mt-4 grid grid-cols-2 gap-3 lg:grid-cols-4">
          <div class="rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-4">
            <p class="text-[12px] text-[#989382]">確認參加</p>

            <p class="mt-1 text-2xl font-semibold text-[#403e37]">
              {{ vendors.length }}
            </p>
          </div>

          <div class="rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-4">
            <p class="text-[12px] text-[#989382]">已安排</p>

            <p class="mt-1 text-2xl font-semibold text-[#626952]">
              {{ assignedCount }}
            </p>
          </div>

          <div class="rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-4">
            <p class="text-[12px] text-[#989382]">待安排</p>

            <p class="mt-1 text-2xl font-semibold text-[#c86132]">
              {{ waitingCount }}
            </p>
          </div>

          <div class="rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-4">
            <p class="text-[12px] text-[#989382]">空攤位</p>

            <p class="mt-1 text-2xl font-semibold text-[#403e37]">
              {{ availableCount }}
            </p>
          </div>
        </div>

        <!-- 進度 -->
        <div class="mt-4 rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-4">
          <div class="flex items-center justify-between gap-3">
            <span class="text-[13px] text-[#777165]"> 攤位安排進度 </span>

            <span class="text-[13px] font-semibold text-[#626952]">
              {{ assignedCount }} / {{ vendors.length }} （{{
                progressPercent
              }}%）
            </span>
          </div>

          <div class="mt-3 h-2 overflow-hidden rounded-full bg-[#ece8df]">
            <div class="h-full rounded-full bg-[#626952] transition-all" :style="{
              width: `${progressPercent}%`,
            }"></div>
          </div>
        </div>

        <!-- ==================================================
                 工作區
            =================================================== -->
        <div class="mt-5 grid grid-cols-1 gap-5 xl:grid-cols-[360px_minmax(0,1fr)]">
          <!-- ==============================================
                     左：待安排攤商
                =============================================== -->
          <aside class="rounded-xl border border-[#e2dacd] bg-[#fffdf7]">
            <div class="border-b border-[#ebe4d8] p-4">
              <div class="flex items-center justify-between">
                <div>
                  <h2 class="text-[17px] font-semibold text-[#403e37]">
                    待安排攤商
                  </h2>

                  <p class="mt-1 text-[12px] text-[#989382]">
                    拖曳攤商至右側攤位
                  </p>
                </div>

                <span class="rounded-full bg-[#f3e8dc] px-2.5 py-1 text-[12px] font-medium text-[#a95a36]">
                  {{ waitingCount }}
                </span>
              </div>

              <!-- 搜尋 -->
              <div class="relative mt-4">
                <input v-model="keyword" type="text" placeholder="搜尋攤商、編號、類別"
                  class="w-full rounded-md border border-[#d8d0be] bg-white px-3 py-2.5 text-[13px] text-[#403e37] outline-none focus:border-[#626952]" />
              </div>
            </div>

            <!-- 攤商列表 -->
            <div class="max-h-[850px] overflow-y-auto p-3">
              <div v-if="unassignedVendors.length === 0" class="px-4 py-12 text-center">
                <template v-if="keyword.trim()">
                  <div class="text-[28px] text-[#9da58d]">⌕</div>

                  <p class="mt-2 text-[14px] font-medium text-[#626952]">
                    找不到符合條件的攤商
                  </p>

                  <button type="button" class="mt-3 text-[12px] text-[#c86132] hover:underline" @click="keyword = ''">
                    清除搜尋條件
                  </button>
                </template>

                <template v-else-if="vendors.length === 0">
                  <div class="text-[28px] text-[#9da58d]">—</div>

                  <p class="mt-2 text-[14px] font-medium text-[#626952]">
                    目前沒有已付款的攤商
                  </p>
                </template>

                <template v-else>
                  <div class="text-[28px] text-[#9da58d]">✓</div>

                  <p class="mt-2 text-[14px] font-medium text-[#626952]">
                    所有攤商都已安排
                  </p>
                </template>
              </div>

              <div v-else class="space-y-2">
                <div v-for="vendor in unassignedVendors" :key="vendor.applicationId" :draggable="canEditAssignments"
                  class="cursor-grab rounded-lg border p-3 transition active:cursor-grabbing" :class="[
                    canEditAssignments
                      ? 'cursor-grab active:cursor-grabbing'
                      : 'cursor-default',
                    selectedApplicationId === vendor.applicationId
                      ? 'border-[#626952] bg-[#eef0e8] shadow-sm'
                      : 'border-[#e2dacd] bg-white hover:border-[#b9b09f] hover:shadow-sm'
                  ]" @click="selectVendor(vendor)" @dragstart="startVendorDrag(vendor)" @dragend="endVendorDrag">
                  <div class="flex items-start gap-3">
                    <!-- Logo -->
                    <div
                      class="flex h-11 w-11 shrink-0 items-center justify-center overflow-hidden rounded-full bg-[#eee8dc] text-[14px] font-semibold text-[#626952]">
                      <img v-if="vendor.vendorLogoUrl" :src="vendor.vendorLogoUrl" :alt="vendor.vendorName"
                        class="h-full w-full object-cover" />

                      <span v-else>
                        {{ getVendorInitial(vendor) }}
                      </span>
                    </div>

                    <div class="min-w-0 flex-1">
                      <div class="flex items-start justify-between gap-2">
                        <div class="min-w-0">
                          <p class="truncate text-[14px] font-semibold text-[#403e37]">
                            {{ vendor.vendorName }}
                          </p>

                          <p class="mt-0.5 text-[11px] text-[#989382]">
                            {{ vendor.applicationNo }}
                          </p>
                        </div>

                        <span class="shrink-0 rounded-full bg-[#f3efe7] px-2 py-0.5 text-[10px] text-[#777165]">
                          {{ vendor.categoryName }}
                        </span>
                      </div>

                      <div class="mt-3 space-y-1 text-[11px] leading-5 text-[#777165]">
                        <p>
                          <span class="text-[#989382]"> 用電： </span>

                          {{
                            vendor.needElectricity
                              ? vendor.electricityNote || "需要用電"
                              : "不需要用電"
                          }}
                        </p>

                        <p v-if="vendor.specialRequest">
                          <span class="text-[#989382]"> 備註： </span>

                          {{ vendor.specialRequest }}
                        </p>
                      </div>

                      <div class="mt-3 flex items-center justify-between">
                        <span class="text-[10px] text-[#aaa391]">
                          ⋮⋮ 拖曳安排
                        </span>

                        <span v-if="selectedApplicationId === vendor.applicationId"
                          class="text-[11px] font-medium text-[#626952]">
                          已選擇
                        </span>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </aside>

          <!-- ==============================================
                     右：配置圖 + 攤位
                =============================================== -->
          <main class="min-w-0 space-y-5">
            <!-- 配置圖 -->

            <section class="rounded-xl border border-[#e2dacd] bg-[#fffdf7] p-5">
              <div class="flex flex-wrap items-center justify-between gap-3">
                <!-- 左側：標題與說明 -->
                <div>
                  <h2 class="text-[17px] font-semibold text-[#403e37]">
                    攤位配置圖
                  </h2>
                  <p class="mt-1 text-[12px] text-[#989382]">
                    安排位置時可對照市集配置圖。
                  </p>
                </div>

                <!-- 右側：操作按鈕 -->
                <div class="ml-auto flex items-center gap-3">
                  <button v-if="market.boothLayoutUrl" type="button"
                    class="text-[13px] font-medium text-[#c86132] hover:underline" @click="showLayoutModal = true">
                    放大查看
                  </button>

                  <RouterLink v-if="isBoothConfiguring" :to="{
                    name: 'organizer-market-edit',
                    params: { id: market.marketId },
                    query: { tab: 'booth' }
                  }" class="rounded-md border border-[#d8d0be] bg-[#fffdf8] px-4 py-2 text-[15px] text-[#625d53]">
                    {{ market.boothLayoutUrl ? "重設攤位配置" : "設定攤位配置" }}
                  </RouterLink>
                </div>
              </div>

              <!-- 攤位配置圖 -->
              <div v-if="market.boothLayoutUrl"
                class="mt-4 flex min-h-[300px] items-center justify-center overflow-hidden rounded-lg border border-[#e2dacd] bg-white p-3">
                <img :src="market.boothLayoutUrl" alt="攤位配置圖" class="max-h-[480px] w-full object-contain" />
              </div>

              <!-- 尚未上傳 -->
              <div v-else
                class="mt-4 rounded-lg border border-dashed border-[#d8cdbd] bg-[#faf8f3] px-5 py-16 text-center text-[14px] text-[#8d8574]">
                此市集尚未上傳攤位配置圖
              </div>
            </section>


            <!-- ==========================================
                         攤位安排區
                    =========================================== -->
            <section class="rounded-xl border border-[#e2dacd] bg-[#fffdf7] p-5">
              <div class="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                <div>
                  <h2 class="text-[17px] font-semibold text-[#403e37]">
                    攤位安排
                  </h2>

                  <p class="mt-1 text-[12px] text-[#989382]">
                    {{
                      selectedVendor
                        ? `目前選擇：${selectedVendor.vendorName}，請點選目標攤位`
                        : "拖曳左側攤商到攤位，或先點選攤商再點攤位"
                    }}
                  </p>
                </div>

                <!-- 圖例 -->
                <div class="flex flex-wrap gap-3 text-[11px] text-[#777165]">
                  <span class="flex items-center gap-1.5">
                    <i class="h-2.5 w-2.5 rounded-sm border border-[#d8d0be] bg-white"></i>
                    空攤位
                  </span>

                  <span class="flex items-center gap-1.5">
                    <i class="h-2.5 w-2.5 rounded-sm bg-[#e7ebdf]"></i>
                    已安排
                  </span>
                </div>
              </div>

              <!-- 攤位 -->
              <div class="mt-5 grid grid-cols-2 gap-3 sm:grid-cols-3 md:grid-cols-4 lg:grid-cols-5">
                <div v-for="booth in booths" :key="booth.marketBoothId"
                  class="group relative min-h-[130px] cursor-pointer rounded-lg border-2 p-3 transition" :class="[
                    booth.vendorApplicationId
                      ? 'border-[#cbd3bd] bg-[#f1f4ec]'
                      : 'border-dashed border-[#d8d0be] bg-white hover:border-[#9da58d] hover:bg-[#fafbf7]',

                    dragOverBoothId === booth.marketBoothId
                      ? 'scale-[1.02] border-[#626952] bg-[#e9eddf] shadow-md'
                      : '',
                  ]" @click="clickBooth(booth)" @dragover.prevent @dragenter.prevent="boothDragEnter(booth)"
                  @dragleave="boothDragLeave(booth)" @drop.prevent="dropVendorToBooth(booth)">
                  <!-- 攤位編號 -->
                  <div class="flex items-center justify-between gap-2">
                    <span class="text-[16px] font-bold text-[#626952]">
                      {{ booth.boothNumber }}
                    </span>

                    <span class="rounded-full px-2 py-0.5 text-[9px]" :class="booth.vendorApplicationId
                      ? 'bg-[#dfe6d5] text-[#626952]'
                      : 'bg-[#f3efe7] text-[#989382]'
                      ">
                      {{ booth.vendorApplicationId ? "已安排" : "空位" }}
                    </span>
                  </div>

                  <!-- 有攤商 -->
                  <template v-if="boothVendor(booth)">
                    <div class="mt-4 flex items-center gap-2" :draggable="canEditAssignments"
                      @dragstart.stop="startVendorDrag(boothVendor(booth))" @dragend="endVendorDrag">
                      <div
                        class="flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-white text-[11px] font-semibold text-[#626952]">
                        {{ getVendorInitial(boothVendor(booth)) }}
                      </div>

                      <div class="min-w-0">
                        <p class="truncate text-[12px] font-semibold text-[#403e37]">
                          {{ boothVendor(booth).vendorName }}
                        </p>

                        <p class="truncate text-[10px] text-[#989382]">
                          {{ boothVendor(booth).categoryName }}
                        </p>
                      </div>
                    </div>

                    <button v-if="canEditAssignments" type="button"
                      class="absolute bottom-2 right-2 rounded px-2 py-1 text-[10px] text-[#a45c43] opacity-0 transition hover:bg-white group-hover:opacity-100"
                      @click.stop="removeAssignment(booth)">
                      移除
                    </button>
                  </template>

                  <!-- 空位 -->
                  <div v-else class="flex h-[75px] items-center justify-center text-center text-[11px] text-[#aaa391]">
                    <span v-if="selectedVendor">
                      點擊安排
                      <br />
                      {{ selectedVendor.vendorName }}
                    </span>

                    <span v-else> 拖曳攤商至此 </span>
                  </div>
                </div>
              </div>
            </section>

            <!-- ==========================================
                         已安排清單
                    =========================================== -->
            <section class="rounded-xl border border-[#e2dacd] bg-[#fffdf7] p-5">
              <h2 class="text-[17px] font-semibold text-[#403e37]">已安排攤位</h2>

              <div class="mt-4 overflow-x-auto">
                <table class="w-full min-w-[650px] border-collapse text-left">
                  <thead>
                    <tr class="border-b border-[#e2dacd] text-[12px] text-[#989382]">
                      <th class="px-3 py-2 font-medium">攤位</th>

                      <th class="px-3 py-2 font-medium">攤商</th>

                      <th class="px-3 py-2 font-medium">類別</th>

                      <th class="px-3 py-2 font-medium">用電需求</th>

                      <th class="px-3 py-2 text-right font-medium">操作</th>
                    </tr>
                  </thead>

                  <tbody>
                    <tr v-for="booth in booths.filter(
                      (item) => item.vendorApplicationId != null,
                    )" :key="booth.marketBoothId" class="border-b border-[#f0ebe2] text-[13px]">
                      <td class="px-3 py-3 font-semibold text-[#626952]">
                        {{ booth.boothNumber }}
                      </td>

                      <td class="px-3 py-3 text-[#403e37]">
                        {{ boothVendor(booth)?.vendorName }}
                      </td>

                      <td class="px-3 py-3 text-[#777165]">
                        {{ boothVendor(booth)?.categoryName }}
                      </td>

                      <td class="px-3 py-3 text-[#777165]">
                        {{
                          boothVendor(booth)?.needElectricity
                            ? boothVendor(booth)?.electricityNote || "需要用電"
                            : "不需要用電"
                        }}
                      </td>

                      <td class="px-3 py-3 text-right">
                        <button v-if="canEditAssignments" type="button"
                          class="text-[12px] text-[#a45c43] hover:underline" @click="removeAssignment(booth)">
                          取消安排
                        </button>
                      </td>
                    </tr>
                  </tbody>
                </table>
              </div>
            </section>

            <!-- ==========================================
                         完成
                    =========================================== -->
            <section v-if="!isBoothConfiguring" class="rounded-xl border border-[#e2dacd] bg-[#fffdf7] p-5">
              <div class="flex flex-col gap-4 lg:flex-row lg:items-center lg:justify-between">
                <div>
                  <h2 class="text-[17px] font-semibold text-[#403e37]">
                    完成攤位安排
                  </h2>

                  <p class="mt-1 text-[13px] text-[#777165]">
                    <template v-if="allAssigned">
                      所有確認參加的攤商皆已完成攤位安排。
                    </template>

                    <template v-else>
                      尚有
                      <strong class="text-[#c86132]">
                        {{ waitingCount }}
                      </strong>
                      位攤商尚未安排。
                    </template>
                  </p>
                </div>

                <button v-if="isBoothAssigning" type="button"
                  class="rounded-md px-6 py-2.5 text-[14px] font-medium transition" :class="allAssigned
                    ? 'bg-[#c86132] text-white hover:opacity-90'
                    : 'cursor-not-allowed bg-[#e5e1d8] text-[#aaa391]'
                    " :disabled="!allAssigned || !canEditAssignments || isPublishing"
                  @click="submitCompleteAssignment">
                  正式公布攤位
                </button>
              </div>
            </section>
          </main>
        </div>
      </template>
    </div>

    <!-- ==================================================
             放大配置圖 Modal
        =================================================== -->
    <div v-if="showLayoutModal" class="fixed inset-0 z-[100] flex items-center justify-center bg-black/60 p-4"
      @click.self="showLayoutModal = false">
      <div class="flex max-h-[92vh] w-full max-w-[1300px] flex-col overflow-hidden rounded-xl bg-[#fffdf7] shadow-xl">
        <div class="flex items-center justify-between border-b border-[#e2dacd] px-5 py-4">
          <div>
            <h2 class="font-semibold text-[#403e37]">
              {{ market.marketName }}
              ・攤位配置圖
            </h2>

            <p class="mt-1 text-[12px] text-[#989382]">可放大查看各攤位位置</p>
          </div>

          <button type="button" class="text-xl text-[#777165]" @click="showLayoutModal = false">
            ×
          </button>
        </div>

        <div class="min-h-0 flex-1 overflow-auto bg-[#f2efe8] p-4">
          <img v-if="market.boothLayoutUrl" :src="market.boothLayoutUrl" alt="攤位配置圖"
            class="mx-auto max-w-none bg-white" />
        </div>
      </div>
    </div>

    <!-- ==================================================
     開始安排攤位確認 Modal
=================================================== -->
    <BaseModal :show="showStartConfirm" @close="!isStartingAssignment && (showStartConfirm = false)">
      <h2 class="text-xl font-semibold text-[#403e37]">
        確認開始安排攤位？
      </h2>

      <p class="mt-3 text-[14px] leading-7 text-[#777165]">
        開始安排後，這場市集的
        <strong class="text-[#403e37]">攤位配置圖與攤位編號將鎖定</strong>，
        無法再新增、刪除或修改。
      </p>

      <p class="mt-2 text-[14px] leading-7 text-[#777165]">
        接下來可以將已付款的攤商安排到攤位，
        並分次儲存尚未完成的安排。
      </p>

      <p v-if="startAssignmentError" class="mt-4 rounded-md bg-[#fff0e9] px-4 py-3 text-[13px] text-[#b44e2d]">
        {{ startAssignmentError }}
      </p>

      <div class="mt-6 flex justify-end gap-3">
        <button type="button"
          class="rounded-md border border-[#d8cdbd] px-5 py-2 text-[14px] text-[#777165] hover:bg-[#f3e8d8] disabled:opacity-60"
          :disabled="isStartingAssignment" @click="showStartConfirm = false">
          再檢查一下
        </button>

        <button type="button"
          class="rounded-md bg-[#c86132] px-5 py-2 text-[14px] font-medium text-white hover:opacity-90 disabled:opacity-60"
          :disabled="isStartingAssignment" @click="confirmStartAssignment">
          {{ isStartingAssignment ? "處理中..." : "確認開始安排" }}
        </button>
      </div>
    </BaseModal>

    <!-- ==================================================
     完成確認 Modal
=================================================== -->

    <BaseModal :show="showCompleteConfirm" @close="!isPublishing && (showCompleteConfirm = false)">
      <h2 class="text-xl font-semibold text-[#403e37]">確認正式公布攤位？</h2>

      <p class="mt-3 text-[14px] leading-6 text-[#777165]">
        目前共安排
        <strong class="text-[#403e37]">
          {{ assignedCount }}
        </strong>
        位攤商。正式公布前，系統會先儲存目前的攤位安排。

        公布後，攤位安排將鎖定，無法再修改攤位編號或更換攤商。

        請確認所有已付款攤商皆已安排完成。
      </p>

      <div class="mt-6 flex justify-end gap-3">
        <button type="button"
          class="rounded-md border border-[#d8cdbd] px-5 py-2 text-[14px] text-[#777165] transition hover:bg-[#f3e8d8]"
          @click="showCompleteConfirm = false" :disabled="isPublishing">
          再檢查一下
        </button>

        <button :disabled="isSaving || isPublishing" type="button"
          class="rounded-md bg-[#c86132] px-5 py-2 text-[14px] text-white transition hover:opacity-90 disabled:cursor-not-allowed disabled:opacity-50"
          @click="confirmCompleteAssignment">
          {{ isPublishing ? "公布中..." : "確認正式公布" }}
        </button>
      </div>
    </BaseModal>

    <!-- ==================================================
     成功 Modal
=================================================== -->

    <BaseModal :show="showCompleteSuccess" @close="showCompleteSuccess = false">
      <div class="text-center">
        <div
          class="mx-auto flex h-14 w-14 items-center justify-center rounded-full bg-[#e4eadb] text-xl text-[#626952]">
          ✓
        </div>

        <h2 class="mt-4 text-xl font-semibold text-[#403e37]">攤位安排已正式公布！</h2>

        <p class="mt-2 text-[14px] text-[#777165]">
          {{ market.marketName }}
          的所有已付款的攤商安排已完成並正式公布。

          攤位安排現已鎖定，無法再修改。

          若有其他問題請聯繫客服。
        </p>

        <button type="button"
          class="mt-6 rounded-md bg-[#626952] px-7 py-2 text-[14px] text-white transition hover:opacity-90"
          @click="showCompleteSuccess = false">
          完成
        </button>
      </div>
    </BaseModal>

    <!-- 尚未儲存提醒 -->
    <BaseModal :show="showLeaveConfirm" @close="cancelLeave">
      <div class="space-y-5">
        <!-- 標題 -->
        <div>
          <h2 class="text-[22px] font-semibold text-[#403e37]">
            尚未儲存攤位安排
          </h2>

          <p class="mt-3 text-[14px] leading-7 text-[#777165]">
            你已調整攤商的攤位位置，但尚未儲存。
            <br />
            離開前要先儲存這次的安排嗎？
          </p>
        </div>

        <!-- 操作按鈕 -->
        <div class="flex flex-col gap-3">
          <!-- 儲存並離開 -->
          <button type="button"
            class="w-full rounded-md bg-[#626952] px-5 py-3 text-[14px] font-medium text-white transition hover:opacity-90 disabled:cursor-not-allowed disabled:opacity-60"
            :disabled="isSavingAndLeaving" @click="saveAndLeave">
            {{ isSavingAndLeaving ? "儲存中..." : "儲存並離開" }}
          </button>

          <!-- 不儲存直接離開 -->
          <button type="button"
            class="w-full rounded-md border border-[#d8cdbd] bg-white px-5 py-3 text-[14px] text-[#625c50] transition hover:bg-[#faf8f3] disabled:opacity-60"
            :disabled="isSavingAndLeaving" @click="discardAndLeave">
            不儲存，直接離開
          </button>

          <!-- 取消 -->
          <button type="button"
            class="w-full px-5 py-2 text-[13px] text-[#777165] transition hover:text-[#626952] disabled:opacity-60"
            :disabled="isSavingAndLeaving" @click="cancelLeave">
            取消，繼續編輯
          </button>
        </div>
      </div>
    </BaseModal>
  </div>

</template>
