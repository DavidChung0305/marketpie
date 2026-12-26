<script setup>
import { ref, computed, onMounted } from "vue";
import { useRouter } from "vue-router";
import {
  getOrganizerApplications,
  markOrganizerApplicationAsRead,
} from "@/services/organizerApplicationService";
import { getOrganizerMarkets } from "@/services/organizerMarketService";
import { toDateValue, formatDateRange, formatDateTime, } from "@/utils/dateUtils";

const router = useRouter();

// ========================================
// 假資料：目前登入主辦方所建立的市集
// 之後改成後端 API
// ========================================
// const markets = ref([
//   {
//     marketId: 1,
//     marketName: "秋日散步市集",
//     startDate: "2026-10-18",
//     endDate: "2026-10-19",
//     applicationEndDate: "2026-10-12",
//     city: "高雄市",
//     district: "鹽埕區",
//     recruitmentStatus: "recruiting",
//     posterUrl: "/test-images/market-demo.jpg",
//   },
//   {
//     marketId: 2,
//     marketName: "週末生活節",
//     startDate: "2026-10-25",
//     endDate: "2026-10-26",
//     applicationEndDate: "2026-10-15",
//     city: "臺南市",
//     district: "中西區",
//     recruitmentStatus: "recruiting",
//     posterUrl: "/test-images/market-demo.jpg",
//   },
//   {
//     marketId: 3,
//     marketName: "午後手作市集",
//     startDate: "2026-09-20",
//     endDate: "2026-09-21",
//     applicationEndDate: "2026-09-10",
//     city: "高雄市",
//     district: "鼓山區",
//     recruitmentStatus: "ended",
//     posterUrl: "/test-images/market-demo.jpg",
//   },
// ]);



// ========================================
// 市集資料（後端 API）
// ========================================
const markets = ref([]);
const isLoadingMarkets = ref(false);
const marketsError = ref("");

async function loadMarkets() {
  isLoadingMarkets.value = true;
  marketsError.value = "";

  try {
    const data = await getOrganizerMarkets();
    //只顯示審核通過的市集
    markets.value = Array.isArray(data)
      ? data.filter(market => market.reviewStatus === 3)
      : [];

    // 預設展開第一個市集
    if (markets.value.length > 0) {
      expandedMarketId.value = markets.value[0].marketId;
    }
  } catch (error) {
    console.error("取得市集資料失敗：", error);
    marketsError.value = "無法取得市集資料，請稍後再試";
    markets.value = [];
  } finally {
    isLoadingMarkets.value = false;
  }
}



// ========================================
// 報名資料（後端 API）
// ========================================
const applications = ref([]);
const isLoadingApplications = ref(false);
const applicationsError = ref("");

async function loadApplications() {
  isLoadingApplications.value = true;
  applicationsError.value = "";

  try {
    const data = await getOrganizerApplications();
    applications.value = Array.isArray(data) ? data : [];
  } catch (error) {
    console.error("取得報名資料失敗：", error);
    applicationsError.value = "無法取得報名資料，請稍後再試";
    applications.value = [];
  } finally {
    isLoadingApplications.value = false;
  }
}

onMounted(async () => {
  await Promise.all([
    loadMarkets(),
    loadApplications(),
  ]);
});

// ========================================
// 招商狀態篩選
// ========================================
const selectedRecruitmentStatus = ref("all");

const recruitmentOptions = [
  { label: "全部", value: "all" },
  { label: "尚未招商", value: "upcoming" },
  { label: "正在招商", value: "recruiting" },
  { label: "招商結束", value: "ended" },
];



function getRecruitmentStatus(market) {
  const start = market.applicationStartDate;
  const end = market.applicationEndDate;

  if (!start || !end) {
    return "unknown";
  }

  // 取得台灣使用者本機的今天日期
  const today = toDateValue(new Date());

  // API 日期統一取 YYYY-MM-DD
  const startDate = start.slice(0, 10);
  const endDate = end.slice(0, 10);

  if (today < startDate) {
    return "upcoming";
  }

  if (today > endDate) {
    return "ended";
  }

  return "recruiting";
}



// ========================================
// 搜尋
// ========================================
const keyword = ref("");

const filteredMarkets = computed(() => {
  const search = keyword.value.trim();

  return markets.value.filter((market) => {
    const matchStatus =
      selectedRecruitmentStatus.value === "all" ||
      getRecruitmentStatus(market) === selectedRecruitmentStatus.value;

    const matchKeyword =
      search === "" ||
      market.marketName.includes(search) ||
      (market.city ?? "").includes(search) ||
      (market.district ?? "").includes(search);

    return matchStatus && matchKeyword;
  });
});

// ========================================
// 市集展開
// 一次只展開一個
// ========================================
const expandedMarketId = ref(markets.value[0]?.marketId ?? null);

function toggleMarket(marketId) {
  expandedMarketId.value =
    expandedMarketId.value === marketId ? null : marketId;
}

// 前往整場市集攤位安排
function goToBoothAssignment(marketId) {
  router.push({
    name: "organizer-booth-assignment",
    params: {
      marketId: marketId,
    },
  });
}

// ========================================
// 其他狀態(審核完成)
// ========================================
const completedExpanded = ref({});

function toggleCompleted(marketId) {
  completedExpanded.value[marketId] = !completedExpanded.value[marketId];
}

// ========================================
// 審核完成目前選擇
// ========================================
const completedTabs = ref({});

function getCompletedTab(marketId) {
  return completedTabs.value[marketId] ?? "waitingPayment";
}

function setCompletedTab(marketId, tab) {
  completedTabs.value[marketId] = tab;
}

// ========================================
// 所有報名
// ========================================
function getMarketApplications(marketId) {
  return applications.value.filter(
    (application) => application.marketId === marketId,
  );
}

// ========================================
// 1. 待審核
// ========================================
function getPendingApplications(marketId) {
  return applications.value.filter(
    (application) =>
      application.marketId === marketId && application.reviewStatus === 0,
  );
}

// 審核通過・等待付款
function getWaitingPaymentApplications(marketId) {
  return applications.value.filter(
    (application) =>
      application.marketId === marketId &&
      application.reviewStatus === 1 &&
      (application.paymentStatus === 0 ||
        application.paymentStatus == null),
  );
}

// 審核通過・已付款
function getPaidApplications(marketId) {
  return applications.value.filter(
    (application) =>
      application.marketId === marketId &&
      application.reviewStatus === 1 &&
      application.paymentStatus === 1,
  );
}

// 審核通過・已退款
function getRefundedApplications(marketId) {
  return applications.value.filter(
    (application) =>
      application.marketId === marketId &&
      application.reviewStatus === 1 &&
      application.paymentStatus === 2,
  );
}

// 逾時未繳費
function getOverdueApplications(marketId) {
  return applications.value.filter(
    (application) =>
      application.marketId === marketId &&
      application.reviewStatus === 3,
  );
}

// 審核未通過
function getRejectedApplications(marketId) {
  return applications.value.filter(
    (application) =>
      application.marketId === marketId &&
      application.reviewStatus === 2,
  );
}

// ========================================
// 數量
// ========================================
function getApplicationCount(marketId) {
  return getMarketApplications(marketId).length;
}

function getUnreadCount(marketId) {
  return applications.value.filter(
    (application) =>
      application.marketId === marketId &&
      application.reviewStatus === 0 &&
      !application.isRead,
  ).length;
}

function getCompletedCount(marketId) {
  return (
    getWaitingPaymentApplications(marketId).length +
    getPaidApplications(marketId).length +
    getRefundedApplications(marketId).length +
    getOverdueApplications(marketId).length +
    getRejectedApplications(marketId).length
  );
}

// ========================================
// 剩餘可核准攤位數
// ========================================
function getRemainingBooths(market) {
  const boothLimit = Number(market.boothLimit ?? 0);

  const approvedCount = applications.value.filter(
    (application) =>
      application.marketId === market.marketId &&
      application.reviewStatus === 1 &&
      application.paymentStatus !== 2,
  ).length;

  return Math.max(0, boothLimit - approvedCount);
}

// ========================================
// 取得其他狀態目前要顯示的攤商
// ========================================
function getCompletedApplications(marketId) {
  const tab = getCompletedTab(marketId);

  if (tab === "paid") {
    return getPaidApplications(marketId);
  }

  if (tab === "refunded") {
    return getRefundedApplications(marketId);
  }

  if (tab === "overdue") {
    return getOverdueApplications(marketId);
  }

  if (tab === "rejected") {
    return getRejectedApplications(marketId);
  }

  return getWaitingPaymentApplications(marketId);
}

// ========================================
// 已讀
// ========================================

async function markAsRead(application) {
  // 已經讀過就不需要再次呼叫 API
  if (application.isRead) {
    return;
  }

  try {
    await markOrganizerApplicationAsRead(application.id);

    // API 成功後才更新畫面
    application.isRead = true;
  } catch (error) {
    console.error("標記報名已讀失敗：", error);
  }
}


// ========================================
// 報名編號
//
// 如果目前 store 已有 applicationNo 就直接使用。
// 假資料還沒有的話，暫時用 id 產生顯示值。
// ========================================
function getApplicationNo(application) {
  return application.applicationNo || "—";
}

// ========================================
// 攤商 Logo
//
// 正式 API 若有 vendorLogoUrl / logoUrl 可直接顯示。
// 沒有圖片時顯示名稱第一個字。
// ========================================
function getVendorLogo(application) {
  return application.vendorLogoUrl || application.logoUrl || null;
}

function getVendorInitial(application) {
  return application.vendorName?.trim()?.charAt(0) || "攤";
}
</script>

<template>
  <section class="m-4 sm:m-6">
    <!-- =====================================
     標題 + 篩選
====================================== -->
    <div class="flex flex-col gap-3 lg:flex-row lg:items-center lg:justify-between">
      <!-- 左側標題 -->
      <div>
        <div class="flex items-center gap-2 text-[12px] text-[#908878]">
          <RouterLink :to="{ name: 'organizer-dashboard' }"
            class="no-underline transition hover:text-[#626952] hover:no-underline">
            主辦專區
          </RouterLink>

          <span>/</span>

          <RouterLink :to="{ name: 'organizer-applications' }"
            class="no-underline transition hover:text-[#626952] hover:no-underline">
            報名管理
          </RouterLink>
        </div>
        <h1 class="text-[24px] font-semibold text-[#3f3d36] lg:text-[28px]">
          報名管理
        </h1>

        <p class="mt-0.5 text-[13px] text-[#8d8574]">
          選擇市集查看報名狀況，處理審核與攤位安排。
        </p>
      </div>

      <!-- 右側：篩選 + 搜尋 -->
      <div class="flex w-full flex-col gap-2 sm:flex-row lg:w-auto lg:items-center">
        <!-- 招商狀態 Select -->
        <div class="relative sm:w-[150px]">
          <select v-model="selectedRecruitmentStatus"
            class="h-10 w-full appearance-none rounded-lg border border-[#ded6c8] bg-[#fffdf8] pl-4 pr-9 text-[13px] text-[#625e55] outline-none transition focus:border-[#9a9e82]">
            <option v-for="option in recruitmentOptions" :key="option.value" :value="option.value">
              {{ option.label }}
            </option>
          </select>

          <i
            class="fa-solid fa-chevron-down pointer-events-none absolute right-3 top-1/2 -translate-y-1/2 text-[10px] text-[#8d8574]"></i>
        </div>

        <!-- 搜尋 -->
        <div class="relative sm:w-[300px]">
          <span class="absolute left-3.5 top-1/2 -translate-y-1/2 text-[#999181]">
            <i class="fa-solid fa-magnifying-glass text-[12px]"></i>
          </span>

          <input v-model="keyword" type="text" placeholder="搜尋市集名稱、城市..."
            class="h-10 w-full rounded-lg border border-[#ded6c8] bg-[#fffdf8] pl-10 pr-4 text-[13px] text-[#555248] outline-none transition focus:border-[#9a9e82]" />
        </div>
      </div>
    </div>

    <!-- =====================================
         無資料
    ====================================== -->
    <div v-if="filteredMarkets.length === 0"
      class="mt-6 rounded-xl border border-dashed border-[#d8cdbd] bg-[#fffdf7] px-5 py-14 text-center text-[15px] text-[#8d8574]">
      找不到符合條件的市集
    </div>

    <!-- =====================================
         市集清單
    ====================================== -->
    <div v-else class="mt-4 flex flex-col gap-2">
      <article v-for="market in filteredMarkets" :key="market.marketId"
        class="mb-2 overflow-hidden rounded-2xl border border-[#e5ded2] bg-[#fffdf9] shadow-[0_3px_14px_rgba(91,77,57,0.05)]">
        <!-- =================================
     市集摘要
================================== -->
        <button type="button" class="flex w-full items-center gap-4 px-4 py-3 text-left transition hover:bg-[#faf7ef]"
          @click="toggleMarket(market.marketId)">
          <!-- ================================
       市集海報
  ================================= -->
          <div class="h-[78px] w-[130px] shrink-0 overflow-hidden rounded-lg border border-[#e5ded2] bg-[#eee9df]">
            <img v-if="market.posterUrl" :src="market.posterUrl" :alt="market.marketName"
              class="h-full w-full object-cover" />

            <!-- 沒有海報 -->
            <div v-else class="flex h-full w-full items-center justify-center text-[#aaa291]">
              <i class="fa-regular fa-image text-[20px]"></i>
            </div>
          </div>

          <!-- ================================
       市集資訊
  ================================= -->
          <div class="min-w-0 flex-1">
            <div class="flex flex-col items-start gap-1.5 lg:flex-row lg:items-center lg:gap-2">
              <!-- 市集名稱 -->
              <h2 class="truncate text-[17px] font-semibold text-[#403e37]">
                {{ market.marketName }}
              </h2>

              <!-- 手機版下一行 / 桌機版同一行 -->
              <div class="flex flex-wrap items-center gap-1.5">
                <!-- 招商狀態 -->

                <span class="mb-3 rounded-full px-3 py-1 text-[12px] font-medium" :class="{
                  'bg-[#e5eee1] text-[#587052]':
                    getRecruitmentStatus(market) === 'recruiting',
                  'bg-[#eef0f5] text-[#66758a]':
                    getRecruitmentStatus(market) === 'upcoming',
                  'bg-[#ece8e0] text-[#777165]':
                    ['ended', 'unknown'].includes(getRecruitmentStatus(market)),
                }">
                  {{
                    {
                      upcoming: "尚未招商",
                      recruiting: "正在招商",
                      ended: "招商結束",
                      unknown: "招商日期未設定",
                    }[getRecruitmentStatus(market)]
                  }}
                </span>


                <!-- 新報名 -->
                <div class="flex flex-wrap items-center justify-end gap-3">
                  <span v-if="getUnreadCount(market.marketId) > 0" class="mb-3 text-[12px] font-medium text-[#c86132]">
                    {{ getUnreadCount(market.marketId) }} 筆新報名
                  </span>
                  <!-- 剩餘可通過審核的攤商數 -->
                  <span class="mb-3 rounded-full px-3 py-1 text-[12px] font-medium" :class="getRemainingBooths(market) === 0
                    ? 'bg-[#f8e7e3] text-[#a94f3d]'
                    : 'bg-[#edf1e7] text-[#626952]'
                    ">
                    <template v-if="getRemainingBooths(market) === 0">
                      名額已滿（0 / {{ market.boothLimit }} 攤）
                    </template>

                    <template v-else>
                      剩餘 {{ getRemainingBooths(market) }} / {{ market.boothLimit }} 攤
                    </template>
                  </span>
                </div>
              </div>
            </div>

            <!-- 日期 -->
            <div class="mt-1.5 flex flex-wrap gap-x-4 gap-y-1 text-[11px] text-[#8d8574]">
              <span>
                <i class="fa-regular fa-calendar mr-1"></i>
                {{ formatDateRange(market.startDate, market.endDate) }}
              </span>

              <span>
                <i class="fa-solid fa-location-dot mr-1"></i>
                {{ market.city }}
                {{ market.district }}
              </span>

              <span>
                共
                {{ getApplicationCount(market.marketId) }}
                筆報名
              </span>
            </div>
          </div>

          <!-- ================================
       狀態摘要
  ================================= -->
          <div class="hidden shrink-0 items-center gap-2 lg:flex">
            <!-- 待審核 -->
            <div class="min-w-[75px] rounded-lg bg-[#fff1df] px-2 py-2 text-center leading-none">
              <p class="text-[18px] font-semibold text-[#b87528] leading-none">
                {{ getPendingApplications(market.marketId).length }}
              </p>

              <p class="text-[12px] text-[#8f704e] leading-none">待審核</p>
            </div>

            <!-- 審核完成 -->
            <div class="min-w-[75px] rounded-lg bg-[#eef0e8] px-2 py-2 text-center leading-none">
              <p class="text-[18px] font-semibold leading-none text-[#626952]">
                {{ getCompletedCount(market.marketId) }}
              </p>

              <p class="text-[12px] leading-none text-[#777165]">審核完成</p>
            </div>

            <!-- 其他 -->
            <!-- <div class="min-w-[75px]
             rounded-lg bg-[#f2f0eb]
             px-0 py-2 text-center leading-none">
              <p class="text-[16px]
               font-semibold text-[#716b61] leading-none">
                {{ getOtherCount(market.marketId) }}
              </p>

              <p class="text-[10px] text-[#8d8574] leading-none">
                其他
              </p>
            </div> -->
          </div>

          <!-- ================================
       展開箭頭
  ================================= -->
          <div class="flex h-8 w-8 shrink-0 items-center justify-center rounded-full text-[#777165]">
            <i class="fa-solid fa-chevron-down text-[11px] transition-transform"
              :class="expandedMarketId === market.marketId ? 'rotate-180' : ''"></i>
          </div>
        </button>

        <!-- =================================
             展開內容
        ================================== -->
        <div v-if="expandedMarketId === market.marketId" class="border-t border-[#eee7dc] bg-[#fcfaf6]">
          <!-- =================================
     招商結束：攤位安排入口
================================== -->
          <div v-if="getRecruitmentStatus(market) === 'ended'"
            class="flex flex-col gap-3 border-b border-[#eee7dc] bg-[#f7f4ed] px-5 py-4 sm:flex-row sm:items-center sm:justify-between">
            <div>
              <p class="text-[14px] font-semibold text-[#403e37]">招商已結束</p>

              <p class="mt-1 text-[12px] text-[#8d8574]">
                審核完所有攤商報名後，可統一進行本場市集的攤位安排。
              </p>
            </div>

            <button type="button"
              class="shrink-0 rounded-lg bg-[#626952] px-5 py-2.5 text-[13px] font-medium text-white transition hover:opacity-90"
              @click="goToBoothAssignment(market.marketId)">
              <i class="fa-solid fa-location-dot mr-2"></i>
              前往安排攤位
            </button>
          </div>

          <!-- 待審核-->
          <div class="flex items-center justify-between border-b border-[#e8e0d5] bg-[#fffdf9] px-5 py-3.5">
            <div class="flex items-center gap-2">
              <i class="fa-solid fa-clipboard-check text-[#9a612a]"></i>

              <span class="text-[14px] font-semibold text-[#625e55]">
                待審核
              </span>

              <span class="rounded-full bg-[#d99c4b] px-2 py-0.5 text-[11px] text-white">
                {{ getPendingApplications(market.marketId).length }}
              </span>
            </div>

            <span v-if="getUnreadCount(market.marketId) > 0" class="text-[11px] font-medium text-[#c86132]">
              {{ getUnreadCount(market.marketId) }} 筆新報名
            </span>
          </div>

          <!-- ===============================
               待審核 
          ================================ -->
          <div class="p-4 sm:p-5">
            <!-- 空資料 -->
            <div v-if="getPendingApplications(market.marketId).length === 0"
              class="rounded-xl bg-[#faf8f3] px-4 py-12 text-center text-[13px] text-[#aaa291]">
              <i class="fa-regular fa-circle-check mb-2 block text-[22px]"></i>

              目前沒有待審核的報名
            </div>

            <!-- 表格 -->
            <div v-else class="overflow-hidden rounded-xl border border-[#e8e1d6] bg-white">
              <!-- 表頭 -->
              <div
                class="hidden grid-cols-[180px_1fr_200px_120px] gap-4 bg-[#f7f3ec] px-5 py-1 text-[12px] font-medium text-[#756e63] lg:grid">
                <div>報名編號</div>
                <div>攤商</div>
                <div>報名時間</div>
                <div class="text-center">操作</div>
              </div>

              <!-- rows -->
              <RouterLink v-for="application in getPendingApplications(market.marketId)" :key="application.id" :to="{
                name: 'organizer-application-detail',
                params: { id: application.id },
              }"
                class="relative grid gap-1 border-t border-[#eee8de] px-5 py-2 transition first:border-t-0 hover:bg-[#fffaf3] lg:grid-cols-[180px_1fr_200px_120px] lg:items-center lg:gap-4"
                @click="markAsRead(application)">
                <!-- 報名編號 -->
                <div>
                  <p class="text-[13px] font-medium text-[#514d45]">
                    #{{ getApplicationNo(application) }}
                  </p>

                  <!-- 桌機版 NEW -->
                  <span v-if="!application.isRead"
                    class="mt-1 hidden rounded-full bg-[#c86132] px-1.5 py-0.5 text-[9px] text-white lg:inline-block">
                    NEW
                  </span>
                </div>

                <!-- 攤商 -->
                <div class="flex min-w-0 items-center gap-3">
                  <!-- 攤商 Logo -->
                  <div
                    class="flex h-11 w-11 shrink-0 items-center justify-center overflow-hidden rounded-full border border-[#e5ded2] bg-[#f2eee6]">
                    <img v-if="getVendorLogo(application)" :src="getVendorLogo(application)"
                      :alt="application.vendorName" class="h-full w-full object-cover" />

                    <!-- 沒有 Logo 時顯示攤商名稱第一個字 -->
                    <span v-else class="text-[14px] font-semibold text-[#786d5e]">
                      {{ getVendorInitial(application) }}
                    </span>
                  </div>

                  <!-- 名稱 + 攤商編號 -->
                  <div class="min-w-0 leading-none">
                    <p class="truncate text-[14px] font-medium leading-[1.25] text-[#403e37]">
                      {{ application.vendorName }}
                    </p>

                    <p class="mt-0 text-[11px] leading-[1.25] text-[#8d8574]">
                      報名類別：{{ application.categoryName || "未分類" }}
                    </p>
                  </div>
                </div>

                <!-- 報名時間 -->
                <div class="text-[12px] text-[#6f695f]">
                  {{ formatDateTime(application.createdTime) }}
                </div>

                <!-- 操作 -->
                <div class="lg:text-center">
                  <span
                    class="inline-flex min-w-[82px] items-center justify-center gap-2 rounded-md bg-[#9a6736] px-3 py-2 text-[12px] font-medium text-white transition group-hover:bg-[#84582f]">
                    審核
                    <i class="fa-solid fa-chevron-right text-[9px]"></i>
                  </span>
                </div>
                <!-- 手機版 NEW：右上角 -->
                <span v-if="!application.isRead"
                  class="absolute right-3 top-2 rounded-full bg-[#c86132] px-2 py-0.5 text-[9px] font-medium text-white lg:hidden">
                  NEW
                </span>
              </RouterLink>
            </div>
          </div>

          <!-- =================================
     審核完成
================================== -->
          <section class="border-t border-[#eee7dc] bg-[#fffdf9]">
            <!-- Header -->
            <button type="button"
              class="flex w-full items-center justify-between px-5 py-3.5 text-left transition hover:bg-[#faf8f3]"
              @click="toggleCompleted(market.marketId)">
              <div class="flex items-center gap-2">
                <span class="flex h-7 w-7 items-center justify-center rounded-full bg-[#e8ede3] text-[#626952]">
                  <i class="fa-solid fa-circle-check text-[11px]"></i>
                </span>

                <span class="text-[13px] font-semibold text-[#625e55]">
                  審核完成
                </span>

                <span class="rounded-full bg-[#ece8e0] px-2 py-0.5 text-[11px] text-[#777165]">
                  {{ getCompletedCount(market.marketId) }}
                </span>
              </div>

              <div class="flex items-center gap-2 text-[12px] text-[#8d8574]">
                <span>
                  {{ completedExpanded[market.marketId] ? "收合" : "查看" }}
                </span>

                <i class="fa-solid fa-chevron-down text-[10px] transition-transform" :class="completedExpanded[market.marketId] ? 'rotate-180' : ''
                  "></i>
              </div>
            </button>

            <!-- =================================
       審核完成展開
  ================================== -->
            <div v-if="completedExpanded[market.marketId]" class="border-t border-[#eee7dc] px-5 pb-5 pt-4">
              <!-- 狀態 Tabs -->
              <div class="mb-5 flex flex-wrap gap-2">
                <!-- 通過・等待付款 -->
                <button type="button" class="rounded-full border px-3 py-1.5 text-[11px] transition" :class="getCompletedTab(market.marketId) === 'waitingPayment'
                  ? 'border-[#89957e] bg-[#edf1e7] text-[#596650]'
                  : 'border-[#ded8ce] bg-white text-[#817a70] hover:bg-[#f7f4ee]'
                  " @click="setCompletedTab(market.marketId, 'waitingPayment')">
                  審核通過・等待付款
                  {{ getWaitingPaymentApplications(market.marketId).length }}
                </button>

                <!-- 通過・已付款 -->
                <button type="button" class="rounded-full border px-3 py-1.5 text-[11px] transition" :class="getCompletedTab(market.marketId) === 'paid'
                  ? 'border-[#71846a] bg-[#e9f0e6] text-[#52674c]'
                  : 'border-[#ded8ce] bg-white text-[#817a70] hover:bg-[#f7f4ee]'
                  " @click="setCompletedTab(market.marketId, 'paid')">
                  審核通過・已付款
                  {{ getPaidApplications(market.marketId).length }}
                </button>

                <!-- 已退款 -->
                <button type="button" class="rounded-full border px-3 py-1.5 text-[11px] transition" :class="getCompletedTab(market.marketId) === 'refunded'
                  ? 'border-[#b98a55] bg-[#f8eee1] text-[#936537]'
                  : 'border-[#ded8ce] bg-white text-[#817a70] hover:bg-[#f7f4ee]'
                  " @click="setCompletedTab(market.marketId, 'refunded')">
                  已退款
                  {{ getRefundedApplications(market.marketId).length }}
                </button>

                <!-- 逾時未繳費 -->
                <button type="button" class="rounded-full border px-3 py-1.5 text-[11px] transition" :class="getCompletedTab(market.marketId) === 'overdue'
                  ? 'border-[#b98a55] bg-[#f8eee1] text-[#936537]'
                  : 'border-[#ded8ce] bg-white text-[#817a70] hover:bg-[#f7f4ee]'
                  " @click="setCompletedTab(market.marketId, 'overdue')">
                  逾時未繳費
                  {{ getOverdueApplications(market.marketId).length }}
                </button>

                <!-- 審核未通過 -->
                <button type="button" class="rounded-full border px-3 py-1.5 text-[11px] transition" :class="getCompletedTab(market.marketId) === 'rejected'
                  ? 'border-[#b87565] bg-[#f8ebe7] text-[#8d675f]'
                  : 'border-[#ded8ce] bg-white text-[#817a70] hover:bg-[#f7f4ee]'
                  " @click="setCompletedTab(market.marketId, 'rejected')">
                  審核未通過
                  {{ getRejectedApplications(market.marketId).length }}
                </button>
              </div>

              <!-- 無資料 -->
              <div v-if="getCompletedApplications(market.marketId).length === 0"
                class="rounded-lg bg-[#faf8f3] px-4 py-8 text-center text-[12px] text-[#aaa291]">
                此狀態目前沒有攤商
              </div>

              <!-- 攤商 -->
              <div v-else class="vendor-scroll overflow-x-auto overflow-y-hidden pb-3">
                <div class="flex w-max min-w-full gap-5">
                  <RouterLink v-for="application in getCompletedApplications(
                    market.marketId,
                  )" :key="application.id" :to="{
                    name: 'organizer-application-detail',
                    params: {
                      id: application.id,
                    },
                  }" class="group flex w-[82px] shrink-0 flex-col items-center text-center">
                    <!-- Logo -->
                    <div
                      class="flex h-[62px] w-[62px] items-center justify-center overflow-hidden rounded-full border border-[#e4ddd2] bg-[#f2eee6] text-[20px] font-semibold text-[#786d5e] transition group-hover:-translate-y-1 group-hover:border-[#c9b69e] group-hover:shadow-sm">
                      <img v-if="getVendorLogo(application)" :src="getVendorLogo(application)"
                        :alt="application.vendorName" class="h-full w-full object-cover" />

                      <span v-else>
                        {{ getVendorInitial(application) }}
                      </span>
                    </div>

                    <!-- 攤商名稱 -->
                    <p class="mt-2 w-full truncate text-[11px] font-medium text-[#625e55]"
                      :title="application.vendorName">
                      {{ application.vendorName }}
                    </p>
                  </RouterLink>
                </div>
              </div>
            </div>
          </section>
        </div>
      </article>
    </div>
  </section>
</template>

<style scoped>
/* ========================================
   一般垂直捲軸
======================================== */
.overflow-y-auto::-webkit-scrollbar {
  width: 5px;
}

.overflow-y-auto::-webkit-scrollbar-track {
  background: transparent;
}

.overflow-y-auto::-webkit-scrollbar-thumb {
  background: #d8d0c3;
  border-radius: 999px;
}

.overflow-y-auto::-webkit-scrollbar-thumb:hover {
  background: #bdb3a3;
}

/* ========================================
   其他狀態：水平捲軸
======================================== */
.vendor-scroll {
  scrollbar-width: thin;
  scrollbar-color: #d2c9bc transparent;
}

.vendor-scroll::-webkit-scrollbar {
  height: 6px;
}

.vendor-scroll::-webkit-scrollbar-track {
  background: #f1ede6;
  border-radius: 999px;
}

.vendor-scroll::-webkit-scrollbar-thumb {
  background: #cfc5b7;
  border-radius: 999px;
}

.vendor-scroll::-webkit-scrollbar-thumb:hover {
  background: #b7aa99;
}
</style>
